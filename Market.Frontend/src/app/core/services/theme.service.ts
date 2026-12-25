import { DOCUMENT } from '@angular/common';
import { computed, effect, inject, Injectable, signal, untracked } from '@angular/core';
import { Subscription } from 'rxjs';
import { ThemeType } from '../../api-services/settings/settings-api.model';
import { SettingsApiService } from '../../api-services/settings/settings-api.service';
import { CurrentUserService } from './auth/current-user.service';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly api = inject(SettingsApiService);
  private readonly root = inject(DOCUMENT).documentElement;
  private readonly auth = inject(CurrentUserService);
  private readonly userId = computed(() => this.auth.currentUser()?.userId);
  private request?: Subscription;
  readonly current = signal(ThemeType.Light);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly message = signal('');

  constructor() {
    effect(onCleanup => {
      const id = this.userId();
      onCleanup(() => this.request?.unsubscribe());
      this.current.set(ThemeType.Light);
      this.busy.set(false);
      this.message.set('');
      this.error.set('');
      if (id) untracked(() => this.load());
    });

    effect(() => this.root.classList.toggle('dark-theme', this.current() === ThemeType.Dark));
  }

  load(): void {
    if (!this.userId() || this.busy()) return;
    this.busy.set(true);
    this.error.set('');
    this.message.set('');
    this.request = this.api.getTheme().subscribe({
      next: result => {
        this.current.set(result.theme);
        this.busy.set(false);
      },
      error: () => {
        this.error.set('Učitavanje teme nije uspjelo.');
        this.busy.set(false);
      }
    });
  }

  save(theme: ThemeType, reset = false): void {
    if (!this.userId() || this.busy()) return;
    this.busy.set(true);
    this.error.set('');
    this.message.set('');
    const operation = reset ? this.api.resetTheme() : this.api.updateTheme(theme);
    this.request = operation.subscribe({
      next: () => {
        this.current.set(reset ? ThemeType.Light : theme);
        this.message.set(reset ? 'Vraćena je svijetla tema.' : 'Tema je sačuvana.');
        this.busy.set(false);
      },
      error: () => {
        this.error.set('Čuvanje teme nije potvrđeno. Ponovo učitajte postavku.');
        this.busy.set(false);
      }
    });
  }
}
