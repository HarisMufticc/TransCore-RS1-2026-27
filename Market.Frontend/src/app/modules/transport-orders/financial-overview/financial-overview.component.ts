import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subscription } from 'rxjs';
import { ListClientsQueryDto } from '../../../api-services/clients/clients-api.model';
import {
  FinancialOrderDto, GetFinancialOverviewResponse, ListFinancialOverviewRequest, ListFinancialOverviewResponse
} from '../../../api-services/financial-overview/financial-overview-api.model';
import { FinancialOverviewApiService } from '../../../api-services/financial-overview/financial-overview-api.service';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';

@Component({
  selector: 'app-financial-overview',
  standalone: false,
  templateUrl: './financial-overview.component.html',
  styleUrl: './financial-overview.component.scss'
})
export class FinancialOverviewComponent extends BaseListPagedComponent<FinancialOrderDto, ListFinancialOverviewRequest>
  implements OnInit {
  private readonly api = inject(FinancialOverviewApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder).nonNullable;
  private listRequest?: Subscription;
  private detailRequest?: Subscription;
  private readonly today = new Intl.DateTimeFormat('sv-SE', { timeZone: 'Europe/Sarajevo' }).format(new Date());
  readonly startDate = new Intl.DateTimeFormat('bs-BA', { timeZone: 'Europe/Sarajevo', dateStyle: 'medium' });
  readonly filters = this.periodForm();
  readonly expenseFilters = this.periodForm();
  client: ListClientsQueryDto | null = null;
  resetKey = 0;
  appliedClient = '';
  overview?: ListFinancialOverviewResponse;
  selected?: FinancialOrderDto;
  details?: GetFinancialOverviewResponse;
  detailLoading = false;
  detailError = '';

  private periodForm() {
    const rules = [Validators.required, Validators.pattern(/^(?!0001-01-01)\d{4}-\d{2}-\d{2}$/)];
    return this.fb.group({
      dateFrom: [this.today.slice(0, 8) + '01', rules],
      dateTo: [this.today, rules]
    }, { validators: group => group.value.dateFrom > group.value.dateTo ? { range: true } : null });
  }

  ngOnInit(): void {
    this.request = new ListFinancialOverviewRequest();
    this.applyFilters();
  }

  applyFilters(): void {
    if (this.filters.invalid || this.isLoading) return;
    Object.assign(this.request, this.filters.getRawValue());
    this.request.clientId = this.client?.id ?? null;
    this.appliedClient = this.client?.name ?? 'Svi klijenti';
    this.goToPage(1);
  }

  reset(): void {
    this.filters.reset();
    this.client = null;
    this.resetKey++;
    this.applyFilters();
  }

  protected override loadPagedData(): void {
    this.closeDetails();
    this.listRequest?.unsubscribe();
    this.startLoading();
    this.overview = undefined;
    this.listRequest = this.api.list(this.request).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: data => {
        this.stopLoading();
        this.overview = data;
        this.handlePageResult(data.orders);
      },
      error: error => this.stopLoading(getErrorMessage(error))
    });
  }

  showDetails(order: FinancialOrderDto): void {
    this.selected = order;
    this.expenseFilters.reset({ dateFrom: this.request.dateFrom, dateTo: this.request.dateTo });
    this.loadDetails();
  }

  loadDetails(): void {
    if (!this.selected || this.expenseFilters.invalid) return;
    this.detailRequest?.unsubscribe();
    this.details = undefined;
    this.detailError = '';
    this.detailLoading = true;
    this.detailRequest = this.api.getById(this.selected.transportOrderId, this.expenseFilters.getRawValue())
      .pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: data => {
          this.details = data;
          this.detailLoading = false;
        },
        error: error => {
          this.detailLoading = false;
          this.detailError = getErrorMessage(error);
        }
      });
  }

  closeDetails(): void {
    this.detailRequest?.unsubscribe();
    this.selected = undefined;
    this.details = undefined;
    this.detailLoading = false;
  }

  plannedDate(utc: string): string {
    return this.startDate.format(new Date(utc));
  }
}
