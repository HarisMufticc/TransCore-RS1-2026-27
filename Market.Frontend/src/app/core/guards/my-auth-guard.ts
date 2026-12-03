import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthFacadeService } from '../services/auth/auth-facade.service';
import { CurrentUserService } from '../services/auth/current-user.service';
import { UserRole } from '../services/auth/user-role';

/** Controls navigation only. Every protected API operation also checks authorization. */
export const myAuthGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthFacadeService);
  const currentUser = inject(CurrentUserService);
  const router = inject(Router);
  const rules = route.pathFromRoot.map(r => r.data['auth'] as MyAuthRouteData | undefined)
    .filter((r): r is MyAuthRouteData => !!r);
  if (!rules.some(r => r.requireAuth || r.roles?.length)) return true;
  const user = currentUser.snapshot;
  if (!user || !auth.hasValidSession()) {
    return router.createUrlTree(['/auth/login'], { queryParams: { returnUrl: state.url } });
  }
  if (rules.some(r => r.roles?.length && !r.roles.includes(user.role))) {
    return router.createUrlTree([currentUser.getDefaultRoute()]);
  }
  return true;
};

export interface MyAuthRouteData {
  requireAuth?: boolean;
  roles?: UserRole[];
}

export function myAuthData(data: MyAuthRouteData): { auth: MyAuthRouteData } {
  return { auth: data };
}
