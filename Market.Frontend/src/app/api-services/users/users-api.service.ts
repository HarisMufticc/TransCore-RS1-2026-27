import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { buildHttpParams } from '../../core/models/build-http-params';
import { CreatedResponse } from '../../core/models/created-response';
import { UserRole } from '../../core/services/auth/user-role';
import { CreateUserCommand, UpdateUserCommand, ListUsersRequest, ListUsersResponse,
  ListLinkableDriversQueryDto } from './users-api.model';

@Injectable({ providedIn: 'root' })
export class UsersApiService {
  private http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl + '/api/users';

  list(request: ListUsersRequest): Observable<ListUsersResponse> {
    return this.http.get<ListUsersResponse>(this.baseUrl, { params: buildHttpParams(request) });
  }

  listLinkableDrivers(): Observable<ListLinkableDriversQueryDto[]> {
    return this.http.get<ListLinkableDriversQueryDto[]>(this.baseUrl + '/linkable-drivers');
  }

  create(command: CreateUserCommand): Observable<CreatedResponse> {
    return this.http.post<CreatedResponse>(this.baseUrl, command);
  }

  update(id: number, command: UpdateUserCommand): Observable<void> {
    return this.http.put<void>(this.baseUrl + '/' + id, command);
  }

  changeRole(id: number, role: UserRole): Observable<void> {
    return this.http.put<void>(this.baseUrl + '/' + id + '/role', { role });
  }

  setEnabled(id: number, isEnabled: boolean): Observable<void> {
    return this.http.put<void>(this.baseUrl + '/' + id + '/enabled', { isEnabled });
  }

  linkDriver(id: number, driverId: number | null): Observable<void> {
    return this.http.put<void>(this.baseUrl + '/' + id + '/driver', { driverId });
  }
}
