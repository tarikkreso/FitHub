import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export const NOTIFICATION_PRIORITIES = ['Low', 'Normal', 'High'];
export const NOTIFICATION_CATEGORIES = ['System', 'Plan', 'Order', 'Message', 'Promotion'];

export class ListNotificationsRequest extends BasePagedQuery {
  search?: string | null;
  centerID?: number | null;
  priority?: string | null;
  category?: string | null;
  createdFrom?: string | null;
  createdTo?: string | null;
}

export interface ListNotificationsQueryDto {
  notificationID: number;
  title: string;
  priority: string;
  category: string;
  createdAtUtc: string;
  centerName?: string | null;
  senderName?: string | null;
  recipientsCount: number;
  readCount: number;
}

export type ListNotificationsResponse = PageResult<ListNotificationsQueryDto>;

export interface GetNotificationByIdQueryDto extends ListNotificationsQueryDto {
  description?: string | null;
  centerID: number;
  userSenderID: number;
  targetUserID?: number | null;
}

export interface UpsertNotificationCommand {
  title: string;
  description?: string | null;
  priority: string;
  category: string;
  centerID?: number | null;
  targetUserID?: number | null;
}

export class ListMyNotificationsRequest extends BasePagedQuery {
  search?: string | null;
  isRead?: boolean | null;
  priority?: string | null;
  category?: string | null;
}

export interface MyNotificationDto {
  userNotificationID: number;
  title: string;
  description?: string | null;
  priority: string;
  category: string;
  createdAtUtc: string;
  senderName?: string | null;
  isRead: boolean;
  isHighlighted: boolean;
}

export interface UnreadCountDto {
  total: number;
  high: number;
}

export interface NotificationRulesDto {
  mutedCategories: string[];
  minPriority: string;
  highlightHighPriority: boolean;
}
