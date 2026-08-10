import { HttpErrorResponse, HttpEventType } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import imageCompression from 'browser-image-compression';
import {
  ACCEPTED_MEDIA_LABEL,
  ACCEPTED_MEDIA_TYPES,
  MediaAssetDto,
  MediaAssetsApiService
} from '../../../../api-services/admin/media-assets-api.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';

export interface MediaItem {
  id: string;
  /** Object URL of the authorized blob, or null while it is still loading. */
  url: string | null;
  name: string;
  category: string;
  size: string;
  type: 'image' | 'video';
  uploadedAt: Date;
  isLocal?: boolean; // locally added (not persisted to server yet)
}

@Component({
  selector: 'app-gallery',
  templateUrl: './gallery.component.html',
  styleUrls: ['./gallery.component.scss'],
  standalone: false
})
export class GalleryComponent implements OnInit, OnDestroy {
  private snackBar = inject(MatSnackBar);
  private mediaApi = inject(MediaAssetsApiService);
  private dialog = inject(DialogHelperService);

  /** Object URLs created for fetched blobs, revoked when no longer displayed. */
  private objectUrls = new Map<string, string>();

  readonly acceptAttr = ACCEPTED_MEDIA_TYPES.join(',');

  categories = ['All', 'Gym Tour', 'Equipment', 'Before/After', 'Promos', 'Video'];
  activeCategory = 'All';

  allItems: MediaItem[] = [];

  filteredItems: MediaItem[] = [];

  // Upload state
  isDragOver = false;
  selectedFile: File | null = null;
  compressedFile: File | null = null;
  previewUrl: string | null = null;
  isCompressing = false;
  isUploading = false;
  uploadProgress = 0;
  originalSize = 0;
  compressedSize = 0;
  uploadCategory = 'Gym Tour';
  selectedItemIndex: number | null = null;
  isLoading = false;

  ngOnInit(): void {
    this.loadItems();
  }

  ngOnDestroy(): void {
    this.objectUrls.forEach((url) => URL.revokeObjectURL(url));
    this.objectUrls.clear();
  }

  private loadItems(): void {
    this.isLoading = true;
    this.mediaApi.list().subscribe({
      next: (items) => {
        this.allItems.forEach((item) => this.revokeObjectUrl(item.id));
        this.allItems = items.map((x) => this.mapMediaItem(x));
        this.filterItems();
        this.isLoading = false;
      },
      error: (err: HttpErrorResponse) => {
        this.isLoading = false;
        this.snackBar.open(this.serverMessage(err, 'Failed to load media library'), 'OK', { duration: 5000 });
      }
    });
  }

  filterItems() {
    if (this.activeCategory === 'All') {
      this.filteredItems = [...this.allItems];
    } else {
      this.filteredItems = this.allItems.filter(i => (i as any).category === this.activeCategory);
    }
  }

  setCategory(cat: string) {
    this.activeCategory = cat;
    this.filterItems();
  }

  // === UPLOAD LOGIC ===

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
    this.compressedSize = 0;
    this.uploadProgress = 0;

    // Create preview
    const reader = new FileReader();
    reader.onload = (e) => this.previewUrl = e.target?.result as string;
    reader.readAsDataURL(file);
  }

  async compressAndUpload() {
    if (!this.selectedFile) return;
    if (this.selectedFile.type.startsWith('image/')) {
      this.isCompressing = true;
      try {
        this.compressedFile = await imageCompression(this.selectedFile, {
          maxSizeMB: 1, maxWidthOrHeight: 1920, useWebWorker: true
        });
        this.compressedSize = +(this.compressedFile.size / 1024 / 1024).toFixed(2);
      } catch {
        this.snackBar.open('Compression failed', 'OK', { duration: 3000 });
        this.isCompressing = false;
        return;
      }
      this.isCompressing = false;
    }

    this.isUploading = true;
    this.uploadProgress = 0;
    this.mediaApi.upload(this.compressedFile ?? this.selectedFile, this.uploadCategory).subscribe({
      next: (event) => {
        if (event.type === HttpEventType.UploadProgress) {
          // Real byte-level progress reported by the browser.
          this.uploadProgress = event.total
            ? Math.round((100 * event.loaded) / event.total)
            : 0;
          return;
        }

        if (event.type === HttpEventType.Response && event.body) {
          this.uploadProgress = 100;
          this.allItems.unshift(this.mapMediaItem(event.body));
          this.filterItems();
          this.clearUpload();
          this.isUploading = false;
          this.snackBar.open('File uploaded and added to library!', 'OK', { duration: 3000 });
        }
      },
      error: (err: HttpErrorResponse) => {
        this.isUploading = false;
        this.uploadProgress = 0;
        this.snackBar.open(this.serverMessage(err, 'Upload failed'), 'OK', { duration: 5000 });
      }
    });
  }

  /** Prefers the API's ErrorDto message over a generic fallback. */
  private serverMessage(err: HttpErrorResponse, fallback: string): string {
    return err?.error?.message || fallback;
  }

  clearUpload() {
    this.selectedFile = null;
    this.compressedFile = null;
    this.previewUrl = null;
    this.uploadProgress = 0;
    this.originalSize = 0;
    this.compressedSize = 0;
  }

  deleteItem(item: MediaItem, event: Event) {
    event.stopPropagation();
    this.dialog.confirmDelete(item.name).subscribe(result => {
      if (result?.button !== DialogButton.DELETE) return;

      this.mediaApi.delete(item.id).subscribe({
        next: () => {
          this.revokeObjectUrl(item.id);
          this.allItems = this.allItems.filter(i => i.id !== item.id);
          this.filterItems();
          this.snackBar.open('Item removed from library', 'OK', { duration: 2000 });
        },
        error: (err: HttpErrorResponse) =>
          this.snackBar.open(this.serverMessage(err, 'Failed to remove item'), 'OK', { duration: 5000 }),
      });
    });
  }

  private mapMediaItem(item: MediaAssetDto): MediaItem {
    const mapped: MediaItem = {
      id: item.id,
      // Filled in by loadContent: the content route is Admin-only, so the bytes
      // must be fetched through HttpClient (Bearer token) rather than a raw src URL.
      url: null,
      name: item.fileName,
      category: item.category,
      size: this.formatSize(item.sizeBytes),
      type: item.contentType.startsWith('video/') ? 'video' : 'image',
      uploadedAt: new Date(item.uploadedAtUtc)
    };

    this.loadContent(mapped);
    return mapped;
  }

  /** Fetches the asset as an authorized blob and exposes it as an object URL. */
  private loadContent(item: MediaItem): void {
    this.mediaApi.content(item.id).subscribe({
      next: (blob) => {
        const objectUrl = URL.createObjectURL(blob);
        this.objectUrls.set(item.id, objectUrl);
        item.url = objectUrl;
      },
      error: () => {
        // Leave url null; the template shows a placeholder.
      }
    });
  }

  private revokeObjectUrl(id: string): void {
    const url = this.objectUrls.get(id);
    if (url) {
      URL.revokeObjectURL(url);
      this.objectUrls.delete(id);
    }
  }

  private formatSize(bytes: number): string {
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} KB`;
    return `${(bytes / 1024 / 1024).toFixed(2)} MB`;
  }
}
