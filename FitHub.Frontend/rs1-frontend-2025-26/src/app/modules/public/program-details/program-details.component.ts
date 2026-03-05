import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { ListFitnessPlansQueryDto } from '../../../api-services/fitness-plans/fitness-plans-api.model'; 
import { ToasterService } from '../../../core/services/toaster.service';

@Component({
  selector: 'app-program-details',
  standalone: false,
  templateUrl: './program-details.component.html',
  styleUrls: ['./program-details.component.scss']
})
export class ProgramDetailsComponent implements OnInit {
  program: ListFitnessPlansQueryDto | null = null;
  
  relatedPrograms: ListFitnessPlansQueryDto[] = [];
  private toaster = inject(ToasterService);

  private route = inject(ActivatedRoute);
  private fitnessPlansService = inject(FitnessPlansService);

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