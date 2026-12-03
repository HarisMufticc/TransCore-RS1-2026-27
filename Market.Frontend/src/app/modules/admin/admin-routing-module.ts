import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

import { AdminLayoutComponent } from './admin-layout/admin-layout.component';
import { ExchangeRatesComponent } from './finance/exchange-rates/exchange-rates.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';
import { UsersComponent } from './users/users.component';
import { ClientsComponent } from '../clients/clients.component';

/**
 * Defines the administrative routes available to the company owner.
 */
const routes: Routes = [

  {
    path: '',
    component: AdminLayoutComponent,

    children: [

      {
        // Employee account management.
        path: 'users',
        component: UsersComponent
      },
      {
        path: 'clients',
        component: ClientsComponent
      },

      {
        // Exchange rate management.
        path: 'exchange-rates',
        component: ExchangeRatesComponent
      },

      {
        // Authenticated owner's personal profile.
        path: 'profile',
        component: MyProfileComponent
      },

      {
        // Open employee management as the default administrative page.
        path: '',
        redirectTo: 'users',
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