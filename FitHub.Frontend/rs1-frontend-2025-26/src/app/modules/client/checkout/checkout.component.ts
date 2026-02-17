import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { OrdersApiService } from '../../../api-services/orders/orders-api.service';
import { CartApiService } from '../../../api-services/cart/cart-api.service';
import { CartItemViewModel } from '../../../api-services/cart/cart-api.models';
import { CreateOrderCommand } from '../../../api-services/orders/orders-api.models';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { HttpClient } from '@angular/common/http';
import { StripeService } from 'ngx-stripe';
import { switchMap } from 'rxjs';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './checkout.component.html',
  styleUrl: './checkout.component.scss'
})
export class CheckoutPageComponent implements OnInit {
  private fb = inject(FormBuilder);
  private orderService = inject(OrdersApiService);
  private cartService = inject(CartApiService);
  private router = inject(Router);
  private toaster = inject(ToasterService);
  private route = inject(ActivatedRoute);
  private http = inject(HttpClient);
  private stripeService = inject(StripeService);

  checkoutForm!: FormGroup;
  isSubmitting = false;
  
  cartItems: CartItemViewModel[] = []; 
  
  totalAmount = 0;

  ngOnInit(): void {
    this.checkoutForm = this.fb.group({
      firstName: ['', [Validators.required, Validators.minLength(2)]],
      lastName: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      address: ['', [Validators.required, Validators.minLength(5)]],
      city: ['', Validators.required],
      zipCode: ['', Validators.required],
      country: ['', Validators.required]
    });

    this.cartService.loadCart().subscribe(res => {
       if(res && res.cartItems) {
         const active = res.cartItems.filter(x => !x.isSavedForLater && !x.isDeleted);
         this.totalAmount = active.reduce((acc, curr) => acc + (curr.price * curr.quantity), 0);
         
         if (active.length === 0) {
            this.toaster.error('Your cart is empty!');
            this.router.navigate(['/cart']);
         }
       }
    });
  }

  onSubmit(): void {
    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }
  
    this.isSubmitting = true;
    const command: CreateOrderCommand = this.checkoutForm.value;
  
    this.orderService.create(command).subscribe({
      next: (newOrder) => {
        console.log('Order created! ID:', newOrder.id);
        
        this.http.post<{ sessionId: string; url: string }>(
          'https://localhost:7260/api/payment/create-checkout-session', 
          newOrder.id 
        ).subscribe({
          next: (stripeResponse) => {
            if (stripeResponse.url) {
              window.location.href = stripeResponse.url;
            }
          },
          error: (err) => {
            console.error('Stripe error', err);
            alert('Greška pri inicijalizaciji plaćanja.');
            this.isSubmitting = false;
          }
        });
      },
      error: (err) => {
        console.error('Order error:', err);
        alert('Greška pri kreiranju narudžbe.');
        this.isSubmitting = false;
      }
    });
}

initiateStripePayment(orderId: number) {
  this.http.post<{ sessionId: string; url: string }>(
    'https://localhost:7260/api/payment/create-checkout-session',
    orderId 
  ).subscribe({
    next: (response) => {
      if (response.url) {
        window.location.href = response.url;
      } else {
         alert('Greška: Stripe nije vratio URL.');
         this.isSubmitting = false;
      }
    },
    error: (err) => {
      console.error('Greška pri plaćanju:', err);
      alert('Narudžba je spremljena, ali plaćanje nije uspjelo inicijalizirati.');
      this.isSubmitting = false;
     
    }
  });
}
}