import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, ValidatorFn, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable, of } from 'rxjs';
import { catchError, map, startWith } from 'rxjs/operators';
import {
  DynamicFormDefinitionDto,
  DynamicFormFieldDto,
  DynamicFormSummaryDto,
  DynamicFormsApiService
} from '../../../../api-services/admin/dynamic-forms-api.service';

@Component({
  selector: 'app-dynamic-forms',
  templateUrl: './dynamic-forms.component.html',
  styleUrls: ['./dynamic-forms.component.scss'],
  standalone: false
})
export class DynamicFormsComponent implements OnInit {
  private fb = inject(FormBuilder);
  private snackBar = inject(MatSnackBar);
  private dynamicFormsApi = inject(DynamicFormsApiService);

  selectorForm = this.fb.group({
    formType: ['user-registration', Validators.required]
  });

  dynamicForm: FormGroup = this.fb.group({});
  availableForms: DynamicFormSummaryDto[] = [];
  currentDefinition: DynamicFormDefinitionDto | null = null;
  filteredOptions: Record<string, Observable<string[]>> = {};
  savedSubmissions: Array<{ formType: string; summary: string; submittedAt: Date }> = [];
  isLoading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadForms();
    this.selectorForm.get('formType')?.valueChanges.subscribe(key => {
      if (key) this.loadDefinition(key);
    });
  }

  loadForms(): void {
    this.isLoading = true;
    this.dynamicFormsApi.list().pipe(
      catchError(() => {
        this.errorMessage = 'Dynamic form definitions could not be loaded.';
        return of([]);
      })
    ).subscribe(forms => {
      this.availableForms = forms;
      this.isLoading = false;
      const selected = this.selectorForm.get('formType')?.value ?? forms[0]?.key;
      if (selected) this.loadDefinition(selected);
    });
  }

  loadDefinition(key: string): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.dynamicFormsApi.get(key).subscribe({
      next: definition => {
        this.currentDefinition = definition;
        this.dynamicForm = this.buildForm(definition);
        this.configureAutocomplete(definition);
        this.isLoading = false;
      },
      error: () => {
        this.currentDefinition = null;
        this.dynamicForm = this.fb.group({});
        this.filteredOptions = {};
        this.isLoading = false;
        this.errorMessage = 'Selected dynamic form definition could not be loaded.';
      }
    });
  }

  optionValue(field: DynamicFormFieldDto, index: number): string {
    return field.optionValues?.[index] ?? field.options?.[index] ?? '';
  }

  onSubmit(): void {
    if (this.dynamicForm.invalid || !this.currentDefinition) {
      this.dynamicForm.markAllAsTouched();
      return;
    }

    const value = this.dynamicForm.value;
    const summary = [value.firstName, value.lastName, value.email]
      .filter(Boolean)
      .join(' ');

    this.savedSubmissions.unshift({
      formType: this.currentDefinition.title,
      summary: summary || this.currentDefinition.title,
      submittedAt: new Date()
    });

    this.snackBar.open('Server-driven form submission saved.', 'OK', { duration: 3000 });
    this.dynamicForm.reset();
  }

  private buildForm(definition: DynamicFormDefinitionDto): FormGroup {
    const group: Record<string, [string, ValidatorFn[]]> = {};
    for (const field of definition.fields) {
      group[field.name] = ['', this.validatorsFor(field)];
    }
    return this.fb.group(group);
  }

  private validatorsFor(field: DynamicFormFieldDto): ValidatorFn[] {
    const validators: ValidatorFn[] = [];
    if (field.required) validators.push(Validators.required);
    if (field.type === 'email') validators.push(Validators.email);
    if (field.minLength) validators.push(Validators.minLength(field.minLength));
    if (field.maxLength) validators.push(Validators.maxLength(field.maxLength));
    return validators;
  }

  private configureAutocomplete(definition: DynamicFormDefinitionDto): void {
    this.filteredOptions = {};
    for (const field of definition.fields.filter(x => x.type === 'autocomplete')) {
      const options = field.options ?? [];
      this.filteredOptions[field.name] = this.dynamicForm.get(field.name)!.valueChanges.pipe(
        startWith(''),
        map(value => options.filter(option => option.toLowerCase().includes((value || '').toLowerCase())))
      );
    }
  }
}
