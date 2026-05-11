import { Component, OnInit, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ProductsApiService } from '../../../api-services/products/products-api.service';
import { ListProductsQueryDto, ListProductsRequest } from '../../../api-services/products/products-api.models';

@Component({
  selector: 'app-admin-products',
  standalone: false,
  templateUrl: './products.component.html',
  styleUrl: './products.component.scss',
})
export class AdminProductsComponent implements OnInit {
  private productsApi = inject(ProductsApiService);
  private snackBar = inject(MatSnackBar);

  displayedColumns = ['name', 'category', 'price', 'stock', 'status', 'actions'];
  items: ListProductsQueryDto[] = [];
  request = new ListProductsRequest();
  loading = false;
  totalItems = 0;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.productsApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.totalItems ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load products.', 'Close', { duration: 3000 });
      },
    });
  }

  search(value: string): void {
    this.request.search = value || null;
    this.request.paging.page = 1;
    this.load();
  }

  delete(item: ListProductsQueryDto): void {
    if (!confirm(`Delete product ${item.name}?`)) return;
    this.productsApi.delete(item.id).subscribe({
      next: () => {
        this.snackBar.open('Product deleted.', 'Close', { duration: 2500 });
        this.load();
      },
      error: () => this.snackBar.open('Failed to delete product.', 'Close', { duration: 3000 }),
    });
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }
}
