import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { listStagger } from '../../shared/animations/app-animations';
import { MatSnackBar } from '@angular/material/snack-bar';
import { debounceTime, distinctUntilChanged, map, Subject, Subscription } from 'rxjs';
import {
  ListMyNotificationsRequest,
  MyNotificationDto,
  NOTIFICATION_CATEGORIES,
  NOTIFICATION_PRIORITIES,
  NotificationRulesDto,
} from '../../../api-services/notifications/notifications-api.model';
import { MyNotificationsApiService } from '../../../api-services/notifications/my-notifications-api.service';
import { DialogButton } from '../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

type ViewMode = 'all' | 'unread' | 'high';

@Component({
  animations: [listStagger],
  selector: 'app-notification-center',
  standalone: false,
  templateUrl: './notification-center.component.html',
  styleUrl: './notification-center.component.scss',
})
export class NotificationCenterComponent implements OnInit, OnDestroy {
  private api = inject(MyNotificationsApiService);
  private dialog = inject(DialogHelperService);
  private snackBar = inject(MatSnackBar);

  readonly priorities = NOTIFICATION_PRIORITIES;
  readonly categories = NOTIFICATION_CATEGORIES;

  request = new ListMyNotificationsRequest();
  items: MyNotificationDto[] = [];
  totalItems = 0;
  loading = false;
  view: ViewMode = 'all';
  searchText = '';

  rules: NotificationRulesDto = { mutedCategories: [], minPriority: 'Low', highlightHighPriority: true };
  savingRules = false;

  private searchChanges = new Subject<string>();
  private searchSubscription?: Subscription;

  ngOnInit(): void {
    this.request.paging.page = 1;
    this.request.paging.pageSize = 10;

    this.searchSubscription = this.searchChanges
      .pipe(map((text) => text.trim()), debounceTime(300), distinctUntilChanged())
      .subscribe((text) => {
        this.request.search = text || null;
        this.applyFilters();
      });

    this.api.getRules().subscribe({ next: (rules) => (this.rules = rules) });
    this.load();
  }

  ngOnDestroy(): void {
    this.searchSubscription?.unsubscribe();
  }

  onSearch(text: string): void {
    this.searchChanges.next(text);
  }

  changeView(view: ViewMode): void {
    this.view = view;
    this.request.isRead = view === 'unread' ? false : null;
    this.request.priority = view === 'high' ? 'High' : null;
    this.applyFilters();
  }

  applyFilters(): void {
    this.request.paging.page = 1;
    this.load();
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }

  load(): void {
    this.loading = true;
    this.api.list(this.request).subscribe({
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

  toggleRead(item: MyNotificationDto): void {
    const request$ = item.isRead ? this.api.markUnread(item.userNotificationID) : this.api.markRead(item.userNotificationID);
    request$.subscribe({
      next: () => (item.isRead = !item.isRead),
      error: () => this.snackBar.open('Failed to update notification.', 'Close', { duration: 3000 }),
    });
  }

  markAllRead(): void {
    this.api.markAllRead().subscribe({
      next: (res) => {
        this.snackBar.open(`${res.updated} notifications marked as read.`, 'Close', { duration: 2500 });
        this.load();
      },
    });
  }

  delete(item: MyNotificationDto): void {
    this.dialog.confirmDelete(item.title).subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;

      this.api.delete(item.userNotificationID).subscribe({
        next: () => {
          this.snackBar.open('Notification deleted.', 'Close', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to delete notification.', 'Close', { duration: 3000 }),
      });
    });
  }

  isMuted(category: string): boolean {
    return this.rules.mutedCategories.includes(category);
  }

  toggleMuted(category: string): void {
    this.rules.mutedCategories = this.isMuted(category)
      ? this.rules.mutedCategories.filter((c) => c !== category)
      : [...this.rules.mutedCategories, category];
  }

  saveRules(): void {
    this.savingRules = true;
    this.api.saveRules(this.rules).subscribe({
      next: () => {
        this.savingRules = false;
        this.snackBar.open('Notification rules saved.', 'Close', { duration: 2500 });
        this.applyFilters();
      },
      error: () => {
        this.savingRules = false;
        this.snackBar.open('Failed to save notification rules.', 'Close', { duration: 3000 });
      },
    });
  }
}
