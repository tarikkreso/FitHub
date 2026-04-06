import { Component, inject, OnInit } from '@angular/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

// API Servisi
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import { CartApiService } from '../../../api-services/cart/cart-api.service';

@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  userName: string = 'User';
  totalOrders: number = 0;
  cartItemsCount: number = 0;
  favoritesCount: number = 0;

  private authFacade = inject(AuthFacadeService);
  private ordersService = inject(OrdersApiService);
  private cartService = inject(CartApiService);

  ngOnInit(): void {
    const user = this.authFacade.currentUser();
    if (user?.email) {
      this.userName = user.email.split('@')[0];
    }

    this.loadDashboardData();
  }

  loadDashboardData(): void {
    // Svi HTTP pozivi su prebačeni u servise
    this.ordersService.list().subscribe({
      next: (res: any) => {
        this.totalOrders = res?.length || res?.items?.length || res?.data?.length || 0;
      },
      error: () => { this.totalOrders = 0; }
    });

    this.cartService.loadCart().subscribe({
      next: (res: any) => {
        // Prilagođeno tvom postojećem modelu za korpu (res.cartItems)
        this.cartItemsCount = res?.items?.length || res?.cartItems?.length || res?.data?.length || 0;
      },
      error: () => { this.cartItemsCount = 0; }
    });

   
  }
}