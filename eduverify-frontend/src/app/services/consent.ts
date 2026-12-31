
import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ConsentService {

  private apiUrl = '/api/consent-requests';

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

