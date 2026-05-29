import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface SystemStatusDto {
  environmentName: string;
  serverTimeUtc: string;
  databaseReachable: boolean;
  usersCount: number;
  ordersCount: number;
  latestAudit?: {
    id: number;
    type: string;
    content?: string | null;
    dateTimeUtc: string;
  } | null;
}

export interface SystemProcessDto {
  key: string;
  name: string;
  category: string;
  status: string;
  lastRunUtc?: string | null;
  nextRunUtc?: string | null;
  details: string;
  source: string;
  runCount: number;
  isScheduled: boolean;
  checkedAtUtc: string;
}

export interface SystemProcessTriggerResultDto {
  key: string;
  name: string;
  status: string;
  requestedAtUtc: string;
}

@Injectable({ providedIn: 'root' })
export class SystemStatusApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/admin/system`;

  status(): Observable<SystemStatusDto> {
    return this.http.get<SystemStatusDto>(`${this.baseUrl}/status`);
  }

  processes(): Observable<SystemProcessDto[]> {
    return this.http.get<SystemProcessDto[]>(`${this.baseUrl}/processes`);
  }

  triggerProcess(key: string): Observable<SystemProcessTriggerResultDto> {
    return this.http.post<SystemProcessTriggerResultDto>(`${this.baseUrl}/processes/${key}/trigger`, {});
  }
}
