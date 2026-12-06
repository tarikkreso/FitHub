import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { listStagger } from '../../shared/animations/app-animations';
import { Router } from '@angular/router';
import { debounceTime, distinctUntilChanged, filter, map, Subject, Subscription } from 'rxjs';
import { ListFitnessCentersQueryDto, ListFitnessCentersRequest } from '../../../api-services/fitness-centers/fitness-centers-api.model';
import { FitnessCentersService } from '../../../api-services/fitness-centers/fitness-centers-api.service';
import {
  FitnessPlanTypeDto,
  ListFitnessPlansQueryDto,
  ListFitnessPlansRequest,
} from '../../../api-services/fitness-plans/fitness-plans-api.model';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { ToasterService } from '../../../core/services/toaster.service';

@Component({
  animations: [listStagger],
  selector: 'app-programs-catalog',
  standalone: false,
  templateUrl: './programs-catalog.component.html',
  styleUrl: './programs-catalog.component.scss',
})
export class ProgramsCatalogComponent implements OnInit, OnDestroy {
  private fitnessPlansService = inject(FitnessPlansService);
  private centersService = inject(FitnessCentersService);
  private authService = inject(AuthFacadeService);
  private toaster = inject(ToasterService);
  private router = inject(Router);

  readonly difficulties = ['Beginner', 'Intermediate', 'Advanced'];

  request = new ListFitnessPlansRequest();
  plans: ListFitnessPlansQueryDto[] = [];
  totalItems = 0;
  loading = false;

  types: FitnessPlanTypeDto[] = [];
  centers: ListFitnessCentersQueryDto[] = [];
  recommendedPlans: ListFitnessPlansQueryDto[] = [];

  searchText = '';
  private searchChanges = new Subject<string>();
  private searchSubscription?: Subscription;

  ngOnInit(): void {
    this.request.paging.page = 1;
    this.request.paging.pageSize = 12;
    this.request.orderBy = 'rating_desc';

    this.searchSubscription = this.searchChanges
      .pipe(
        map((text) => text.trim()),
        filter((text) => text.length === 0 || text.length >= 2),
        debounceTime(300),
        distinctUntilChanged(),
      )
      .subscribe((text) => {
        this.request.search = text || null;
        this.applyFilters();
      });

    this.fitnessPlansService.listTypes().subscribe({ next: (types) => (this.types = types) });

    const centersRequest = new ListFitnessCentersRequest();
    centersRequest.paging.pageSize = 100;
    this.centersService.list(centersRequest).subscribe({ next: (res) => (this.centers = res.items ?? []) });

    if (this.authService.isAuthenticated()) {
      this.fitnessPlansService.getRecommendations().subscribe({ next: (plans) => (this.recommendedPlans = plans) });
    }

    this.load();
  }

  ngOnDestroy(): void {
    this.searchSubscription?.unsubscribe();
  }

  onSearch(text: string): void {
    this.searchChanges.next(text);
  }

  applyFilters(): void {
    this.request.paging.page = 1;
    this.load();
  }

  resetFilters(): void {
    this.searchText = '';
    this.request.search = null;
    this.request.difficulty = null;
    this.request.centerID = null;
    this.request.fitnessPlanTypeID = null;
    this.request.minPrice = null;
    this.request.maxPrice = null;
    this.request.orderBy = 'rating_desc';
    this.applyFilters();
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }

  load(): void {
    this.loading = true;
    this.fitnessPlansService.list(this.request).subscribe({
      next: (res) => {
        this.plans = res.items ?? [];
        this.totalItems = res.total ?? this.plans.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.toaster.error('Error loading plans');
      },
    });
  }

  openProgram(id: number): void {
    this.router.navigate(['/program-details', id]);
  }
}
