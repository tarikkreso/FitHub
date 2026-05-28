import { Component, OnInit, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import imageCompression from 'browser-image-compression';
import { environment } from '../../../../../environments/environment';
import { MediaAssetDto, MediaAssetsApiService } from '../../../../api-services/admin/media-assets-api.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';

export interface MediaItem {
  id: string;
  url: string;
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
export class GalleryComponent implements OnInit {
  private snackBar = inject(MatSnackBar);
  private mediaApi = inject(MediaAssetsApiService);
  private dialog = inject(DialogHelperService);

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

  private loadItems(): void {
    this.isLoading = true;
    this.mediaApi.list().subscribe({
      next: (items) => {
        this.allItems = items.map((x) => this.mapMediaItem(x));
        this.filterItems();
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
        this.snackBar.open('Failed to load media library', 'OK', { duration: 3000 });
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
    if (!file.type.startsWith('image/') && !file.type.startsWith('video/')) {
      this.snackBar.open('Only image and video files are supported.', 'OK', { duration: 3000 });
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
    this.uploadProgress = 30;
    this.mediaApi.upload(this.compressedFile ?? this.selectedFile, this.uploadCategory).subscribe({
      next: (item) => {
        this.uploadProgress = 100;
        this.allItems.unshift(this.mapMediaItem(item));
        this.filterItems();
        this.clearUpload();
        this.isUploading = false;
        this.snackBar.open('File uploaded and added to library!', 'OK', { duration: 3000 });
      },
      error: () => {
        this.isUploading = false;
        this.uploadProgress = 0;
        this.snackBar.open('Upload failed', 'OK', { duration: 3000 });
      }
    });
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
          this.allItems = this.allItems.filter(i => i.id !== item.id);
          this.filterItems();
          this.snackBar.open('Item removed from library', 'OK', { duration: 2000 });
        },
        error: () => this.snackBar.open('Failed to remove item', 'OK', { duration: 3000 }),
      });
    });
  }

  private mapMediaItem(item: MediaAssetDto): MediaItem {
    return {
      id: item.id,
      url: item.url.startsWith('http') ? item.url : `${environment.apiUrl}${item.url}`,
      name: item.fileName,
      category: item.category,
      size: this.formatSize(item.sizeBytes),
      type: item.contentType.startsWith('video/') ? 'video' : 'image',
      uploadedAt: new Date(item.uploadedAtUtc)
    };
  }

  private formatSize(bytes: number): string {
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} KB`;
    return `${(bytes / 1024 / 1024).toFixed(2)} MB`;
  }
}
