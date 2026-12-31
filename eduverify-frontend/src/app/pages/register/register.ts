
import { Component, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {

  fullName = '';
  email = '';
  password = '';
  role = 'Student';
  studentCode = '';

  message = '';
  isLoading = false;
  showSuccessPopup = false;

  constructor(
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  onSubmit(): void {

    if (!this.fullName.trim() || !this.email.trim() || !this.password) {
      this.message = 'Please fill in all required fields.';
      return;
    }

    if (this.role === 'Student' && !this.studentCode.trim()) {
      this.message = 'Please enter your Student Code.';
      return;
    }

    this.isLoading = true;
    this.message = '';

    this.authService.register({
      fullName: this.fullName.trim(),
      email: this.email.trim(),
      password: this.password,
      role: this.role,
      studentCode: this.role === 'Student'
        ? this.studentCode.trim()
        : ''
    }).subscribe({

      next: (response) => {

        if (response.data?.token) {
          sessionStorage.setItem('token', response.data.token);
        }

        this.isLoading = false;
        this.showSuccessPopup = true;
        this.cdr.detectChanges();

        console.log('Registration response:', response);
      },

      error: (error) => {

        console.error('Registration error:', error);

        this.message =
          error.error?.message ||
          'Registration failed. Please try again.';

        this.isLoading = false;
        this.cdr.detectChanges();
      }

    });
  }

  continueToLogin(): void {
    sessionStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
}
