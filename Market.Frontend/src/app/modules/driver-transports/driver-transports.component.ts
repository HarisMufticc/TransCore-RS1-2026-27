import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder } from '@angular/forms';
import { Subscription } from 'rxjs';
import { DriverTransportsApiService } from '../../api-services/driver-transports/driver-transports-api.service';
import { ListDriverTransportsQueryDto, ListDriverTransportsRequest } from '../../api-services/driver-transports/driver-transports-api.model';
import { TransportOrderStatus } from '../../api-services/transport-orders/transport-orders-api.model';
import { BaseListPagedComponent } from '../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../core/interceptors/error-logging-interceptor.service';
import { driverStatuses, localTime, statusLabel } from './driver-transport-display';

@Component({
  selector: 'app-driver-transports',
  standalone: false,
  templateUrl: './driver-transports.component.html',
  styleUrl: './driver-transports.component.scss'
})
export class DriverTransportsComponent
  extends BaseListPagedComponent<ListDriverTransportsQueryDto, ListDriverTransportsRequest>
  implements OnInit {
  private readonly api = inject(DriverTransportsApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder);
  private pending?: Subscription;
  readonly statuses = driverStatuses;
  readonly localTime = localTime;
  readonly statusLabel = statusLabel;
  readonly filters = this.fb.group({
    search: this.fb.nonNullable.control(''),
    status: this.fb.control<TransportOrderStatus | null>(null)
  });

  ngOnInit(): void {
    this.request = new ListDriverTransportsRequest();
    this.initList();
  }

  search(): void {
    const filters = this.filters.getRawValue();
    this.request.search = filters.search.trim() || null;
    this.request.status = filters.status;
    this.goToPage(1);
  }

  protected override loadPagedData(): void {
    this.pending?.unsubscribe();
    this.startLoading();
    this.pending = this.api.list(this.request).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        this.stopLoading();
        this.handlePageResult(result);
      },
      error: error => this.stopLoading(getErrorMessage(error))
    });
  }
}
