import { Component, OnInit, inject } from '@angular/core';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable } from 'rxjs';
import { ListFitnessCentersQueryDto, ListFitnessCentersRequest } from '../../../api-services/fitness-centers/fitness-centers-api.model';
import { FitnessCentersService } from '../../../api-services/fitness-centers/fitness-centers-api.service';
import {
  FitnessPlanTypeDto,
  GetFitnessPlanByIdQueryDto,
  ListFitnessPlansQueryDto,
  ListFitnessPlansRequest,
  UpsertFitnessPlanCommand,
} from '../../../api-services/fitness-plans/fitness-plans-api.model';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

export const PLAN_DIFFICULTIES = ['Beginner', 'Intermediate', 'Advanced'];

function rangeValidator(group: AbstractControl): ValidationErrors | null {
  const minPrice = group.get('minPrice')?.value;
  const maxPrice = group.get('maxPrice')?.value;
  const from = group.get('createdFrom')?.value;
  const to = group.get('createdTo')?.value;
  const errors: ValidationErrors = {};
  if (minPrice != null && maxPrice != null && minPrice > maxPrice) errors['priceRange'] = true;
  if (from && to && from > to) errors['dateRange'] = true;
  return Object.keys(errors).length ? errors : null;
}

@Component({
  selector: 'app-admin-fitness-plans',
  standalone: false,
  templateUrl: './fitness-plans.component.html',
  styleUrl: './fitness-plans.component.scss',
})
export class AdminFitnessPlansComponent implements OnInit {
  private plansApi = inject(FitnessPlansService);
  private centersApi = inject(FitnessCentersService);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(DialogHelperService);
  private matDialog = inject(MatDialog);
  private fb = inject(FormBuilder);

  displayedColumns = ['id', 'title', 'type', 'difficulty', 'price', 'duration', 'rating', 'created', 'actions'];
  request = new ListFitnessPlansRequest();
  items: ListFitnessPlansQueryDto[] = [];
  totalItems = 0;
  loading = false;
  types: FitnessPlanTypeDto[] = [];
  centers: ListFitnessCentersQueryDto[] = [];

  readonly pageSizeOptions = [5, 10, 25, 50];
  readonly difficulties = PLAN_DIFFICULTIES;

