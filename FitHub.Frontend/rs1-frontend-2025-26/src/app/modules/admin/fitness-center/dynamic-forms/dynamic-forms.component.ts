import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, ValidatorFn, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Observable, of } from 'rxjs';
import { catchError, debounceTime, startWith, switchMap } from 'rxjs/operators';
import {
  DynamicFormDefinitionDto,
  DynamicFormFieldDto,
  DynamicFormSubmissionDto,
  DynamicFormSummaryDto,
  DynamicFormsApiService,
  ListDynamicFormSubmissionsRequest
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

  // Left empty on purpose: the initial key is only known once the catalog loads.
  selectorForm = this.fb.group({
    formType: ['', Validators.required]
  });

  dynamicForm: FormGroup = this.fb.group({});
  availableForms: DynamicFormSummaryDto[] = [];
  currentDefinition: DynamicFormDefinitionDto | null = null;
  filteredOptions: Record<string, Observable<string[]>> = {};
  savedSubmissions: DynamicFormSubmissionDto[] = [];
  isLoading = false;
  isSaving = false;
  errorMessage = '';
  lastSavedSubmissionId: number | null = null;
  lastCreatedFitnessCenterId: number | null = null;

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

      // Keep the current selection only if the catalog still offers it,
      // otherwise fall back to the first definition the backend returned.
      const current = this.selectorForm.get('formType')?.value;
      const selected = forms.some(form => form.key === current)
        ? current
        : forms[0]?.key;

      if (!selected) return;

      // setValue fires valueChanges, which loads the definition.
      this.selectorForm.get('formType')?.setValue(selected);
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
        this.loadSubmissions(definition.key);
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
    this.isSaving = true;

    this.dynamicFormsApi.submit(this.currentDefinition.key, { values: value }).subscribe({
      next: ({ id, fitnessCenterId }) => {
        this.isSaving = false;
        this.lastSavedSubmissionId = id;
        this.lastCreatedFitnessCenterId = fitnessCenterId ?? null;
        const message = fitnessCenterId
          ? `Fitness center #${fitnessCenterId} created and submission #${id} saved.`
          : `Submission #${id} saved to the database.`;
        this.snackBar.open(message, 'OK', { duration: 4500 });
        this.dynamicForm.reset();
        this.loadSubmissions(this.currentDefinition!.key);
      },
      error: () => {
        this.isSaving = false;
        this.snackBar.open('Form submission failed validation on the server.', 'OK', { duration: 4000 });
      }
    });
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
        debounceTime(250),
        switchMap(value => {
          const term = (value || '').trim();

          if (field.autocompleteSource) {
            return this.dynamicFormsApi.searchOptions(field.autocompleteSource, term).pipe(
              catchError(() => of([]))
            );
          }

          return of(options.filter(option => option.toLowerCase().includes(term.toLowerCase())));
        })
      );
    }
  }

  private loadSubmissions(key: string): void {
    const request = new ListDynamicFormSubmissionsRequest();
    request.paging.pageSize = 5;

    this.dynamicFormsApi.listSubmissions(key, request).pipe(
      catchError(() => of({ items: [], total: 0 } as any))
    ).subscribe(response => {
      this.savedSubmissions = response.items ?? [];
    });
  }
}
