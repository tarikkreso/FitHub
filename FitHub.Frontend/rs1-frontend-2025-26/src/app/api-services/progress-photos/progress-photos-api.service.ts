import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { buildHttpParams } from '../../core/models/build-http-params';

export const PHOTO_POSES = ['Front', 'Side', 'Back', 'Other'];

export class ListProgressPhotosRequest extends BasePagedQuery {
  pose?: string | null;
  from?: string | null;
  to?: string | null;
  oldestFirst?: boolean;
}

export interface ProgressPhotoDto {
  progressPhotoID: number;
  takenAt: string;
  pose: string;
  weightKg?: number | null;
  note?: string | null;
}

export interface UploadProgressPhoto {
  file: File;
  takenAt: string;
  pose: string;
  weightKg?: number | null;
  note?: string | null;
}

@Injectable({
  providedIn: 'root',
})
export class ProgressPhotosApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/ProgressPhotos`;
  private http = inject(HttpClient);

  list(request: ListProgressPhotosRequest): Observable<PageResult<ProgressPhotoDto>> {
    return this.http.get<PageResult<ProgressPhotoDto>>(this.baseUrl, { params: buildHttpParams(request as any) });
  }

  image(id: number): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/${id}/content`, { responseType: 'blob' });
  }

  upload(photo: UploadProgressPhoto): Observable<{ id: number }> {
    const form = new FormData();
    form.append('file', photo.file);
    form.append('takenAt', photo.takenAt);
    form.append('pose', photo.pose);
    if (photo.weightKg != null) form.append('weightKg', String(photo.weightKg));
    if (photo.note) form.append('note', photo.note);
    return this.http.post<{ id: number }>(this.baseUrl, form);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
