import { AppValidators } from '../../core/forms/validators';
import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, Subscription, filter, switchMap, finalize } from 'rxjs';

import { DriversApiService } from '../../api-services/drivers/drivers-api.service';

import {
  ListDriversQueryDto,
  ListDriversRequest,
  CreateDriverCommand,
  UpdateDriverCommand
} from '../../api-services/drivers/drivers-api.model';

import {
  BaseListPagedComponent
} from '../../core/components/base-classes/base-list-paged-component';

import { applyServerErrors } from '../../core/forms/server-errors';
import { getErrorMessage } from '../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../core/services/toaster.service';

import { DialogHelperService } from '../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../shared/models/dialog-config.model';

@Component({
  selector: 'app-drivers',
  standalone: false,
  templateUrl: './drivers.component.html',
  styleUrl: './drivers.component.scss'
})
export class DriversComponent
  extends BaseListPagedComponent<ListDriversQueryDto, ListDriversRequest>
  implements OnInit {

  private api = inject(DriversApiService);
  private fb = inject(FormBuilder);
  private toaster = inject(ToasterService);
  private dialogs = inject(DialogHelperService);
  private destroyRef = inject(DestroyRef);

  private listSubscription?: Subscription;

  readonly displayedColumns = [
    'firstName',
    'lastName',
    'phoneNumber',
    'drivingLicenseNumber',
    'isEnabled',
    'hasUserAccount',
    'actions'
  ];

  readonly filters = this.fb.group({
    search: this.fb.nonNullable.control(
      '', Validators.maxLength(200)
    ),
    isEnabled: this.fb.control<boolean | null>(null),
    hasUserAccount: this.fb.control<boolean | null>(null)
  });

  readonly form = this.fb.nonNullable.group({
    firstName: ['', [
      Validators.required,
      Validators.maxLength(100),
      Validators.pattern(/\S/)
    ]],
    lastName: ['', [
      Validators.required,
      Validators.maxLength(100),
      Validators.pattern(/\S/)
    ]],
    phoneNumber: ['', [Validators.maxLength(30), AppValidators.phone]],
    drivingLicenseNumber: ['', Validators.maxLength(50)],
    isEnabled: [true]
  });

  selectedDriverId: number | null = null;

  editorOpen = false;
  isSaving = false;
  isLoadingDetails = false;
  isDeleting = false;

  formError: string | null = null;

  constructor() {
    super();
    this.request = new ListDriversRequest();
  }

  ngOnInit(): void {
    this.initList();
  }

  protected override loadPagedData(): void {
    this.listSubscription?.unsubscribe();

    this.startLoading();

    this.listSubscription = this.api.list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: result => {
          this.stopLoading();
          this.handlePageResult(result);
        },
        error: error => {
          this.stopLoading(getErrorMessage(error));
        }
      });
  }

  applyFilters(): void {
    if (this.filters.invalid) {
      this.filters.markAllAsTouched();
      return;
    }

    const value = this.filters.getRawValue();

    this.request.search = value.search.trim() || null;
    this.request.isEnabled = value.isEnabled;
    this.request.hasUserAccount = value.hasUserAccount;

    this.request.paging.page = 1;

    this.loadPagedData();
  }

  resetFilters(): void {
    this.filters.reset();
    this.applyFilters();
  }

  openCreate(): void {
    if (this.isSaving || this.isLoadingDetails || this.isDeleting) {
      return;
    }

    this.selectedDriverId = null;
    this.form.reset();
    this.formError = null;
    this.editorOpen = true;
  }

  openEdit(driver: ListDriversQueryDto): void {
    if (this.isSaving || this.isLoadingDetails || this.isDeleting) {
      return;
    }

    this.isLoadingDetails = true;
    this.formError = null;

    this.api.getById(driver.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isLoadingDetails = false)
      )
      .subscribe({
        next: details => {
          this.selectedDriverId = details.id;

          this.form.reset({
            firstName: details.firstName,
            lastName: details.lastName,
            phoneNumber: details.phoneNumber ?? '',
            drivingLicenseNumber:
              details.drivingLicenseNumber ?? '',
            isEnabled: details.isEnabled
          });

          this.editorOpen = true;
        },
        error: error => {
          this.toaster.error(getErrorMessage(error));
        }
      });
  }

  closeEditor(): void {
    if (this.isSaving || this.isLoadingDetails) {
      return;
    }

    this.editorOpen = false;
    this.selectedDriverId = null;
    this.formError = null;
    this.form.reset();
  }

  save(): void {
    if (this.isSaving || this.isLoadingDetails || this.isDeleting) {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();

    const payload: CreateDriverCommand = {
      firstName: value.firstName.trim(),
      lastName: value.lastName.trim(),
      phoneNumber: value.phoneNumber.trim() || null,
      drivingLicenseNumber:
        value.drivingLicenseNumber.trim() || null
    };

    const isEdit = this.selectedDriverId !== null;

    const updatePayload: UpdateDriverCommand = {
      ...payload,
      isEnabled: value.isEnabled
    };

    const request: Observable<unknown> =
      this.selectedDriverId !== null
        ? this.api.update(this.selectedDriverId, updatePayload)
        : this.api.create(payload);

    this.isSaving = true;
    this.formError = null;

    request
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving = false;

          this.closeEditor();

          this.toaster.success(
            isEdit
              ? 'Podaci vozača su uspješno izmijenjeni.'
              : 'Vozač je uspješno kreiran.'
          );

          this.loadPagedData();
        },
        error: error => {
          this.isSaving = false;

          this.formError = applyServerErrors(
            this.form,
            error
          );
        }
      });
  }

  deleteDriver(driver: ListDriversQueryDto): void {
    if (this.isDeleting || this.isSaving || this.isLoadingDetails) {
      return;
    }

    this.isDeleting = true;

    this.dialogs.open({
      type: DialogType.WARNING,
      title: 'Brisanje vozača',
      message: `Da li ste sigurni da želite obrisati vozača "${driver.firstName} ${driver.lastName}"?`,
      buttons: [
        { type: DialogButton.CANCEL, label: 'Odustani' },
        {
          type: DialogButton.DELETE,
          label: 'Obriši',
          color: 'warn'
        }
      ]
    })
      .pipe(
        filter(result => result?.button === DialogButton.DELETE),
        switchMap(() => this.api.delete(driver.id)),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isDeleting = false)
      )
      .subscribe({
        next: () => {
          if (this.selectedDriverId === driver.id) {
            this.closeEditor();
          }

          this.toaster.success('Vozač je uspješno obrisan.');
          this.loadPagedData();
        },
        error: error => {
          this.toaster.error(getErrorMessage(error));
        }
      });
  }
}