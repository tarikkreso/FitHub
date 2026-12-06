import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';

@Component({
  selector: 'app-forgot-password',
  standalone: false,
  templateUrl: './forgot-password.component.html',
  styleUrl: '../login/login.component.scss',
})
export class ForgotPasswordComponent {
  private fb = inject(FormBuilder);
  private authApi = inject(AuthApiService);

  isLoading = false;
  sent = false;
  errorMessage = '';

  form = this.fb.group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(200)]],
  });

  onSubmit(): void {
    if (this.form.invalid || this.isLoading) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.authApi.forgotPassword(this.form.value.email!.trim()).subscribe({
      next: () => {
        this.isLoading = false;
        this.sent = true;
      },
      error: () => {
        this.isLoading = false;
        this.errorMessage = 'Something went wrong. Please try again.';
      },
    });
  }
}
