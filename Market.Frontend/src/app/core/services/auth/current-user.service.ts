import { Injectable, inject, computed } from '@angular/core';
import { AuthFacadeService } from './auth-facade.service';
import { UserRole } from './user-role';

@Injectable({ providedIn: 'root' })
export class CurrentUserService {
  private auth = inject(AuthFacadeService);
  currentUser = this.auth.currentUser;
  isAuthenticated = computed(() => this.auth.isAuthenticated());
  isOwner = computed(() => this.auth.isOwner());
  isDispatcher = computed(() => this.auth.isDispatcher());
  isDriver = computed(() => this.auth.isDriver());

  get snapshot() { return this.auth.currentUser(); }

  getDefaultRoute(): string {
    const user = this.snapshot;
    if (!user) return '/auth/login';
    return user.role === UserRole.Owner ? '/admin' : '/client';
  }
}
