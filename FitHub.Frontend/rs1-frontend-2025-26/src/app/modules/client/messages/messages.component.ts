import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Subscription } from 'rxjs';
import { ChatRealtimeService } from '../../../api-services/messages/chat-realtime.service';
import { ChatListItemDto, MessageDto } from '../../../api-services/messages/messages-api.models';
import { MessagesApiService } from '../../../api-services/messages/messages-api.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { ListUsersQueryDto } from '../../../api-services/users/users-api.models';

@Component({
  selector: 'app-client-messages',
  standalone: false,
  templateUrl: './messages.component.html',
  styleUrl: './messages.component.scss',
})
export class MessagesComponent implements OnInit, OnDestroy {
  private api = inject(MessagesApiService);
  private realtime = inject(ChatRealtimeService);
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  auth = inject(AuthFacadeService);

  chats: ChatListItemDto[] = [];
  messages: MessageDto[] = [];
  selectedChatId: number | null = null;
  loading = false;
  errorMessage: string | null = null;
  creatingChat = false;
  userSearch = '';
  users: ListUsersQueryDto[] = [];
  usersLoading = false;
  private sub?: Subscription;

  form = this.fb.group({
    content: ['', [Validators.required, Validators.maxLength(2000)]],
  });

  newChatForm = this.fb.group({
    search: [''],
  });

  ngOnInit(): void {
    this.loadChats();
    this.searchUsers();
    this.sub = this.realtime.messageReceived$.subscribe((message) => {
      const mine = this.isMine(message);
      if (message.chatId === this.selectedChatId) {
        this.messages = [...this.messages, message];
        if (!mine) {
          this.api.markRead(message.chatId).subscribe();
        }
      } else if (!mine) {
        this.snackBar.open('Nova poruka je stigla.', 'Otvori', { duration: 5000 })
          .onAction()
          .subscribe(() => this.openChat(message.chatId));
      }
      this.loadChats();
    });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
    this.realtime.disconnect();
  }

  loadChats(): void {
    this.api.chats().subscribe((items) => {
      this.chats = items;
      if (!this.selectedChatId && items.length > 0) {
        this.openChat(items[0].chatId);
      }
    });
  }

  searchUsers(): void {
    this.usersLoading = true;
    const search = this.newChatForm.value.search?.trim() || null;
    this.api.users({ search, paging: { page: 1, pageSize: 25 } } as any).subscribe({
      next: (res) => {
        const currentUserId = this.auth.currentUser()?.userId;
        this.users = (res.items ?? []).filter((user) => user.id !== currentUserId);
        this.usersLoading = false;
      },
      error: () => {
        this.users = [];
        this.usersLoading = false;
      }
    });
  }

  startConversation(user: ListUsersQueryDto): void {
    if (this.creatingChat) return;
    this.creatingChat = true;
    this.api.findOrCreate({ participantUserId: user.id }).subscribe({
      next: (chat) => {
        this.creatingChat = false;
        const exists = this.chats.some((x) => x.chatId === chat.chatId);
        this.chats = exists ? this.chats : [chat, ...this.chats];
        this.openChat(chat.chatId);
      },
      error: () => {
        this.creatingChat = false;
        this.errorMessage = 'Razgovor nije moguce kreirati. Provjerite da li klijent ima kupljen plan tog trenera.';
      }
    });
  }

  openChat(chatId: number): void {
    this.selectedChatId = chatId;
    this.loading = true;
    this.errorMessage = null;
    this.realtime.join(chatId).catch(() => {
      this.errorMessage = 'Nemate pristup ovom razgovoru.';
      this.loading = false;
    });
    this.api.messages(chatId).subscribe({
      next: (items) => {
        this.messages = items;
        this.loading = false;
        this.api.markRead(chatId).subscribe();
      },
      error: () => {
        this.messages = [];
        this.errorMessage = 'Razgovor nije moguce ucitati.';
        this.loading = false;
      },
    });
  }

  send(): void {
    if (!this.selectedChatId || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const content = this.form.value.content ?? '';
    this.form.reset();
    this.realtime.send(this.selectedChatId, content).catch(() => {
      this.api.send(this.selectedChatId!, { content }).subscribe({
        next: (message) => this.messages = [...this.messages, message],
        error: () => this.errorMessage = 'Poruka nije poslana.',
      });
    });
  }

  isMine(message: MessageDto): boolean {
    return message.senderUserId === this.auth.currentUser()?.userId;
  }

  roleLabel(roleId: number): string {
    if (roleId === 3) return 'Admin';
    if (roleId === 2) return 'Trainer';
    return 'Client';
  }

  selectedChatTitle(): string {
    if (!this.selectedChatId) return 'Conversation';
    return this.chats.find((chat) => chat.chatId === this.selectedChatId)?.participantNames || `Chat #${this.selectedChatId}`;
  }
}
