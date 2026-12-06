import { Component, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { FitnessCentersService } from '../../../api-services/fitness-centers/fitness-centers-api.service';
import { ListFitnessCentersQueryDto } from '../../../api-services/fitness-centers/fitness-centers-api.model';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { CurrentUserService } from '../../../core/services/auth/current-user.service';
import { ActivatedRoute, Router } from '@angular/router';
import { RegisterCommand } from '../../../api-services/auth/auth-api.model';
import { BaseComponent } from '../../../core/components/base-classes/base-component';
import { ToasterService } from '../../../core/services/toaster.service';
import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss',
})
export class RegisterComponent extends BaseComponent {
  private fb = inject(FormBuilder);
  private auth = inject(AuthFacadeService);
  private currentUser = inject(CurrentUserService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private fitnessCentersService = inject(FitnessCentersService);
    private toaster = inject(ToasterService);

  fitnessCenters: ListFitnessCentersQueryDto[] = [];
  
  captchaToken: string|null = null;
  captchaEnabled = !!environment.recaptchaSiteKey;

  resolved(token: string | null) {
    this.captchaToken = token;
     
  }
  
    ngOnInit(): void {
      this.loadFitnessCenters();
    }
  
    loadFitnessCenters(): void {
      this.fitnessCentersService.list().subscribe({
        next: (data) => {
          this.fitnessCenters = data.items;
        },
        error: (err) => {
          this.toaster.error('Error loading fitness centers');
          this.toaster.error('Status:', err.status);
          this.toaster.error('Message:', err.message);
          this.toaster.error('Error body:', err.error);
        }
      });
    }

    // Password/phone patterns mirror RegistrationCommandValidator.cs exactly, so the
    // form rejects invalid input before it ever reaches the backend.
    form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    gender: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phoneNumber: ['', [Validators.required, Validators.pattern(/^\+?\d{9,15}$/)]],
    password: ['', [
      Validators.required,
      Validators.minLength(8),
      Validators.pattern(/[A-Z]/), // at least one uppercase letter
      Validators.pattern(/[a-z]/), // at least one lowercase letter
      Validators.pattern(/\d/),    // at least one digit
      Validators.pattern(/[\W_]/), // at least one special character
    ]],
    fitnessCenter: [null, Validators.required],
    });

  onSubmit(): void {
    if (this.form.invalid || this.isLoading) return;

    this.startLoading();

    if(this.captchaEnabled && !this.captchaToken) {
      this.errorMessage = 'Please complete CAPTCHA verification.';
      this.stopLoading();
      return;
    }

        const payload:any = {
          dto : {
            name: this.form.value.firstName ?? '',
            surname: this.form.value.lastName ?? '',
            gender: this.form.value.gender == "Male" ? true : false,
            email: this.form.value.email ?? '',
            password: this.form.value.password ?? '',
            centerID: Number(this.form.value.fitnessCenter) ?? 0,
            phoneNumber: this.form.value.phoneNumber ?? '',
            captchaToken: this.captchaToken ?? '',
            inviteToken: this.route.snapshot.queryParamMap.get('invite')
          }
      }
    

      this.auth.register(payload).subscribe({
        next: () => {
          this.router.navigate([this.currentUser.getDefaultRoute()]);
        },
        error: (err) => {
          this.isLoading = false;
          this.errorMessage =
            err?.error?.message ?? 'Registration failed. Please try again.';
          },
        complete: () => {
          this.stopLoading();
        }
      });
  }

}
