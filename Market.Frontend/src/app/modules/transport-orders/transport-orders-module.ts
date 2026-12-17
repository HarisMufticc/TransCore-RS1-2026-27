import { ResourceAssignmentComponent } from './components/resource-assignment/resource-assignment.component';
import { NgModule } from '@angular/core';
import { SharedModule } from '../shared/shared-module';
import { TransportExpensesComponent } from './components/transport-expenses/transport-expenses.component';
import { TransportOrdersComponent } from './transport-orders.component';
import { ClientAutocompleteComponent } from './components/client-autocomplete/client-autocomplete.component';
import { TransportRouteMapComponent } from './components/transport-route-map/transport-route-map.component';

@NgModule({
  declarations: [ResourceAssignmentComponent, TransportOrdersComponent, ClientAutocompleteComponent, TransportRouteMapComponent,
    TransportExpensesComponent],
  imports: [SharedModule],
  exports: [TransportOrdersComponent, TransportRouteMapComponent]
})
export class TransportOrdersModule {}
