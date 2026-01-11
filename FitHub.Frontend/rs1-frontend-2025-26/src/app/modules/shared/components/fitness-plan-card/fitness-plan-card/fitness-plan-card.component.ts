import { Component, inject, Input } from '@angular/core';
import { AuthFacadeService } from '../../../../../core/services/auth/auth-facade.service';
import { CartApiService } from '../../../../../api-services/cart/cart-api.service';
import { Router } from '@angular/router';
import { AddToCartCommand } from '../../../../../api-services/cart/cart-api.models';
import { ToasterService } from '../../../../../core/services/toaster.service';
import { take } from 'rxjs';

@Component({
  selector: 'app-fitness-plan-card',
  standalone: true,
  templateUrl: './fitness-plan-card.component.html',
  styleUrl: './fitness-plan-card.component.scss',
})
export class FitnessPlanCardComponent {
  @Input() fitnessPlan: any;
  private authService = inject(AuthFacadeService);
  private cartService = inject(CartApiService);
  private router = inject(Router);
  private modal = inject(ToasterService);

  addToCart() {
    if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/auth/login']);
      return;
    }

    // ✅ KORISTI PIPE(TAKE(1))
    // Ovo osigurava da se subscribe izvrši samo jednom, a ne svaki put kad se korpa ažurira
    this.cartService.getCartItems()
      .pipe(take(1)) 
      .subscribe(items => {
        
        const alreadyInCart = items.some(item => 
          item.fitnessPlanID === this.fitnessPlan.planID
        );

        if (alreadyInCart) {
          this.modal.info('This fitness plan is already in your cart.');
          return;
        }

        const payload: AddToCartCommand = {
          fitnessPlanID: this.fitnessPlan.planID,
          quantity: 1
        };

        this.cartService.addToCart(payload).subscribe({
          next: (cartItemId) => {
            console.log('✅ Fitness plan added to cart with item ID:', cartItemId);
            this.modal.success('Fitness plan added to cart!');
            },
          error: (error) => {
            console.error('❌ Error adding fitness plan to cart:', error);
            this.modal.error('Failed to add fitness plan to cart.');
          }
        });
      });
  }
}
