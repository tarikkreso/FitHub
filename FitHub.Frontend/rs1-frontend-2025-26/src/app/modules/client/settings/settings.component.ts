import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

@Component({
  selector: 'app-settings',
  standalone: false,
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.scss',
})
export class SettingsComponent implements OnInit {
  settingsForm!: FormGroup;
  isSaved: boolean = false;
  private apiUrl = environment.apiUrl; 
  private authFacade = inject(AuthFacadeService);
  currentUserId: number | undefined;

  constructor(private fb: FormBuilder, private http: HttpClient) {}

  ngOnInit(): void {
   
    const user = this.authFacade.currentUser();
    this.currentUserId = user?.userId;

    this.settingsForm = this.fb.group({
      id: [this.currentUserId], 
      name: ['', [Validators.required, Validators.maxLength(50)]],
      surname: ['', [Validators.required, Validators.maxLength(50)]],
      phoneNumber: ['', [Validators.pattern('^[0-9+ ]*$')]],
      address: ['', [Validators.maxLength(100)]],
      weight: [null],
      height: [null]
    });

    if (this.currentUserId) {
      this.loadUserProfile();
    }
  }

  loadUserProfile(): void {
    this.http.get<any>(`${this.apiUrl}/api/Users/${this.currentUserId}`).subscribe({
      next: (userData) => {
        this.settingsForm.patchValue({
          id: userData.userID, 
           name: userData.name,
          surname: userData.surname,
          phoneNumber: userData.phoneNumber,
          address: userData.address,
          weight: userData.weight,
          height: userData.height
        });
      },
      error: (err) => console.error('Error', err)
    });
  }

  onSubmit(): void {
    if (this.settingsForm.valid && this.currentUserId) {
      const updateData = this.settingsForm.value;

      this.http.put(`${this.apiUrl}/api/Users/${this.currentUserId}`, updateData).subscribe({
        next: () => {
          this.isSaved = true;
          setTimeout(() => this.isSaved = false, 3000); 
        },
        error: (err) => {
          console.error('Error while saving profile data', err);
          alert('Došlo je do greške pri spašavanju!');
        }
      });
    } else {
      this.settingsForm.markAllAsTouched();
    }
  }
}