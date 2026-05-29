import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { UsersApiService } from '../../../api-services/users/users-api.service';
import { GetUserByIdQueryDto, ListUsersQueryDto, ListUsersRequest, UpdateUserCommand } from '../../../api-services/users/users-api.models';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton } from '../../shared/models/dialog-config.model';

@Component({
  selector: 'app-admin-users',
  standalone: false,
  templateUrl: './users.component.html',
  styleUrl: './users.component.scss',
})
export class AdminUsersComponent implements OnInit {
  private usersApi = inject(UsersApiService);
  private snackBar = inject(MatSnackBar);
  private matDialog = inject(MatDialog);
  private dialog = inject(DialogHelperService);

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

  details(user: ListUsersQueryDto): void {
    this.usersApi.getById(user.id).subscribe({
      next: (details) => {
        const ref = this.matDialog.open(AdminUserDetailsDialogComponent, {
          width: '720px',
          maxWidth: 'calc(100vw - 32px)',
          data: details,
          panelClass: 'admin-dialog-panel',
        });

        ref.afterClosed().subscribe((result?: { action: 'save'; payload: UpdateUserCommand }) => {
          if (result?.action !== 'save') return;

          this.usersApi.update(details.id, result.payload).subscribe({
            next: () => {
              this.snackBar.open('User updated.', 'Close', { duration: 2500 });
              this.load();
            },
            error: () => this.snackBar.open('Failed to update user.', 'Close', { duration: 3000 }),
          });
        });
      },
      error: () => this.snackBar.open('Failed to load user details.', 'Close', { duration: 3000 }),
    });
  }

  delete(user: ListUsersQueryDto): void {
    this.dialog.confirmDelete(`${user.name} ${user.surname}`).subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;

      this.usersApi.delete(user.id).subscribe({
        next: () => {
          this.snackBar.open('User deleted.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to delete user.', 'Close', { duration: 3000 }),
      });
    });
  }
}

@Component({
  selector: 'app-admin-user-details-dialog',
  standalone: false,
  templateUrl: './user-details-dialog.component.html',
  styleUrl: './user-details-dialog.component.scss',
})
export class AdminUserDetailsDialogComponent {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AdminUserDetailsDialogComponent>);
  user = inject<GetUserByIdQueryDto>(MAT_DIALOG_DATA);
  editMode = false;

  form = this.fb.group({
    name: [this.user.name ?? '', [Validators.required, Validators.maxLength(80)]],
    surname: [this.user.surname ?? '', [Validators.required, Validators.maxLength(80)]],
    email: [this.user.email ?? '', [Validators.required, Validators.email]],
    phoneNumber: [this.user.phoneNumber ?? '', [Validators.maxLength(40)]],
    address: [this.user.address ?? '', [Validators.maxLength(160)]],
    centerID: [this.user.centerID ?? 1, [Validators.required, Validators.min(1)]],
    roleID: [this.user.roleID ?? 1, [Validators.required]],
    status: [this.user.status ?? 'Active', [Validators.required]],
    gender: [this.user.gender === 'Female' ? false : true, [Validators.required]],
  });

  roleLabel(roleId: number): string {
    if (roleId === 3) return 'Admin';
    if (roleId === 2) return 'Manager';
    return 'Employee';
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
        name: value.name?.trim(),
        surname: value.surname?.trim(),
        email: value.email?.trim(),
        phoneNumber: value.phoneNumber?.trim() || null,
        address: value.address?.trim() || null,
        centerID: value.centerID,
        roleID: value.roleID,
        status: value.status,
        gender: value.gender,
      } satisfies UpdateUserCommand,
    });
  }
}
