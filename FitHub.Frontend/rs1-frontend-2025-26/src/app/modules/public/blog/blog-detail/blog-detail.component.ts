import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BlogPostsApiService } from '../../../../api-services/blog/blog-posts-api.service';
import { CommentsApiService } from '../../../../api-services/blog/comments-api.service';
import { ReactionsApiService } from '../../../../api-services/blog/reactions-api.service';
import { GetBlogPostByIdQueryDto } from '../../../../api-services/blog/blog-posts-api.models';
import { CommentListItemDto, ListCommentsRequest } from '../../../../api-services/blog/comments-api.models';
import { ReactionSummaryDto } from '../../../../api-services/blog/reactions-api.models';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { ToasterService } from '../../../../core/services/toaster.service';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-blog-detail',
  standalone: false,
  templateUrl: './blog-detail.component.html',
  styleUrl: './blog-detail.component.scss'
})
export class BlogDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private blogApi = inject(BlogPostsApiService);
  private commentsApi = inject(CommentsApiService);
  private reactionsApi = inject(ReactionsApiService);
  private authService = inject(AuthFacadeService);
  private dialogHelper = inject(DialogHelperService);
  private toaster = inject(ToasterService);

  post: GetBlogPostByIdQueryDto | null = null;
  readonly fallbackImageUrl = '/images/findyourfit.jpg';
  comments: CommentListItemDto[] = [];
  reactionSummary: ReactionSummaryDto | null = null;

  isLoading = true;
  isLoadingComments = false;
  errorMessage: string | null = null;

  newCommentContent = '';
  isSubmittingComment = false;

  // Comment editing state
  editingCommentId: number | null = null;
  editingCommentContent = '';
  isSavingComment = false;

  ngOnInit(): void {
    const postId = Number(this.route.snapshot.paramMap.get('id'));
    if (postId) {
      this.loadPost(postId);
    } else {
      this.router.navigate(['/blog']);
    }
  }

  private loadPost(id: number): void {
    this.isLoading = true;
    this.blogApi.getById(id).subscribe({
      next: (post) => {
        this.post = post;
        this.isLoading = false;
        this.loadComments();
        this.loadReactions();
      },
      error: (err) => {
        this.errorMessage = 'Failed to load blog post';
        this.isLoading = false;
        this.toaster.error('Load post error:', err);
      }
    });
  }

  private loadComments(): void {
    if (!this.post) return;

    this.isLoadingComments = true;
    const request = new ListCommentsRequest();
    request.blogPostId = this.post.id;
    request.paging.pageSize = 50;

    this.commentsApi.list(request).subscribe({
      next: (response) => {
        this.comments = response.items;
        this.isLoadingComments = false;
      },
      error: (err) => {
        this.isLoadingComments = false;
        this.toaster.error('Load comments error:', err);
      }
    });
  }

  private loadReactions(): void {
    if (!this.post) return;

    this.reactionsApi.getSummary(this.post.id).subscribe({
      next: (summary) => {
        this.reactionSummary = summary;
      },
      error: (err) => {
        this.toaster.error('Load reactions error:', err);
      }
    });
  }

  get isLoggedIn(): boolean {
    return this.authService.isAuthenticated();
  }

  get currentUserId(): number | null {
    return this.authService.currentUser()?.userId ?? null;
  }

  onSubmitComment(): void {
    if (!this.post || !this.newCommentContent.trim() || !this.currentUserId) return;

    this.isSubmittingComment = true;
    this.commentsApi.create({
      blogPostId: this.post.id,
      userId: this.currentUserId,
      content: this.newCommentContent.trim()
    }).subscribe({
      next: () => {
        this.newCommentContent = '';
        this.isSubmittingComment = false;
        this.loadComments();
      },
      error: (err) => {
        this.isSubmittingComment = false;
        this.toaster.error('Submit comment error:', err);
      }
    });
  }

  onReact(type: string): void {
    if (!this.post || !this.currentUserId) return;

    this.reactionsApi.create({
      blogPostId: this.post.id,
      userId: this.currentUserId,
      type: type
    }).subscribe({
      next: () => {
        this.loadReactions();
      },
      error: (err) => {
        this.toaster.error('Reaction error:', err);
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/blog']);
  }

  formatDate(dateString: string): string {
    return new Date(dateString).toLocaleDateString('bs-BA', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  formatDateTime(dateString: string): string {
    return new Date(dateString).toLocaleDateString('bs-BA', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }

  getReactionCount(type: string): number {
    return this.reactionSummary?.byType[type] || 0;
  }

  getPostImageUrl(): string {
    return this.resolveImageUrl(this.post?.imageUrl);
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

  // === Comment Edit/Delete ===

  onEditComment(comment: CommentListItemDto): void {
    this.editingCommentId = comment.id;
    this.editingCommentContent = comment.content;
  }

  onCancelEdit(): void {
    this.editingCommentId = null;
    this.editingCommentContent = '';
  }

  onSaveEdit(comment: CommentListItemDto): void {
    if (!this.editingCommentContent.trim() || this.isSavingComment) return;

    this.isSavingComment = true;
    this.commentsApi.update(comment.id, {
      content: this.editingCommentContent.trim()
    }).subscribe({
      next: () => {
        this.isSavingComment = false;
        this.editingCommentId = null;
        this.editingCommentContent = '';
        this.toaster.success('Comment updated');
        this.loadComments();
      },
      error: (err) => {
        this.isSavingComment = false;
        this.toaster.error('Failed to update comment');
        console.error('Update comment error:', err);
      }
    });
  }

  onDeleteComment(comment: CommentListItemDto): void {
    this.dialogHelper.confirmDelete('this comment').subscribe(result => {
      if (result && result.button === DialogButton.DELETE) {
        this.performDeleteComment(comment.id);
      }
    });
  }

  private performDeleteComment(commentId: number): void {
    this.commentsApi.delete(commentId).subscribe({
      next: () => {
        this.toaster.success('Comment deleted');
        this.loadComments();
      },
      error: (err) => {
        this.toaster.error('Failed to delete comment');
        console.error('Delete comment error:', err);
      }
    });
  }
}
