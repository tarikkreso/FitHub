import { PageResult } from '../../core/models/paging/page-result';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * Query parameters for GET /Messages/users
 * Corresponds to: ListChatEligibleUsersQuery.cs
 */
export class ListChatEligibleUsersRequest extends BasePagedQuery {
  search?: string | null;
}

/**
 * Minimal user projection for the conversation picker.
 * Corresponds to: ChatEligibleUserDto.cs
 */
export interface ChatEligibleUserDto {
  id: number;
  name: string;
  surname: string;
  roleID: number;
}

export type ListChatEligibleUsersResponse = PageResult<ChatEligibleUserDto>;

export interface ChatListItemDto {
  chatId: number;
  startedAt: string;
  participantNames: string;
  lastMessage?: string | null;
  lastMessageAt?: string | null;
  unreadCount: number;
}

export interface MessageDto {
  messageId: number;
  chatId: number;
  senderUserId: number;
  content: string;
  sentAt: string;
  status: string;
}

export interface SendChatMessageCommand {
  content: string;
}

export interface FindOrCreateChatCommand {
  participantUserId: number;
}
