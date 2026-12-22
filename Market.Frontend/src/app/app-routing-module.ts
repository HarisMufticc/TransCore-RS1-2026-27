import { UserRole } from './core/services/auth/user-role';
import { inject, NgModule } from '@angular/core';
import { CanActivateFn, Router, RouterModule, Routes } from '@angular/router';
import { CurrentUserService } from './core/services/auth/current-user.service';
import {myAuthData, myAuthGuard} from './core/guards/my-auth-guard';

const openScannedOrder: CanActivateFn = route => {
  const user = inject(CurrentUserService);
  const router = inject(Router);
  const id = route.paramMap.get('id') ?? '';
  const area = user.isOwner() ? 'admin' : 'client';
  const queryParams = /^[1-9]\d{0,9}$/.test(id) && Number(id) <= 2147483647 ? { orderId: id } : {};
  return router.createUrlTree(['/', area, 'transport-orders'], { queryParams });
};

const routes: Routes = [
  {
    path: 'qr/transport-orders/:id',
    canActivate: [myAuthGuard, openScannedOrder],
    data: myAuthData({ requireAuth: true, roles: [UserRole.Owner, UserRole.Dispatcher] }),
    children: []
  },
  {
    path: 'admin',
    canActivate: [myAuthGuard],
    canActivateChild: [myAuthGuard],
    data: myAuthData({ requireAuth: true, roles: [UserRole.Owner] }),
    loadChildren: () =>
      import('./modules/admin/admin-module').then(m => m.AdminModule)
  },
  {
    path: 'auth',
    loadChildren: () =>
      import('./modules/auth/auth-module').then(m => m.AuthModule)
  },
  {
    path: 'client',
    canActivate: [myAuthGuard],
    canActivateChild: [myAuthGuard],
    data: myAuthData({ requireAuth: true }),// bilo ko logiran
    loadChildren: () =>
      import('./modules/client/client-module').then(m => m.ClientModule)
  },
  { path: '', redirectTo: 'auth/login', pathMatch: 'full' },
  {
    path: '',
    loadChildren: () => import('./modules/public/public-module').then(m => m.PublicModule)
  },
  // fallback 404
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
