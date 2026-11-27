import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  GetExerciseByIdQueryDto,
  ListExercisesRequest,
  ListExercisesResponse,
  UpsertExerciseCommand,
} from './exercises-api.model';

@Injectable({
  providedIn: 'root',
})
export class ExercisesApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/Exercises`;
  private http = inject(HttpClient);

  list(request?: ListExercisesRequest): Observable<ListExercisesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListExercisesResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetExerciseByIdQueryDto> {
    return this.http.get<GetExerciseByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: UpsertExerciseCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  update(id: number, payload: UpsertExerciseCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
