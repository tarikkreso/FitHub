import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { MatSnackBar } from '@angular/material/snack-bar';
import { SystemStatusApiService } from '../../../../api-services/admin/system-status-api.service';
import {
  CreateWorkflowCommand,
  ListWorkflowsRequest,
  WorkflowDto,
  WorkflowsApiService
} from '../../../../api-services/admin/workflows-api.service';
import { DialogButton } from '../../../shared/models/dialog-config.model';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';

@Component({
  selector: 'app-workflows',
  standalone: false,
  templateUrl: './workflows.component.html',
  styleUrl: './workflows.component.scss',
})
export class WorkflowsComponent implements OnInit {
  private snackBar = inject(MatSnackBar);
  private systemApi = inject(SystemStatusApiService);
  private workflowsApi = inject(WorkflowsApiService);
  private matDialog = inject(MatDialog);
  private dialog = inject(DialogHelperService);

  workflows: WorkflowDto[] = [];
  request = new ListWorkflowsRequest();
  totalItems = 0;
  loading = false;
  runningKey: string | null = null;

  ngOnInit(): void {
    this.request.paging.page = 1;
    this.request.paging.pageSize = 12;
    this.load();
  }

  load(): void {
    this.loading = true;
    this.workflowsApi.list(this.request).subscribe({
      next: (res) => {
        this.workflows = res.items ?? [];
        this.totalItems = res.totalItems ?? this.workflows.length;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.snackBar.open('Failed to load workflows.', 'OK', { duration: 3000 });
      }
    });
  }

  page(event: { pageIndex: number; pageSize: number }): void {
    this.request.paging.page = event.pageIndex + 1;
    this.request.paging.pageSize = event.pageSize;
    this.load();
  }

  createNewWorkflow(): void {
    const ref = this.matDialog.open(WorkflowDialogComponent, {
      width: '640px',
      maxWidth: 'calc(100vw - 32px)',
      panelClass: 'admin-dialog-panel',
    });

    ref.afterClosed().subscribe((result?: { action: 'save'; payload: CreateWorkflowCommand }) => {
      if (result?.action !== 'save') return;

      this.workflowsApi.create(result.payload).subscribe({
        next: () => {
          this.snackBar.open('Workflow created.', 'OK', { duration: 2500 });
          this.request.paging.page = 1;
          this.load();
        },
        error: () => this.snackBar.open('Failed to create workflow.', 'OK', { duration: 3000 }),
      });
    });
  }

  toggleWorkflow(workflow: WorkflowDto): void {
    this.workflowsApi.toggle(workflow.id).subscribe({
      next: (res) => {
        workflow.isActive = res.isActive;
        this.snackBar.open(
          `${workflow.title} ${res.isActive ? 'activated' : 'paused'}.`, 'OK', { duration: 2500 });
      },
      error: () => this.snackBar.open('Failed to change workflow status.', 'OK', { duration: 3000 }),
    });
  }

  deleteWorkflow(workflow: WorkflowDto): void {
    this.dialog.confirmDelete(workflow.title).subscribe((result) => {
      if (result?.button !== DialogButton.DELETE) return;

      this.workflowsApi.delete(workflow.id).subscribe({
        next: () => {
          this.snackBar.open('Workflow deleted.', 'OK', { duration: 2500 });
          this.load();
        },
        error: () => this.snackBar.open('Failed to delete workflow.', 'OK', { duration: 3000 }),
      });
    });
  }

  testWorkflow(workflow: WorkflowDto): void {
    if (!workflow.triggerKey) {
      this.snackBar.open('This workflow has no system process attached.', 'OK', { duration: 3000 });
      return;
    }

    this.runningKey = workflow.key;
    this.systemApi.triggerProcess(workflow.triggerKey).subscribe({
      next: () => {
        this.runningKey = null;
        this.snackBar.open(`${workflow.title} executed.`, 'OK', { duration: 3000 });
      },
      error: () => {
        this.runningKey = null;
        this.snackBar.open(`${workflow.title} could not be triggered.`, 'OK', { duration: 3000 });
      }
    });
  }
}

@Component({
  selector: 'app-workflow-dialog',
  standalone: false,
  templateUrl: './workflow-dialog.component.html',
  styleUrl: './workflows.component.scss',
})
export class WorkflowDialogComponent {
  private fb = inject(FormBuilder);
  private dialogRef = inject(MatDialogRef<WorkflowDialogComponent>);

  /** Keys of the background processes a workflow can be attached to. */
  readonly triggerKeys = ['email-queue', 'database-backup', 'report-generator', 'media-optimizer'];
  readonly icons = ['schema', 'email', 'payment', 'backup', 'analytics', 'build'];

  form = this.fb.group({
    title: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(120)]],
    subtitle: ['', [Validators.required, Validators.maxLength(180)]],
    description: ['', [Validators.required, Validators.maxLength(1000)]],
    icon: ['schema', [Validators.required]],
    triggerKey: [null as string | null],
    isActive: [true],
  });

  close(): void {
    this.dialogRef.close();
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    this.dialogRef.close({
      action: 'save',
      payload: {
        title: value.title?.trim() ?? '',
        subtitle: value.subtitle?.trim() ?? '',
        description: value.description?.trim() ?? '',
        icon: value.icon ?? 'schema',
        triggerKey: value.triggerKey || null,
        isActive: value.isActive ?? true,
      } satisfies CreateWorkflowCommand,
    });
  }
}
