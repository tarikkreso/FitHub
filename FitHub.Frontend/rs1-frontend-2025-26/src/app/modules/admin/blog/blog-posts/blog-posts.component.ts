import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder } from '@angular/forms';
import {
    ListBlogPostsRequest,
    BlogPostListItemDto,
    BlogCategoryDto
} from '../../../../api-services/blog/blog-posts-api.models';
import { BlogPostsApiService } from '../../../../api-services/blog/blog-posts-api.service';
import { UsersApiService } from '../../../../api-services/users/users-api.service';
import { ListUsersRequest } from '../../../../api-services/users/users-api.models';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { ToasterService } from '../../../../core/services/toaster.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { Subject, Subscription, of } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, catchError } from 'rxjs/operators';

@Component({
    selector: 'app-admin-blog-posts',
    standalone: false,
    templateUrl: './blog-posts.component.html',
    styleUrl: './blog-posts.component.scss'
})
export class AdminBlogPostsComponent
    extends BaseListPagedComponent<BlogPostListItemDto, ListBlogPostsRequest>
    implements OnInit, OnDestroy {

    private api = inject(BlogPostsApiService);
    private router = inject(Router);
    private toaster = inject(ToasterService);
    private dialogHelper = inject(DialogHelperService);
    private fb = inject(FormBuilder);
    private usersApi = inject(UsersApiService);

    categories: BlogCategoryDto[] = [];
    authors: { id: number; name: string }[] = [];

    filterForm = this.fb.group({
        search: [''],
        categoryId: [null as number | null],
        userId: [null as number | null],
        createdFrom: [null as Date | null],
        createdTo: [null as Date | null],
    });

    displayedColumns: string[] = [
        'title',
        'categoryTitle',
        'authorName',
        'createdAtUtc',
        'actions'
    ];

    // Autocomplete
    searchSuggestions: string[] = [];
    private searchInput$ = new Subject<string>();
    private autocompleteSub?: Subscription;

    constructor() {
        super();
        this.request = new ListBlogPostsRequest();
    }

    ngOnInit(): void {
        this.initList();
        this.setupAutocomplete();
        this.loadCategories();
        this.loadAuthors();
    }

    private loadCategories(): void {
        this.api.categories().subscribe({
            next: (categories) => this.categories = categories,
            error: () => this.toaster.error('Failed to load blog categories.')
        });
    }

    /** Admins (role 3) are the users who author posts. */
    private loadAuthors(): void {
        const request = new ListUsersRequest();
        request.roleId = 3;
        request.paging.pageSize = 100;

        this.usersApi.list(request).subscribe({
            next: (response) => {
                this.authors = (response.items ?? []).map(user => ({
                    id: user.id,
                    name: `${user.name} ${user.surname}`.trim()
                }));
            },
            error: () => this.toaster.error('Failed to load authors.')
        });
    }

    /** Copies the filter form into the request and reloads from the first page. */
    applyFilters(): void {
        const value = this.filterForm.getRawValue();
        this.request.search = value.search?.trim() || null;
        this.request.categoryId = value.categoryId ?? null;
        this.request.userId = value.userId ?? null;
        this.request.createdFrom = value.createdFrom ?? null;
        this.request.createdTo = value.createdTo ?? null;

        this.request.paging.page = 1;
        this.loadPagedData();
    }

    resetFilters(): void {
        this.filterForm.reset({
            search: '',
            categoryId: null,
            userId: null,
            createdFrom: null,
            createdTo: null,
        });
        this.applyFilters();
    }

    ngOnDestroy(): void {
        this.autocompleteSub?.unsubscribe();
    }

    private setupAutocomplete(): void {
        this.autocompleteSub = this.searchInput$.pipe(
            debounceTime(300),
            distinctUntilChanged(),
            switchMap(term => {
                if (!term || term.length < 2) return of([]);
                const req = new ListBlogPostsRequest();
                req.search = term;
                req.paging.pageSize = 5;
                return this.api.list(req).pipe(catchError(() => of({ items: [] })));
            })
        ).subscribe(result => {
            if (Array.isArray(result)) {
                this.searchSuggestions = [];
            } else {
                this.searchSuggestions = result.items.map((p: BlogPostListItemDto) => p.title);
            }
        });
    }

    onSearchInput(value: string): void {
        this.searchInput$.next(value);
    }

    onSuggestionSelected(title: string): void {
        this.filterForm.patchValue({ search: title });
        this.applyFilters();
    }

    protected loadPagedData(): void {
        this.startLoading();

        this.api.list(this.request).subscribe({
            next: (response) => {
                this.handlePageResult(response);
                this.stopLoading();
            },
            error: (err) => {
                this.stopLoading('Failed to load blog posts');
                console.error('Load blog posts error:', err);
            }
        });
    }

    // === UI Actions ===

    onCreate(): void {
        this.router.navigate(['/admin/blog-posts/add']);
    }

    onEdit(post: BlogPostListItemDto): void {
        this.router.navigate(['/admin/blog-posts', post.id, 'edit']);
    }

    onDelete(post: BlogPostListItemDto): void {
        this.dialogHelper.confirmDelete(post.title).subscribe(result => {
            if (result && result.button === DialogButton.DELETE) {
                this.performDelete(post);
            }
        });
    }

    private performDelete(post: BlogPostListItemDto): void {
        this.startLoading();

        this.api.delete(post.id).subscribe({
            next: () => {
                this.toaster.success('Blog post deleted successfully');
                this.loadPagedData();
            },
            error: (err) => {
                this.stopLoading();
                this.toaster.error('Failed to delete blog post');
                console.error('Delete blog post error:', err);
            }
        });
    }

    onSearch(): void {
        this.request.paging.page = 1;
        this.loadPagedData();
    }

    formatDate(dateString: string): string {
        return new Date(dateString).toLocaleDateString('en-GB', {
            year: 'numeric',
            month: 'short',
            day: 'numeric'
        });
    }
}
