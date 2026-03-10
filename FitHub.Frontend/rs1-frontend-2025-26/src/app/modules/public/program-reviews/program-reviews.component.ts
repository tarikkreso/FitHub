import { Component, inject, Input, OnInit } from '@angular/core';
import { ReviewsApiService } from '../../../api-services/reviews/reviews-api.service';
import { GetReviewsByPlanIdQueryDto, ListReviewsResponse } from '../../../api-services/reviews/reviews-api.models';

@Component({
  selector: 'app-program-reviews',
  standalone: false,
  templateUrl: './program-reviews.component.html',
  styleUrl: './program-reviews.component.scss',
})
export class ProgramReviewsComponent implements OnInit {
  @Input() planId!: number;
  @Input() centerId!: number; 

  private reviewsService = inject(ReviewsApiService);

  reviews: GetReviewsByPlanIdQueryDto[] = [];
  
  newComment: string = '';
  newRating: number = 0;
  hoverRating: number = 0; 
  
  stars: number[] = [1, 2, 3, 4, 5];
  isSubmitting = false;

  ngOnInit(): void {
    if (this.planId) {
      this.loadReviews();
    }
  }

  loadReviews(): void {
    this.reviewsService.getByPlanId(this.planId).subscribe({
      next: (data) => this.reviews = data,
      error: (err) => console.error('Greška pri učitavanju recenzija', err)
    });
    console.log("Reviews: ",this.reviews);
  }

  setRating(rating: number): void {
    this.newRating = rating;
  }

  submitReview(): void {
    if (this.newRating === 0) {
      alert('Please choose rating');
      return;
    }

    this.isSubmitting = true;
    const request = {
      rating: this.newRating,
      comment: this.newComment,
      fitnessPlanID: this.planId
    };

    console.log(request);

    this.reviewsService.create(request).subscribe({
      next: () => {
      this.loadReviews(); 
     this.newComment = '';
      this.newRating = 0;
      this.hoverRating = 0;
      this.isSubmitting = false;
      },
      error: (err) => {
        console.error('Greška', err);
        alert(err.error?.message || 'Greška pri slanju recenzije. Da li ste sigurni da ste kupili program?');
        this.isSubmitting = false;
      }
    });
  }
  getArray(count: number): number[] {
    return Array(Math.floor(count)).fill(0);
  }
}
