import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import {
  FinancialPeriod, GetFinancialOverviewResponse, ListFinancialOverviewRequest, ListFinancialOverviewResponse
} from './financial-overview-api.model';

@Injectable({ providedIn: 'root' })
export class FinancialOverviewApiService {
  private readonly http = inject(HttpClient);
  private readonly url = environment.apiUrl + '/api/financial-overview';

  list(request: ListFinancialOverviewRequest) {
    return this.http.get<ListFinancialOverviewResponse>(this.url, { params: buildHttpParams(request) });
  }

  getById(id: number, period: FinancialPeriod) {
    return this.http.get<GetFinancialOverviewResponse>(`${this.url}/${id}`, { params: buildHttpParams(period) });
  }

  downloadSummaryPdf(period: FinancialPeriod, clientId: number | null) {
    return this.http.get(`${this.url}/pdf`, {
      params: buildHttpParams({ ...period, clientId }), responseType: 'blob'
    });
  }

  downloadOrderPdf(id: number, period: FinancialPeriod) {
    return this.http.get(`${this.url}/${id}/pdf`, {
      params: buildHttpParams(period), responseType: 'blob'
    });
  }
}
