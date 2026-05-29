import { Component, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { SystemStatusApiService } from '../../../../api-services/admin/system-status-api.service';

interface WorkflowItem {
  key: string;
  title: string;
  subtitle: string;
  description: string;
  icon: string;
  active: boolean;
  triggerKey?: string;
}

@Component({
  selector: 'app-workflows',
  standalone: false,
  templateUrl: './workflows.component.html',
  styleUrl: './workflows.component.scss',
})
export class WorkflowsComponent {
  private snackBar = inject(MatSnackBar);
  private systemApi = inject(SystemStatusApiService);

  runningKey: string | null = null;

  workflows: WorkflowItem[] = [
    {
      key: 'welcome-email',
      title: 'New User Welcome Email',
      subtitle: 'Triggered on registration',
      description: 'Sends onboarding instructions to newly registered users.',
      icon: 'email',
      active: true,
      triggerKey: 'email-queue'
    },
    {
      key: 'renewal-reminder',
      title: 'Subscription Renewal Reminder',
      subtitle: 'Triggered 3 days before expiry',
      description: 'Queues reminder notifications for users whose subscriptions are about to expire.',
      icon: 'payment',
      active: true,
      triggerKey: 'email-queue'
    },
    {
      key: 'daily-backup',
      title: 'Daily Database Backup',
      subtitle: 'Scheduled every night at 03:00',
      description: 'Records a safe manual trigger request for backup monitoring.',
      icon: 'backup',
      active: false,
      triggerKey: 'database-backup'
    },
    {
      key: 'report-refresh',
      title: 'Analytics Report Refresh',
      subtitle: 'Triggered before PDF export',
      description: 'Refreshes reporting process status used by dashboards and PDF reports.',
      icon: 'analytics',
      active: true,
      triggerKey: 'report-generator'
    }
  ];

  createNewWorkflow(): void {
    this.workflows.unshift({
      key: `custom-${Date.now()}`,
      title: 'Custom Admin Workflow',
      subtitle: 'Manual configuration',
      description: 'Draft workflow created from the admin workflow configuration screen.',
      icon: 'schema',
      active: false
    });
    this.snackBar.open('Draft workflow added.', 'OK', { duration: 2500 });
  }

  toggleWorkflow(workflow: WorkflowItem): void {
    workflow.active = !workflow.active;
    this.snackBar.open(`${workflow.title} ${workflow.active ? 'activated' : 'paused'}.`, 'OK', { duration: 2500 });
  }

  testWorkflow(workflow: WorkflowItem): void {
    if (!workflow.triggerKey) {
      this.snackBar.open('Workflow saved as draft. Add a backend process before testing.', 'OK', { duration: 3000 });
      return;
    }

    this.runningKey = workflow.key;
    this.systemApi.triggerProcess(workflow.triggerKey).subscribe({
      next: () => {
        this.runningKey = null;
        this.snackBar.open(`${workflow.title} trigger recorded.`, 'OK', { duration: 3000 });
      },
      error: () => {
        this.runningKey = null;
        this.snackBar.open(`${workflow.title} could not be triggered.`, 'OK', { duration: 3000 });
      }
    });
  }
}
