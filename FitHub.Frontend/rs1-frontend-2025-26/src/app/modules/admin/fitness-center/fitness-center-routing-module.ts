import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { WorkflowsComponent } from './workflows/workflows.component';
import { BackgroundProcessesComponent } from './background-processes/background-processes.component';
import { DynamicFormsComponent } from './dynamic-forms/dynamic-forms.component';

const routes: Routes = [
  { path: '', redirectTo: 'workflows', pathMatch: 'full' },
  { path: 'workflows', component: WorkflowsComponent },
  { path: 'background-processes', component: BackgroundProcessesComponent },
  { path: 'dynamic-forms', component: DynamicFormsComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class FitnessCenterRoutingModule { }
