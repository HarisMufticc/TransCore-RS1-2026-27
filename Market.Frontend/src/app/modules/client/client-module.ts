import { TransportOrdersModule } from '../transport-orders/transport-orders-module';
import { DriverTransportsModule } from '../driver-transports/driver-transports-module';
import { NgModule } from '@angular/core';
import { PendingCmrComponent } from './pending-cmr/pending-cmr.component';
import { ClientRoutingModule } from './client-routing-module';
import { SharedModule } from '../shared/shared-module';
import { ClientLayoutComponent } from './client-layout/client-layout.component';
import { AccountModule } from '../account/account-module';
import { ClientsModule } from '../clients/clients-module';
import { DriversModule } from '../drivers/drivers-module';
import { DashboardModule } from '../dashboard/dashboard-module';
import { VehiclesModule } from '../vehicles/vehicles-module';

@NgModule({
  declarations: [
    PendingCmrComponent,
    ClientLayoutComponent
  ],
  imports: [
    SharedModule,
    ClientRoutingModule,
    AccountModule,
    ClientsModule,
    DriversModule,
    DashboardModule,
    VehiclesModule,
    TransportOrdersModule,
    DriverTransportsModule
  ]
})
export class ClientModule {}
