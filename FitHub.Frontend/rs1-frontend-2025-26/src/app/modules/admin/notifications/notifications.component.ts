import { Component, OnInit, inject } from '@angular/core';
import { AbstractControl, FormBuilder, ValidationErrors, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable } from 'rxjs';
import { ListFitnessCentersQueryDto, ListFitnessCentersRequest } from '../../../api-services/fitness-centers/fitness-centers-api.model';
import { FitnessCentersService } from '../../../api-services/fitness-centers/fitness-centers-api.service';
import {
  GetNotificationByIdQueryDto,
  ListNotificationsQueryDto,
  ListNotificationsRequest,
  NOTIFICATION_CATEGORIES,
  NOTIFICATION_PRIORITIES,
  UpsertNotificationCommand,
} from '../../../api-services/notifications/notifications-api.model';
import { NotificationsApiService } from '../../../api-services/notifications/notifications-api.service';
import { ListUsersQueryDto, ListUsersRequest } from '../../../api-services/users/users-api.models';
import { UsersApiService } from '../../../api-services/users/users-api.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

function dateRangeValidator(group: AbstractControl): ValidationErrors | null {
  const from = group.get('createdFrom')?.value;
  const to = group.get('createdTo')?.value;
  return from && to && from > to ? { dateRange: true } : null;
}

@Component({
  selector: 'app-admin-notifications',
  standalone: false,
  templateUrl: './notifications.component.html',
  styleUrl: './notifications.component.scss',
})
export class AdminNotificationsComponent implements OnInit {
  private notificationsApi = inject(NotificationsApiService);
  private centersApi = inject(FitnessCentersService);
  private usersApi = inject(UsersApiService);
  private snackBar = inject(MatSnackBar);
  private dialog = inject(DialogHelperService);
  private matDialog = inject(MatDialog);
  private fb = inject(FormBuilder);

  displayedColumns = ['id', 'title', 'category', 'priority', 'center', 'sender', 'created', 'read', 'actions'];
  request = new ListNotificationsRequest();
  items: ListNotificationsQueryDto[] = [];
  totalItems = 0;
  loading = false;
  centers: ListFitnessCentersQueryDto[] = [];
  users: ListUsersQueryDto[] = [];

  readonly pageSizeOptions = [5, 10, 25, 50];
  readonly priorities = NOTIFICATION_PRIORITIES;
  readonly categories = NOTIFICATION_CATEGORIES;

  filterForm = this.fb.group(
    {
      search: ['', [Validators.maxLength(100)]],
      centerID: [null as number | null],
      priority: [null as string | null],
      category: [null as string | null],
      createdFrom: [null as string | null],
      createdTo: [null as string | null],
    },
    { validators: dateRangeValidator },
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
    this.request.centerID = value.centerID ?? null;
    this.request.priority = value.priority ?? null;
    this.request.category = value.category ?? null;
    this.request.createdFrom = value.createdFrom || null;
    this.request.createdTo = value.createdTo ? `${value.createdTo}T23:59:59` : null;
    this.request.paging.page = 1;
    this.load();
  }

  resetFilters(): void {
    this.filterForm.reset({
      search: '',
      centerID: null,
      priority: null,
      category: null,
      createdFrom: null,
      createdTo: null,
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
    this.notificationsApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.total ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load notifications.', 'Close', { duration: 3000 });
      },
    });
  }

  create(): void {
    this.openForm();
  }

  details(item: ListNotificationsQueryDto): void {
    this.notificationsApi.getById(item.notificationID).subscribe({
      next: (notification) => this.openForm(notification, false),
      error: () => this.snackBar.open('Failed to load notification details.', 'Close', { duration: 3000 }),
    });
  }

  edit(item: ListNotificationsQueryDto): void {
    this.notificationsApi.getById(item.notificationID).subscribe({
      next: (notification) => this.openForm(notification, true),
      error: () => this.snackBar.open('Failed to load notification details.', 'Close', { duration: 3000 }),
    });
  }

  delete(item: ListNotificationsQueryDto): void {
    this.dialog.confirmDelete(item.title).subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;

      this.notificationsApi.delete(item.notificationID).subscribe({
        next: () => {
          this.snackBar.open('Notification deleted.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to delete notification.', 'Close', { duration: 3000 }),
      });
    });
  }

  private loadLookups(): void {
    const centersRequest = new ListFitnessCentersRequest();
    centersRequest.paging.pageSize = 100;
    this.centersApi.list(centersRequest).subscribe({ next: (res) => (this.centers = res.items ?? []) });

    const usersRequest = new ListUsersRequest();
    usersRequest.paging.pageSize = 100;
    this.usersApi.list(usersRequest).subscribe({ next: (res) => (this.users = res.items ?? []) });
  }

  private openForm(notification?: GetNotificationByIdQueryDto, editMode = true): void {
    const ref = this.matDialog.open(AdminNotificationDialogComponent, {
      width: '640px',
      maxWidth: 'calc(100vw - 32px)',
      data: { notification, editMode, centers: this.centers, users: this.users },
      panelClass: 'admin-dialog-panel',
    });

    ref.afterClosed().subscribe((result?: { action: 'save'; payload: UpsertNotificationCommand }) => {
      if (result?.action !== 'save') return;

      const request$: Observable<unknown> = notification
        ? this.notificationsApi.update(notification.notificationID, result.payload)
        : this.notificationsApi.create(result.payload);

      request$.subscribe({
        next: () => {
          this.snackBar.open(notification ? 'Notification updated.' : 'Notification sent.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to save notification.', 'Close', { duration: 3000 }),
      });
    });
  }
}

@Component({
  selector: 'app-admin-notification-dialog',
  standalone: false,
  templateUrl: './notification-dialog.component.html',
  styleUrl: './notification-dialog.component.scss',
})
export class AdminNotificationDialogComponent {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<AdminNotificationDialogComponent>);
  data = inject<{
    notification?: GetNotificationByIdQueryDto;
    editMode: boolean;
    centers: ListFitnessCentersQueryDto[];
    users: ListUsersQueryDto[];
  }>(MAT_DIALOG_DATA);
  editMode = this.data.editMode;

  readonly priorities = NOTIFICATION_PRIORITIES;
  readonly categories = NOTIFICATION_CATEGORIES;

  form = this.fb.group({
    title: [this.data.notification?.title ?? '', [Validators.required, Validators.maxLength(150)]],
    description: [this.data.notification?.description ?? '', [Validators.maxLength(2000)]],
    priority: [this.data.notification?.priority ?? 'Normal', [Validators.required]],
    category: [this.data.notification?.category ?? 'System', [Validators.required]],
    centerID: [null as number | null],
    targetUserID: [null as number | null],
  });

  get usersOfCenter(): ListUsersQueryDto[] {
    const centerId = this.form.controls.centerID.value;
    return centerId ? this.data.users.filter((u) => u.centerID === centerId) : this.data.users;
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
        priority: value.priority ?? 'Normal',
        category: value.category ?? 'System',
        centerID: this.data.notification ? null : value.centerID,
        targetUserID: this.data.notification ? null : value.targetUserID,
      } satisfies UpsertNotificationCommand,
    });
  }
}
