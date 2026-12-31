
import {
  Component,
  OnInit,
  OnDestroy,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

import { AuthService } from '../../services/auth';

import {
  AcademicRecordsService,
  AcademicRecord
} from '../../services/academic-records';

import { CredentialsService } from '../../services/credentials';
import { ConsentService } from '../../services/consent';

@Component({
  selector: 'app-student-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './student-dashboard.html',
  styleUrl: './student-dashboard.css'
})
export class StudentDashboard implements OnInit, OnDestroy {

  isSidebarOpen = false;
  isLoading = true;
  isAcademicLoading = false;
  isCredentialsLoading = false;
  isConsentLoading = false;

  errorMessage = '';
  academicError = '';
  credentialsError = '';
  consentError = '';
  consentMessage = '';

  user: any = null;

  academicRecords: AcademicRecord[] = [];
  credentials: any[] = [];
  consentRequests: any[] = [];

  respondingRequestId: number | null = null;

  // QR CODE PROPERTIES
  isQrModalOpen = false;
  isQrLoading = false;
  qrError = '';
  qrCodeUrl = '';
  selectedCredential: any = null;
  publicVerificationUrl = '';

  constructor(
    private router: Router,
    private authService: AuthService,
    private academicRecordsService: AcademicRecordsService,
    private credentialsService: CredentialsService,
    private consentService: ConsentService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadUserProfile();
  }

  ngOnDestroy(): void {
    this.clearQrCode();
  }

  get verifiedRecordsCount(): number {
    return this.academicRecords.filter(
      record => record.isVerified
    ).length;
  }

  get pendingRecordsCount(): number {
    return this.academicRecords.filter(
      record => !record.isVerified
    ).length;
  }

  get pendingConsentCount(): number {
    return this.consentRequests.filter(
      request => request.status === 'Pending'
    ).length;
  }

  loadUserProfile(): void {
    this.authService.getCurrentUser().subscribe({
      next: (response) => {
        this.user = response.data ?? response;
        this.isLoading = false;

        if (this.user?.studentId) {
          this.loadAcademicRecords(this.user.studentId);
          this.loadCredentials(this.user.studentId);
          this.loadConsentRequests();
        } else {
          this.academicError =
            'No student record is linked to this account.';
        }

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Profile loading error:', error);
        this.isLoading = false;
        this.errorMessage =
          'Unable to load your profile. Please log in again.';

        if (error.status === 401) {
          sessionStorage.removeItem('token');
          this.router.navigate(['/login']);
        }

        this.cdr.detectChanges();
      }
    });
  }

  loadAcademicRecords(studentId: number): void {
    this.isAcademicLoading = true;
    this.academicError = '';

    this.academicRecordsService
      .getStudentRecords(studentId)
      .subscribe({
        next: (records) => {
          this.academicRecords = records;
          this.isAcademicLoading = false;
          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Academic records error:', error);
          this.academicError =
            'Unable to load academic records. Please try again.';
          this.isAcademicLoading = false;
          this.cdr.detectChanges();
        }
      });
  }

  loadCredentials(studentId: number): void {
    this.isCredentialsLoading = true;
    this.credentialsError = '';

    this.credentialsService
      .getStudentCredentials(studentId)
      .subscribe({
        next: (response) => {
          this.credentials = response;
          this.isCredentialsLoading = false;
          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Credentials loading error:', error);
          this.credentialsError =
            'Unable to load credentials. Please try again.';
          this.isCredentialsLoading = false;
          this.cdr.detectChanges();
        }
      });
  }

  openQrCode(credential: any): void {
    this.clearQrCode();

    this.selectedCredential = credential;
    this.isQrModalOpen = true;
    this.isQrLoading = true;
    this.qrError = '';

    this.publicVerificationUrl =
      this.credentialsService.getPublicVerificationUrl(
        credential.credentialNumber
      );

    this.credentialsService
      .getCredentialQrCode(credential.id)
      .subscribe({
        next: (imageBlob) => {
          if (!imageBlob || imageBlob.size === 0) {
            this.qrError = 'QR code image is empty.';
            this.isQrLoading = false;
            this.cdr.detectChanges();
            return;
          }

          this.qrCodeUrl = URL.createObjectURL(imageBlob);
          this.isQrLoading = false;
          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('QR code loading error:', error);
          this.qrError =
            'Unable to load QR code. Please try again.';
          this.isQrLoading = false;
          this.cdr.detectChanges();
        }
      });
  }

  closeQrCode(): void {
    this.isQrModalOpen = false;
    this.selectedCredential = null;
    this.publicVerificationUrl = '';
    this.clearQrCode();
  }

  private clearQrCode(): void {
    if (this.qrCodeUrl) {
      URL.revokeObjectURL(this.qrCodeUrl);
    }

    this.qrCodeUrl = '';
  }

  openPublicVerification(): void {
    if (this.publicVerificationUrl) {
      window.open(
        this.publicVerificationUrl,
        '_blank',
        'noopener,noreferrer'
      );
    }
  }

  // DOWNLOAD QR CODE
  downloadQrCode(): void {
    if (!this.qrCodeUrl || !this.selectedCredential) {
      return;
    }

    const link = document.createElement('a');

    link.href = this.qrCodeUrl;
    link.download =
      `EduVerify-${this.selectedCredential.credentialNumber}-QR.png`;

    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
  }

  loadConsentRequests(): void {
    this.isConsentLoading = true;
    this.consentError = '';

    this.consentService.getMyRequests().subscribe({
      next: (response) => {
        this.consentRequests = response;
        this.isConsentLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Consent requests error:', error);
        this.consentError =
          'Unable to load consent requests. Please try again.';
        this.isConsentLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  respondToConsent(
    requestId: number,
    status: 'Approved' | 'Rejected'
  ): void {
    this.respondingRequestId = requestId;
    this.consentMessage = '';
    this.consentError = '';

    this.consentService
      .respondToRequest(requestId, status)
      .subscribe({
        next: () => {
          const request = this.consentRequests.find(
            item => item.id === requestId
          );

          if (request) {
            request.status = status;
            request.respondedAt = new Date().toISOString();
          }

          this.consentMessage =
            status === 'Approved'
              ? 'Access request approved successfully.'
              : 'Access request rejected successfully.';

          this.respondingRequestId = null;
          this.cdr.detectChanges();
        },
        error: (error) => {
          console.error('Consent response error:', error);
          this.consentError =
            error.error?.message ||
            'Unable to process this request. Please try again.';
          this.respondingRequestId = null;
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
