import { NgModule } from '@angular/core';

import { SharedModule } from '../shared/shared-module';
import { VehiclesComponent } from './vehicles.component';

@NgModule({
  declarations: [
    VehiclesComponent
  ],
  imports: [
    SharedModule
  ],
  exports: [
    VehiclesComponent
  ]
})
export class VehiclesModule {}