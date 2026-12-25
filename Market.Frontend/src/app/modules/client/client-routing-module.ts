import { TransportOrdersComponent } from '../transport-orders/transport-orders.component';
import { DriverTransportsComponent } from '../driver-transports/driver-transports.component';
import { DriverTransportDetailsComponent } from '../driver-transports/driver-transport-details.component';
import { FinancialOverviewComponent } from '../transport-orders/financial-overview/financial-overview.component';
import { inject, NgModule } from '@angular/core';
import { CurrentUserService } from '../../core/services/auth/current-user.service';
import { RouterModule, Routes } from '@angular/router';

import { PendingCmrComponent } from './pending-cmr/pending-cmr.component';
import { ClientLayoutComponent } from './client-layout/client-layout.component';
import { NotificationsComponent } from '../shared/components/notifications/notifications.component';
import { SettingsComponent } from '../shared/components/settings/settings.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { ClientsComponent } from '../clients/clients.component';
import { DriversComponent } from '../drivers/drivers.component';
import { DashboardComponent } from '../dashboard/dashboard.component';
import { VehiclesComponent } from '../vehicles/vehicles.component';

import { UserRole } from '../../core/services/auth/user-role';
import { myAuthData } from '../../core/guards/my-auth-guard';

const routes: Routes = [
  {
    path: '',
    component: ClientLayoutComponent,

    children: [
      {
        path: 'dashboard',
        component: DashboardComponent,
        data: myAuthData({ requireAuth: true, roles: [UserRole.Dispatcher] })
      },
      {
        path: 'financial-overview',
        component: FinancialOverviewComponent,
        data: myAuthData({ requireAuth: true, roles: [UserRole.Dispatcher] })
      },
      {
        path: 'cmr-review',
        component: PendingCmrComponent,
        data: myAuthData({ requireAuth: true, roles: [UserRole.Dispatcher] })
      },
      {
        path: 'driver-transports',
        component: DriverTransportsComponent,
        data: myAuthData({ requireAuth: true, roles: [UserRole.Driver] })
      },
      {
        path: 'driver-transports/:id',
        component: DriverTransportDetailsComponent,
        data: myAuthData({ requireAuth: true, roles: [UserRole.Driver] })
      },
      {
        path: 'transport-orders',
        component: TransportOrdersComponent,
        data: myAuthData({ requireAuth: true, roles: [UserRole.Dispatcher] })
      },
      {
        path: 'clients',
        component: ClientsComponent,
        data: myAuthData({
          requireAuth: true,
          roles: [UserRole.Dispatcher]
        })
      },
      {
        path: 'drivers',
        component: DriversComponent,
        data: myAuthData({
          requireAuth: true,
          roles: [UserRole.Dispatcher]
        })
      },
      {
        path: 'vehicles',
        component: VehiclesComponent,
        data: myAuthData({
          requireAuth: true,
          roles: [UserRole.Dispatcher]
        })
      },
      {
        path: 'notifications',
        component: NotificationsComponent
      },
      {
        path: 'settings',
        component: SettingsComponent
      },
      {
        path: 'profile',
        component: MyProfileComponent
      },
      {
        path: '',
        redirectTo: () => inject(CurrentUserService).isDispatcher() ? 'dashboard' : 'profile',
        pathMatch: 'full'
      }
    ]
  }
];

@NgModule({
  imports: [
    RouterModule.forChild(routes)
  ],
  exports: [
    RouterModule
  ]
})
export class ClientRoutingModule {}
