import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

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
}
