import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';

export interface AdminReportRequest {
  reportType: 'sales' | 'plans' | 'users';
  startDate?: string | null;
  endDate?: string | null;
  userId?: number | null;
  fitnessPlanId?: number | null;
  centerId?: number | null;
}

export interface AdminReportDto {
  title: string;
  startDate?: string | null;
  endDate?: string | null;
  recordsCount: number;
  /** Per-report-type summary metric label, or null when the report has none. */
  summaryLabel?: string | null;
  /** Preformatted value matching summaryLabel, or null. */
  summaryValue?: string | null;
  headers: string[];
  rows: string[][];
}

@Injectable({ providedIn: 'root' })
export class AdminReportsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/admin/reports`;

  get(request: AdminReportRequest): Observable<AdminReportDto> {
    return this.http.get<AdminReportDto>(this.baseUrl, { params: buildHttpParams(request as any) });
  }
}
