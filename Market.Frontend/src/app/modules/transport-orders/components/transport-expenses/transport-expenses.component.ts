import { Component, DestroyRef, inject, Input, OnChanges, SimpleChanges } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, Validators } from '@angular/forms';
import { EMPTY, finalize, Observable, Subscription, switchMap } from 'rxjs';
import {
  ExpenseCategoryDto, ListTransportExpensesRequest, TransportExpenseDto
} from '../../../../api-services/transport-expenses/transport-expenses-api.model';
import { TransportExpensesApiService } from '../../../../api-services/transport-expenses/transport-expenses-api.service';
import { GetTransportOrderFinancialSummaryQueryDto } from '../../../../api-services/transport-orders/transport-orders-api.model';
import { TransportOrdersApiService } from '../../../../api-services/transport-orders/transport-orders-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';
import { DialogHelperService } from '../../../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../../../shared/models/dialog-config.model';

@Component({
  selector: 'app-transport-expenses',
  standalone: false,
  templateUrl: './transport-expenses.component.html',
  styleUrl: './transport-expenses.component.scss'
})
export class TransportExpensesComponent extends BaseListPagedComponent<TransportExpenseDto, ListTransportExpensesRequest>
  implements OnChanges {
  @Input({ required: true }) orderId!: number;
  @Input({ required: true }) closed!: boolean;

  private readonly api = inject(TransportExpensesApiService);
  private readonly ordersApi = inject(TransportOrdersApiService);
  private summaryRequest?: Subscription;
  private readonly dialogs = inject(DialogHelperService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly fb = inject(FormBuilder).nonNullable;
  private listRequest?: Subscription;
  private action?: Subscription;

  categories: ExpenseCategoryDto[] | null = null;
  categoryError = '';
  summary: GetTransportOrderFinancialSummaryQueryDto | null = null;
  summaryError = '';
  total: number | null = null;
  currency = '';
  busy = false;
  success = '';
  actionError = '';
  editing = false;
  editId?: number;

  readonly filters = this.fb.group({
    expenseCategoryId: this.fb.control<number | null>(null),
    dateFrom: [''],
    dateTo: ['']
  });
  readonly form = this.fb.group({
    expenseCategoryId: [0, Validators.min(1)],
    amount: this.fb.control('', [
      Validators.required, Validators.pattern(/^\d{1,16}([.,]\d{1,2})?$/),
      control => {
        // Reject amounts that would change when serialized as a JSON number.
        const [whole, fraction = ''] = String(control.value).replace(',', '.').split('.');
        const cents = fraction.replace(/0+$/, '');
        const normalized = whole.replace(/^0+(?=\d)/, '') + (cents ? '.' + cents : '');
        return String(Number(normalized)) === normalized ? null : { precision: true };
      }
    ]),
    expenseDate: ['', [Validators.required, Validators.pattern(/^(?!0001-01-01)\d{4}-\d{2}-\d{2}$/)]],
    description: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(500)]]
  });

  ngOnChanges(changes: SimpleChanges): void {
    this.action?.unsubscribe();
    this.editing = false;
    this.actionError = this.success = '';
    if (changes['orderId']) {
      this.filters.reset();
      this.request = new ListTransportExpensesRequest();
      this.items = [];
      this.totalItems = 0;
      this.total = null;
      if (changes['orderId'].firstChange) this.loadCategories();
    }
    this.refreshExpenses();
  }

  private refreshExpenses(): void {
    this.loadPagedData();
    this.loadSummary();
  }

  loadSummary(): void {
    this.summaryRequest?.unsubscribe();
    this.summary = null;
    this.summaryError = '';
    this.summaryRequest = this.ordersApi.getFinancialSummary(this.orderId).pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      next: summary => this.summary = summary,
      error: error => this.summaryError = getErrorMessage(error)
    });
  }

  loadCategories(): void {
    this.categoryError = '';
    this.api.categories().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: categories => this.categories = categories,
      error: error => this.categoryError = getErrorMessage(error)
    });
  }

  get invalidRange(): boolean {
    const { dateFrom, dateTo } = this.filters.getRawValue();
    return !!(dateFrom && dateTo && dateFrom > dateTo);
  }

  applyFilters(): void {
    if (this.invalidRange) return;
    Object.assign(this.request, this.filters.getRawValue());
    this.goToPage(1);
  }

  protected override loadPagedData(): void {
    this.listRequest?.unsubscribe();
    this.startLoading();
    this.listRequest = this.api.list(this.orderId, this.request).pipe(
      takeUntilDestroyed(this.destroyRef)
    ).subscribe({
      next: data => {
        this.stopLoading();
        this.total = data.totalAmount;
        this.currency = data.currency;
        this.handlePageResult(data.expenses);
      },
      error: error => {
        this.total = null;
        this.stopLoading(getErrorMessage(error));
      }
    });
  }

  openForm(id?: number): void {
    if (this.busy || this.closed || !this.categories?.length) return;
    this.success = this.actionError = '';
    this.editId = id;
    this.form.reset();
    if (!id) {
      this.editing = true;
      return;
    }
    this.busy = true;
    this.action = this.api.getById(this.orderId, id).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.busy = false)
    ).subscribe({
      next: expense => {
        const active = this.categories?.some(c => c.id === expense.expenseCategoryId);
        this.form.reset({
          expenseCategoryId: active ? expense.expenseCategoryId : 0,
          amount: String(expense.amount), expenseDate: expense.expenseDate, description: expense.description
        });
        if (!active) this.actionError = 'Prethodna kategorija više nije aktivna. Odaberite drugu.';
        this.editing = true;
      },
      error: error => this.actionError = getErrorMessage(error)
    });
  }

  save(): void {
    if (this.closed || this.busy || !this.editing || this.form.invalid) return;
    const value = this.form.getRawValue();
    const command = { ...value, amount: Number(value.amount.replace(',', '.')), description: value.description.trim() };
    this.submit(this.editId ? this.api.update(this.orderId, this.editId, command)
      : this.api.create(this.orderId, command), 'Trošak je sačuvan.');
  }

  remove(id: number): void {
    if (this.closed || this.busy || this.editing) return;
    this.submit(this.dialogs.open({
      type: DialogType.QUESTION,
      title: 'Brisanje troška',
      message: 'Želite li obrisati odabrani trošak?',
      buttons: [
        { type: DialogButton.CANCEL, label: 'Odustani' },
        { type: DialogButton.YES, label: 'Obriši', color: 'primary' }
      ]
    }).pipe(switchMap(result => result?.button === DialogButton.YES
      ? this.api.delete(this.orderId, id) : EMPTY)), 'Trošak je obrisan.');
  }

  private submit(operation: Observable<unknown>, message: string): void {
    this.busy = true;
    this.success = this.actionError = '';
    this.action = operation.pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.busy = false)
    ).subscribe({
      next: () => {
        this.editing = false;
        this.success = message;
        this.refreshExpenses();
      },
      error: error => {
        this.actionError = getErrorMessage(error);
        this.refreshExpenses();
      }
    });
  }
}
