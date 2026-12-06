import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  FitnessPlanContentDto,
  FitnessPlanTypeDto,
  GetFitnessPlanByIdQueryDto,
  ListFitnessPlansRequest,
  ListFitnessPlansResponse,
  ListFitnessPlansQueryDto,
  UpsertFitnessPlanCommand
} from './fitness-plans-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';


@Injectable({
  providedIn: 'root',
})
export class FitnessPlansService {
  private readonly baseUrl = `${environment.apiUrl}/api/FitnessPlans`;
  private http = inject(HttpClient);
  
    /**
     * GET /FitnessPlans
     */
    list(request?: ListFitnessPlansRequest): Observable<ListFitnessPlansResponse> {
      const params = request ? buildHttpParams(request as any) : undefined;
  
      return this.http.get<ListFitnessPlansResponse>(this.baseUrl, {
        params,
      });
    }

    getByID(planID: number): Observable<ListFitnessPlansQueryDto> {
      return this.http.get<ListFitnessPlansQueryDto>(`${this.baseUrl}/${planID}`);
    }

    getRecommendations(): Observable<ListFitnessPlansQueryDto[]> {
    return this.http.get<ListFitnessPlansQueryDto[]>(`${this.baseUrl}/recommendations`);
  }

  getById(id: number): Observable<GetFitnessPlanByIdQueryDto> {
    return this.http.get<GetFitnessPlanByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  getContent(id: number): Observable<FitnessPlanContentDto> {
    return this.http.get<FitnessPlanContentDto>(`${this.baseUrl}/${id}/content`);
  }

  listTypes(): Observable<FitnessPlanTypeDto[]> {
    return this.http.get<FitnessPlanTypeDto[]>(`${this.baseUrl}/types`);
  }

  create(payload: UpsertFitnessPlanCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  update(id: number, payload: UpsertFitnessPlanCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
  
}