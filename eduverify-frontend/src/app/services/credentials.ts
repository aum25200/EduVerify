import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api.config';

@Injectable({
  providedIn: 'root'
})
export class CredentialsService {

  private apiUrl = `${API_BASE_URL}/credentials`;

  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
  }

  getStudentCredentials(studentId: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.apiUrl}/student/${studentId}`,
      { headers: this.getHeaders() }
    );
  }

  getCredentialQrCode(credentialId: number): Observable<Blob> {
    return this.http.get(
      `${this.apiUrl}/${credentialId}/qrcode`,
      {
        headers: this.getHeaders(),
        responseType: 'blob'
      }
    );
  }

  getPublicVerificationUrl(credentialNumber: string): string {
    return `${this.apiUrl}/verify/${encodeURIComponent(credentialNumber)}`;
  }
}