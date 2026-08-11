import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export interface DynamicFormSummaryDto {
  key: string;
  title: string;
  description: string;
}

export interface DynamicFormDefinitionDto {
  key: string;
  title: string;
  description: string;
  fields: DynamicFormFieldDto[];
}

export interface DynamicFormFieldDto {
  name: string;
  label: string;
  type: 'text' | 'email' | 'textarea' | 'select' | 'autocomplete';
  required: boolean;
  options?: string[] | null;
  optionValues?: string[] | null;
  minLength?: number | null;
  maxLength?: number | null;
  autocompleteSource?: string | null;
}

export interface SubmitDynamicFormCommand {
  values: Record<string, string | null>;
}

export interface SubmitDynamicFormResponse {
  id: number;
  fitnessCenterId?: number | null;
}

export interface DynamicFormSubmissionDto {
  id: number;
  formKey: string;
  summary: string;
  values: Record<string, string | null>;
  submittedBy: string;
  createdAtUtc: string;
}

export class ListDynamicFormSubmissionsRequest extends BasePagedQuery {
}

@Injectable({ providedIn: 'root' })
export class DynamicFormsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/admin/dynamic-forms`;

  list(): Observable<DynamicFormSummaryDto[]> {
    return this.http.get<DynamicFormSummaryDto[]>(this.baseUrl);
  }

  get(key: string): Observable<DynamicFormDefinitionDto> {
    return this.http.get<DynamicFormDefinitionDto>(`${this.baseUrl}/${key}`);
  }

  searchOptions(source: string, search?: string | null): Observable<string[]> {
    const params = search ? { search } : undefined;
    return this.http.get<string[]>(`${this.baseUrl}/options/${source}`, { params });
  }

  submit(key: string, payload: SubmitDynamicFormCommand): Observable<SubmitDynamicFormResponse> {
    return this.http.post<SubmitDynamicFormResponse>(`${this.baseUrl}/${key}/submissions`, payload);
  }

  listSubmissions(
    key: string,
    request?: ListDynamicFormSubmissionsRequest
  ): Observable<PageResult<DynamicFormSubmissionDto>> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<PageResult<DynamicFormSubmissionDto>>(
      `${this.baseUrl}/${key}/submissions`,
      { params }
    );
  }
}
