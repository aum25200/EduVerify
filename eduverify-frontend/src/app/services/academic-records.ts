import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from './api.config';

export interface AcademicRecord {
  id: number;
  studentId: number;
  courseName: string;
  semester: string;
  cgpa: number;
  passingYear: number;
  createdAt: string;
  isVerified: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class AcademicRecordsService {

  private apiUrl = `${API_BASE_URL}/academicrecords`;

  constructor(private http: HttpClient) {}

  getStudentRecords(studentId: number): Observable<AcademicRecord[]> {
    const token = sessionStorage.getItem('token');

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<AcademicRecord[]>(
      `${this.apiUrl}/student/${studentId}`,
      { headers }
    );
  }
}