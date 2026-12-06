import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PageResult } from '../../core/models/paging/page-result';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  ListMyNotificationsRequest,
  MyNotificationDto,
  NotificationRulesDto,
  UnreadCountDto,
} from './notifications-api.model';

@Injectable({
  providedIn: 'root',
})
export class MyNotificationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/my-notifications`;
  private http = inject(HttpClient);

  list(request: ListMyNotificationsRequest): Observable<PageResult<MyNotificationDto>> {
    return this.http.get<PageResult<MyNotificationDto>>(this.baseUrl, { params: buildHttpParams(request as any) });
  }

  unreadCount(): Observable<UnreadCountDto> {
    return this.http.get<UnreadCountDto>(`${this.baseUrl}/unread-count`);
  }

  markRead(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/read`, {});
  }

  markUnread(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/unread`, {});
  }

  markAllRead(): Observable<{ updated: number }> {
    return this.http.put<{ updated: number }>(`${this.baseUrl}/read-all`, {});
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  getRules(): Observable<NotificationRulesDto> {
    return this.http.get<NotificationRulesDto>(`${this.baseUrl}/preferences`);
  }

  saveRules(rules: NotificationRulesDto): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/preferences`, rules);
  }
}
