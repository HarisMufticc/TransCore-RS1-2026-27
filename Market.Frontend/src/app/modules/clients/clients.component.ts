import { AppValidators } from '../../core/forms/validators';
import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Sort } from '@angular/material/sort';
import { Observable, Subscription, filter, switchMap, finalize } from 'rxjs';

import { ClientsApiService } from '../../api-services/clients/clients-api.service';

import {
  ListClientsQueryDto,
  ListClientsRequest,
  CreateClientCommand
} from '../../api-services/clients/clients-api.model';

import {
  BaseListPagedComponent
} from '../../core/components/base-classes/base-list-paged-component';

import { applyServerErrors } from '../../core/forms/server-errors';
import { getErrorMessage } from '../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../core/services/toaster.service';

import { DialogHelperService } from '../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../shared/models/dialog-config.model';

@Component({
  selector: 'app-clients',
  standalone: false,
  templateUrl: './clients.component.html',
  styleUrl: './clients.component.scss'
})
export class ClientsComponent
  extends BaseListPagedComponent<ListClientsQueryDto, ListClientsRequest>
  implements OnInit {

  private api = inject(ClientsApiService);
  private fb = inject(FormBuilder);
  private toaster = inject(ToasterService);
  private dialogs = inject(DialogHelperService);
  private destroyRef = inject(DestroyRef);

  private listSubscription?: Subscription;

  readonly displayedColumns = [
    'name',
    'taxNumber',
    'contactPerson',
    'email',
    'phoneNumber',
    'city',
    'country',
    'actions'
  ];

  readonly filters = this.fb.nonNullable.group({
    search: ['', Validators.maxLength(200)],
    city: ['', Validators.maxLength(100)],
    country: ['', Validators.maxLength(100)]
  });

  readonly form = this.fb.nonNullable.group({
    name: ['', [
      Validators.required,
      Validators.maxLength(150),
      Validators.pattern(/\S/)
    ]],
    taxNumber: ['', Validators.maxLength(30)],
    contactPerson: ['', Validators.maxLength(100)],
    email: ['', [
      Validators.email,
      Validators.maxLength(200)
    ]],
    phoneNumber: ['', [Validators.maxLength(30), AppValidators.phone]],
    address: ['', Validators.maxLength(200)],
    city: ['', Validators.maxLength(100)],
    country: ['', Validators.maxLength(100)]
  });

  selectedClientId: number | null = null;

  editorOpen = false;
  isSaving = false;
  isLoadingDetails = false;
  isDeleting = false;

  formError: string | null = null;

  constructor() {
    super();
    this.request = new ListClientsRequest();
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

  sortClients(sort: Sort): void {
    if (!sort.direction) return;
    this.request.sortBy = sort.active;
    this.request.sortDirection = sort.direction;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  applyFilters(): void {
    if (this.filters.invalid) {
      this.filters.markAllAsTouched();
      return;
    }

    const value = this.filters.getRawValue();

    this.request.search = value.search.trim() || null;
    this.request.city = value.city.trim() || null;
    this.request.country = value.country.trim() || null;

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

    this.selectedClientId = null;
    this.form.reset();
    this.formError = null;
    this.editorOpen = true;
  }

  openEdit(client: ListClientsQueryDto): void {
    if (this.isSaving || this.isLoadingDetails || this.isDeleting) {
      return;
    }

    this.isLoadingDetails = true;
    this.formError = null;

    this.api.getById(client.id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isLoadingDetails = false)
      )
      .subscribe({
        next: details => {
          this.selectedClientId = details.id;

          this.form.reset({
            name: details.name,
            taxNumber: details.taxNumber ?? '',
            contactPerson: details.contactPerson ?? '',
            email: details.email ?? '',
            phoneNumber: details.phoneNumber ?? '',
            address: details.address ?? '',
            city: details.city ?? '',
            country: details.country ?? ''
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
    this.selectedClientId = null;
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

    const payload: CreateClientCommand = {
      name: value.name.trim(),
      taxNumber: value.taxNumber.trim() || null,
      contactPerson: value.contactPerson.trim() || null,
      email: value.email.trim() || null,
      phoneNumber: value.phoneNumber.trim() || null,
      address: value.address.trim() || null,
      city: value.city.trim() || null,
      country: value.country.trim() || null
    };

    const isEdit = this.selectedClientId !== null;

    const request: Observable<unknown> =
      this.selectedClientId !== null
        ? this.api.update(this.selectedClientId, payload)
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
              ? 'Podaci klijenta su uspješno izmijenjeni.'
              : 'Klijent je uspješno kreiran.'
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

  deleteClient(client: ListClientsQueryDto): void {
    if (this.isDeleting || this.isSaving || this.isLoadingDetails) {
      return;
    }

    this.isDeleting = true;

    this.dialogs.open({
      type: DialogType.WARNING,
      title: 'Brisanje klijenta',
      message: `Da li ste sigurni da želite obrisati klijenta "${client.name}"?`,
      buttons: [
        { type: DialogButton.CANCEL, label: 'Odustani' },
        { type: DialogButton.DELETE, label: 'Obriši', color: 'warn' }
      ]
    })
      .pipe(
        filter(result => result?.button === DialogButton.DELETE),
        switchMap(() => this.api.delete(client.id)),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isDeleting = false)
      )
      .subscribe({
        next: () => {
          if (this.selectedClientId === client.id) {
            this.closeEditor();
          }

          this.toaster.success('Klijent je uspješno obrisan.');
          this.loadPagedData();
        },
        error: error => {
          this.toaster.error(getErrorMessage(error));
        }
      });
  }
}
