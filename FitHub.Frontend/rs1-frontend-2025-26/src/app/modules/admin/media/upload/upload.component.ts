import { HttpErrorResponse, HttpEventType } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import imageCompression from 'browser-image-compression';
import {
  ACCEPTED_MEDIA_LABEL,
  ACCEPTED_MEDIA_TYPES,
  MediaAssetsApiService
} from '../../../../api-services/admin/media-assets-api.service';

@Component({
  selector: 'app-upload',
  templateUrl: './upload.component.html',
  styleUrls: ['./upload.component.scss'],
  standalone: false
})
export class UploadComponent {
  private snackBar = inject(MatSnackBar);
  private mediaApi = inject(MediaAssetsApiService);

  selectedFile: File | null = null;
  compressedFile: File | null = null;
  isCompressing = false;
  isUploading = false;
  uploadProgress = 0;
  originalSize = 0;
  compressedSize = 0;
  isDragOver = false;
  category = 'General';

  readonly acceptAttr = ACCEPTED_MEDIA_TYPES.join(',');

  onDragOver(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = true;
  }

  onDragLeave(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = false;
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    this.isDragOver = false;
    const file = event.dataTransfer?.files[0];
    if (file) this.handleFile(file);
  }

  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) this.handleFile(file);
  }

  private handleFile(file: File) {
    // Checked against the exact server allow-list rather than a broad image/* video/*
    // prefix, so unsupported formats (e.g. QuickTime .mov) are rejected here with a
    // clear message instead of failing server-side.
    if (!(ACCEPTED_MEDIA_TYPES as readonly string[]).includes(file.type)) {
      this.snackBar.open(
        `Unsupported file type. Supported formats: ${ACCEPTED_MEDIA_LABEL}.`,
        'OK',
        { duration: 5000 }
      );
      return;
    }

    this.selectedFile = file;
    this.originalSize = +(file.size / 1024 / 1024).toFixed(2);
    this.compressedFile = null;
    this.uploadProgress = 0;
  }

  async compressImage() {
    if (!this.selectedFile) return;
    if (!this.selectedFile.type.startsWith('image/')) {
      this.snackBar.open('Video upload keeps the original encoded file.', 'OK', { duration: 3000 });
      return;
    }
    this.isCompressing = true;
    try {
      this.compressedFile = await imageCompression(this.selectedFile, {
        maxSizeMB: 1, maxWidthOrHeight: 1920, useWebWorker: true
      });
      this.compressedSize = +(this.compressedFile.size / 1024 / 1024).toFixed(2);
      this.snackBar.open(`Compressed: ${this.originalSize}MB -> ${this.compressedSize}MB`, 'OK', { duration: 3000 });
    } catch (error) {
      this.snackBar.open('Compression failed', 'OK', { duration: 3000 });
    } finally {
      this.isCompressing = false;
    }
  }

  uploadFile() {
    if (!this.compressedFile && !this.selectedFile) return;
    this.isUploading = true;
    this.uploadProgress = 0;

    this.mediaApi.upload(this.compressedFile ?? this.selectedFile!, this.category).subscribe({
      next: (event) => {
        if (event.type === HttpEventType.UploadProgress) {
          // Real byte-level progress reported by the browser.
          this.uploadProgress = event.total
            ? Math.round((100 * event.loaded) / event.total)
            : 0;
          return;
        }

        if (event.type === HttpEventType.Response) {
          this.uploadProgress = 100;
          this.isUploading = false;
          this.snackBar.open('Upload complete. The file is now in the media library.', 'OK', { duration: 3000 });
          this.cancelUpload();
        }
      },
      error: (err: HttpErrorResponse) => {
        this.isUploading = false;
        this.uploadProgress = 0;
        // Surface the API's ErrorDto message (e.g. unsupported format, file too large)
        // instead of a generic failure the user cannot act on.
        this.snackBar.open(err?.error?.message || 'Upload failed.', 'OK', { duration: 5000 });
      }
    });
  }

  cancelUpload() {
    this.selectedFile = null;
    this.compressedFile = null;
    this.uploadProgress = 0;
  }
}
