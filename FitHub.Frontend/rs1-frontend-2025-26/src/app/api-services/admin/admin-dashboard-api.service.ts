import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface AdminRevenuePointDto {
  month: string;
  revenue: number;
}

export interface AdminDashboardSummaryDto {
  usersCount: number;
  ordersCount: number;
  revenueTotal: number;
  productsCount: number;
  fitnessPlansCount: number;
  blogPostsCount: number;
  revenueByMonth: AdminRevenuePointDto[];
}

@Injectable({ providedIn: 'root' })
export class AdminDashboardApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/admin/dashboard`;
  private http = inject(HttpClient);

  summary(): Observable<AdminDashboardSummaryDto> {
    return this.http.get<AdminDashboardSummaryDto>(`${this.baseUrl}/summary`);
  }
}
