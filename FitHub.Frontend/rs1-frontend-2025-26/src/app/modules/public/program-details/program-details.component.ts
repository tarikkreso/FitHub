import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { ListFitnessPlansQueryDto } from '../../../api-services/fitness-plans/fitness-plans-api.model'; 
import { ToasterService } from '../../../core/services/toaster.service';
import { CartApiService } from '../../../api-services/cart/cart-api.service';
import { AuthApiService } from '../../../api-services/auth/auth-api.service';
import { AddToCartCommand } from '../../../api-services/cart/cart-api.models';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';

@Component({
  selector: 'app-program-details',
  standalone: false,
  templateUrl: './program-details.component.html',
  styleUrls: ['./program-details.component.scss']
})
export class ProgramDetailsComponent implements OnInit {
 
onAddToCart() {
   if (!this.authService.isAuthenticated()) {
      this.router.navigate(['/auth/login']);
      return;
    }
  const payload:AddToCartCommand = {
    fitnessPlanID: this.program!.planID,
    quantity: 1
  }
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
}
  program: ListFitnessPlansQueryDto | null = null;
  private authService=inject(AuthFacadeService);
  relatedPrograms: ListFitnessPlansQueryDto[] = [];
  private toaster = inject(ToasterService);
  private cartService = inject(CartApiService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private fitnessPlansService = inject(FitnessPlansService);
  private modal = inject(ToasterService);

  placeholderImage = '/images/planphoto.jpg'; 
  mockReviews = [
    { userName: 'Sarah M.', userAvatar: 'images/review1.png', rating: 5, text: 'Odličan program za početnike!' },
    { userName: 'Emily R.', userAvatar: 'images/review2.png', rating: 4, text: 'Vježbe su super, ali mi fali malo više kardija.' }
  ];

  ngOnInit(): void {
     const planId = Number(this.route.snapshot.paramMap.get('id'));

    if (planId) {
      this.loadProgram(planId);
    }
  }

  loadProgram(id: number): void {
    console.log(id);
    this.fitnessPlansService.getByID(id).subscribe({
      next: (data) => {
        this.program = data;
      },
      error: (err) => {
        console.error('Greška pri učitavanju programa:', err);
        this.toaster.error("Error while fetching program");
      }
    });
  }

  getStars(rating: number | null): number[] {
    if (!rating) return [];
    return Array(Math.floor(rating)).fill(0);
  }
}