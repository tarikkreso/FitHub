import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable } from 'rxjs';
import { FitnessCentersService } from '../../../api-services/fitness-centers/fitness-centers-api.service';
import { ListFitnessCentersQueryDto, ListFitnessCentersRequest } from '../../../api-services/fitness-centers/fitness-centers-api.model';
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
  private fb = inject(FormBuilder);
  private dialog = inject(DialogHelperService);

  displayedColumns = ['id', 'name', 'location', 'capacity', 'actions'];
  request = new ListFitnessCentersRequest();
  items: ListFitnessCentersQueryDto[] = [];
  totalItems = 0;
  loading = false;
  saving = false;
  editingId: number | null = null;

  form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(120)]],
    location: ['', [Validators.maxLength(200)]],
    capacity: [null as number | null, [Validators.min(1)]],
  });

  ngOnInit(): void {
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

  edit(item: ListFitnessCentersQueryDto): void {
    this.editingId = item.id;
    this.form.patchValue({
      name: item.name,
      location: item.location ?? '',
      capacity: item.capacity ?? null,
    });
  }

  cancel(): void {
    this.editingId = null;
    this.form.reset({ name: '', location: '', capacity: null });
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    const payload = {
      name: this.form.value.name?.trim() ?? '',
      location: this.form.value.location?.trim() || null,
      capacity: this.form.value.capacity ?? null,
    };
    const request$: Observable<unknown> = this.editingId
      ? this.centersApi.update(this.editingId, payload)
      : this.centersApi.create(payload);

    request$.subscribe({
      next: () => {
        this.saving = false;
        this.snackBar.open(this.editingId ? 'Fitness center updated.' : 'Fitness center created.', 'Close', { duration: 2500 });
        this.cancel();
        this.load();
      },
      error: () => {
        this.saving = false;
        this.snackBar.open('Failed to save fitness center.', 'Close', { duration: 3000 });
      },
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
}
