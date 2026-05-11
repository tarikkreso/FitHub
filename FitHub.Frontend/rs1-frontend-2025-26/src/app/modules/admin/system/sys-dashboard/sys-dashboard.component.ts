import { Component, OnInit, inject } from '@angular/core';
import { SystemStatusApiService, SystemStatusDto } from '../../../../api-services/admin/system-status-api.service';

@Component({
  selector: 'app-sys-dashboard',
  templateUrl: './sys-dashboard.component.html',
  styleUrls: ['./sys-dashboard.component.scss'],
  standalone: false
})
export class SysDashboardComponent implements OnInit {
  private api = inject(SystemStatusApiService);

  status: SystemStatusDto | null = null;
  loading = false;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.refresh();
  }

  refresh(): void {
    this.loading = true;
    this.errorMessage = null;
    this.api.status().subscribe({
      next: (status) => {
        this.status = status;
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Failed to load system status.';
        this.loading = false;
      }
    });
  }

  formatDate(value?: string | null): string {
    return value ? new Date(value).toLocaleString('bs-BA') : '-';
  }
}
