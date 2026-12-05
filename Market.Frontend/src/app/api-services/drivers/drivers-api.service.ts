import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';

import {
  ListDriversRequest,
  ListDriversResponse,
  GetDriverByIdQueryDto,
  CreateDriverCommand,
  UpdateDriverCommand
} from './drivers-api.model';

@Injectable({
  providedIn: 'root'
})
export class DriversApiService {

  private readonly baseUrl = `${environment.apiUrl}/api/drivers`;

  private http = inject(HttpClient);

  list(request?: ListDriversRequest): Observable<ListDriversResponse> {
    const params = request ? buildHttpParams(request) : undefined;

    return this.http.get<ListDriversResponse>(this.baseUrl, { params });
  }

  getById(id: number): Observable<GetDriverByIdQueryDto> {
    return this.http.get<GetDriverByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  create(payload: CreateDriverCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, payload);
  }

  update(id: number, payload: UpdateDriverCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}