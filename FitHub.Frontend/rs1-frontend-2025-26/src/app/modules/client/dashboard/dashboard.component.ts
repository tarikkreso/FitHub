import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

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

  private apiUrl = environment.apiUrl; 
  private authFacade = inject(AuthFacadeService);

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    const user = this.authFacade.currentUser();
    if (user?.email) {
      this.userName = user.email.split('@')[0];
    }

    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.http.get<any>(`${this.apiUrl}/api/Orders`).subscribe({
      next: (res) => {
        this.totalOrders = res?.length || res?.items?.length || res?.data?.length || 0;
      },
      error: () => { this.totalOrders = 0; }
    });

    this.http.get<any>(`${this.apiUrl}/api/Cart`).subscribe({
      next: (res) => {
        this.cartItemsCount = res?.items?.length || res?.data?.length || 0;
      },
      error: () => { this.cartItemsCount = 0; }
    });

    this.http.get<any>(`${this.apiUrl}/api/Wishlists`).subscribe({
      next: (res) => {
        this.favoritesCount = res?.length || res?.items?.length || res?.data?.length || 0;
      },
      error: () => { this.favoritesCount = 0; }
    });
  }
}