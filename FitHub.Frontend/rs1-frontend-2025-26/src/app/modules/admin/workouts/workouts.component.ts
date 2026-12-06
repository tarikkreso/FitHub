import { Component, OnInit, inject } from '@angular/core';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable } from 'rxjs';
import { ListFitnessCentersQueryDto, ListFitnessCentersRequest } from '../../../api-services/fitness-centers/fitness-centers-api.model';
import { FitnessCentersService } from '../../../api-services/fitness-centers/fitness-centers-api.service';
import {
  GetWorkoutByIdQueryDto,
  ListWorkoutsQueryDto,
  ListWorkoutsRequest,
  UpsertWorkoutCommand,
} from '../../../api-services/workouts/workouts-api.model';
import { WorkoutsApiService } from '../../../api-services/workouts/workouts-api.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

function rangeValidator(group: AbstractControl): ValidationErrors | null {
  const minDuration = group.get('minDuration')?.value;
  const maxDuration = group.get('maxDuration')?.value;
  const minDifficulty = group.get('minDifficulty')?.value;
  const maxDifficulty = group.get('maxDifficulty')?.value;
  const errors: ValidationErrors = {};
  if (minDuration != null && maxDuration != null && minDuration > maxDuration) errors['durationRange'] = true;
  if (minDifficulty != null && maxDifficulty != null && minDifficulty > maxDifficulty) errors['difficultyRange'] = true;
  return Object.keys(errors).length ? errors : null;
}

@Component({
  selector: 'app-admin-workouts',
  standalone: false,
  templateUrl: './workouts.component.html',
  styleUrl: './workouts.component.scss',
})
export class AdminWorkoutsComponent implements OnInit {
  private workoutsApi = inject(WorkoutsApiService);
  private centersApi = inject(FitnessCentersService);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(DialogHelperService);
  private matDialog = inject(MatDialog);
  private fb = inject(FormBuilder);

  displayedColumns = ['id', 'name', 'duration', 'difficulty', 'volume', 'trainer', 'center', 'updated', 'actions'];
  request = new ListWorkoutsRequest();
  items: ListWorkoutsQueryDto[] = [];
  totalItems = 0;
  loading = false;
  centers: ListFitnessCentersQueryDto[] = [];

  readonly pageSizeOptions = [5, 10, 25, 50];
  readonly difficulties = [1, 2, 3, 4, 5];

  filterForm = this.fb.group(
    {
      search: ['', [Validators.maxLength(100)]],
      centerID: [null as number | null],
      minDuration: [null as number | null, [Validators.min(1), Validators.max(600)]],
      maxDuration: [null as number | null, [Validators.min(1), Validators.max(600)]],
      minDifficulty: [null as number | null],
      maxDifficulty: [null as number | null],
    },
    { validators: rangeValidator },
  );

  ngOnInit(): void {
    this.request.paging.page = 1;
    this.request.paging.pageSize = 10;
    this.loadCenters();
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
    this.request.minDuration = value.minDuration ?? null;
    this.request.maxDuration = value.maxDuration ?? null;
    this.request.minDifficulty = value.minDifficulty ?? null;
    this.request.maxDifficulty = value.maxDifficulty ?? null;
    this.request.paging.page = 1;
    this.load();
  }

  resetFilters(): void {
    this.filterForm.reset({
      search: '',
      centerID: null,
      minDuration: null,
      maxDuration: null,
      minDifficulty: null,
      maxDifficulty: null,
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
    this.workoutsApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.total ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load workouts.', 'Close', { duration: 3000 });
      },
    });
  }

  create(): void {
    this.openForm();
  }

  details(item: ListWorkoutsQueryDto): void {
    this.workoutsApi.getById(item.workoutID).subscribe({
      next: (workout) => this.openForm(workout, false),
      error: () => this.snackBar.open('Failed to load workout details.', 'Close', { duration: 3000 }),
    });
  }

  edit(item: ListWorkoutsQueryDto): void {
    this.workoutsApi.getById(item.workoutID).subscribe({
      next: (workout) => this.openForm(workout, true),
      error: () => this.snackBar.open('Failed to load workout details.', 'Close', { duration: 3000 }),
    });
  }

  delete(item: ListWorkoutsQueryDto): void {
    this.dialog.confirmDelete(item.name).subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;

      this.workoutsApi.delete(item.workoutID).subscribe({
        next: () => {
          this.snackBar.open('Workout deleted.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to delete workout.', 'Close', { duration: 3000 }),
      });
    });
  }

  private loadCenters(): void {
    const centersRequest = new ListFitnessCentersRequest();
    centersRequest.paging.pageSize = 100;
    this.centersApi.list(centersRequest).subscribe({
      next: (res) => (this.centers = res.items ?? []),
    });
  }

  private openForm(workout?: GetWorkoutByIdQueryDto, editMode = true): void {
    const ref = this.matDialog.open(AdminWorkoutDialogComponent, {
      width: '640px',
      maxWidth: 'calc(100vw - 32px)',
      data: { workout, editMode, centers: this.centers },
      panelClass: 'admin-dialog-panel',
    });

    ref.afterClosed().subscribe((result?: { action: 'save'; payload: UpsertWorkoutCommand }) => {
      if (result?.action !== 'save') return;

      const request$: Observable<unknown> = workout
        ? this.workoutsApi.update(workout.workoutID, result.payload)
        : this.workoutsApi.create(result.payload);

      request$.subscribe({
        next: () => {
          this.snackBar.open(workout ? 'Workout updated.' : 'Workout created.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to save workout.', 'Close', { duration: 3000 }),
      });
    });
  }
}

@Component({
  selector: 'app-admin-workout-dialog',
  standalone: false,
  templateUrl: './workout-dialog.component.html',
  styleUrl: './workout-dialog.component.scss',
})
export class AdminWorkoutDialogComponent {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AdminWorkoutDialogComponent>);
  data = inject<{
    workout?: GetWorkoutByIdQueryDto;
    editMode: boolean;
    centers: ListFitnessCentersQueryDto[];
  }>(MAT_DIALOG_DATA);
  editMode = this.data.editMode;

  readonly difficulties = [1, 2, 3, 4, 5];

  form = this.fb.group({
    name: [this.data.workout?.name ?? '', [Validators.required, Validators.maxLength(150)]],
    durationInMinutes: [
      this.data.workout?.durationInMinutes ?? (null as number | null),
      [Validators.required, Validators.min(1), Validators.max(600)],
    ],
    difficulty: [this.data.workout?.difficulty ?? (null as number | null), [Validators.min(1), Validators.max(5)]],
    numberOfSeries: [
      this.data.workout?.numberOfSeries ?? (null as number | null),
      [Validators.min(1), Validators.max(100)],
    ],
    numberOfRepetitions: [
      this.data.workout?.numberOfRepetitions ?? (null as number | null),
      [Validators.min(1), Validators.max(1000)],
    ],
    description: [this.data.workout?.description ?? '', [Validators.maxLength(2000)]],
    centerID: [null as number | null],
  });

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
        name: value.name?.trim() ?? '',
        durationInMinutes: value.durationInMinutes ?? 0,
        difficulty: value.difficulty ?? null,
        numberOfSeries: value.numberOfSeries ?? null,
        numberOfRepetitions: value.numberOfRepetitions ?? null,
        description: value.description?.trim() || null,
        centerID: this.data.workout ? null : value.centerID,
      } satisfies UpsertWorkoutCommand,
    });
  }
}
