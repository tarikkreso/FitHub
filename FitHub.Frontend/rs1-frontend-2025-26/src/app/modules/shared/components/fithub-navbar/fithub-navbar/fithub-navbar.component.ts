import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { AuthApiService } from '../../../../../api-services/auth/auth-api.service';
import { AuthFacadeService } from '../../../../../core/services/auth/auth-facade.service';
import { CartApiService } from '../../../../../api-services/cart/cart-api.service';
import { Router } from '@angular/router';
import { Subscription, catchError, interval, of, startWith, switchMap } from 'rxjs';
import { MessagesApiService } from '../../../../../api-services/messages/messages-api.service';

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
  private unreadSub?: Subscription;

  cartCount$ = this.cartService.getCartItemsCount();
  unreadMessages = 0;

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
  }

  ngOnDestroy(): void {
    this.unreadSub?.unsubscribe();
  }

  logout(): void {
 
  localStorage.removeItem('jwt_token'); 
  localStorage.removeItem('refresh_token');
  this.authApi.logout();
  this.router.navigate(['/']);
}
  
}
