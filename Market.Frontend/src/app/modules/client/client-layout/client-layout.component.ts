import { Component, inject, computed } from '@angular/core';
import { UserRole } from '../../../core/services/auth/user-role';
import { NotificationsApiService } from '../../../api-services/notifications/notifications-api.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

/**
 * Provides the operational layout for dispatchers and drivers.
 */
@Component({
  selector: 'app-client-layout',
  standalone: false,
  templateUrl: './client-layout.component.html',
  styleUrl: './client-layout.component.scss'
})
export class ClientLayoutComponent {
  readonly unreadCount$ = inject(NotificationsApiService).unreadCount$;

  // Provide access to the authenticated employee.
  readonly auth = inject(AuthFacadeService);

  /**
   * Returns the localized label of the authenticated user's role.
   */
  readonly roleLabel = computed(() => {

    const role = this.auth.currentUser()?.role;

    switch (role) {

      case UserRole.Dispatcher:
        return 'Dispečer';

      case UserRole.Driver:
        return 'Vozač';

      default:
        return '';
    }
  });
}