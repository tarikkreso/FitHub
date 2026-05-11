import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { AnalyticsRoutingModule } from './analytics-routing-module';
import { DashboardComponent } from './dashboard/dashboard.component';
import { PdfReportComponent } from './pdf-report/pdf-report.component';
import { SharedModule } from '../../shared/shared-module';
import { BaseChartDirective } from 'ng2-charts';

@NgModule({
  declarations: [
    DashboardComponent,
    PdfReportComponent
  ],
  imports: [
    CommonModule,
    AnalyticsRoutingModule,
    SharedModule,
    BaseChartDirective
  ]
})
export class AnalyticsModule { }
