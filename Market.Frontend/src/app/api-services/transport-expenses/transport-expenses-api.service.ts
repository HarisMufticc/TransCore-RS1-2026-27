import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import {
  ExpenseCategoryDto, ListTransportExpensesRequest, ListTransportExpensesResponse,
  SaveTransportExpenseCommand, TransportExpenseDto
} from './transport-expenses-api.model';

@Injectable({ providedIn: 'root' })
export class TransportExpensesApiService {
  private readonly http = inject(HttpClient);
  private readonly api = environment.apiUrl + '/api';

  private url(orderId: number) {
    return `${this.api}/transport-orders/${orderId}/expenses`;
  }

  categories() {
    return this.http.get<ExpenseCategoryDto[]>(this.api + '/expense-categories');
  }

  list(orderId: number, request: ListTransportExpensesRequest) {
    return this.http.get<ListTransportExpensesResponse>(this.url(orderId), { params: buildHttpParams(request) });
  }

  getById(orderId: number, id: number) {
    return this.http.get<TransportExpenseDto>(`${this.url(orderId)}/${id}`);
  }

  create(orderId: number, command: SaveTransportExpenseCommand) {
    return this.http.post<CreatedResponse>(this.url(orderId), command);
  }

  update(orderId: number, id: number, command: SaveTransportExpenseCommand) {
    return this.http.put<void>(`${this.url(orderId)}/${id}`, command);
  }

  delete(orderId: number, id: number) {
    return this.http.delete<void>(`${this.url(orderId)}/${id}`);
  }
}
