import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router } from '@angular/router';
import { finalize, interval, Subscription } from 'rxjs';
import { NotificationDto, NotificationType } from '../../../../api-services/notifications/notifications-api.model';
import { NotificationsApiService } from '../../../../api-services/notifications/notifications-api.service';
import { BaseListPagedComponent } from '../../../../core/components/base-classes/base-list-paged-component';
import { BasePagedQuery } from '../../../../core/models/paging/base-paged-query';
import { CurrentUserService } from '../../../../core/services/auth/current-user.service';

@Component({
  selector: 'app-notifications',
  standalone: false,
  templateUrl: './notifications.component.html',
  styleUrl: './notifications.component.scss'
})
export class NotificationsComponent extends BaseListPagedComponent<NotificationDto, BasePagedQuery> implements OnInit {
  private readonly api = inject(NotificationsApiService);
  private readonly auth = inject(CurrentUserService);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private pending?: Subscription;
  readonly types = NotificationType;
  readonly dateTime = new Intl.DateTimeFormat('bs-BA', {
    day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit',
    timeZone: 'Europe/Sarajevo', hourCycle: 'h23'
  });
  override request = new BasePagedQuery();
  readingId: number | null = null;
  actionError = '';

  ngOnInit(): void {
    this.initList();
    interval(this.api.pollInterval).pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      if (!this.isLoading && !this.readingId) this.loadPagedData();
    });
  }

  protected loadPagedData(): void {
    this.pending?.unsubscribe();
    this.startLoading();
    this.pending = this.api.list(this.paging).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: page => {
        this.stopLoading();
        this.handlePageResult(page);
      },
      error: () => this.stopLoading('Obavijesti nije moguće učitati. Pokušajte ponovo.')
    });
  }

  refresh(): void {
    this.api.refreshCount();
    this.loadPagedData();
  }

  read(item: NotificationDto, open = false): void {
    if (this.readingId) return;
    this.actionError = '';
    if (item.isRead) {
      if (open) this.navigate(item);
      return;
    }

    this.readingId = item.id;
    this.api.markAsRead(item.id).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.readingId = null)
    ).subscribe({
      next: () => {
        this.loadPagedData();
        if (open) this.navigate(item);
      },
      error: () => {
        this.actionError = 'Označavanje obavijesti nije potvrđeno.';
        this.refresh();
      }
    });
  }

  private navigate(item: NotificationDto): void {
    const area = this.auth.isOwner() ? '/admin' : '/client';
    if (item.vehicleId) {
      void this.router.navigate([area, 'vehicles'], { queryParams: { vehicleId: item.vehicleId } });
    } else if (item.transportOrderId) {
      const driver = this.auth.isDriver();
      const route = driver ? ['/client/driver-transports', item.transportOrderId] : [area, 'transport-orders'];
      void this.router.navigate(route, {
        queryParams: { orderId: driver ? null : item.transportOrderId, cmrId: item.cmrDocumentId }
      });
    }
  }

  formatDate(value: string): string {
    return this.dateTime.format(new Date(value));
  }
}
