import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ClientLayoutComponent } from './client-layout/client-layout.component';
import { MyProfileComponent } from '../account/my-profile/my-profile.component';

const routes: Routes = [{
  path: '', component: ClientLayoutComponent,
  children: [
    { path: 'profile', component: MyProfileComponent },
    { path: '', redirectTo: 'profile', pathMatch: 'full' }
  ]
}];

@NgModule({ imports: [RouterModule.forChild(routes)], exports: [RouterModule] })
export class ClientRoutingModule {}
