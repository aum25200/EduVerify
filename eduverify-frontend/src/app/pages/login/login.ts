
import { Component, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../services/auth';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  email = '';
  password = '';

  message = '';
  isLoading = false;
  showSuccessPopup = false;

  private dashboardUrl = '';

  constructor(
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  onSubmit(): void {

    if (!this.email.trim() || !this.password) {
      this.message = 'Please enter your email and password.';
      return;
    }

    this.isLoading = true;
    this.message = '';

    this.authService.login({
      email: this.email.trim(),
      password: this.password
    }).subscribe({

      next: (response) => {

        console.log('Login response:', response);

        const token = response.data?.token;

        if (!token) {
          this.message = 'Login response did not contain a token.';
          this.isLoading = false;
          this.cdr.detectChanges();
          return;
        }

        sessionStorage.setItem('token', token);

        this.loadUserRole();

      },

      error: (error) => {

        console.error('Login error:', error);

        this.message =
          error.error?.message ||
          'Login failed. Please check your credentials.';

        this.isLoading = false;
        this.cdr.detectChanges();

      }

    });

  }

  private loadUserRole(): void {

    this.authService.getCurrentUser().subscribe({

      next: (response) => {

        console.log('Logged-in user profile:', response);

        const user = response.data ?? response;

        const roles: string[] = user.roles ?? [];

        if (roles.includes('Student')) {

          this.dashboardUrl = '/student-dashboard';

        } else if (roles.includes('Recruiter')) {

          this.dashboardUrl = '/recruiter-dashboard';

        } else if (
          roles.includes('CollegeAdmin') ||
          roles.includes('AICTEAdmin')
        ) {

          this.dashboardUrl = '/admin-dashboard';

        } else {

          sessionStorage.removeItem('token');

          this.message = 'Your account does not have an authorized role.';
          this.isLoading = false;
          this.cdr.detectChanges();
          return;

        }

        this.showSuccessPopup = true;
        this.isLoading = false;
        this.cdr.detectChanges();

      },

      error: (error) => {

        console.error('Profile loading error:', error);

        sessionStorage.removeItem('token');

        this.message =
          'Unable to identify your account role. Please try again.';

        this.isLoading = false;
        this.cdr.detectChanges();

      }

    });

  }

  continueToDashboard(): void {

    this.showSuccessPopup = false;

    if (this.dashboardUrl) {
      this.router.navigate([this.dashboardUrl]);
    }

  }

}
