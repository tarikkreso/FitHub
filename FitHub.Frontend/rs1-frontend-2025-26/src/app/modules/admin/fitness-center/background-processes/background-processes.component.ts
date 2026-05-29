import { Component, OnInit, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { SystemProcessDto, SystemStatusApiService } from '../../../../api-services/admin/system-status-api.service';

export interface BackgroundProcess {
  key: string;
  name: string;
  status: string;
  lastRun: Date | null;
  nextRun: Date | null;
  checkedAt: Date | null;
  category: string;
  details: string;
  source: string;
  runCount: number;
  isScheduled: boolean;
}

@Component({
  selector: 'app-background-processes',
  templateUrl: './background-processes.component.html',
  styleUrls: ['./background-processes.component.scss'],
  standalone: false
})
export class BackgroundProcessesComponent implements OnInit {
  private snackBar = inject(MatSnackBar);
  private statusApi = inject(SystemStatusApiService);

  displayedColumns: string[] = ['name', 'status', 'lastRun', 'nextRun', 'source', 'actions'];
  dataSource: BackgroundProcess[] = [];
  isRefreshing = false;
  runningKey: string | null = null;

  ngOnInit(): void {
    this.loadProcesses();
  }

  loadProcesses(): void {
    this.isRefreshing = true;
    this.statusApi.processes().subscribe({
      next: (items) => {
        this.dataSource = items.map((item) => this.mapProcess(item));
        this.isRefreshing = false;
      },
      error: () => {
        this.dataSource = [];
        this.isRefreshing = false;
        this.snackBar.open('System process status could not be loaded.', 'OK', { duration: 3000 });
      }
    });
  }

  refreshData(): void {
    this.loadProcesses();
  }

  triggerProcess(process: BackgroundProcess): void {
    this.runningKey = process.key;
    this.statusApi.triggerProcess(process.key).subscribe({
      next: () => {
        this.snackBar.open(`${process.name} trigger recorded.`, 'OK', { duration: 2500 });
        this.runningKey = null;
        this.loadProcesses();
      },
      error: () => {
        this.runningKey = null;
        this.snackBar.open(`${process.name} could not be triggered.`, 'OK', { duration: 3000 });
      }
    });
  }

  private mapProcess(item: SystemProcessDto): BackgroundProcess {
    return {
      key: item.key,
      name: item.name,
      category: item.category,
      status: item.status,
      lastRun: item.lastRunUtc ? new Date(item.lastRunUtc) : null,
      nextRun: item.nextRunUtc ? new Date(item.nextRunUtc) : null,
      checkedAt: item.checkedAtUtc ? new Date(item.checkedAtUtc) : null,
      details: item.details,
      source: item.source,
      runCount: item.runCount,
      isScheduled: item.isScheduled
    };
  }
}
