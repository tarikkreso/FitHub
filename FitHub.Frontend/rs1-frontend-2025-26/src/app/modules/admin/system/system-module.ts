import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { SystemRoutingModule } from './system-routing-module';
import { SysDashboardComponent } from './sys-dashboard/sys-dashboard.component';
import { SharedModule } from '../../shared/shared-module';

@NgModule({
  declarations: [
    SysDashboardComponent
  ],
  imports: [
    CommonModule,
    SystemRoutingModule,
    SharedModule
  ]
})
export class SystemModule { }
