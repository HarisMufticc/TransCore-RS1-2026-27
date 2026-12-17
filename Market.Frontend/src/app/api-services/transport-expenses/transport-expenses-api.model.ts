import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export interface ExpenseCategoryDto {
  id: number;
  name: string;
}

export interface SaveTransportExpenseCommand {
  expenseCategoryId: number;
  amount: number;
  expenseDate: string;
  description: string;
}

export interface TransportExpenseDto extends SaveTransportExpenseCommand {
  id: number;
  transportOrderId: number;
  categoryName: string;
  currency: string;
  recordedByUserId: number;
}

export class ListTransportExpensesRequest extends BasePagedQuery {
  expenseCategoryId: number | null = null;
  dateFrom = '';
  dateTo = '';
}

export interface ListTransportExpensesResponse {
  expenses: PageResult<TransportExpenseDto>;
  totalAmount: number;
  currency: string;
}
