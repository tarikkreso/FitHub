import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable, of } from 'rxjs';
import { map, startWith } from 'rxjs/operators';

@Component({
  selector: 'app-dynamic-forms',
  templateUrl: './dynamic-forms.component.html',
  styleUrls: ['./dynamic-forms.component.scss'],
  standalone: false
})
export class DynamicFormsComponent implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);

  dynamicForm: FormGroup;
  selectedFormType = 'user-registration';
  cities: string[] = ['Sarajevo', 'Mostar', 'Tuzla', 'Zenica', 'Banja Luka', 'Bihać', 'Travnik', 'Brčko', 'Livno', 'Goražde'];
  filteredCities!: Observable<string[]>;

  constructor() {
    this.dynamicForm = this.fb.group({
      formType: ['user-registration'],
      firstName: ['', Validators.required],
      lastName: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      city: [''],
      subscriptionPlan: [''],
      notes: ['']
    });
  }

  ngOnInit(): void {
    this.filteredCities = this.dynamicForm.get('city')!.valueChanges.pipe(
      startWith(''),
      map(value => this._filter(value || ''))
    );

    this.dynamicForm.get('formType')?.valueChanges.subscribe(type => {
      this.selectedFormType = type;
    });
  }

  private _filter(value: string): string[] {
    return this.cities.filter(c => c.toLowerCase().includes(value.toLowerCase()));
  }

  onSubmit() {
    if (this.dynamicForm.valid) {
      this.snackBar.open('Data saved successfully!', 'OK', { duration: 3000 });
      console.log('Form submitted:', this.dynamicForm.value);
    }
  }
}
