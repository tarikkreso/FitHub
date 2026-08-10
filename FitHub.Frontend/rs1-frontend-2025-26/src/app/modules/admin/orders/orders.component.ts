import { Component, OnInit, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import { ListOrdersQueryDto, ListOrdersRequest, ORDER_ADMIN_STATUSES } from '../../../api-services/orders/orders-api.models';

@Component({
  selector: 'app-admin-orders',
  standalone: false,
  templateUrl: './orders.component.html',
  styleUrl: './orders.component.scss',
})
export class AdminOrdersComponent implements OnInit {
  private ordersApi = inject(OrdersApiService);
  private snackBar = inject(MatSnackBar);

  displayedColumns = ['id', 'createdAt', 'center', 'items', 'total', 'status', 'actions'];
  items: ListOrdersQueryDto[] = [];
  request = new ListOrdersRequest();
  loading = false;
  totalItems = 0;
  // Matches the backend's allowed manual transitions (UpdateOrderCommandValidator);
  // Draft and Paid are system-controlled and were never valid targets here.
  statuses = ORDER_ADMIN_STATUSES;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.ordersApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.totalItems ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load orders.', 'Close', { duration: 3000 });
      },
    });
  }

  setStatus(order: ListOrdersQueryDto, status: string): void {
    if (order.status === status) return;
    if (!confirm(`Change order #${order.orderID} status to ${status}?`)) return;
    this.ordersApi.update(order.orderID, { status }).subscribe({
      next: () => {
        this.snackBar.open('Order status updated.', 'Close', { duration: 2500 });
        this.load();
      },
      error: () => this.snackBar.open('Failed to update order.', 'Close', { duration: 3000 }),
    });
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }
}
