import { Component, OnInit } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

export interface BackgroundProcess {
  id: number;
  name: string;
  status: string;
  lastRun: Date;
  nextRun: Date;
  duration: string;
}

@Component({
  selector: 'app-background-processes',
  templateUrl: './background-processes.component.html',
  styleUrls: ['./background-processes.component.scss'],
  standalone: false
})
export class BackgroundProcessesComponent implements OnInit {

  displayedColumns: string[] = ['name', 'status', 'lastRun', 'nextRun', 'duration', 'actions'];
  dataSource: BackgroundProcess[] = [];
  isRefreshing = false;

  constructor(private snackBar: MatSnackBar) {}

  ngOnInit(): void {
    this.loadProcesses();
  }

  loadProcesses() {
    this.isRefreshing = true;
    // Simulate fetching from a real system monitoring endpoint
    setTimeout(() => {
      this.dataSource = [
        { id: 1, name: 'Daily Backup', status: 'Success', lastRun: new Date(Date.now() - 3600000 * 5), nextRun: new Date(Date.now() + 3600000 * 19), duration: '2m 14s' },
        { id: 2, name: 'Email Queue Worker', status: 'Running', lastRun: new Date(Date.now() - 300000), nextRun: new Date(Date.now() + 300000), duration: '---' },
        { id: 3, name: 'Subscription Expiry Check', status: 'Success', lastRun: new Date(Date.now() - 3600000 * 20), nextRun: new Date(Date.now() + 3600000 * 4), duration: '12s' },
        { id: 4, name: 'Generate Weekly Reports', status: 'Failed', lastRun: new Date(Date.now() - 86400000 * 2), nextRun: new Date(Date.now() + 86400000 * 5), duration: '4s' },
      ];
      this.isRefreshing = false;
    }, 800);
  }

  refreshData() {
    this.loadProcesses();
    this.snackBar.open('Refreshing process data...', '', { duration: 1500 });
  }

  triggerProcess(process: BackgroundProcess) {
    process.status = 'Running';
    process.lastRun = new Date();
    process.duration = '---';
    this.snackBar.open(`Triggered: ${process.name}`, 'OK', { duration: 3000 });

    setTimeout(() => {
      process.status = 'Success';
      process.duration = `${Math.floor(Math.random() * 10) + 1}s`;
      this.snackBar.open(`${process.name} completed!`, 'OK', { duration: 2000 });
    }, 2000 + Math.random() * 3000);
  }
}
