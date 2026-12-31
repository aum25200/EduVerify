
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api.config';

@Injectable({
  providedIn: 'root'
})
export class AdminService {

  private apiUrl = API_BASE_URL;

  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  importStudents(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);

    return this.http.post<any>(
      `${this.apiUrl}/import/students`,
      formData,
      { headers: this.getHeaders() }
    );
  }

  detectAnomalies(): Observable<any> {
    return this.http.post<any>(
      `${this.apiUrl}/anomalies/detect`,
      {},
      { headers: this.getHeaders() }
    );
  }

  getAnomalies(): Observable<any> {
    return this.http.get<any>(
      `${this.apiUrl}/anomalies`,
      { headers: this.getHeaders() }
    );
  }

  getStudentAnomalies(studentId: number): Observable<any> {
    return this.http.get<any>(
      `${this.apiUrl}/anomalies/student/${studentId}`,
      { headers: this.getHeaders() }
    );
  }

  resolveAnomaly(anomalyId: number): Observable<any> {
    return this.http.put<any>(
      `${this.apiUrl}/anomalies/${anomalyId}/resolve`,
      {},
      { headers: this.getHeaders() }
    );
  }

  getStudentCredentials(studentId: number): Observable<any> {
    return this.http.get<any>(
      `${this.apiUrl}/credentials/student/${studentId}`,
      { headers: this.getHeaders() }
    );
  }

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

  verifyCredential(credentialId: number): Observable<any> {
    return this.http.patch<any>(
      `${this.apiUrl}/credentials/${credentialId}/verify`,
      {},
      { headers: this.getHeaders() }
    );
  }

  revokeCredential(credentialId: number): Observable<any> {
    return this.http.patch<any>(
      `${this.apiUrl}/credentials/${credentialId}/revoke`,
      {},
      { headers: this.getHeaders() }
    );
  }
}
