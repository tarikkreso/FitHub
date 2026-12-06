import { Component, HostListener, inject, OnDestroy, OnInit } from '@angular/core';
import { listStagger, fadeInOut, fadeInUp } from '../../shared/animations/app-animations';
import { FormBuilder, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import {
  ListProgressPhotosRequest,
  PHOTO_POSES,
  ProgressPhotoDto,
  ProgressPhotosApiService,
} from '../../../api-services/progress-photos/progress-photos-api.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

const MAX_BYTES = 10 * 1024 * 1024;
const IMAGE_TYPES = ['image/jpeg', 'image/png', 'image/webp'];

@Component({
  animations: [listStagger, fadeInOut, fadeInUp],
  selector: 'app-progress-gallery',
  standalone: false,
  templateUrl: './progress-gallery.component.html',
  styleUrl: './progress-gallery.component.scss',
})
export class ProgressGalleryComponent implements OnInit, OnDestroy {
  private api = inject(ProgressPhotosApiService);
  private dialog = inject(DialogHelperService);
  private snackBar = inject(MatSnackBar);
  private fb = inject(FormBuilder);

  readonly poses = PHOTO_POSES;
  readonly today = new Date().toISOString().substring(0, 10);

  request = new ListProgressPhotosRequest();
  photos: ProgressPhotoDto[] = [];
  imageUrls: Record<number, string> = {};
  totalItems = 0;
  loading = false;

  selectedFile: File | null = null;
  previewUrl: string | null = null;
  fileError = '';
  isDragOver = false;
  uploading = false;

  lightboxIndex: number | null = null;
  compareIds: number[] = [];

  uploadForm = this.fb.group({
    takenAt: [this.today, [Validators.required]],
    pose: ['Front', [Validators.required]],
    weightKg: [null as number | null, [Validators.min(20), Validators.max(400)]],
    note: ['', [Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    this.request.paging.page = 1;
    this.request.paging.pageSize = 12;
    this.load();
  }

  ngOnDestroy(): void {
    this.clearImages();
    if (this.previewUrl) URL.revokeObjectURL(this.previewUrl);
  }

  load(): void {
    this.loading = true;
    this.api.list(this.request).subscribe({
      next: (res) => {
        this.clearImages();
        this.photos = res.items ?? [];
        this.totalItems = res.total ?? this.photos.length;
        this.loading = false;
        this.photos.forEach((photo) => this.loadImage(photo.progressPhotoID));
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load your photos.', 'Close', { duration: 3000 });
      },
    });
  }

  applyFilters(): void {
    this.request.paging.page = 1;
    this.compareIds = [];
    this.load();
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver = true;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragOver = false;
    const file = event.dataTransfer?.files?.[0];
    if (file) this.selectFile(file);
  }

  onFileInput(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (file) this.selectFile(file);
  }

  selectFile(file: File): void {
    this.fileError = '';
    if (!IMAGE_TYPES.includes(file.type)) {
      this.fileError = 'Only JPG, PNG and WEBP images are allowed.';
      return;
    }
    if (file.size > MAX_BYTES) {
      this.fileError = 'The image must be smaller than 10 MB.';
      return;
    }
    if (this.previewUrl) URL.revokeObjectURL(this.previewUrl);
    this.selectedFile = file;
    this.previewUrl = URL.createObjectURL(file);
  }

  upload(): void {
    if (!this.selectedFile) {
      this.fileError = 'Choose a photo first.';
      return;
    }
    if (this.uploadForm.invalid || this.uploading) {
      this.uploadForm.markAllAsTouched();
      return;
    }

    const value = this.uploadForm.getRawValue();
    this.uploading = true;
    this.api
      .upload({
        file: this.selectedFile,
        takenAt: value.takenAt!,
        pose: value.pose!,
        weightKg: value.weightKg,
        note: value.note?.trim() || null,
      })
      .subscribe({
        next: () => {
          this.uploading = false;
          this.selectedFile = null;
          if (this.previewUrl) URL.revokeObjectURL(this.previewUrl);
          this.previewUrl = null;
          this.uploadForm.reset({ takenAt: this.today, pose: 'Front', weightKg: null, note: '' });
          this.snackBar.open('Photo uploaded.', 'Close', { duration: 2500 });
          this.applyFilters();
        },
        error: (err) => {
          this.uploading = false;
          this.snackBar.open(err?.error?.message ?? 'Failed to upload the photo.', 'Close', { duration: 3000 });
        },
      });
  }

  delete(photo: ProgressPhotoDto): void {
    this.dialog.confirmDelete('this photo').subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;
      this.api.delete(photo.progressPhotoID).subscribe({
        next: () => {
          this.lightboxIndex = null;
          this.snackBar.open('Photo deleted.', 'Close', { duration: 2500 });
          this.load();
        },
      });
    });
  }

  openLightbox(index: number): void {
    this.lightboxIndex = index;
  }

  closeLightbox(): void {
    this.lightboxIndex = null;
  }

  move(step: number): void {
    if (this.lightboxIndex === null) return;
    this.lightboxIndex = (this.lightboxIndex + step + this.photos.length) % this.photos.length;
  }

  @HostListener('document:keydown', ['$event'])
  onKey(event: KeyboardEvent): void {
    if (this.lightboxIndex === null) return;
    if (event.key === 'ArrowRight') this.move(1);
    if (event.key === 'ArrowLeft') this.move(-1);
    if (event.key === 'Escape') this.closeLightbox();
  }

  toggleCompare(photo: ProgressPhotoDto): void {
    const id = photo.progressPhotoID;
    if (this.compareIds.includes(id)) {
      this.compareIds = this.compareIds.filter((x) => x !== id);
    } else {
      this.compareIds = [...this.compareIds, id].slice(-2);
    }
  }

  get comparePhotos(): ProgressPhotoDto[] {
    return this.photos
      .filter((p) => this.compareIds.includes(p.progressPhotoID))
      .sort((a, b) => a.takenAt.localeCompare(b.takenAt));
  }

  get weightChange(): number | null {
    const [before, after] = this.comparePhotos;
    return before?.weightKg != null && after?.weightKg != null ? after.weightKg - before.weightKg : null;
  }

  private loadImage(id: number): void {
    this.api.image(id).subscribe({
      next: (blob) => (this.imageUrls[id] = URL.createObjectURL(blob)),
    });
  }

  private clearImages(): void {
    Object.values(this.imageUrls).forEach((url) => URL.revokeObjectURL(url));
    this.imageUrls = {};
  }
}
