import { AppValidators } from '../../../../core/forms/validators';
import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { CompanySettingsDto, ThemeType } from '../../../../api-services/settings/settings-api.model';
import { SettingsApiService } from '../../../../api-services/settings/settings-api.service';
import { CurrentUserService } from '../../../../core/services/auth/current-user.service';
import { ThemeService } from '../../../../core/services/theme.service';
import { applyServerErrors } from '../../../../core/forms/server-errors';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

@Component({
  selector: 'app-settings',
  standalone: false,
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.scss'
})
export class SettingsComponent implements OnInit {
  private readonly api = inject(SettingsApiService);
  private readonly destroyRef = inject(DestroyRef);
  readonly auth = inject(CurrentUserService);
  readonly theme = inject(ThemeService);
  readonly types = ThemeType;
  readonly form = inject(FormBuilder).nonNullable.group({
    name: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(150)]],
    address: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)]],
    phoneNumber: ['', [Validators.required, AppValidators.nonBlank, Validators.maxLength(30),
      AppValidators.phone]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(200)]]
  });

  company?: CompanySettingsDto;
  loading = false;
  saving = false;
  error = '';
  saved = false;

  ngOnInit(): void {
    this.theme.message.set('');
    this.loadCompany();
  }

  loadCompany(): void {
    if (this.loading) return;
    this.loading = true;
    this.error = '';
    this.api.getCompany().pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.loading = false)
    ).subscribe({
      next: company => {
        this.company = company;
        this.form.reset(company);
      },
      error: error => this.error = getErrorMessage(error)
    });
  }

  saveCompany(): void {
    if (!this.auth.isOwner() || this.saving || this.form.invalid || !this.company) return;
    const value = this.form.getRawValue();
    const company = {
      name: value.name.trim(), address: value.address.trim(),
      phoneNumber: value.phoneNumber.trim(), email: value.email.trim()
    };
    this.error = '';
    this.saved = false;
    this.saving = true;
    this.api.updateCompany(company).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.saving = false)
    ).subscribe({
      next: () => {
        this.company = company;
        this.form.reset(company);
        this.saved = true;
      },
      error: error => this.error = applyServerErrors(this.form, error)
    });
  }
}
