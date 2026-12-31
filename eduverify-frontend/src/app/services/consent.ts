import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api.config';

@Injectable({
  providedIn: 'root'
})
export class ConsentService {

  private apiUrl = `${API_BASE_URL}/consent-requests`;

  constructor(private http: HttpClient) {}

  private getHeaders(): HttpHeaders {
    const token = sessionStorage.getItem('token');

    return new HttpHeaders({
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json'
    });
  }

  getMyRequests(): Observable<any[]> {
    return this.http.get<any[]>(
      `${this.apiUrl}/my-requests`,
      { headers: this.getHeaders() }
    );
  }

  respondToRequest(
    requestId: number,
    status: 'Approved' | 'Rejected'
  ): Observable<any> {
    return this.http.put<any>(
      `${this.apiUrl}/${requestId}/respond`,
      JSON.stringify(status),
      { headers: this.getHeaders() }
    );
  }
}