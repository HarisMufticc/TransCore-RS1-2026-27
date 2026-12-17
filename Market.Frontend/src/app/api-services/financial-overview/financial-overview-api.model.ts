import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { TransportExpenseDto } from '../transport-expenses/transport-expenses-api.model';
import { GetTransportOrderFinancialSummaryQueryDto } from '../transport-orders/transport-orders-api.model';

export interface FinancialPeriod {
  dateFrom: string;
  dateTo: string;
}

export class ListFinancialOverviewRequest extends BasePagedQuery implements FinancialPeriod {
  dateFrom = '';
  dateTo = '';
  clientId: number | null = null;
}

export interface FinancialOrderDto extends GetTransportOrderFinancialSummaryQueryDto {
  clientId: number;
  clientName: string;
  plannedStartAtUtc: string;
  loadingAddress: string;
  unloadingAddress: string;
}

export interface ListFinancialOverviewResponse {
  orders: PageResult<FinancialOrderDto>;
  totalAgreedPrice: number;
  totalExpenses: number;
  financialResult: number;
  currency: string;
  message: string | null;
}

export interface GetFinancialOverviewResponse extends FinancialPeriod {
  order: FinancialOrderDto;
  expenses: TransportExpenseDto[];
  filteredTotalExpenses: number;
  filteredFinancialResult: number;
}
