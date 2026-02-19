import { Component } from '@angular/core';
import { AIChatService } from '../../../../api-services/ai-chat/ai-chat.service';

@Component({
  selector: 'app-ai-chat',
  standalone: false,
  templateUrl: './ai-chat.component.html',
  styleUrl: './ai-chat.component.scss',
})
export class AiChatComponent {
  userMessage: string = '';
  chatHistory: { sender: string, text: string }[] = [];
  isLoading: boolean = false;

  constructor(private chatService: AIChatService) {}

  sendMessage() {
    if (!this.userMessage.trim()) return;

    this.chatHistory.push({ sender: 'Korisnik', text: this.userMessage });
    const messageToSend = this.userMessage;
    this.userMessage = ''; 
    this.isLoading = true;

    this.chatService.sendMessage(messageToSend).subscribe({
      next: (response) => {
        this.chatHistory.push({ sender: 'FitHub AI', text: response.reply });
        this.isLoading = false;
      },
      error: (err) => {
        console.error("Error:", err);
        this.chatHistory.push({ sender: 'System', text: 'An error occured.' });
        this.isLoading = false;
      }
    });
  }
}
