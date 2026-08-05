import { Component, inject, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { BlogPostFormService } from '../services/blog-post-form.service';
import { BlogCategoryDto, CreateBlogPostCommand, GetBlogPostByIdQueryDto } from '../../../../api-services/blog/blog-posts-api.models';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { BlogPostsApiService } from '../../../../api-services/blog/blog-posts-api.service';
import { ToasterService } from '../../../../core/services/toaster.service';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';

@Component({
    selector: 'app-blog-posts-add',
    standalone: false,
    templateUrl: './blog-posts-add.component.html',
    styleUrl: './blog-posts-add.component.scss',
    providers: [BlogPostFormService]
})
export class BlogPostsAddComponent
    extends BaseFormComponent<GetBlogPostByIdQueryDto>
    implements OnInit {

    private api = inject(BlogPostsApiService);
    private formService = inject(BlogPostFormService);
    private router = inject(Router);
    private toaster = inject(ToasterService);
    private authService = inject(AuthFacadeService);

    categories: BlogCategoryDto[] = [];

    ngOnInit(): void {
        this.initForm(false); // Add mode
        this.loadCategories();
    }

    private loadCategories(): void {
        this.api.categories().subscribe({
            next: (categories) => this.categories = categories,
            error: (err) => {
                this.toaster.error('Failed to load categories');
                console.error('Load blog categories error:', err);
            }
        });
    }

    protected loadData(): void {
        // Not needed in add mode
    }

    protected save(): void {
        if (this.form.invalid || this.isLoading) {
            return;
        }

        this.startLoading();

        const command: CreateBlogPostCommand = {
            title: this.form.value.title,
            content: this.form.value.content,
            categoryId: this.form.value.categoryId,
            userId: this.authService.currentUser()?.userId ?? 0
        };

        this.api.create(command).subscribe({
            next: () => {
                this.stopLoading();
                this.toaster.success('Blog post created successfully');
                this.router.navigate(['/admin/blog-posts']);
            },
            error: (err) => {
                this.stopLoading('Failed to create blog post');
                console.error('Create blog post error:', err);
            }
        });
    }

    protected override initForm(isEdit: boolean): void {
        super.initForm(isEdit);
        this.form = this.formService.createBlogPostForm();
    }

    onCancel(): void {
        this.router.navigate(['/admin/blog-posts']);
    }

    getErrorMessage(controlName: string): string {
        return this.formService.getErrorMessage(this.form, controlName);
    }
}
