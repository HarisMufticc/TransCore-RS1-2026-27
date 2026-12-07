import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';

import {
  ListVehiclesRequest,
  ListVehiclesResponse,
  GetVehicleByIdQueryDto,
  CreateVehicleCommand,
  UpdateVehicleCommand
} from './vehicles-api.model';

@Injectable({
  providedIn: 'root'
})
export class VehiclesApiService {

  private readonly baseUrl = `${environment.apiUrl}/api/vehicles`;

  private http = inject(HttpClient);

  list(request?: ListVehiclesRequest): Observable<ListVehiclesResponse> {
    const params = request ? buildHttpParams(request) : undefined;

    return this.http.get<ListVehiclesResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetVehicleByIdQueryDto> {
    return this.http.get<GetVehicleByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateVehicleCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateVehicleCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}