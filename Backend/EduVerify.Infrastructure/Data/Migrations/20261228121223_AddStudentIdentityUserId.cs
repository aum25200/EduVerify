
using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduVerify.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261228121223_AddStudentIdentityUserId : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Add IdentityUserId column to Students table
        migrationBuilder.AddColumn<string>(
            name: "IdentityUserId",
            table: "Students",
            type: "nvarchar(max)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Remove IdentityUserId column if migration is rolled back
        migrationBuilder.DropColumn(
            name: "IdentityUserId",
            table: "Students");
    }
}
