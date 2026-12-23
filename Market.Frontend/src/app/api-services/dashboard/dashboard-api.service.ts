import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { GetDashboardResponse } from './dashboard-api.model';

@Injectable({ providedIn: 'root' })
export class DashboardApiService {
  private readonly http = inject(HttpClient);

  getDashboard() {
    return this.http.get<GetDashboardResponse>(`${environment.apiUrl}/api/dashboard`);
  }
}
