import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CalculateTransportRouteQueryDto } from '../transport-orders/transport-orders-api.model';
import {
  CompleteDriverTransportCommand, GetDriverTransportByIdResponse,
  ListDriverTransportsRequest, ListDriverTransportsResponse
} from './driver-transports-api.model';

@Injectable({ providedIn: 'root' })
export class DriverTransportsApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl + '/api/driver-transports';

  list(request: ListDriverTransportsRequest) {
    return this.http.get<ListDriverTransportsResponse>(this.baseUrl, { params: buildHttpParams(request) });
  }

  getById(id: number) {
    return this.http.get<GetDriverTransportByIdResponse>(this.baseUrl + '/' + id);
  }

  getRoute(id: number) {
    return this.http.get<CalculateTransportRouteQueryDto>(this.baseUrl + '/' + id + '/route');
  }

  start(id: number) {
    return this.http.post<void>(this.baseUrl + '/' + id + '/start', null);
  }

  complete(id: number, command: CompleteDriverTransportCommand) {
    return this.http.post<void>(this.baseUrl + '/' + id + '/complete', command);
  }
}
