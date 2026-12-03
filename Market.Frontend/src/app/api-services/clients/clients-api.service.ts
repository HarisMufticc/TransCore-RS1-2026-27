import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';

import {
  ListClientsRequest,
  ListClientsResponse,
  GetClientByIdQueryDto,
  CreateClientCommand,
  UpdateClientCommand
} from './clients-api.model';

@Injectable({
  providedIn: 'root'
})
export class ClientsApiService {

  private readonly baseUrl = `${environment.apiUrl}/api/clients`;

  private http = inject(HttpClient);

  list(request?: ListClientsRequest): Observable<ListClientsResponse> {
    const params = request ? buildHttpParams(request) : undefined;

    return this.http.get<ListClientsResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetClientByIdQueryDto> {
    return this.http.get<GetClientByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateClientCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateClientCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}