import { TransportOrdersModule } from '../transport-orders/transport-orders-module';
import { UsersComponent } from './users/users.component';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { NgModule } from '@angular/core';

import { AdminRoutingModule } from './admin-routing-module';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';

import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';
import { ClientsModule } from '../clients/clients-module';
import { DriversModule } from '../drivers/drivers-module';
import { DashboardModule } from '../dashboard/dashboard-module';
import { VehiclesModule } from '../vehicles/vehicles-module';

/**
 * Contains administrative features available to the company owner.
 */
@NgModule({
  declarations: [
    AdminLayoutComponent,
    ExchangeRatesComponent,
    UsersComponent
  ],
  imports: [
    AdminRoutingModule,
    SharedModule,
    AccountModule,
    ClientsModule,
    DriversModule,
    DashboardModule,
    VehiclesModule,
    TransportOrdersModule
  ]
})
export class AdminModule {}