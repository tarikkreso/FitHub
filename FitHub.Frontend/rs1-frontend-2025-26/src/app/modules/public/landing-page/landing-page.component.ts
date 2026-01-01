import { Component, OnInit } from '@angular/core';
import { inject } from '@angular/core';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';


@Component({
  selector: 'app-landing-page',
  standalone: false,
  templateUrl: './landing-page.component.html',
  styleUrl: './landing-page.component.scss',
})
export class LandingPageComponent implements OnInit {
 
private fitnessPlansService = inject(FitnessPlansService);
  currentYear: string = "2026";

  fitnessPlans: any[] = [];

  ngOnInit(): void {
    this.fitnessPlansService.list().subscribe({
      next: (response) => {
        this.fitnessPlans = response.items;
      },
      error: (error) => {
        console.error('Error fetching fitness plans:', error);
      }
    });
  }

}
 
 
 
 