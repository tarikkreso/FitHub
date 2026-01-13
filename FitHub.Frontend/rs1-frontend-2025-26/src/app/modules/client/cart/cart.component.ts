import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { forkJoin, of } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { CartApiService } from '../../../api-services/cart/cart-api.service';
import { CartItemViewModel, GetMyCartItemQueryDto, GetMyCartQueryDto } from '../../../api-services/cart/cart-api.models';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { CartItemComponent } from '../../shared/components/cart-item/cart-item.component';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-cart-page',
  standalone: true,
  imports: [CommonModule, CartItemComponent,RouterLink],
  templateUrl: './cart.component.html',
  styleUrl: './cart.component.scss'
})
export class CartPageComponent implements OnInit {
  private fitnessPlansService = inject(FitnessPlansService);
  private cartService = inject(CartApiService);

  cartItems: CartItemViewModel[] = [];
  savedItems: CartItemViewModel[] = [];
  isLoading = true;

  ngOnInit(): void {
    this.loadCart();
  }

  private loadCart(): void {
    this.isLoading = true;

    this.cartService.loadCart().subscribe({
      next: (response) => {
        if (response && response.cartItems.length > 0) {
          const activeRaw = response.cartItems.filter(x => !x.isSavedForLater);
          const savedRaw = response.cartItems.filter(x => x.isSavedForLater);
          this.loadFitnessPlanDetails(activeRaw, 'cart');
          this.loadFitnessPlanDetails(savedRaw, 'saved');
          
          if (activeRaw.length === 0) {
             this.cartItems = [];
             this.isLoading = false; 
          }
        } else {
          this.cartItems = [];
          this.savedItems = [];
          this.isLoading = false;
        }
      },
      error: (err) => {
        console.error('❌ Failed to load cart:', err);
        this.isLoading = false;
      }
    });
  }



  private loadFitnessPlanDetails(items: GetMyCartItemQueryDto[], target: 'cart' | 'saved'): void {
    if (items.length === 0) {
      if (target === 'cart') this.cartItems = [];
      if (target === 'saved') this.savedItems = [];
      return;
    }

    const planRequests = items.map(item =>
      this.fitnessPlansService.getByID(item.fitnessPlanID).pipe(
        map(plan => ({
          cartItemID: item.cartItemID,
          fitnessPlanID: item.fitnessPlanID,
          price: item.price,
          quantity: item.quantity,
          title: plan.title,
          isSavedForLater: item.isSavedForLater
        })),
        catchError(err => {
          console.error('Error loading plan:', item.fitnessPlanID, err);
          return of(null); 
        })
      )
    );

   forkJoin(planRequests).subscribe({
      next: (results) => {
        const validItems = results.filter(item => item !== null) as CartItemViewModel[];
        
        // Smjesti rezultate u odgovarajuću listu
        if (target === 'cart') {
          this.cartItems = validItems;
          this.isLoading = false; // Loading gasimo kad se učita glavna korpa
        } else {
          this.savedItems = validItems;
        }
        
        console.log(`✅ Loaded ${target} items:`, validItems);
      },
      error: (err) => {
        console.error('❌ Failed to load plan details:', err);
        if (target === 'cart') this.isLoading = false;
      }
    });
  }

  saveForLater(item: CartItemViewModel): void {
    this.isLoading = true; 
    this.cartService.saveForLater(item.cartItemID).subscribe({
      next: () => {
        console.log('✅ Item saved for later');
        this.loadCart(); 
      },
      error: (err) => {
        console.error('❌ Error saving for later', err);
        this.isLoading = false;
      }
    });
  }

  moveToCart(item: CartItemViewModel): void {
    this.isLoading = true;
    this.cartService.moveBackToCart(item.cartItemID).subscribe({
      next: () => {
        console.log('✅ Item moved back to cart');
        this.loadCart(); 
      },
      error: (err) => {
        console.error('❌ Error moving back to cart', err);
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