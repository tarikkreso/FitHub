import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { SysDashboardComponent } from './sys-dashboard/sys-dashboard.component';

const routes: Routes = [
  { path: '', component: SysDashboardComponent }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class SystemRoutingModule { }
