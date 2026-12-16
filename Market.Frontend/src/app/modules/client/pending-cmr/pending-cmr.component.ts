import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize } from 'rxjs';
import { CmrDocumentsApiService } from '../../../api-services/cmr-documents/cmr-documents-api.service';
import { PendingCmrDocumentDto } from '../../../api-services/cmr-documents/cmr-documents-api.model';
import { TransportOrderStatus } from '../../../api-services/transport-orders/transport-orders-api.model';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

@Component({
  selector: 'app-pending-cmr',
  standalone: false,
  templateUrl: './pending-cmr.component.html',
  styleUrl: './pending-cmr.component.scss'
})
export class PendingCmrComponent implements OnInit {
  private readonly api = inject(CmrDocumentsApiService);
  private readonly destroyRef = inject(DestroyRef);
  // The pending endpoint returns only completed orders.
  readonly completed = TransportOrderStatus.Completed;
  private readonly formatter = new Intl.DateTimeFormat(['bs-BA', 'hr-HR', 'de-DE'], {
    timeZone: 'Europe/Sarajevo', day: '2-digit', month: '2-digit', year: 'numeric',
    hour: '2-digit', minute: '2-digit', hourCycle: 'h23'
  });
  items: PendingCmrDocumentDto[] = [];
  selectedId: number | null = null;
  loading = false;
  error = '';
  feedback?: { message: string; failed: boolean };

  ngOnInit(): void {
    this.refresh();
  }

  date(value: string): string {
    return this.formatter.format(new Date(value));
  }

  refresh(result?: { message: string; failed: boolean }): void {
    if (this.loading) return;
    this.loading = true;
    this.feedback = result;
    this.selectedId = null;
    this.items = [];
    this.error = '';
    this.api.getPending().pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.loading = false)
    ).subscribe({
      next: items => this.items = items,
      error: error => this.error = getErrorMessage(error)
    });
  }
}
