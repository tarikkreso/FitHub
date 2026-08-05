import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { FitnessCenterRoutingModule } from './fitness-center-routing-module';
import { WorkflowDialogComponent, WorkflowsComponent } from './workflows/workflows.component';
import { BackgroundProcessesComponent } from './background-processes/background-processes.component';
import { DynamicFormsComponent } from './dynamic-forms/dynamic-forms.component';
import { SharedModule } from '../../shared/shared-module';

@NgModule({
  declarations: [
    WorkflowsComponent,
    WorkflowDialogComponent,
    BackgroundProcessesComponent,
    DynamicFormsComponent
  ],
  imports: [
    CommonModule,
    FitnessCenterRoutingModule,
    SharedModule
  ]
})
export class FitnessCenterModule { }
