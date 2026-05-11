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

@Injectable({ providedIn: 'root' })
export class SystemStatusApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/admin/system`;

  status(): Observable<SystemStatusDto> {
    return this.http.get<SystemStatusDto>(`${this.baseUrl}/status`);
  }
}
