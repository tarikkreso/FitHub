import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-fitness-plan-card',
  standalone: false,
  templateUrl: './fitness-plan-card.component.html',
  styleUrl: './fitness-plan-card.component.scss',
})
export class FitnessPlanCardComponent {
  @Input() fitnessPlan!: any;
}
