
import { Component, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { RecruiterService } from '../../services/recruiter';

@Component({
  selector: 'app-recruiter-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './recruiter-dashboard.html',
  styleUrl: './recruiter-dashboard.css'
})
export class RecruiterDashboard {

  isSidebarOpen = false;
  isLoading = false;

  studentId: number | null = null;
  purpose = 'Employment background verification';

  credentials: any[] = [];

  message = '';
  errorMessage = '';

  isSendingRequest = false;
  isLoadingCredentials = false;

  constructor(
    private recruiterService: RecruiterService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  sendConsentRequest(): void {
    this.message = '';
    this.errorMessage = '';

    if (!this.studentId || this.studentId <= 0) {
      this.errorMessage = 'Please enter a valid Student ID.';
      return;
    }

    if (!this.purpose.trim()) {
      this.errorMessage = 'Please enter the purpose of verification.';
      return;
    }

    this.isSendingRequest = true;

    this.recruiterService.sendConsentRequest(
      this.studentId,
      this.purpose.trim()
    ).subscribe({
      next: (response) => {
        this.message =
          response.message || 'Consent request sent successfully.';

        this.isSendingRequest = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Consent request error:', error);

        this.errorMessage =
          error.error?.message ||
          'Unable to send request. Please check the Student ID and try again.';

        this.isSendingRequest = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadStudentCredentials(): void {
    this.message = '';
    this.errorMessage = '';
    this.credentials = [];

    if (!this.studentId || this.studentId <= 0) {
      this.errorMessage = 'Please enter a valid Student ID.';
      return;
    }

    this.isLoadingCredentials = true;

    this.recruiterService
      .getStudentCredentials(this.studentId)
      .subscribe({
        next: (response) => {
          this.credentials = response;
          this.isLoadingCredentials = false;

          if (response.length === 0) {
            this.message = 'No credentials found for this student.';
          }

          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Credential loading error:', error);

          this.errorMessage =
            error.status === 403
              ? 'Access denied. The student must approve your consent request first.'
              : error.error?.message ||
                'Unable to load student credentials.';

          this.isLoadingCredentials = false;
          this.cdr.detectChanges();
        }
      });
  }

  // SIDEBAR SECTION NAVIGATION
  navigateToSection(event: Event, sectionId: string): void {
    event.preventDefault();

    const section = document.getElementById(sectionId);

    if (!section) {
      console.error('Dashboard section not found:', sectionId);
      return;
    }

    this.closeSidebar();

    section.scrollIntoView({
      behavior: 'smooth',
      block: 'start'
    });
  }

  toggleSidebar(): void {
    this.isSidebarOpen = !this.isSidebarOpen;
  }

  closeSidebar(): void {
    this.isSidebarOpen = false;
  }

  logout(): void {
    sessionStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
}
