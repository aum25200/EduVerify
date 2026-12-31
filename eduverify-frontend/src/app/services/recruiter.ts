import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api.config';

@Injectable({
  providedIn: 'root'
})
export class RecruiterService {

  private consentApiUrl = `${API_BASE_URL}/consent-requests`;

  private credentialsApiUrl = `${API_BASE_URL}/credentials`;

  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  sendConsentRequest(
    studentId: number,
    purpose: string
  ): Observable<any> {
    return this.http.post<any>(
      this.consentApiUrl,
      {
        studentId: studentId,
        purpose: purpose
      },
      { headers: this.getHeaders() }
    );
  }

  getStudentCredentials(studentId: number): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.credentialsApiUrl}/student/${studentId}`,
      { headers: this.getHeaders() }
    );
  }
}