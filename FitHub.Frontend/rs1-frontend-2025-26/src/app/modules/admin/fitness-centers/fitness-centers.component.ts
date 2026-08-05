import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable } from 'rxjs';
import { FitnessCentersService } from '../../../api-services/fitness-centers/fitness-centers-api.service';
import { ListFitnessCentersQueryDto, ListFitnessCentersRequest, UpsertFitnessCenterCommand } from '../../../api-services/fitness-centers/fitness-centers-api.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';

@Component({
  selector: 'app-admin-fitness-centers',
  standalone: false,
  templateUrl: './fitness-centers.component.html',
  styleUrl: './fitness-centers.component.scss',
})
export class AdminFitnessCentersComponent implements OnInit {
  private centersApi = inject(FitnessCentersService);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(DialogHelperService);
  private matDialog = inject(MatDialog);

  private fb = inject(FormBuilder);

  displayedColumns = ['id', 'name', 'location', 'capacity', 'status', 'actions'];
  request = new ListFitnessCentersRequest();
  items: ListFitnessCentersQueryDto[] = [];
  totalItems = 0;
  loading = false;
  saving = false;

  readonly pageSizeOptions = [5, 10, 25, 50];

  filterForm = this.fb.group({
    name: [''],
    location: [''],
    minCapacity: [null as number | null, [Validators.min(0)]],
    maxCapacity: [null as number | null, [Validators.min(0)]],
    status: ['all' as 'all' | 'active' | 'inactive'],
  });

  ngOnInit(): void {
    this.request.paging.page = 1;
    this.request.paging.pageSize = 10;
    this.load();
  }

  /** Copies the filter form into the request and reloads from the first page. */
  applyFilters(): void {
    if (this.filterForm.invalid) {
      this.filterForm.markAllAsTouched();
      return;
    }

    const value = this.filterForm.getRawValue();
    this.request.name = value.name?.trim() || null;
    this.request.location = value.location?.trim() || null;
    this.request.minCapacity = value.minCapacity ?? null;
    this.request.maxCapacity = value.maxCapacity ?? null;
    this.request.isActive = value.status === 'all' ? null : value.status === 'active';

    this.request.paging.page = 1;
    this.load();
  }

  resetFilters(): void {
    this.filterForm.reset({
      name: '',
      location: '',
      minCapacity: null,
      maxCapacity: null,
      status: 'all',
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
    this.centersApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.totalItems ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load fitness centers.', 'Close', { duration: 3000 });
      },
    });
  }

  create(): void {
    this.openForm();
  }

  details(item: ListFitnessCentersQueryDto): void {
    this.centersApi.getById(item.id).subscribe({
      next: (details) => this.openForm(details, false),
      error: () => this.snackBar.open('Failed to load fitness center details.', 'Close', { duration: 3000 }),
    });
  }

  edit(item: ListFitnessCentersQueryDto): void {
    this.centersApi.getById(item.id).subscribe({
      next: (details) => this.openForm(details, true),
      error: () => this.snackBar.open('Failed to load fitness center details.', 'Close', { duration: 3000 }),
    });
  }

  delete(item: ListFitnessCentersQueryDto): void {
    this.dialog.confirmDelete(item.name).subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;

      this.centersApi.delete(item.id).subscribe({
        next: () => {
          this.snackBar.open('Fitness center deactivated.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to deactivate fitness center.', 'Close', { duration: 3000 }),
      });
    });
  }

  private openForm(center?: ListFitnessCentersQueryDto, editMode = true): void {
    const ref = this.matDialog.open(AdminFitnessCenterDialogComponent, {
      width: '640px',
      maxWidth: 'calc(100vw - 32px)',
      data: { center, editMode },
      panelClass: 'admin-dialog-panel',
    });

    ref.afterClosed().subscribe((result?: { action: 'save'; payload: UpsertFitnessCenterCommand }) => {
      if (result?.action !== 'save') return;

      this.saving = true;
      const request$: Observable<unknown> = center
        ? this.centersApi.update(center.id, result.payload)
        : this.centersApi.create(result.payload);

      request$.subscribe({
        next: () => {
          this.saving = false;
          this.snackBar.open(center ? 'Fitness center updated.' : 'Fitness center created.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => {
          this.saving = false;
          this.snackBar.open('Failed to save fitness center.', 'Close', { duration: 3000 });
        },
      });
    });
  }
}

@Component({
  selector: 'app-admin-fitness-center-dialog',
  standalone: false,
  templateUrl: './fitness-center-dialog.component.html',
  styleUrl: './fitness-center-dialog.component.scss',
})
export class AdminFitnessCenterDialogComponent {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AdminFitnessCenterDialogComponent>);
  data = inject<{ center?: ListFitnessCentersQueryDto; editMode: boolean }>(MAT_DIALOG_DATA);
  editMode = this.data.editMode;

  form = this.fb.group({
    name: [this.data.center?.name ?? '', [Validators.required, Validators.maxLength(120)]],
    location: [this.data.center?.location ?? '', [Validators.maxLength(200)]],
    capacity: [this.data.center?.capacity ?? null as number | null, [Validators.min(1)]],
    isActive: [this.data.center?.isActive ?? true],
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
        location: value.location?.trim() || null,
        capacity: value.capacity ?? null,
        isActive: value.isActive ?? true,
      } satisfies UpsertFitnessCenterCommand,
    });
  }
}
