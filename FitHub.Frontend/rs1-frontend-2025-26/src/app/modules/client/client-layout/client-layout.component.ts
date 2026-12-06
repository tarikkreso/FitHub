import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { routeFade } from '../../shared/animations/app-animations';
import { TranslateService } from '@ngx-translate/core';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { SharedModule } from '../../shared/shared-module';

@Component({
  animations: [routeFade],
  selector: 'app-client-layout',
  standalone: false,
  templateUrl: './client-layout.component.html',
  styleUrl: './client-layout.component.scss'
})
export class ClientLayoutComponent {
  routeKey(outlet: RouterOutlet): string {
    return outlet?.isActivated ? (outlet.activatedRoute.routeConfig?.path ?? '') : '';
  }

  private translate = inject(TranslateService);
  auth = inject(AuthFacadeService);
}