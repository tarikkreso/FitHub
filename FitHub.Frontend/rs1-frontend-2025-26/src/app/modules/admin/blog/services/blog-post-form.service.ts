import { Injectable, inject } from '@angular/core';
import { FormBuilder, Validators, FormGroup } from '@angular/forms';
import { GetBlogPostByIdQueryDto } from '../../../../api-services/blog/blog-posts-api.models';

/**
 * Service for creating and managing blog post forms.
 * Provides reusable form creation with validation for Add and Edit components.
 */
@Injectable()
export class BlogPostFormService {
    private fb = inject(FormBuilder);

    /**
     * Create a blog post form with validation.
     * If post data is provided, form is pre-filled (edit mode).
     */
    createBlogPostForm(post?: GetBlogPostByIdQueryDto): FormGroup {
        return this.fb.group({
            title: [
                post?.title ?? '',
                [
                    Validators.required,
                    Validators.minLength(3),
                    Validators.maxLength(200)
                ]
            ],
            content: [
                post?.content ?? '',
                [Validators.maxLength(10000)]
            ],
            categoryId: [
                post?.categoryId ?? null,
                [Validators.required]
            ]
        });
    }

    /**
     * Get validation error message for a form control.
     */
    getErrorMessage(form: FormGroup, controlName: string): string {
        const control = form.get(controlName);
        if (!control || !control.errors || !control.touched) {
            return '';
        }

        const errors = control.errors;

        if (errors['required']) {
            return 'This field is required';
        }
        if (errors['minlength']) {
            return `Minimum ${errors['minlength'].requiredLength} characters required`;
        }
        if (errors['maxlength']) {
            return `Maximum ${errors['maxlength'].requiredLength} characters allowed`;
        }

        return 'Invalid value';
    }
}
