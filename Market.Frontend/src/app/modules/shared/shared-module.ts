import { NotificationsComponent } from './components/notifications/notifications.component';
import { SettingsComponent } from './components/settings/settings.component';
import { CmrDocumentsComponent } from './components/cmr-documents/cmr-documents.component';
import { CurrencySelectorComponent } from './components/currency-selector/currency-selector.component';
import { MoneyPipe } from './pipes/money.pipe';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import {FitPaginatorBarComponent} from './components/fit-paginator-bar/fit-paginator-bar.component';
import {materialModules} from './material-modules';
import {FormsModule, ReactiveFormsModule} from '@angular/forms';
import {TranslatePipe} from '@ngx-translate/core';
import { FitConfirmDialogComponent } from './components/fit-confirm-dialog/fit-confirm-dialog.component';
import {DialogHelperService} from './services/dialog-helper.service';
import { FitLoadingBarComponent } from './components/fit-loading-bar/fit-loading-bar.component';
import { FitTableSkeletonComponent } from './components/fit-table-skeleton/fit-table-skeleton.component';
import { FitFieldErrorComponent } from './components/fit-field-error/fit-field-error.component';
import { ApiUrlPipe } from './pipes/api-url.pipe';



@NgModule({
  declarations: [
    NotificationsComponent,
    SettingsComponent,
    CmrDocumentsComponent,
    CurrencySelectorComponent,
    MoneyPipe,
    FitPaginatorBarComponent,
    FitConfirmDialogComponent,
    FitLoadingBarComponent,
    FitTableSkeletonComponent,
    FitFieldErrorComponent,
    ApiUrlPipe
  ],
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    FormsModule,
    TranslatePipe,
    ...materialModules
  ],
  providers: [
    DialogHelperService
  ],
  exports:[
    NotificationsComponent,
    SettingsComponent,
    CmrDocumentsComponent,
    CurrencySelectorComponent,
    MoneyPipe,
    FitPaginatorBarComponent,
    CommonModule,
    ReactiveFormsModule,
    TranslatePipe,
    FormsModule,
    FitLoadingBarComponent,
    FitTableSkeletonComponent,
    FitFieldErrorComponent,
    ApiUrlPipe,
    materialModules
  ]
})
export class SharedModule { }
