import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { EMPTY, finalize, Subscription, switchMap } from 'rxjs';
import { DriverTransportsApiService } from '../../api-services/driver-transports/driver-transports-api.service';
import { GetDriverTransportByIdResponse } from '../../api-services/driver-transports/driver-transports-api.model';
import { CalculateTransportRouteQueryDto, GeoCoordinate, TransportOrderStatus } from '../../api-services/transport-orders/transport-orders-api.model';
import { getErrorMessage } from '../../core/interceptors/error-logging-interceptor.service';
import { ToasterService } from '../../core/services/toaster.service';
import { DialogHelperService } from '../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../shared/models/dialog-config.model';
import { localTime, statusLabel } from './driver-transport-display';

@Component({
  selector: 'app-driver-transport-details',
  standalone: false,
  templateUrl: './driver-transport-details.component.html',
  styleUrl: './driver-transports.component.scss'
})
export class DriverTransportDetailsComponent implements OnInit {
  private readonly api = inject(DriverTransportsApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialogs = inject(DialogHelperService);
  private readonly toaster = inject(ToasterService);
  private detailsRequest?: Subscription;
  private mapRequest?: Subscription;
  private id = 0;
  readonly status = TransportOrderStatus;
  readonly localTime = localTime;
  readonly statusLabel = statusLabel;
  readonly mileage = new FormControl<number | null>(null, [
    Validators.required, Validators.min(0), Validators.max(2147483647),
    control => control.value == null || Number.isInteger(control.value) ? null : { integer: true }
  ]);
  order: GetDriverTransportByIdResponse | null = null;
  loadingPoint: GeoCoordinate | null = null;
  unloadingPoint: GeoCoordinate | null = null;
  routeResult: CalculateTransportRouteQueryDto | null = null;
  routeMessage = '';
  error = '';
  busy = false;

  ngOnInit(): void {
    this.route.paramMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(params => {
      this.id = Number(params.get('id'));
      this.mileage.reset();
      this.load();
    });
  }

  load(): void {
    this.detailsRequest?.unsubscribe();
    this.mapRequest?.unsubscribe();
    this.order = null;
    this.routeResult = null;
    this.error = '';
    if (!Number.isInteger(this.id) || this.id < 1 || this.id > 2147483647) {
      this.error = 'Neispravan broj transportnog naloga.';
      return;
    }

    this.detailsRequest = this.api.getById(this.id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: order => {
        this.order = order;
        this.loadRoute(order);
      },
      error: error => this.error = getErrorMessage(error)
    });
  }

  private loadRoute(order: GetDriverTransportByIdResponse): void {
    this.loadingPoint = order.loadingLatitude != null && order.loadingLongitude != null
      ? { latitude: order.loadingLatitude, longitude: order.loadingLongitude } : null;
    this.unloadingPoint = order.unloadingLatitude != null && order.unloadingLongitude != null
      ? { latitude: order.unloadingLatitude, longitude: order.unloadingLongitude } : null;
    if (!this.loadingPoint || !this.unloadingPoint) {
      this.routeMessage = 'Za prikaz rute nedostaju koordinate utovara ili istovara.';
      return;
    }

    this.routeMessage = 'Učitavanje rute…';
    this.mapRequest = this.api.getRoute(order.id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.routeResult = result;
        this.routeMessage = '';
      },
      error: error => this.routeMessage = 'Ruta nije dostupna. ' + getErrorMessage(error)
    });
  }

  confirmAction(): void {
    const order = this.order;
    if (!order || this.busy) return;
    const starting = order.status === this.status.Assigned;
    if (!starting && order.status !== this.status.InProgress) return;
    const km = this.mileage.value;
    if (!starting && (this.mileage.invalid || km === null)) {
      this.mileage.markAsTouched();
      return;
    }

    this.busy = true;
    this.dialogs.open({
      type: DialogType.QUESTION,
      title: starting ? 'Početak transporta' : 'Završetak transporta',
      message: starting ? 'Započeti transport #' + order.id + '?'
        : 'Završiti transport #' + order.id + ' sa stanjem kilometraže ' + km + ' km?',
      buttons: [
        { type: DialogButton.CANCEL, label: 'Odustani' },
        { type: DialogButton.YES, label: starting ? 'Započni' : 'Završi', color: 'primary' }
      ]
    }).pipe(
      switchMap(result => {
        if (result?.button !== DialogButton.YES || this.order !== order) return EMPTY;
        return starting ? this.api.start(order.id) : this.api.complete(order.id, { endingMileageKm: km! });
      }),
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.busy = false)
    ).subscribe({
      next: () => {
        this.toaster.success(starting ? 'Transport je započet.' : 'Transport je završen.');
        if (this.id === order.id) this.load();
      },
      error: error => {
        this.toaster.error(getErrorMessage(error));
        if (this.id === order.id && [403, 404, 409].includes(error.status)) this.load();
      }
    });
  }
}
