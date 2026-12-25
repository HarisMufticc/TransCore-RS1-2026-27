import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { CompanySettingsDto, ThemeDto, ThemeType } from './settings-api.model';

@Injectable({ providedIn: 'root' })
export class SettingsApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/api/settings`;

  getCompany() {
    return this.http.get<CompanySettingsDto>(`${this.url}/company`);
  }

  updateCompany(company: CompanySettingsDto) {
    return this.http.put<void>(`${this.url}/company`, company);
  }

  getTheme() {
    return this.http.get<ThemeDto>(`${this.url}/theme`);
  }

  updateTheme(theme: ThemeType) {
    return this.http.put<void>(`${this.url}/theme`, { theme });
  }

  resetTheme() {
    return this.http.post<void>(`${this.url}/theme/reset`, {});
  }
}
