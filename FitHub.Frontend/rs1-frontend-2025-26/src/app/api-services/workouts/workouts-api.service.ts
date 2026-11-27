import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  GetWorkoutByIdQueryDto,
  ListWorkoutsRequest,
  ListWorkoutsResponse,
  UpsertWorkoutCommand,
} from './workouts-api.model';

@Injectable({
  providedIn: 'root',
})
export class WorkoutsApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/Workouts`;
  private http = inject(HttpClient);

  list(request?: ListWorkoutsRequest): Observable<ListWorkoutsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListWorkoutsResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetWorkoutByIdQueryDto> {
    return this.http.get<GetWorkoutByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: UpsertWorkoutCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  update(id: number, payload: UpsertWorkoutCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
