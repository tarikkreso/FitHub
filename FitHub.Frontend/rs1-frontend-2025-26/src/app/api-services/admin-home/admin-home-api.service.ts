import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AdminHomeSummaryDto } from './admin-home-api.model';

@Injectable({
  providedIn: 'root',
})
export class AdminHomeApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/AdminHome`;
  private http = inject(HttpClient);

  getSummary(): Observable<AdminHomeSummaryDto> {
    return this.http.get<AdminHomeSummaryDto>(`${this.baseUrl}/summary`);
  }
}
