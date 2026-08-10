import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable } from 'rxjs';
import { ProductCategoriesApiService } from '../../../api-services/product-categories/product-categories-api.service';
import { ListProductCategoriesRequest, ProductCategoryDto } from '../../../api-services/product-categories/product-categories-api.models';

@Component({
  selector: 'app-admin-product-categories',
  standalone: false,
  templateUrl: './product-categories.component.html',
  styleUrl: './product-categories.component.scss',
})
export class AdminProductCategoriesComponent implements OnInit {
  private api = inject(ProductCategoriesApiService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  displayedColumns = ['name', 'description', 'status', 'actions'];
  request = new ListProductCategoriesRequest();
  items: ProductCategoryDto[] = [];
  totalItems = 0;
  loading = false;
  editingId: number | null = null;
  form = this.fb.group({
    name: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(120)]],
    description: [''],
  });

  ngOnInit(): void {
    // This screen has no paginator, so it asks for the server's maximum page
    // size (MaxPageSize = 100) instead of the smaller shared default.
    this.request.paging.pageSize = 100;
    this.load();
  }

  load(): void {
    this.loading = true;
    this.api.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.totalItems ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load categories.', 'Close', { duration: 3000 });
      },
    });
  }

  edit(item: ProductCategoryDto): void {
    this.editingId = item.id;
    this.form.patchValue({ name: item.name, description: item.description ?? '' });
  }

  cancel(): void {
    this.editingId = null;
    this.form.reset();
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const payload = {
      name: this.form.value.name ?? '',
      description: this.form.value.description ?? null,
    };
    const saveRequest: Observable<unknown> = this.editingId ? this.api.update(this.editingId, payload) : this.api.create(payload);
    saveRequest.subscribe({
      next: () => {
        this.snackBar.open('Category saved.', 'Close', { duration: 2500 });
        this.cancel();
        this.load();
      },
      error: () => this.snackBar.open('Failed to save category.', 'Close', { duration: 3000 }),
    });
  }

  toggle(item: ProductCategoryDto): void {
    const action = item.isEnabled ? this.api.disable(item.id) : this.api.enable(item.id);
    action.subscribe({
      next: () => this.load(),
      error: () => this.snackBar.open('Failed to change category status.', 'Close', { duration: 3000 }),
    });
  }
}
