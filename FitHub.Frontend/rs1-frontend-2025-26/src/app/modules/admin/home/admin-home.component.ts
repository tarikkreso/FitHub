import { Component, OnInit, inject } from '@angular/core';
import { fadeInUp } from '../../shared/animations/app-animations';
import { AdminHomeSummaryDto } from '../../../api-services/admin-home/admin-home-api.model';
import { AdminHomeApiService } from '../../../api-services/admin-home/admin-home-api.service';

@Component({
  animations: [fadeInUp],
  selector: 'app-admin-home',
  standalone: false,
  templateUrl: './admin-home.component.html',
  styleUrl: './admin-home.component.scss',
})
export class AdminHomeComponent implements OnInit {
  private homeApi = inject(AdminHomeApiService);

  summary: AdminHomeSummaryDto | null = null;
  loading = false;
  failed = false;
  today = new Date();

  readonly quickActions = [
    { label: 'Fitness plans', icon: 'fitness_center', link: '/admin/fitness-plans' },
    { label: 'Workouts', icon: 'timer', link: '/admin/workouts' },
    { label: 'Exercises', icon: 'sports_gymnastics', link: '/admin/exercises' },
    { label: 'Orders', icon: 'receipt_long', link: '/admin/orders' },
    { label: 'Blog posts', icon: 'article', link: '/admin/blog-posts' },
    { label: 'Media', icon: 'perm_media', link: '/admin/media/gallery' },
  ];

  get greeting(): string {
    const hour = this.today.getHours();
    if (hour < 12) return 'Good morning';
    if (hour < 18) return 'Good afternoon';
    return 'Good evening';
  }

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.failed = false;
    this.homeApi.getSummary().subscribe({
      next: (summary) => {
        this.summary = summary;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.failed = true;
      },
    });
  }
}
