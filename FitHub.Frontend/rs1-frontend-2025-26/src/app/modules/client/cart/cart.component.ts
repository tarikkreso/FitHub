import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { forkJoin, of } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { CartApiService } from '../../../api-services/cart/cart-api.service';
import { CartItemViewModel, GetMyCartItemQueryDto, GetMyCartQueryDto } from '../../../api-services/cart/cart-api.models';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { CartItemComponent } from '../../shared/components/cart-item/cart-item.component';

@Component({
  selector: 'app-cart-page',
  standalone: true,
  imports: [CommonModule, CartItemComponent],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.scss'
})
export class CartPageComponent implements OnInit {
  private fitnessPlansService = inject(FitnessPlansService);
  private cartService = inject(CartApiService);

  cartItems: CartItemViewModel[] = [];
  isLoading = true;

  ngOnInit(): void {
    this.loadCart();
  }

  private loadCart(): void {
    this.isLoading = true;

    this.cartService.loadCart().subscribe({
      next: (response) => {
        if (response && response.cartItems.length > 0) {
          this.loadFitnessPlanDetails(response.cartItems);
        } else {
          this.cartItems = [];
          this.isLoading = false;
        }
      },
      error: (err) => {
        console.error('❌ Failed to load cart:', err);
        this.isLoading = false;
      }
    });
  }

  private loadFitnessPlanDetails(items: GetMyCartItemQueryDto[]): void {
    if (items.length === 0) {
      this.cartItems = [];
      this.isLoading = false;
      return;
    }

    // ✅ Kreiraj observables za sve planove odjednom
    const planRequests = items.map(item =>
      this.fitnessPlansService.getByID(item.fitnessPlanID).pipe(
        map(plan => ({
          cartItemID: item.cartItemID,
          fitnessPlanID: item.fitnessPlanID,
          price: item.price,
          quantity: item.quantity,
          title: plan.title
        })),
        catchError(err => {
          console.error('Error loading plan:', item.fitnessPlanID, err);
          return of(null); // Vrati null ako fail
        })
      )
    );

    // ✅ Čekaj da se SVI završe
    forkJoin(planRequests).subscribe({
      next: (results) => {
        // Filter out null values (failed requests)
        this.cartItems = results.filter(item => item !== null) as CartItemViewModel[];
        this.isLoading = false;
        console.log('✅ Loaded cart items:', this.cartItems);
      },
      error: (err) => {
        console.error('❌ Failed to load plan details:', err);
        this.isLoading = false;
      }
    });
  }

  remove(item: CartItemViewModel): void {
    this.cartService.deleteFromCart(item.cartItemID).subscribe({
      next: () => {
        console.log('✅ Item removed');
        this.loadCart(); // Reload cart
      },
      error: (err) => {
        console.error('❌ Failed to remove item:', err);
      }
    });
  }

  clearAll(): void {
    if (this.cartItems.length === 0) return;

    const deleteRequests = this.cartItems.map(item =>
      this.cartService.deleteFromCart(item.cartItemID).pipe(
        catchError(err => {
          console.error('Error deleting item:', err);
          return of(null);
        })
      )
    );

    forkJoin(deleteRequests).subscribe({
      next: () => {
        console.log('✅ All items cleared');
        this.cartItems = [];
      }
    });
  }

  get subtotal(): number {
    return this.cartItems.reduce(
      (sum, item) => sum + item.price * item.quantity,
      0
    );
  }
}