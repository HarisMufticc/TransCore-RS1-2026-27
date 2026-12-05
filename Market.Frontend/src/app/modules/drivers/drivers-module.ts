import { NgModule } from '@angular/core';

import { SharedModule } from '../shared/shared-module';
import { DriversComponent } from './drivers.component';

@NgModule({
  declarations: [
    DriversComponent
  ],
  imports: [
    SharedModule
  ],
  exports: [
    DriversComponent
  ]
})
export class DriversModule {}