import { Component, inject, OnInit } from '@angular/core';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { FilterGroup, FilterOption } from '../../shared/models/filter.model';
import { FilterGroupComponent } from '../../shared/components/filter-group/filter-group.component';

@Component({
  selector: 'app-programs-catalog',
  standalone: false,
  templateUrl: './programs-catalog.component.html',
  styleUrl: './programs-catalog.component.scss',
})
export class ProgramsCatalogComponent implements OnInit {
  fitnessPlansService = inject(FitnessPlansService);
  filterConfigs: FilterGroup[] = [
    {
      title: 'Difficulty',
      icon: 'fa-solid fa-bolt',
      options: [
        { label: 'Beginner', value: 'Beginner', checked: false },
        { label: 'Intermediate', value: 'Intermediate', checked: false },
        { label: 'Advanced', value: 'Advanced', checked: false }
      ],
      type: 'checkbox'
    },
    {
      title: 'Fitness Centre',
      icon: 'fa-solid fa-building',
      options: [
        { label: 'Arena fitness centar', value: 1, checked: false },
        { label: 'Perfect Fit Gym & Fitness', value: 2, checked: false }
      ],
      type: 'checkbox'
    }
  ];

  allWorkouts: any[] = [];
  filteredWorkouts: any[] = [];

  searchQuery = '';

  ngOnInit(): void {
    this.loadWorkouts();
  }

  loadWorkouts() {
    this.fitnessPlansService.list().subscribe({
      next: plans => {
        this.allWorkouts = plans.items;
        console.log('Loaded plans:', this.allWorkouts);
        this.applyFilters();
      },
      error: err => console.error('Error loading plans', err)
    });
  }

  applyFilters() {
  const difficultyFilters = this.filterConfigs[0].options.filter((o:FilterOption) => o.checked).map((o:FilterOption) => o.value);
   
   const activeCentres = this.filterConfigs[1].options.filter((o:FilterOption) => o.checked).map((o:FilterOption) => o.value);

    this.filteredWorkouts = this.allWorkouts.filter(workout => {
      const difficultyMatch =
        difficultyFilters.length === 0 || difficultyFilters.includes(workout.difficulty);
      const centreMatch =
        activeCentres.length === 0 || activeCentres.includes(workout.centerID);

      const searchMatch =
        this.searchQuery === '' ||
        workout.title.toLowerCase().includes(this.searchQuery.toLowerCase());

      return centreMatch && searchMatch && difficultyMatch;
    });
  }

  onSearch(event: any) {
    this.searchQuery = event.target.value.toLowerCase();
    this.applyFilters();
  }
}
