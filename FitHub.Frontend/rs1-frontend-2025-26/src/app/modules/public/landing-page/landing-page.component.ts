import { Component, OnInit } from '@angular/core';
import { inject } from '@angular/core';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { ActivatedRoute, Router } from '@angular/router';
import { ListFitnessPlansQueryDto, ListFitnessPlansResponse } from '../../../api-services/fitness-plans/fitness-plans-api.model';
import { ListFitnessCentersQueryDto } from '../../../api-services/fitness-centers/fitness-centers-api.model';


@Component({
  selector: 'app-landing-page',
  standalone: false,
  templateUrl: './landing-page.component.html',
  styleUrl: './landing-page.component.scss',
})
export class LandingPageComponent implements OnInit {
  
openProgram(id: number) {
  console.log(id);
  this.router.navigate(['/program-details',id]);
}
 
private fitnessPlansService = inject(FitnessPlansService);
private router = inject(Router);
private route = inject(ActivatedRoute);
  currentYear: string = "2026";

  fitnessPlans: ListFitnessPlansQueryDto[] = [];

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
 
 
 
 