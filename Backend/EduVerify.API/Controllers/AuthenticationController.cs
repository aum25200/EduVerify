
using System.Security.Claims;
using EduVerify.API.DTOs.Authentication;
using EduVerify.API.Services;
using EduVerify.Infrastructure.Identity;
using EduVerify.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EduVerify.API.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenService _jwtTokenService;
    private readonly EduVerifyDbContext _context;

    public AuthenticationController(
        UserManager<ApplicationUser> userManager,
        JwtTokenService jwtTokenService,
        EduVerifyDbContext context)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var allowedRoles = new[] { "Student", "Recruiter" };

        if (!allowedRoles.Contains(request.Role))
        {
            return BadRequest(new
            {
                message = "Public registration is allowed only for Student and Recruiter."
            });
        }

        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser != null)
        {
            return Conflict(new
            {
                message = "An account with this email already exists."
            });
        }

        EduVerify.Domain.Entities.Student? student = null;

        if (request.Role == "Student")
        {
            if (string.IsNullOrWhiteSpace(request.StudentCode))
            {
                return BadRequest(new
                {
                    message = "StudentCode is required for student registration."
                });
            }

            student = await _context.Students.FirstOrDefaultAsync(s =>
                s.StudentCode == request.StudentCode &&
                s.Email == request.Email &&
                s.IsActive);

            if (student == null)
            {
                return BadRequest(new
                {
                    message = "No matching active student record was found."
                });
            }

            if (!string.IsNullOrEmpty(student.IdentityUserId))
            {
                return Conflict(new
                {
                    message = "This student record is already linked to an account."
                });
            }
        }

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            UserName = request.Email,
            Email = request.Email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                message = "Registration failed.",
                errors = result.Errors.Select(e => e.Description)
            });
        }

        var roleResult = await _userManager.AddToRoleAsync(user, request.Role);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            return StatusCode(500, new
            {
                message = "Could not assign the user role."
            });
        }

        if (student != null)
        {
            student.IdentityUserId = user.Id;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch
            {
                await _userManager.DeleteAsync(user);

                return StatusCode(500, new
                {
                    message = "Could not link the student record to the account."
                });
            }
        }

        var token = await _jwtTokenService.GenerateTokenAsync(user);

        return StatusCode(201, new
        {
            message = "Registration successful.",
            data = token
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null || !user.IsActive)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        var passwordValid = await _userManager.CheckPasswordAsync(
            user, request.Password);

        if (!passwordValid)
        {
            return Unauthorized(new
            {
                message = "Invalid email or password."
            });
        }

        var token = await _jwtTokenService.GenerateTokenAsync(user);

        return Ok(new
        {
            message = "Login successful.",
            data = token
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null || !user.IsActive)
        {
            return Unauthorized();
        }

        var roles = await _userManager.GetRolesAsync(user);

        var student = await _context.Students
            .AsNoTracking()
            .Where(s => s.IdentityUserId == user.Id)
            .Select(s => new
            {
                s.Id,
                s.StudentCode
            })
            .FirstOrDefaultAsync();

        return Ok(new
        {
            message = "JWT authentication successful.",
            userId = user.Id,
            fullName = user.FullName,
            email = user.Email,
            roles,
            studentId = student?.Id,
            studentCode = student?.StudentCode
        });
    }

    [Authorize(Roles = "Student")]
    [HttpGet("student-access")]
    public IActionResult StudentAccess()
    {
        return Ok(new
        {
            message = "Student access granted.",
            user = User.Identity?.Name,
            role = "Student"
        });
    }

    [Authorize(Roles = "CollegeAdmin")]
    [HttpGet("admin-access")]
    public IActionResult AdminAccess()
    {
        return Ok(new
        {
            message = "College Admin access granted.",
            role = "CollegeAdmin"
        });
    }
}
