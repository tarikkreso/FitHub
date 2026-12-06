import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  GetNotificationByIdQueryDto,
  ListNotificationsRequest,
  ListNotificationsResponse,
  UpsertNotificationCommand,
} from './notifications-api.model';

@Injectable({
  providedIn: 'root',
})
export class NotificationsApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/Notifications`;
  private http = inject(HttpClient);

  list(request?: ListNotificationsRequest): Observable<ListNotificationsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListNotificationsResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetNotificationByIdQueryDto> {
    return this.http.get<GetNotificationByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: UpsertNotificationCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  update(id: number, payload: UpsertNotificationCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
