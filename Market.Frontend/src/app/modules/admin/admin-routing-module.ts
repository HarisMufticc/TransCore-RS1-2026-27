import { UsersComponent } from './users/users.component';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';

const routes: Routes = [{
  path: '', component: AdminLayoutComponent,
  children: [
    { path: 'users', component: UsersComponent },
    { path: 'exchange-rates', component: ExchangeRatesComponent },
    { path: 'profile', component: MyProfileComponent },
    { path: '', redirectTo: 'users', pathMatch: 'full' }
  ]
}];

@NgModule({ imports: [RouterModule.forChild(routes)], exports: [RouterModule] })
export class AdminRoutingModule {}
