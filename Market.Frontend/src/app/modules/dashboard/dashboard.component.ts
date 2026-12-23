import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import { DashboardApiService } from '../../api-services/dashboard/dashboard-api.service';
import { GetDashboardResponse } from '../../api-services/dashboard/dashboard-api.model';
import { CmrReviewStatus } from '../../api-services/cmr-documents/cmr-documents-api.model';
import { TransportOrderStatus } from '../../api-services/transport-orders/transport-orders-api.model';
import { getErrorMessage } from '../../core/interceptors/error-logging-interceptor.service';

@Component({
  selector: 'app-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly api = inject(DashboardApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly statusLabels: Record<TransportOrderStatus, string> = {
    [TransportOrderStatus.Draft]: 'Nacrt',
    [TransportOrderStatus.Planned]: 'Planiran',
    [TransportOrderStatus.Assigned]: 'Dodijeljen',
    [TransportOrderStatus.InProgress]: 'U toku',
    [TransportOrderStatus.Completed]: 'Izvršen',
    [TransportOrderStatus.Closed]: 'Zatvoren',
    [TransportOrderStatus.Cancelled]: 'Otkazan'
  };
  readonly cmr = CmrReviewStatus;
  private readonly departureTime = new Intl.DateTimeFormat('en-GB', {
    timeZone: 'Europe/Sarajevo', day: '2-digit', month: '2-digit', year: 'numeric',
    hour: '2-digit', minute: '2-digit', hourCycle: 'h23'
  });
  dashboard?: GetDashboardResponse;
  loading = false;
  error = '';

  ngOnInit(): void {
    this.refresh();
  }

  refresh(): void {
    if (this.loading) return;
    this.loading = true;
    this.error = '';
    this.api.getDashboard().pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.loading = false)
    ).subscribe({
      next: data => this.dashboard = data,
      error: error => this.error = getErrorMessage(error)
    });
  }

  formatDeparture(value: string): string {
    const parts = Object.fromEntries(
      this.departureTime.formatToParts(new Date(value)).map(part => [part.type, part.value])
    );
    return `${parts['day']}.${parts['month']}.${parts['year']}. ${parts['hour']}:${parts['minute']}`;
  }
}
