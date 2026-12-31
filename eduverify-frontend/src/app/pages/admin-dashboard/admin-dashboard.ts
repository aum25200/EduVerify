
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { AuthService } from '../../services/auth';
import { AdminService } from '../../services/admin';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboard implements OnInit {

  isSidebarOpen = false;
  isLoading = true;
  errorMessage = '';

  user: any = null;
  anomalies: any[] = [];

  isImporting = false;
  isDetecting = false;
  isLoadingAnomalies = false;

  selectedFile: File | null = null;

  successMessage = '';
  actionError = '';

  importResult: any = null;
  detectionResult: any = null;

  studentIdSearch = '';
  credentials: any[] = [];
  isSearchingCredentials = false;
  hasSearchedCredentials = false;

  credentialStudentId = '';
  credentialType = '';
  credentialNumber = '';
  credentialIssuedAt = '';
  credentialFile: File | null = null;

  isUploadingCredential = false;
  isVerifyingCredential = false;
  isRevokingCredential = false;

  constructor(
    private authService: AuthService,
    private adminService: AdminService,
    private router: Router,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadAdminProfile();
  }

  loadAdminProfile(): void {
    this.authService.getCurrentUser().subscribe({
      next: (response) => {
        this.user = response.data ?? response;
        this.isLoading = false;
        this.loadAnomalies();
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Admin profile error:', error);

        this.isLoading = false;
        this.errorMessage = 'Unable to load administrator profile.';

        if (error.status === 401 || error.status === 403) {
          sessionStorage.removeItem('token');
          this.router.navigate(['/login']);
        }

        this.cdr.detectChanges();
      }
    });
  }

  get adminName(): string {
    return this.user?.fullName || 'Administrator';
  }

  get adminRole(): string {
    const roles: string[] = this.user?.roles ?? [];

    if (roles.includes('AICTEAdmin')) {
      return 'AICTE Administrator';
    }

    if (roles.includes('CollegeAdmin')) {
      return 'College Administrator';
    }

    return 'Administrator';
  }

  // DASHBOARD SECTION NAVIGATION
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

  // CSV IMPORT
  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.selectedFile =
      input.files && input.files.length > 0
        ? input.files[0]
        : null;

    this.successMessage = '';
    this.actionError = '';
  }

  importStudents(): void {
    this.successMessage = '';
    this.actionError = '';
    this.importResult = null;

    if (!this.selectedFile) {
      this.actionError = 'Please select a CSV file.';
      return;
    }

    if (!this.selectedFile.name.toLowerCase().endsWith('.csv')) {
      this.actionError = 'Only CSV files are allowed.';
      return;
    }

    this.isImporting = true;

    this.adminService.importStudents(this.selectedFile).subscribe({
      next: (response) => {
        this.importResult = response;
        this.successMessage =
          response.message || 'Student import completed.';

        this.isImporting = false;
        this.selectedFile = null;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Student import error:', error);

        this.actionError =
          error.error?.message || 'Student import failed.';

        this.isImporting = false;
        this.cdr.detectChanges();
      }
    });
  }

  // ANOMALY MANAGEMENT
  detectAnomalies(): void {
    this.successMessage = '';
    this.actionError = '';
    this.detectionResult = null;

    this.isDetecting = true;

    this.adminService.detectAnomalies().subscribe({
      next: (response) => {
        this.detectionResult = response;

        this.successMessage =
          response.message || 'Anomaly detection completed.';

        this.isDetecting = false;
        this.loadAnomalies();
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Anomaly detection error:', error);

        this.actionError =
          error.error?.message || 'Anomaly detection failed.';

        this.isDetecting = false;
        this.cdr.detectChanges();
      }
    });
  }

  loadAnomalies(): void {
    this.isLoadingAnomalies = true;

    this.adminService.getAnomalies().subscribe({
      next: (response) => {
        this.anomalies = Array.isArray(response)
          ? response
          : response.data ?? response.anomalies ?? [];

        this.isLoadingAnomalies = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Anomaly loading error:', error);

        this.actionError =
          error.error?.message || 'Unable to load anomalies.';

        this.isLoadingAnomalies = false;
        this.cdr.detectChanges();
      }
    });
  }

  resolveAnomaly(anomalyId: number): void {
    this.successMessage = '';
    this.actionError = '';

    this.adminService.resolveAnomaly(anomalyId).subscribe({
      next: () => {
        this.successMessage = 'Anomaly resolved successfully.';
        this.loadAnomalies();
      },
      error: (error) => {
        console.error('Anomaly resolution error:', error);

        this.actionError =
          error.error?.message || 'Unable to resolve anomaly.';

        this.cdr.detectChanges();
      }
    });
  }

  // CREDENTIAL SEARCH
  searchCredentials(): void {
    this.successMessage = '';
    this.actionError = '';

    const studentId = Number(this.studentIdSearch);

    if (!Number.isInteger(studentId) || studentId <= 0) {
      this.actionError = 'Please enter a valid Student ID.';
      return;
    }

    this.isSearchingCredentials = true;
    this.hasSearchedCredentials = false;
    this.credentials = [];

    this.adminService.getStudentCredentials(studentId).subscribe({
      next: (response) => {
        this.credentials = Array.isArray(response)
          ? response
          : response.data ?? response.credentials ?? [];

        this.hasSearchedCredentials = true;
        this.isSearchingCredentials = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Credential search error:', error);

        this.actionError =
          error.error?.message ||
          'Unable to retrieve credentials for this student.';

        this.hasSearchedCredentials = true;
        this.isSearchingCredentials = false;
        this.cdr.detectChanges();
      }
    });
  }

  // PDF SELECTION
  onCredentialFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.credentialFile =
      input.files && input.files.length > 0
        ? input.files[0]
        : null;

    this.actionError = '';

    if (this.credentialFile) {
      const file = this.credentialFile;

      if (
        file.type !== 'application/pdf' &&
        !file.name.toLowerCase().endsWith('.pdf')
      ) {
        this.actionError = 'Please select a PDF document.';
        this.credentialFile = null;
        input.value = '';
        return;
      }

      if (file.size > 5 * 1024 * 1024) {
        this.actionError = 'PDF file must not exceed 5 MB.';
        this.credentialFile = null;
        input.value = '';
      }
    }
  }

  // UPLOAD CREDENTIAL
  uploadCredential(): void {
    this.successMessage = '';
    this.actionError = '';

    const studentId = Number(this.credentialStudentId);

    if (!Number.isInteger(studentId) || studentId <= 0) {
      this.actionError = 'Enter a valid Student ID.';
      return;
    }

    if (!this.credentialType.trim()) {
      this.actionError = 'Enter the credential type.';
      return;
    }

    if (!this.credentialNumber.trim()) {
      this.actionError = 'Enter the credential number.';
      return;
    }

    if (!this.credentialIssuedAt) {
      this.actionError = 'Select the issue date.';
      return;
    }

    if (!this.credentialFile) {
      this.actionError = 'Please select a PDF document.';
      return;
    }

    this.isUploadingCredential = true;

    this.adminService.uploadCredential(
      studentId,
      this.credentialType.trim(),
      this.credentialNumber.trim(),
      this.credentialIssuedAt,
      this.credentialFile
    ).subscribe({
      next: (response) => {
        this.successMessage =
          response.message || 'Credential uploaded successfully.';

        this.isUploadingCredential = false;

        this.credentialStudentId = '';
        this.credentialType = '';
        this.credentialNumber = '';
        this.credentialIssuedAt = '';
        this.credentialFile = null;

        this.searchCredentialsForStudent(studentId);
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Credential upload error:', error);

        this.actionError =
          error.error?.message || 'Credential upload failed.';

        this.isUploadingCredential = false;
        this.cdr.detectChanges();
      }
    });
  }

  private searchCredentialsForStudent(studentId: number): void {
    this.studentIdSearch = studentId.toString();
    this.searchCredentials();
  }

  // VERIFY CREDENTIAL
  verifyCredential(credentialId: number): void {
    this.successMessage = '';
    this.actionError = '';
    this.isVerifyingCredential = true;

    this.adminService.verifyCredential(credentialId).subscribe({
      next: () => {
        this.successMessage = 'Credential verified successfully.';
        this.isVerifyingCredential = false;

        if (this.studentIdSearch) {
          this.searchCredentialsForStudent(
            Number(this.studentIdSearch)
          );
        }

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Credential verification error:', error);

        this.actionError =
          error.error?.message || 'Unable to verify credential.';

        this.isVerifyingCredential = false;
        this.cdr.detectChanges();
      }
    });
  }

  // REVOKE CREDENTIAL
  revokeCredential(credentialId: number): void {
    const confirmed = window.confirm(
      'Are you sure you want to revoke this credential? This action may not be reversible.'
    );

    if (!confirmed) {
      return;
    }

    this.successMessage = '';
    this.actionError = '';
    this.isRevokingCredential = true;

    this.adminService.revokeCredential(credentialId).subscribe({
      next: () => {
        this.successMessage = 'Credential revoked successfully.';
        this.isRevokingCredential = false;

        if (this.studentIdSearch) {
          this.searchCredentialsForStudent(
            Number(this.studentIdSearch)
          );
        }

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Credential revocation error:', error);

        this.actionError =
          error.error?.message || 'Unable to revoke credential.';

        this.isRevokingCredential = false;
        this.cdr.detectChanges();
      }
    });
  }

  // SIDEBAR
  toggleSidebar(): void {
    this.isSidebarOpen = !this.isSidebarOpen;
  }

  closeSidebar(): void {
    this.isSidebarOpen = false;
  }

  // LOGOUT
  logout(): void {
    sessionStorage.removeItem('token');
    this.router.navigate(['/login']);
  }
}
