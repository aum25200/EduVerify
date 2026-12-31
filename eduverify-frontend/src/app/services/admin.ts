
import { Injectable } from '@angular/core';
import {
  HttpClient,
  HttpHeaders
} from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AdminService {

  private apiUrl = '/api';

  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  // Bulk student CSV import
  importStudents(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<any>(
      `${this.apiUrl}/import/students`,
      formData,
      { headers: this.getHeaders() }
    );
  }

  // Run anomaly detection
  detectAnomalies(): Observable<any> {
    return this.http.post<any>(
      `${this.apiUrl}/anomalies/detect`,
      {},
      { headers: this.getHeaders() }
    );
  }

  // Get all anomalies
  getAnomalies(): Observable<any> {
    return this.http.get<any>(
      `${this.apiUrl}/anomalies`,
      { headers: this.getHeaders() }
    );
  }

  // Get anomalies for a student
  getStudentAnomalies(studentId: number): Observable<any> {
    return this.http.get<any>(
      `${this.apiUrl}/anomalies/student/${studentId}`,
      { headers: this.getHeaders() }
    );
  }

  // Resolve anomaly
  resolveAnomaly(anomalyId: number): Observable<any> {
    return this.http.put<any>(
      `${this.apiUrl}/anomalies/${anomalyId}/resolve`,
      {},
      { headers: this.getHeaders() }
    );
  }

  // Get student credentials
  getStudentCredentials(studentId: number): Observable<any> {
    return this.http.get<any>(
      `${this.apiUrl}/credentials/student/${studentId}`,
      { headers: this.getHeaders() }
    );
  }

  // Upload credential PDF
  uploadCredential(
    studentId: number,
    credentialType: string,
    credentialNumber: string,
    issuedAt: string,
    file: File
  ): Observable<any> {

    const formData = new FormData();

    formData.append('studentId', studentId.toString());
    formData.append('credentialType', credentialType);
    formData.append('credentialNumber', credentialNumber);
    formData.append('issuedAt', issuedAt);
    formData.append('file', file);

    return this.http.post<any>(
      `${this.apiUrl}/credentials`,
      formData,
      { headers: this.getHeaders() }
    );
  }

  // Verify credential
  verifyCredential(credentialId: number): Observable<any> {
    return this.http.patch<any>(
      `${this.apiUrl}/credentials/${credentialId}/verify`,
      {},
      { headers: this.getHeaders() }
    );
  }

  // Revoke credential
  revokeCredential(credentialId: number): Observable<any> {
    return this.http.patch<any>(
      `${this.apiUrl}/credentials/${credentialId}/revoke`,
      {},
      { headers: this.getHeaders() }
    );
  }
}

