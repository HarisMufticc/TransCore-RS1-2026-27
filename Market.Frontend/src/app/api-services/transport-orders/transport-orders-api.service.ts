import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';

import {
  ListTransportOrdersRequest,
  ListTransportOrdersResponse,
  GetTransportOrderByIdQueryDto,
  GetTransportOrderFinancialSummaryQueryDto,
  CreateTransportOrderCommand,
  UpdateTransportOrderCommand,
  AssignTransportOrderCommand,
  CalculateTransportRouteQuery,
  CalculateTransportRouteQueryDto
} from './transport-orders-api.model';

@Injectable({
  providedIn: 'root'
})
export class TransportOrdersApiService {

  private readonly baseUrl =
    `${environment.apiUrl}/api/transport-orders`;

  private http = inject(HttpClient);

  list(
    request?: ListTransportOrdersRequest
  ): Observable<ListTransportOrdersResponse> {

    const params = request
      ? buildHttpParams(request)
      : undefined;

    return this.http.get<ListTransportOrdersResponse>(
      this.baseUrl,
      { params }
    );
  }

  downloadPdf(id: number): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/${id}/pdf`, { responseType: 'blob' });
  }

  getQrCode(id: number): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/${id}/qr-code`, { responseType: 'blob' });
  }

  getFinancialSummary(id: number): Observable<GetTransportOrderFinancialSummaryQueryDto> {
    return this.http.get<GetTransportOrderFinancialSummaryQueryDto>(
      `${this.baseUrl}/${id}/financial-summary`
    );
  }

  getById(
    id: number
  ): Observable<GetTransportOrderByIdQueryDto> {

    return this.http.get<GetTransportOrderByIdQueryDto>(
      `${this.baseUrl}/${id}`
    );
  }

  create(
    payload: CreateTransportOrderCommand
  ): Observable<CreatedResponse> {

    return this.http.post<CreatedResponse>(
      this.baseUrl,
      payload
    );
  }

  update(
    id: number,
    payload: UpdateTransportOrderCommand
  ): Observable<void> {

    return this.http.put<void>(
      `${this.baseUrl}/${id}`,
      payload
    );
  }

  cancel(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/cancel`, null);
  }

  close(id: number): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${id}/close`, null);
  }

  plan(
    id: number
  ): Observable<void> {

    return this.http.post<void>(
      `${this.baseUrl}/${id}/plan`,
      null
    );
  }

  assign(
    id: number,
    payload: AssignTransportOrderCommand
  ): Observable<void> {

    return this.http.post<void>(
      `${this.baseUrl}/${id}/assign`,
      payload
    );
  }

  calculateRoute(
    payload: CalculateTransportRouteQuery
  ): Observable<CalculateTransportRouteQueryDto> {

    return this.http.post<CalculateTransportRouteQueryDto>(
      `${this.baseUrl}/route`,
      payload
    );
  }
}
