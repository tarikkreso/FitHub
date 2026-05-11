import { Component, inject, OnInit, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import {
    ListBlogPostsRequest,
    BlogPostListItemDto
} from '../../../../api-services/blog/blog-posts-api.models';
import { BlogPostsApiService } from '../../../../api-services/blog/blog-posts-api.service';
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
        this.request.search = title;
        this.request.paging.page = 1;
        this.loadPagedData();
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
        return new Date(dateString).toLocaleDateString('en-US', {
            year: 'numeric',
            month: 'short',
            day: 'numeric'
        });
    }
}
