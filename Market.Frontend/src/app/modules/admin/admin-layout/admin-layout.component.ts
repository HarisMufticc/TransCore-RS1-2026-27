import { USER_ROLE_LABELS } from '../../../core/services/auth/user-role';
import { Component, inject } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { BreakpointObserver } from '@angular/cdk/layout';
import { NotificationsApiService } from '../../../api-services/notifications/notifications-api.service';
import { AuthFacadeService } from '../../../core/services/auth/auth-facade.service';

@Component({
  selector: 'app-admin-layout',
  standalone: false,
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.scss'
})
export class AdminLayoutComponent {
  readonly unreadCount$ = inject(NotificationsApiService).unreadCount$;
  readonly narrow$ = inject(BreakpointObserver).observe('(max-width: 768px)');
  private translate = inject(TranslateService);
  auth = inject(AuthFacadeService);

  readonly roleLabels = USER_ROLE_LABELS;
  currentLang: string;

  languages = [
    { code: 'bs', name: 'Bosanski', flag: '🇧🇦' },
    { code: 'en', name: 'English', flag: '🇬🇧' }
  ];

  constructor() {
    this.currentLang = this.translate.currentLang || 'bs';
  }

  switchLanguage(langCode: string): void {
    this.currentLang = langCode;
    this.translate.use(langCode);
    localStorage.setItem('language', langCode);
  }

  getCurrentLanguage() {
    return this.languages.find(lang => lang.code === this.currentLang);
  }
}
