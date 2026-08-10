import { Component, OnInit, inject, OnDestroy } from '@angular/core';
import { BlogPostsApiService } from '../../../../api-services/blog/blog-posts-api.service';
import { BlogPostListItemDto, ListBlogPostsRequest } from '../../../../api-services/blog/blog-posts-api.models';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { Router } from '@angular/router';
import { ToasterService } from '../../../../core/services/toaster.service';
import { Subject, Subscription, of } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap, catchError } from 'rxjs/operators';
import { environment } from '../../../../../environments/environment';

export interface CategoryFilter {
  id: number | null;
  title: string;
}

export type SortOption = 'newest' | 'oldest' | 'title-asc' | 'title-desc';

@Component({
  selector: 'app-blog-list',
  standalone: false,
  templateUrl: './blog-list.component.html',
  styleUrl: './blog-list.component.scss'
})
export class BlogListComponent
  extends BaseListPagedComponent<BlogPostListItemDto, ListBlogPostsRequest>
  implements OnInit, OnDestroy {

  readonly fallbackImageUrl = '/images/findyourfit.jpg';

  private api = inject(BlogPostsApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);

  // Filter & Sort
  categories: CategoryFilter[] = [
    { id: null, title: 'All' },
    { id: 1, title: 'Fitness' },
    { id: 2, title: 'Nutrition' },
    { id: 3, title: 'Wellness' },
    { id: 4, title: 'Motivation' },
    { id: 5, title: 'Training Tips' }
  ];
  selectedCategoryId: number | null = null;
  currentSort: SortOption = 'newest';

  sortOptions = [
    { value: 'newest' as SortOption, label: 'Newest First' },
    { value: 'oldest' as SortOption, label: 'Oldest First' },
    { value: 'title-asc' as SortOption, label: 'Title A-Z' },
    { value: 'title-desc' as SortOption, label: 'Title Z-A' }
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
    this.onSearch();
  }

  protected loadPagedData(): void {
    this.startLoading();

    this.api.list(this.request).subscribe({
      next: (response) => {
        this.handlePageResult(response);
        this.applySorting();
        this.stopLoading();
      },
      error: (err) => {
        this.stopLoading('Failed to load blog posts');
        this.toaster.error('Load blog posts error:', err);
      }
    });
  }

  onViewPost(post: BlogPostListItemDto): void {
    this.router.navigate(['/blog', post.id]);
  }

  onSearch(): void {
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onCategoryFilter(categoryId: number | null): void {
    this.selectedCategoryId = categoryId;
    this.request.categoryId = categoryId;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  onSortChange(sort: SortOption): void {
    this.currentSort = sort;
    this.applySorting();
  }

  private applySorting(): void {
    if (!this.items || this.items.length === 0) return;

    switch (this.currentSort) {
      case 'newest':
        this.items.sort((a, b) => new Date(b.createdAtUtc).getTime() - new Date(a.createdAtUtc).getTime());
        break;
      case 'oldest':
        this.items.sort((a, b) => new Date(a.createdAtUtc).getTime() - new Date(b.createdAtUtc).getTime());
        break;
      case 'title-asc':
        this.items.sort((a, b) => a.title.localeCompare(b.title));
        break;
      case 'title-desc':
        this.items.sort((a, b) => b.title.localeCompare(a.title));
        break;
    }
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString('en-GB', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  getPostImageUrl(post: BlogPostListItemDto): string {
    return this.resolveImageUrl(post.imageUrl);
  }

  onImageError(event: Event): void {
    const image = event.target as HTMLImageElement;
    image.src = this.fallbackImageUrl;
  }

  private resolveImageUrl(imageUrl?: string | null): string {
    if (!imageUrl?.trim()) {
      return this.fallbackImageUrl;
    }

    if (/^(https?:)?\/\//i.test(imageUrl) || imageUrl.startsWith('data:')) {
      return imageUrl;
    }

    if (imageUrl.startsWith('/')) {
      return `${environment.apiUrl}${imageUrl}`;
    }

    return `${environment.apiUrl}/${imageUrl}`;
  }
}
