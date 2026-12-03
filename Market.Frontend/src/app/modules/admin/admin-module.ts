import { UsersComponent } from './users/users.component';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { NgModule } from '@angular/core';
import { AdminRoutingModule } from './admin-routing-module';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { SharedModule } from '../shared/shared-module';
import { AccountModule } from '../account/account-module';

@NgModule({
  declarations: [AdminLayoutComponent, ExchangeRatesComponent, UsersComponent],
  imports: [AdminRoutingModule, SharedModule, AccountModule]
})
export class AdminModule {}