  filterForm = this.fb.group(
    {
      search: ['', [Validators.maxLength(100)]],
      fitnessPlanTypeID: [null as number | null],
      difficulty: [null as string | null],
      centerID: [null as number | null],
      minPrice: [null as number | null, [Validators.min(0)]],
      maxPrice: [null as number | null, [Validators.min(0)]],
      createdFrom: [null as string | null],
      createdTo: [null as string | null],
      orderBy: ['' as string],
    },
    { validators: rangeValidator },
  );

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
    this.request.fitnessPlanTypeID = value.fitnessPlanTypeID ?? null;
    this.request.difficulty = value.difficulty ?? null;
    this.request.centerID = value.centerID ?? null;
    this.request.minPrice = value.minPrice ?? null;
    this.request.maxPrice = value.maxPrice ?? null;
    this.request.createdFrom = value.createdFrom || null;
    this.request.createdTo = value.createdTo ? `${value.createdTo}T23:59:59` : null;
    this.request.orderBy = value.orderBy || null;
    this.request.paging.page = 1;
    this.load();
  }

  resetFilters(): void {
    this.filterForm.reset({
      search: '',
      fitnessPlanTypeID: null,
      difficulty: null,
      centerID: null,
      minPrice: null,
      maxPrice: null,
      createdFrom: null,
      createdTo: null,
      orderBy: '',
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
    this.plansApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.total ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load fitness plans.', 'Close', { duration: 3000 });
      },
    });
  }

  create(): void {
    this.openForm();
  }

  details(item: ListFitnessPlansQueryDto): void {
    this.plansApi.getById(item.planID).subscribe({
      next: (plan) => this.openForm(plan, false),
      error: () => this.snackBar.open('Failed to load fitness plan details.', 'Close', { duration: 3000 }),
    });
  }

  edit(item: ListFitnessPlansQueryDto): void {
    this.plansApi.getById(item.planID).subscribe({
      next: (plan) => this.openForm(plan, true),
      error: () => this.snackBar.open('Failed to load fitness plan details.', 'Close', { duration: 3000 }),
    });
  }

  delete(item: ListFitnessPlansQueryDto): void {
    this.dialog.confirmDelete(item.title).subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;

      this.plansApi.delete(item.planID).subscribe({
        next: () => {
          this.snackBar.open('Fitness plan deleted.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to delete fitness plan.', 'Close', { duration: 3000 }),
      });
    });
  }

  private loadLookups(): void {
    this.plansApi.listTypes().subscribe({
      next: (types) => (this.types = types),
    });

    const centersRequest = new ListFitnessCentersRequest();
    centersRequest.paging.pageSize = 100;
    this.centersApi.list(centersRequest).subscribe({
      next: (res) => (this.centers = res.items ?? []),
    });
  }

  private openForm(plan?: GetFitnessPlanByIdQueryDto, editMode = true): void {
    const ref = this.matDialog.open(AdminFitnessPlanDialogComponent, {
      width: '720px',
      maxWidth: 'calc(100vw - 32px)',
      data: { plan, editMode, types: this.types, centers: this.centers },
      panelClass: 'admin-dialog-panel',
    });

    ref.afterClosed().subscribe((result?: { action: 'save'; payload: UpsertFitnessPlanCommand }) => {
      if (result?.action !== 'save') return;

      const request$: Observable<unknown> = plan
        ? this.plansApi.update(plan.planID, result.payload)
        : this.plansApi.create(result.payload);

      request$.subscribe({
        next: () => {
          this.snackBar.open(plan ? 'Fitness plan updated.' : 'Fitness plan created.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to save fitness plan.', 'Close', { duration: 3000 }),
      });
    });
  }
}

@Component({
  selector: 'app-admin-fitness-plan-dialog',
  standalone: false,
  templateUrl: './fitness-plan-dialog.component.html',
  styleUrl: './fitness-plan-dialog.component.scss',
})
export class AdminFitnessPlanDialogComponent {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AdminFitnessPlanDialogComponent>);
  data = inject<{
    plan?: GetFitnessPlanByIdQueryDto;
    editMode: boolean;
    types: FitnessPlanTypeDto[];
    centers: ListFitnessCentersQueryDto[];
  }>(MAT_DIALOG_DATA);
  editMode = this.data.editMode;

  readonly difficulties = PLAN_DIFFICULTIES;

  form = this.fb.group({
    title: [this.data.plan?.title ?? '', [Validators.required, Validators.maxLength(200)]],
    fitnessPlanTypeID: [this.data.plan?.fitnessPlanTypeID ?? (null as number | null), [Validators.required]],
    difficulty: [this.data.plan?.difficulty ?? (null as string | null)],
    price: [this.data.plan?.price ?? (null as number | null), [Validators.required, Validators.min(0), Validators.max(10000)]],
    dailyDurationInMinutes: [
      this.data.plan?.dailyDurationInMinutes ?? (null as number | null),
      [Validators.min(5), Validators.max(300)],
    ],
    durationInWeeks: [this.data.plan?.durationInWeeks ?? (null as number | null), [Validators.min(1), Validators.max(52)]],
    description: [this.data.plan?.description ?? '', [Validators.maxLength(4000)]],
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
        title: value.title?.trim() ?? '',
        fitnessPlanTypeID: value.fitnessPlanTypeID ?? 0,
        difficulty: value.difficulty ?? null,
        price: value.price ?? 0,
        dailyDurationInMinutes: value.dailyDurationInMinutes ?? null,
        durationInWeeks: value.durationInWeeks ?? null,
        description: value.description?.trim() || null,
        centerID: this.data.plan ? null : value.centerID,
      } satisfies UpsertFitnessPlanCommand,
    });
  }
}
