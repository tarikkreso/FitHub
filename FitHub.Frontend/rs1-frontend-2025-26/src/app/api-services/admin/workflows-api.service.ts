import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { buildHttpParams } from '../../core/models/build-http-params';

/**
 * Query parameters for GET /api/admin/workflows
 * Corresponds to: ListWorkflowsQuery.cs
 */
export class ListWorkflowsRequest extends BasePagedQuery {
  /** Free-text match over title and description. */
  search?: string | null;
  /** Filter by activation state; null returns both. */
  isActive?: boolean | null;
}

/** Corresponds to: WorkflowDto.cs */
export interface WorkflowDto {
  id: number;
  key: string;
  title: string;
  subtitle: string;
  description: string;
  icon: string;
  isActive: boolean;
  triggerKey?: string | null;
  createdAtUtc: string;
}

/** Corresponds to: CreateWorkflowCommand.cs */
export interface CreateWorkflowCommand {
  title: string;
  subtitle: string;
  description: string;
  icon: string;
  isActive: boolean;
  triggerKey?: string | null;
}

@Injectable({ providedIn: 'root' })
export class WorkflowsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/admin/workflows`;

  list(request?: ListWorkflowsRequest): Observable<PageResult<WorkflowDto>> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<PageResult<WorkflowDto>>(this.baseUrl, { params });
  }

  create(payload: CreateWorkflowCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  /** Activates a paused workflow, or pauses an active one. */
  toggle(id: number): Observable<{ id: number; isActive: boolean }> {
    return this.http.post<{ id: number; isActive: boolean }>(`${this.baseUrl}/${id}/toggle`, {});
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
