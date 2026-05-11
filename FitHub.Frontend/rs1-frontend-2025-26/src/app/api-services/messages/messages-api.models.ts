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
