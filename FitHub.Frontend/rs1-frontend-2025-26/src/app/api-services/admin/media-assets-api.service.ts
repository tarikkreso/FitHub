import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface MediaAssetDto {
  id: string;
  fileName: string;
  url: string;
  category: string;
  sizeBytes: number;
  contentType: string;
  uploadedAtUtc: string;
}

@Injectable({ providedIn: 'root' })
export class MediaAssetsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/api/admin/media-assets`;

  list(): Observable<MediaAssetDto[]> {
    return this.http.get<MediaAssetDto[]>(this.baseUrl);
  }

  upload(file: File, category: string): Observable<MediaAssetDto> {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('category', category);
    return this.http.post<MediaAssetDto>(this.baseUrl, formData);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
