import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BlogPostFormService } from '../services/blog-post-form.service';
import { BaseFormComponent } from '../../../../core/components/base-classes/base-form-component';
import { BlogCategoryDto, GetBlogPostByIdQueryDto, UpdateBlogPostCommand } from '../../../../api-services/blog/blog-posts-api.models';
import { BlogPostsApiService } from '../../../../api-services/blog/blog-posts-api.service';
import { ToasterService } from '../../../../core/services/toaster.service';

@Component({
    selector: 'app-blog-posts-edit',
    standalone: false,
    templateUrl: './blog-posts-edit.component.html',
    styleUrl: './blog-posts-edit.component.scss',
    providers: [BlogPostFormService]
})
export class BlogPostsEditComponent
    extends BaseFormComponent<GetBlogPostByIdQueryDto>
    implements OnInit {

    private api = inject(BlogPostsApiService);
    private formService = inject(BlogPostFormService);
    private route = inject(ActivatedRoute);
    private router = inject(Router);
    private toaster = inject(ToasterService);

    postId!: number;

    categories: BlogCategoryDto[] = [];

    ngOnInit(): void {
        this.postId = +this.route.snapshot.params['id'];
        this.initForm(true); // Edit mode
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
        this.startLoading();

        this.api.getById(this.postId).subscribe({
            next: (post) => {
                this.model = post;
                this.form = this.formService.createBlogPostForm(post);
                this.stopLoading();
            },
            error: (err) => {
                this.stopLoading('Failed to load blog post');
                this.toaster.error('Blog post not found');
                console.error('Load blog post error:', err);
                this.router.navigate(['/admin/blog-posts']);
            }
        });
    }

    protected save(): void {
        if (this.form.invalid || this.isLoading) {
            return;
        }

        this.startLoading();

        const command: UpdateBlogPostCommand = {
            title: this.form.value.title,
            content: this.form.value.content,
            categoryId: this.form.value.categoryId
        };

        this.api.update(this.postId, command).subscribe({
            next: () => {
                this.stopLoading();
                this.toaster.success('Blog post updated successfully');
                this.router.navigate(['/admin/blog-posts']);
            },
            error: (err) => {
                this.stopLoading('Failed to update blog post');
                console.error('Update blog post error:', err);
            }
        });
    }

    onCancel(): void {
        this.router.navigate(['/admin/blog-posts']);
    }

    getErrorMessage(controlName: string): string {
        return this.formService.getErrorMessage(this.form, controlName);
    }
}
