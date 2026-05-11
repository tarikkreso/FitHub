import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  CreateProductCategoryCommand,
  ListProductCategoriesRequest,
  ListProductCategoriesResponse,
  ProductCategoryDto,
  UpdateProductCategoryCommand,
} from './product-categories-api.models';

@Injectable({ providedIn: 'root' })
export class ProductCategoriesApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/ProductCategories`;
  private http = inject(HttpClient);

  list(request?: ListProductCategoriesRequest): Observable<ListProductCategoriesResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListProductCategoriesResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<ProductCategoryDto> {
    return this.http.get<ProductCategoryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateProductCategoryCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateProductCategoryCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  enable(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/enable`, {});
  }

  disable(id: number): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}/disable`, {});
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
