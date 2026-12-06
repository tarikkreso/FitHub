import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { routeFade } from '../../shared/animations/app-animations';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';
import { ThemeService } from '../../../core/services/theme/theme.service';

@Component({
  animations: [routeFade],
  selector: 'app-admin-layout',
  standalone: false,
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.scss',
})
export class AdminLayoutComponent {
  routeKey(outlet: RouterOutlet): string {
    return outlet?.isActivated ? (outlet.activatedRoute.routeConfig?.path ?? '') : '';
  }

  auth = inject(AuthFacadeService);
  theme = inject(ThemeService);
}
