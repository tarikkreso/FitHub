// users-api.service.ts
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { GetUserByIdQueryDto, ListUsersRequest, ListUsersResponse, UpdateUserCommand } from './users-api.models';

@Injectable({
  providedIn: 'root',
})
export class UsersApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/Users`;
  private http = inject(HttpClient);

  /**
   * GET /Users
   */
  list(request?: ListUsersRequest): Observable<ListUsersResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListUsersResponse>(this.baseUrl, { params });
  }

  /**
   * GET /Users/{id}
   */
  getById(id: number): Observable<GetUserByIdQueryDto> {
    return this.http.get<GetUserByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * PUT /Users/{id}
   */
  update(id: number, payload: UpdateUserCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
