import { Component, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import imageCompression from 'browser-image-compression';

@Component({
  selector: 'app-upload',
  templateUrl: './upload.component.html',
  styleUrls: ['./upload.component.scss'],
  standalone: false
})
export class UploadComponent {
  private snackBar = inject(MatSnackBar);

  selectedFile: File | null = null;
  compressedFile: File | null = null;
  isCompressing = false;
  isUploading = false;
  uploadProgress = 0;
  originalSize = 0;
  compressedSize = 0;
  isDragOver = false;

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
    this.selectedFile = file;
    this.originalSize = +(file.size / 1024 / 1024).toFixed(2);
    this.compressedFile = null;
    this.uploadProgress = 0;
  }

  async compressImage() {
    if (!this.selectedFile) return;
    this.isCompressing = true;
    try {
      this.compressedFile = await imageCompression(this.selectedFile, {
        maxSizeMB: 1, maxWidthOrHeight: 1920, useWebWorker: true
      });
      this.compressedSize = +(this.compressedFile.size / 1024 / 1024).toFixed(2);
      this.snackBar.open(`Compressed: ${this.originalSize}MB → ${this.compressedSize}MB`, 'OK', { duration: 3000 });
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
    const interval = setInterval(() => {
      this.uploadProgress += Math.floor(Math.random() * 15) + 5;
      if (this.uploadProgress >= 100) {
        this.uploadProgress = 100;
        clearInterval(interval);
        setTimeout(() => {
          this.isUploading = false;
          this.snackBar.open('Upload complete!', 'OK', { duration: 3000 });
        }, 500);
      }
    }, 200);
  }

  cancelUpload() {
    this.selectedFile = null;
    this.compressedFile = null;
    this.uploadProgress = 0;
  }
}
