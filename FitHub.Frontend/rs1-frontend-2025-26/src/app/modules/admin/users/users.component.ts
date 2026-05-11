import { Component, OnInit, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { UsersApiService } from '../../../api-services/users/users-api.service';
import { ListUsersQueryDto, ListUsersRequest } from '../../../api-services/users/users-api.models';

@Component({
  selector: 'app-admin-users',
  standalone: false,
  templateUrl: './users.component.html',
  styleUrl: './users.component.scss',
})
export class AdminUsersComponent implements OnInit {
  private usersApi = inject(UsersApiService);
  private snackBar = inject(MatSnackBar);

  displayedColumns = ['name', 'email', 'role', 'status', 'center', 'actions'];
  items: ListUsersQueryDto[] = [];
  request = new ListUsersRequest();
  loading = false;
  totalItems = 0;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.usersApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.totalItems ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load users.', 'Close', { duration: 3000 });
      },
    });
  }

  search(value: string): void {
    this.request.search = value || null;
    this.request.paging.page = 1;
    this.load();
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }

  roleLabel(roleId: number): string {
    if (roleId === 3) return 'Admin';
    if (roleId === 2) return 'Manager';
    return 'Employee';
  }

  delete(user: ListUsersQueryDto): void {
    if (!confirm(`Delete user ${user.name} ${user.surname}?`)) return;
    this.usersApi.delete(user.id).subscribe({
      next: () => {
        this.snackBar.open('User deleted.', 'Close', { duration: 2500 });
        this.load();
      },
      error: () => this.snackBar.open('Failed to delete user.', 'Close', { duration: 3000 }),
    });
  }
}
