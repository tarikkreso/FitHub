import { Component, OnInit, inject } from '@angular/core';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable } from 'rxjs';
import {
  ExerciseSortBy,
  GetExerciseByIdQueryDto,
  ListExercisesQueryDto,
  ListExercisesRequest,
  UpsertExerciseCommand,
} from '../../../api-services/exercises/exercises-api.model';
import { ExercisesApiService } from '../../../api-services/exercises/exercises-api.service';
import { ListFitnessCentersQueryDto, ListFitnessCentersRequest } from '../../../api-services/fitness-centers/fitness-centers-api.model';
import { FitnessCentersService } from '../../../api-services/fitness-centers/fitness-centers-api.service';
import { ListUsersQueryDto, ListUsersRequest } from '../../../api-services/users/users-api.models';
import { UsersApiService } from '../../../api-services/users/users-api.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

type MediaFilter = 'all' | 'yes' | 'no';

function absoluteUrl(control: AbstractControl): ValidationErrors | null {
  const value = (control.value ?? '').trim();
  if (!value) return null;
  try {
    const url = new URL(value);
    return url.protocol === 'http:' || url.protocol === 'https:' ? null : { url: true };
  } catch {
    return { url: true };
  }
}

@Component({
  selector: 'app-admin-exercises',
  standalone: false,
  templateUrl: './exercises.component.html',
  styleUrl: './exercises.component.scss',
})
export class AdminExercisesComponent implements OnInit {
  private exercisesApi = inject(ExercisesApiService);
  private centersApi = inject(FitnessCentersService);
  private usersApi = inject(UsersApiService);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(DialogHelperService);
  private matDialog = inject(MatDialog);
  private fb = inject(FormBuilder);

  displayedColumns = ['id', 'title', 'trainer', 'center', 'media', 'actions'];
  request = new ListExercisesRequest();
  items: ListExercisesQueryDto[] = [];
  totalItems = 0;
  loading = false;
  centers: ListFitnessCentersQueryDto[] = [];
  trainers: ListUsersQueryDto[] = [];

  readonly pageSizeOptions = [5, 10, 25, 50];

  filterForm = this.fb.group({
    search: ['', [Validators.maxLength(100)]],
    centerID: [null as number | null],
    userID: [null as number | null],
    hasImage: ['all' as MediaFilter],
    hasVideo: ['all' as MediaFilter],
    sortBy: ['title_asc' as ExerciseSortBy],
  });

  ngOnInit(): void {
    this.request.paging.page = 1;
    this.request.paging.pageSize = 10;
    this.loadLookups();
    this.load();
  }

  applyFilters(): void {
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }

    const value = this.filterForm.getRawValue();
    this.request.search = value.search?.trim() || null;
    this.request.centerID = value.centerID ?? null;
    this.request.userID = value.userID ?? null;
    this.request.hasImage = this.toBool(value.hasImage);
    this.request.hasVideo = this.toBool(value.hasVideo);
    this.request.sortBy = value.sortBy ?? 'title_asc';
    this.request.paging.page = 1;
    this.load();
  }

  resetFilters(): void {
    this.filterForm.reset({
      search: '',
      centerID: null,
      userID: null,
      hasImage: 'all',
      hasVideo: 'all',
      sortBy: 'title_asc',
    });
    this.applyFilters();
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }

  load(): void {
    this.loading = true;
    this.exercisesApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.total ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load exercises.', 'Close', { duration: 3000 });
      },
    });
  }

  create(): void {
    this.openForm();
  }

  details(item: ListExercisesQueryDto): void {
    this.exercisesApi.getById(item.exerciseID).subscribe({
      next: (exercise) => this.openForm(exercise, false),
      error: () => this.snackBar.open('Failed to load exercise details.', 'Close', { duration: 3000 }),
    });
  }

  edit(item: ListExercisesQueryDto): void {
    this.exercisesApi.getById(item.exerciseID).subscribe({
      next: (exercise) => this.openForm(exercise, true),
      error: () => this.snackBar.open('Failed to load exercise details.', 'Close', { duration: 3000 }),
    });
  }

  delete(item: ListExercisesQueryDto): void {
    this.dialog.confirmDelete(item.title).subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;

      this.exercisesApi.delete(item.exerciseID).subscribe({
        next: () => {
          this.snackBar.open('Exercise deleted.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to delete exercise.', 'Close', { duration: 3000 }),
      });
    });
  }

  private loadLookups(): void {
    const centersRequest = new ListFitnessCentersRequest();
    centersRequest.paging.pageSize = 100;
    this.centersApi.list(centersRequest).subscribe({
      next: (res) => (this.centers = res.items ?? []),
    });

    const usersRequest = new ListUsersRequest();
    usersRequest.paging.pageSize = 100;
    usersRequest.excludeRoleId = 1;
    this.usersApi.list(usersRequest).subscribe({
      next: (res) => (this.trainers = res.items ?? []),
    });
  }

  private toBool(value: MediaFilter | null): boolean | null {
    if (value === 'yes') return true;
    if (value === 'no') return false;
    return null;
  }

  private openForm(exercise?: GetExerciseByIdQueryDto, editMode = true): void {
    const ref = this.matDialog.open(AdminExerciseDialogComponent, {
      width: '640px',
      maxWidth: 'calc(100vw - 32px)',
      data: { exercise, editMode, centers: this.centers },
      panelClass: 'admin-dialog-panel',
    });

    ref.afterClosed().subscribe((result?: { action: 'save'; payload: UpsertExerciseCommand }) => {
      if (result?.action !== 'save') return;

      const request$: Observable<unknown> = exercise
        ? this.exercisesApi.update(exercise.exerciseID, result.payload)
        : this.exercisesApi.create(result.payload);

      request$.subscribe({
        next: () => {
          this.snackBar.open(exercise ? 'Exercise updated.' : 'Exercise created.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to save exercise.', 'Close', { duration: 3000 }),
      });
    });
  }
}

@Component({
  selector: 'app-admin-exercise-dialog',
  standalone: false,
  templateUrl: './exercise-dialog.component.html',
  styleUrl: './exercise-dialog.component.scss',
})
export class AdminExerciseDialogComponent {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AdminExerciseDialogComponent>);
  data = inject<{
    exercise?: GetExerciseByIdQueryDto;
    editMode: boolean;
    centers: ListFitnessCentersQueryDto[];
  }>(MAT_DIALOG_DATA);
  editMode = this.data.editMode;

  form = this.fb.group({
    title: [this.data.exercise?.title ?? '', [Validators.required, Validators.maxLength(200)]],
    description: [this.data.exercise?.description ?? '', [Validators.maxLength(2000)]],
    imageURL: [this.data.exercise?.imageURL ?? '', [Validators.maxLength(500), absoluteUrl]],
    videoURL: [this.data.exercise?.videoURL ?? '', [Validators.maxLength(500), absoluteUrl]],
    centerID: [null as number | null],
  });

  get imagePreview(): string | null {
    const control = this.form.controls.imageURL;
    return control.valid && control.value?.trim() ? control.value.trim() : null;
  }

  close(): void {
    this.dialogRef.close();
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.dialogRef.close({
      action: 'save',
      payload: {
        title: value.title?.trim() ?? '',
        description: value.description?.trim() || null,
        imageURL: value.imageURL?.trim() || null,
        videoURL: value.videoURL?.trim() || null,
        centerID: this.data.exercise ? null : value.centerID,
      } satisfies UpsertExerciseCommand,
    });
  }
}
