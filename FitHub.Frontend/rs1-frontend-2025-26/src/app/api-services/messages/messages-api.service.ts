import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { ListUsersRequest, ListUsersResponse } from '../users/users-api.models';
import { ChatListItemDto, FindOrCreateChatCommand, MessageDto, SendChatMessageCommand } from './messages-api.models';

@Injectable({ providedIn: 'root' })
export class MessagesApiService {
  private readonly baseUrl = `${environment.apiUrl}/api/Messages`;
  private http = inject(HttpClient);

  chats(): Observable<ChatListItemDto[]> {
    return this.http.get<ChatListItemDto[]>(`${this.baseUrl}/chats`);
  }

  users(request?: ListUsersRequest): Observable<ListUsersResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListUsersResponse>(`${this.baseUrl}/users`, { params });
  }

  messages(chatId: number): Observable<MessageDto[]> {
    return this.http.get<MessageDto[]>(`${this.baseUrl}/chats/${chatId}`);
  }

  findOrCreate(payload: FindOrCreateChatCommand): Observable<ChatListItemDto> {
    return this.http.post<ChatListItemDto>(`${this.baseUrl}/chats`, payload);
  }

  send(chatId: number, payload: SendChatMessageCommand): Observable<MessageDto> {
    return this.http.post<MessageDto>(`${this.baseUrl}/chats/${chatId}`, payload);
  }

  markRead(chatId: number): Observable<{ count: number }> {
    return this.http.post<{ count: number }>(`${this.baseUrl}/chats/${chatId}/read`, {});
  }
}
