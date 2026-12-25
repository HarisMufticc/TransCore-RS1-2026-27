import { TransportOrdersComponent } from '../transport-orders/transport-orders.component';
import { FinancialOverviewComponent } from '../transport-orders/financial-overview/financial-overview.component';
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { NotificationsComponent } from '../shared/components/notifications/notifications.component';
import { SettingsComponent } from '../shared/components/settings/settings.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { UsersComponent } from './users/users.component';
import { ClientsComponent } from '../clients/clients.component';
import { DriversComponent } from '../drivers/drivers.component';
import { DashboardComponent } from '../dashboard/dashboard.component';
import { VehiclesComponent } from '../vehicles/vehicles.component';

/**
 * Defines the administrative routes available to the company owner.
 */
const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,

    children: [
      {
        path: 'dashboard',
        component: DashboardComponent
      },
      {
        path: 'financial-overview',
        component: FinancialOverviewComponent,
      },
      {
        path: 'transport-orders',
        component: TransportOrdersComponent
      },
      {
        path: 'users',
        component: UsersComponent
      },
      {
        path: 'clients',
        component: ClientsComponent
      },
      {
        path: 'drivers',
        component: DriversComponent
      },
      {
        path: 'vehicles',
        component: VehiclesComponent
      },
      {
        path: 'exchange-rates',
        component: ExchangeRatesComponent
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
        redirectTo: 'dashboard',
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
export class AdminRoutingModule {}
