import { Component, OnInit } from '@angular/core';
import { inject } from '@angular/core';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';

@Component({
  selector: 'app-public-layout',
  standalone: false,
  templateUrl: './public-layout.component.html',
  styleUrl: './public-layout.component.scss',
})
export class PublicLayoutComponent implements OnInit {
  private fitnessPlansService = inject(FitnessPlansService);
  currentYear: string = "2025";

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
