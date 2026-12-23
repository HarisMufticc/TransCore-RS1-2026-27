import { ActivatedRoute } from '@angular/router';
import { Component, DestroyRef, ElementRef, inject, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, Subscription, filter, switchMap, finalize } from 'rxjs';

import { VehiclesApiService } from '../../api-services/vehicles/vehicles-api.service';

import {
  ListVehiclesQueryDto,
  ListVehiclesRequest,
  CreateVehicleCommand,
  UpdateVehicleCommand
} from '../../api-services/vehicles/vehicles-api.model';

import {
  BaseListPagedComponent
} from '../../core/components/base-classes/base-list-paged-component';

import { applyServerErrors } from '../../core/forms/server-errors';
import { getErrorMessage } from '../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../core/services/toaster.service';

import { DialogHelperService } from '../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../shared/models/dialog-config.model';

@Component({
  selector: 'app-vehicles',
  standalone: false,
  templateUrl: './vehicles.component.html',
  styleUrl: './vehicles.component.scss'
})
export class VehiclesComponent
  extends BaseListPagedComponent<ListVehiclesQueryDto, ListVehiclesRequest>
  implements OnInit {

  private api = inject(VehiclesApiService);
  private fb = inject(FormBuilder);
  private toaster = inject(ToasterService);
  private dialogs = inject(DialogHelperService);
  private destroyRef = inject(DestroyRef);

  private listSubscription?: Subscription;

  readonly displayedColumns = [
    'registrationPlate',
    'brand',
    'model',
    'registrationExpiryDate',
    'isEnabled',
    'isRegistrationExpired',
    'actions'
  ];

  readonly filters = this.fb.group({
    search: this.fb.nonNullable.control(
      '', Validators.maxLength(200)
    ),
    isEnabled: this.fb.control<boolean | null>(null),
    isRegistrationExpired: this.fb.control<boolean | null>(null)
  });

  readonly form = this.fb.nonNullable.group({
    registrationPlate: ['', [
      Validators.required,
      Validators.maxLength(20),
      Validators.pattern(/\S/)
    ]],
    brand: ['', [
      Validators.required,
      Validators.maxLength(50),
      Validators.pattern(/\S/)
    ]],
    model: ['', [
      Validators.required,
      Validators.maxLength(50),
      Validators.pattern(/\S/)
    ]],
    registrationExpiryDate: ['', [
      Validators.required,
      Validators.pattern(/^\d{4}-\d{2}-\d{2}$/),
      Validators.pattern(/^(?!0001-01-01$).+$/)
    ]],
    isEnabled: [true]
  });

  selectedVehicleId: number | null = null;

  private readonly route = inject(ActivatedRoute);

  @ViewChild('editor', { read: ElementRef })
  set editor(element: ElementRef<HTMLElement> | undefined) {
    if (element && this.route.snapshot.queryParamMap.has('vehicleId')) {
      element.nativeElement.scrollIntoView({ block: 'start' });
    }
  }

  editorOpen = false;
  isSaving = false;
  isLoadingDetails = false;
  isDeleting = false;

  formError: string | null = null;

  constructor() {
    super();
    this.request = new ListVehiclesRequest();
  }

  ngOnInit(): void {
    this.initList();
    const id = Number(this.route.snapshot.queryParamMap.get('vehicleId'));
    if (Number.isSafeInteger(id) && id > 0) this.openEdit(id);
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
    this.request.isRegistrationExpired =
      value.isRegistrationExpired;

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

    this.selectedVehicleId = null;
    this.form.reset();
    this.formError = null;
    this.editorOpen = true;
  }

  openEdit(id: number): void {
    if (this.isSaving || this.isLoadingDetails || this.isDeleting) {
      return;
    }

    this.isLoadingDetails = true;
    this.formError = null;

    this.api.getById(id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isLoadingDetails = false)
      )
      .subscribe({
        next: details => {
          this.selectedVehicleId = details.id;

          this.form.reset({
            registrationPlate: details.registrationPlate,
            brand: details.brand,
            model: details.model,
            registrationExpiryDate: details.registrationExpiryDate,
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
    this.selectedVehicleId = null;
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

    const payload: CreateVehicleCommand = {
      registrationPlate: value.registrationPlate.trim().toUpperCase(),
      brand: value.brand.trim(),
      model: value.model.trim(),
      registrationExpiryDate: value.registrationExpiryDate
    };

    const isEdit = this.selectedVehicleId !== null;

    const updatePayload: UpdateVehicleCommand = {
      ...payload,
      isEnabled: value.isEnabled
    };

    const request: Observable<unknown> =
      this.selectedVehicleId !== null
        ? this.api.update(this.selectedVehicleId, updatePayload)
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
              ? 'Podaci vozila su uspješno izmijenjeni.'
              : 'Vozilo je uspješno kreirano.'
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

  deleteVehicle(vehicle: ListVehiclesQueryDto): void {
    if (this.isDeleting || this.isSaving || this.isLoadingDetails) {
      return;
    }

    this.isDeleting = true;

    this.dialogs.open({
      type: DialogType.WARNING,
      title: 'Brisanje vozila',
      message: `Da li ste sigurni da želite obrisati vozilo "${vehicle.registrationPlate}" (${vehicle.brand} ${vehicle.model})?`,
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
        switchMap(() => this.api.delete(vehicle.id)),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isDeleting = false)
      )
      .subscribe({
        next: () => {
          if (this.selectedVehicleId === vehicle.id) {
            this.closeEditor();
          }

          this.toaster.success('Vozilo je uspješno obrisano.');
          this.loadPagedData();
        },
        error: error => {
          this.toaster.error(getErrorMessage(error));
        }
      });
  }
}