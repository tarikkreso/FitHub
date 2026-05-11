import { Component, OnInit, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { FitnessPlansService } from '../../../api-services/fitness-plans/fitness-plans-api.service';
import { ListFitnessPlansQueryDto, ListFitnessPlansRequest } from '../../../api-services/fitness-plans/fitness-plans-api.model';

@Component({
  selector: 'app-admin-fitness-plans',
  standalone: false,
  templateUrl: './fitness-plans.component.html',
  styleUrl: './fitness-plans.component.scss',
})
export class AdminFitnessPlansComponent implements OnInit {
  private plansApi = inject(FitnessPlansService);
  private snackBar = inject(MatSnackBar);

  displayedColumns = ['title', 'type', 'price', 'duration', 'actions'];
  request = new ListFitnessPlansRequest();
  items: ListFitnessPlansQueryDto[] = [];
  totalItems = 0;
  loading = false;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.plansApi.list(this.request).subscribe({
      next: (res) => {
        this.items = res.items ?? [];
        this.totalItems = res.totalItems ?? this.items.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load fitness plans.', 'Close', { duration: 3000 });
      },
    });
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }
}
