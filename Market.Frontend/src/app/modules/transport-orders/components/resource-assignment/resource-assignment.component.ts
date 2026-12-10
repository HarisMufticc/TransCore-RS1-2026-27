import { Component, DestroyRef, EventEmitter, inject, Input, OnChanges, Output } from '@angular/core';
import { AbstractControl, FormControl, FormGroup } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, EMPTY, finalize, Observable, Subject, switchMap, timer } from 'rxjs';
import { DriversApiService } from '../../../../api-services/drivers/drivers-api.service';
import { ListDriversQueryDto, ListDriversRequest } from '../../../../api-services/drivers/drivers-api.model';
import { VehiclesApiService } from '../../../../api-services/vehicles/vehicles-api.service';
import { ListVehiclesQueryDto, ListVehiclesRequest } from '../../../../api-services/vehicles/vehicles-api.model';
import { AssignTransportOrderCommand, GetTransportOrderByIdQueryDto } from '../../../../api-services/transport-orders/transport-orders-api.model';
import { PageResult } from '../../../../core/models/paging/page-result';

interface SearchState<T> {
  items: T[];
  loading: boolean;
  searched: boolean;
  more: boolean;
  error: string | null;
}

@Component({
  selector: 'app-resource-assignment',
  standalone: false,
  templateUrl: './resource-assignment.component.html',
  styleUrl: './resource-assignment.component.scss'
})
export class ResourceAssignmentComponent implements OnChanges {
  @Input({ required: true }) order!: GetTransportOrderByIdQueryDto;
  @Input() isSaving = false;
  @Input() errorMessage: string | null = null;
  @Output() readonly assignmentConfirmed = new EventEmitter<AssignTransportOrderCommand>();
  @Output() readonly cancelled = new EventEmitter<void>();

  private readonly driversApi = inject(DriversApiService);
  private readonly vehiclesApi = inject(VehiclesApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly driverSearch = new Subject<string | null>();
  private readonly vehicleSearch = new Subject<string | null>();
  private readonly selectedResource = (control: AbstractControl) =>
    control.value && typeof control.value === 'object' && control.value.id > 0 && control.value.isEnabled
      ? null : { selectionRequired: true };

  readonly form = new FormGroup({
    driver: new FormControl<string | ListDriversQueryDto>('', { nonNullable: true, validators: this.selectedResource }),
    vehicle: new FormControl<string | ListVehiclesQueryDto>('', { nonNullable: true, validators: this.selectedResource })
  });
  readonly drivers: SearchState<ListDriversQueryDto> = { items: [], loading: false, searched: false, more: false, error: null };
  readonly vehicles: SearchState<ListVehiclesQueryDto> = { items: [], loading: false, searched: false, more: false, error: null };

  constructor() {
    this.connectSearch(this.driverSearch, this.drivers, search => {
      const request = new ListDriversRequest();
      request.search = search;
      request.isEnabled = true;
      request.paging.page = 1;
      request.paging.pageSize = 10;
      return this.driversApi.list(request);
    });
    this.connectSearch(this.vehicleSearch, this.vehicles, search => {
      const request = new ListVehiclesRequest();
      request.search = search;
      request.isEnabled = true;
      request.paging.page = 1;
      request.paging.pageSize = 10;
      return this.vehiclesApi.list(request);
    });
    this.form.controls.driver.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(value => this.driverSearch.next(typeof value === 'string' ? value : null));
    this.form.controls.vehicle.valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(value => this.vehicleSearch.next(typeof value === 'string' ? value : null));
  }

  private connectSearch<T>(searches: Subject<string | null>, state: SearchState<T>, load: (search: string | null) => Observable<PageResult<T>>): void {
    searches.pipe(
      // Cancel stale requests immediately, before waiting for the next search.
      switchMap(search => {
        Object.assign(state, { items: [], loading: false, searched: false, more: false, error: null });
        if (search === null || this.isSaving) return EMPTY;
        state.loading = true;
        return timer(300).pipe(
          switchMap(() => load(search.trim() || null)),
          catchError(() => { state.error = 'Pretraga nije uspjela. Ponovo unesite pojam ili odaberite polje.'; return EMPTY; }),
          finalize(() => state.loading = false)
        );
      }),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(result => {
      state.items = result.items.slice(0, 10);
      state.more = result.totalItems > state.items.length || result.totalPages > 1;
      state.searched = true;
    });
  }

  ngOnChanges(): void {
    if (this.isSaving) {
      this.form.disable({ emitEvent: false });
      this.driverSearch.next(null);
      this.vehicleSearch.next(null);
    } else this.form.enable({ emitEvent: false });
  }

  searchOnFocus(kind: 'driver' | 'vehicle'): void {
    const value = this.form.controls[kind].value;
    if (!this.isSaving && typeof value === 'string')
      (kind === 'driver' ? this.driverSearch : this.vehicleSearch).next(value);
  }

  clear(kind: 'driver' | 'vehicle'): void {
    if (this.isSaving) return;
    this.form.controls[kind].setValue('');
    this.form.controls[kind].markAsTouched();
  }

  readonly displayDriver = (value: string | ListDriversQueryDto | null): string =>
    typeof value === 'string' ? value : value ? value.firstName + ' ' + value.lastName : '';
  readonly displayVehicle = (value: string | ListVehiclesQueryDto | null): string =>
    typeof value === 'string' ? value : value?.registrationPlate ?? '';
  get selectedDriver(): ListDriversQueryDto | null {
    const value = this.form.controls.driver.value;
    return typeof value === 'object' ? value : null;
  }
  get selectedVehicle(): ListVehiclesQueryDto | null {
    const value = this.form.controls.vehicle.value;
    return typeof value === 'object' ? value : null;
  }
  formatDate(value: string): string {
    return new Intl.DateTimeFormat('bs-BA', { timeZone: 'Europe/Sarajevo', dateStyle: 'medium', timeStyle: 'short' }).format(new Date(value));
  }
  confirm(): void {
    if (this.isSaving) return;
    this.form.markAllAsTouched();
    if (this.form.invalid || !this.selectedDriver || !this.selectedVehicle) return;
    this.assignmentConfirmed.emit({ driverId: this.selectedDriver.id, vehicleId: this.selectedVehicle.id });
  }
}
