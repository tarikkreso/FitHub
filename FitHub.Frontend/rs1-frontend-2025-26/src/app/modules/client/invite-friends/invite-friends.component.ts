import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MyInviteDto } from '../../../api-services/auth/auth-api.model';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { ToasterService } from '../../../core/services/toaster.service';

@Component({
  selector: 'app-invite-friends',
  standalone: false,
  templateUrl: './invite-friends.component.html',
  styleUrl: './invite-friends.component.scss',
})
export class InviteFriendsComponent implements OnInit {
  private fb = inject(FormBuilder);
  private authApi = inject(AuthApiService);
  private toaster = inject(ToasterService);

  invites: MyInviteDto[] = [];
  sending = false;

  form = this.fb.group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
    message: ['', [Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    this.loadInvites();
  }

  loadInvites(): void {
    this.authApi.myInvites().subscribe({ next: (invites) => (this.invites = invites) });
  }

  send(): void {
    if (this.form.invalid || this.sending) {
      this.form.markAllAsTouched();
      return;
    }

    this.sending = true;
    this.authApi
      .inviteFriend({ email: this.form.value.email!.trim(), message: this.form.value.message?.trim() || null })
      .subscribe({
        next: () => {
          this.sending = false;
          this.toaster.success('Invitation sent!');
          this.form.reset({ email: '', message: '' });
          this.loadInvites();
        },
        error: (err) => {
          this.sending = false;
          this.toaster.error(err?.error?.message ?? 'Failed to send the invitation.');
        },
      });
  }
}
