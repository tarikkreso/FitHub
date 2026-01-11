import {NgModule} from '@angular/core';

import {ClientRoutingModule} from './client-routing-module';
import {SharedModule} from '../shared/shared-module';
import { ClientLayoutComponent } from './client-layout/client-layout.component';
import { PublicRoutingModule } from '../public/public-routing-module';
import { FitnessPlanCardComponent } from '../shared/components/fitness-plan-card/fitness-plan-card/fitness-plan-card.component';
import { materialModules } from '../shared/material-modules';


@NgModule({
  declarations: [
    ClientLayoutComponent
  ],
  imports: [
    SharedModule,
    ClientRoutingModule,
    ClientRoutingModule,
    FitnessPlanCardComponent,
    ...materialModules
  ]
})
export class ClientModule { }
