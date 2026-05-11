import { Injectable, inject } from '@angular/core';
import { Subject } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthFacadeService } from '../../core/services/auth/auth-facade.service';
import { MessageDto } from './messages-api.models';

@Injectable({ providedIn: 'root' })
export class ChatRealtimeService {
  private auth = inject(AuthFacadeService);
  private connection?: any;
  readonly messageReceived$ = new Subject<MessageDto>();
  readonly read$ = new Subject<{ chatId: number; count: number }>();

  async connect(): Promise<void> {
    const signalR = await import('@microsoft/signalr');
    if (this.connection?.state === signalR.HubConnectionState.Connected) return;

    this.connection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/chat`, {
        accessTokenFactory: () => this.auth.getAccessToken() ?? '',
        withCredentials: true,
      })
      .withAutomaticReconnect()
      .build();

    this.connection.on('MessageReceived', (message: MessageDto) => {
      this.messageReceived$.next(message);
    });
    this.connection.on('MessagesRead', (payload: { chatId: number; count: number }) => {
      this.read$.next(payload);
    });

    await this.connection.start();
  }

  async join(chatId: number): Promise<void> {
    await this.connect();
    await this.connection?.invoke('JoinChat', chatId);
  }

  async send(chatId: number, content: string): Promise<void> {
    await this.connect();
    await this.connection?.invoke('SendMessage', chatId, content);
  }

  async markRead(chatId: number): Promise<void> {
    await this.connect();
    await this.connection?.invoke('MarkRead', chatId);
  }

  async disconnect(): Promise<void> {
    await this.connection?.stop();
  }
}
