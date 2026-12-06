import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { AuthApiService } from '../../../../../api-services/auth/auth-api.service';
import { AuthFacadeService } from '../../../../../core/services/auth/auth-facade.service';
import { CartApiService } from '../../../../../api-services/cart/cart-api.service';
import { Router } from '@angular/router';
import { Subscription, catchError, interval, of, startWith, switchMap } from 'rxjs';
import { MessagesApiService } from '../../../../../api-services/messages/messages-api.service';
import { MyNotificationsApiService } from '../../../../../api-services/notifications/my-notifications-api.service';
import { ThemeService } from '../../../../../core/services/theme/theme.service';

@Component({
  selector: 'app-fithub-navbar',
  standalone: false,
  templateUrl: './fithub-navbar.component.html',
  styleUrl: './fithub-navbar.component.scss',
})
export class FithubNavbarComponent implements OnInit, OnDestroy {
  private authApi = inject(AuthFacadeService);
  isAuthenticated = this.authApi.isAuthenticated;
  currentUser = this.authApi.currentUser;
  private cartService = inject(CartApiService);
  private router = inject(Router);
  private messagesApi = inject(MessagesApiService);
  private notificationsApi = inject(MyNotificationsApiService);
  theme = inject(ThemeService);
  private unreadSub?: Subscription;
  private notificationsSub?: Subscription;

  cartCount$ = this.cartService.getCartItemsCount();
  unreadMessages = 0;
  unreadNotifications = 0;
  hasHighPriority = false;

  ngOnInit(): void {
    this.unreadSub = interval(30000).pipe(
      startWith(0),
      switchMap(() => this.isAuthenticated()
        ? this.messagesApi.chats().pipe(catchError(() => of([])))
        : of([])
      )
    ).subscribe(chats => {
      this.unreadMessages = chats.reduce((total, chat) => total + (chat.unreadCount || 0), 0);
    });

    this.notificationsSub = interval(60000).pipe(
      startWith(0),
      switchMap(() => this.isAuthenticated()
        ? this.notificationsApi.unreadCount().pipe(catchError(() => of({ total: 0, high: 0 })))
        : of({ total: 0, high: 0 })
      )
    ).subscribe(count => {
      this.unreadNotifications = count.total;
      this.hasHighPriority = count.high > 0;
    });
  }

  ngOnDestroy(): void {
    this.unreadSub?.unsubscribe();
    this.notificationsSub?.unsubscribe();
  }

  logout(): void {
 
  localStorage.removeItem('jwt_token'); 
  localStorage.removeItem('refresh_token');
  this.authApi.logout();
  this.router.navigate(['/']);
}
  
}
