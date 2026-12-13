import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { SharedModule } from '../shared/shared-module';
import { TransportOrdersModule } from '../transport-orders/transport-orders-module';
import { DriverTransportsComponent } from './driver-transports.component';
import { DriverTransportDetailsComponent } from './driver-transport-details.component';

@NgModule({
  declarations: [DriverTransportsComponent, DriverTransportDetailsComponent],
  imports: [SharedModule, RouterModule, TransportOrdersModule]
})
export class DriverTransportsModule {}
