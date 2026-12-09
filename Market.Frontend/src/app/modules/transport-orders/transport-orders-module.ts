import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared-module';
import { TransportOrdersComponent } from './transport-orders.component';
import { ClientAutocompleteComponent } from './components/client-autocomplete/client-autocomplete.component';
import { TransportRouteMapComponent } from './components/transport-route-map/transport-route-map.component';

@NgModule({
  declarations: [TransportOrdersComponent, ClientAutocompleteComponent, TransportRouteMapComponent],
  imports: [SharedModule],
  exports: [TransportOrdersComponent]
})
export class TransportOrdersModule {}
