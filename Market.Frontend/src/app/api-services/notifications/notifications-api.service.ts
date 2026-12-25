import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { catchError, map, merge, of, Subject, switchMap, tap, timer } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PageRequest } from '../../core/models/paging/page-request';
import { ListNotificationsResponse, UnreadCountDto } from './notifications-api.model';

@Injectable({ providedIn: 'root' })
export class NotificationsApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/api/notifications`;
  private readonly refresh = new Subject<void>();
  readonly pollInterval = 30_000;

  // Only the active layout subscribes. No counts are cached between sessions.
  readonly unreadCount$ = merge(timer(0, this.pollInterval), this.refresh).pipe(
    switchMap(() => this.http.get<UnreadCountDto>(`${this.url}/unread-count`).pipe(
      map(result => result.unreadCount),
      catchError(() => of(null))
    ))
  );

  list(paging: PageRequest) {
    return this.http.get<ListNotificationsResponse>(this.url, {
      params: { 'paging.page': paging.page, 'paging.pageSize': paging.pageSize }
    });
  }

  refreshCount(): void {
    this.refresh.next();
  }

  markAsRead(id: number) {
    return this.http.post<void>(`${this.url}/${id}/read`, {}).pipe(
      tap(() => this.refreshCount())
    );
  }
}
