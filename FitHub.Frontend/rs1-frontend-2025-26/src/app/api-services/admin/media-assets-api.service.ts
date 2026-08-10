import { HttpClient, HttpEvent } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

/**
 * Mirrors the server-side allow-list in LocalMediaAssetStorage. QuickTime (.mov) is
 * excluded there because legacy QuickTime files cannot be validated by the same
 * magic-byte check as .mp4, so rejecting them up front gives a clearer message.
 */
export const ACCEPTED_MEDIA_TYPES = [
  'image/jpeg', 'image/png', 'image/webp', 'image/gif', 'video/mp4', 'video/webm'
] as const;

export const ACCEPTED_MEDIA_LABEL = 'JPG, PNG, WebP, GIF, MP4 and WebM';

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

  /**
   * Uploads a file and reports real upload progress.
   * Emits HttpEvents so callers can compute a percentage from UploadProgress
   * events and read the created asset from the final Response event.
   */
  upload(file: File, category: string): Observable<HttpEvent<MediaAssetDto>> {
    const formData = new FormData();
    // Explicit filename: browser-image-compression's output is a Blob with a
    // manually-attached `.name`, not always a real File — the two-arg form of
    // append() ignores that and would send the file as "blob" (no extension),
    // which the backend's extension allow-list then rejects.
    formData.append('file', file, file.name);
    formData.append('category', category);
    return this.http.post<MediaAssetDto>(this.baseUrl, formData, {
      observe: 'events',
      reportProgress: true,
    });
  }

  /**
   * Fetches the raw bytes of an asset through HttpClient, so the auth interceptor
   * attaches the Bearer token. Native <img>/<video> src requests cannot do that,
   * and the content route is Admin-only.
   */
  content(id: string): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/${id}/content`, { responseType: 'blob' });
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
