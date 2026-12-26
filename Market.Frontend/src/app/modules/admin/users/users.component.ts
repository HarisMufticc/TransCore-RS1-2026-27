import { Component, DestroyRef, inject, OnInit } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { Observable, Subscription, filter, switchMap, tap } from 'rxjs';
import { UsersApiService } from '../../../api-services/users/users-api.service';
import { ListUsersQueryDto, ListUsersRequest, ListLinkableDriversQueryDto, UpdateUserCommand } from '../../../api-services/users/users-api.model';
import { BaseListPagedComponent } from '../../../core/components/base-classes/base-list-paged-component';
import { applyServerErrors } from '../../../core/forms/server-errors';
import { AppValidators } from '../../../core/forms/validators';
import { getErrorMessage } from '../../../core/interceptors/error-logging-interceptor.service';
import { UserRole, USER_ROLE_LABELS } from '../../../core/services/auth/user-role';
import { ToasterService } from '../../../core/services/toaster.service';
import { DialogHelperService } from '../../shared/services/dialog-helper.service';
import { DialogButton, DialogType } from '../../shared/models/dialog-config.model';
import { USER_CONSTRAINTS } from '../../account/user-constraints';

@Component({
  selector: 'app-users',
  standalone: false,
  templateUrl: './users.component.html',
  styleUrl: './users.component.scss'
})
export class UsersComponent extends BaseListPagedComponent<ListUsersQueryDto, ListUsersRequest> implements OnInit {
  private api = inject(UsersApiService);
  private fb = inject(FormBuilder);
  private destroyRef = inject(DestroyRef);
  private dialogs = inject(DialogHelperService);
  private toaster = inject(ToasterService);
  private listSubscription?: Subscription;
  private driversSubscription?: Subscription;

  readonly roles = UserRole;
  readonly roleLabels = USER_ROLE_LABELS;
  readonly employeeRoles = [UserRole.Dispatcher, UserRole.Driver];
  readonly displayedColumns = ['name', 'email', 'role', 'enabled', 'driver', 'actions'];
  readonly filters = this.fb.group({
    search: ['', Validators.maxLength(200)],
    role: new FormControl<UserRole | null>(null),
    isEnabled: new FormControl<boolean | null>(null)
  });
  readonly form = this.fb.nonNullable.group({
    firstname: ['', [Validators.required, AppValidators.nonBlank, Validators.maxLength(USER_CONSTRAINTS.firstnameMaxLength)]],
    lastname: ['', [Validators.required, AppValidators.nonBlank, Validators.maxLength(USER_CONSTRAINTS.lastnameMaxLength)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(USER_CONSTRAINTS.emailMaxLength)]],
    address: ['', Validators.maxLength(USER_CONSTRAINTS.addressMaxLength)],
    city: ['', Validators.maxLength(USER_CONSTRAINTS.cityMaxLength)],
    password: ['', [Validators.required, AppValidators.password]],
    role: [UserRole.Dispatcher, Validators.required]
  });
  readonly roleForm = this.fb.nonNullable.group({ role: [UserRole.Dispatcher, Validators.required] });
  readonly driverForm = this.fb.group({ driverId: new FormControl<number | null>(null) });

  selectedUser: ListUsersQueryDto | null = null;
  editorOpen = false;
  isSaving = false;
  isLoadingDrivers = false;
  formError: string | null = null;
  actionError: string | null = null;
  driverError: string | null = null;
  drivers: ListLinkableDriversQueryDto[] = [];

  constructor() {
    super();
    this.request = new ListUsersRequest();
  }

  ngOnInit(): void { this.initList(); }

  protected loadPagedData(): void {
    this.listSubscription?.unsubscribe();
    this.startLoading();
    this.listSubscription = this.api.list(this.request).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => { this.stopLoading(); this.handlePageResult(result); },
      error: error => this.stopLoading(getErrorMessage(error))
    });
  }

  applyFilters(): void {
    if (this.filters.invalid) { this.filters.markAllAsTouched(); return; }
    const value = this.filters.getRawValue();
    this.request.search = value.search?.trim() || null;
    this.request.role = value.role;
    this.request.isEnabled = value.isEnabled;
    this.request.paging.page = 1;
    this.loadPagedData();
  }

  roleLabel(role: UserRole): string { return this.roleLabels[role] ?? 'Nepoznata uloga'; }

  canManage(user: ListUsersQueryDto): boolean {
    return this.employeeRoles.includes(user.role);
  }

  openEditor(user: ListUsersQueryDto | null = null): void {
    if (this.isSaving || (user && !this.canManage(user))) return;
    this.selectedUser = user;
    this.form.reset({ firstname: user?.firstname ?? '', lastname: user?.lastname ?? '',
      email: user?.email ?? '', address: user?.address ?? '', city: user?.city ?? '',
      password: '', role: user?.role ?? UserRole.Dispatcher });
    if (user) { this.form.controls.password.disable(); this.form.controls.role.disable(); }
    else { this.form.controls.password.enable(); this.form.controls.role.enable(); }
    this.roleForm.reset({ role: user?.role ?? UserRole.Dispatcher });
    this.driverForm.reset({ driverId: user?.driverId ?? null });
    this.formError = this.actionError = this.driverError = null;
    this.editorOpen = true;
    this.driversSubscription?.unsubscribe();
    this.drivers = [];
    this.isLoadingDrivers = false;
    if (user?.role === UserRole.Driver) this.loadDrivers();
  }

  closeEditor(): void {
    if (this.isSaving) return;
    this.editorOpen = false;
    this.selectedUser = null;
    this.form.controls.password.reset();
  }

  save(): void {
    if (this.form.invalid || this.isSaving) { this.form.markAllAsTouched(); return; }
    const value = this.form.getRawValue();
    const details: UpdateUserCommand = { firstname: value.firstname.trim(), lastname: value.lastname.trim(),
      email: value.email.trim(), address: value.address.trim() || null, city: value.city.trim() || null };
    const request: Observable<unknown> = this.selectedUser
      ? this.api.update(this.selectedUser.id, details)
      : this.api.create({ ...details, password: value.password, role: value.role });
    this.isSaving = true;
    this.formError = null;
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.saved('Korisnički račun je sačuvan.'),
      error: error => { this.isSaving = false; this.formError = applyServerErrors(this.form, error); }
    });
  }

  changeRole(): void {
    const user = this.selectedUser;
    if (!user || this.roleForm.invalid || !this.canManage(user)) return;
    const role = this.roleForm.getRawValue().role;
    if (role === user.role) return;
    this.confirmAction('Promjena uloge',
      'Promjena uloge odjavljuje korisnika. Prelazak na dispečera uklanja vezu s vozačkim profilom ako nema nezavršenih naloga.',
      () => this.api.changeRole(user.id, role), this.roleForm);
  }

  setEnabled(user: ListUsersQueryDto): void {
    if (!this.canManage(user)) return;
    this.confirmAction(user.isEnabled ? 'Deaktivacija računa' : 'Aktivacija računa',
      'Potvrditi promjenu statusa računa ' + user.email + '? Postojeće sesije bit će opozvane.',
      () => this.api.setEnabled(user.id, !user.isEnabled));
  }

  linkDriver(): void {
    const user = this.selectedUser;
    if (!user || user.role !== UserRole.Driver || this.isLoadingDrivers || this.driverError) return;
    const driverId = this.driverForm.getRawValue().driverId;
    if (driverId === user.driverId) return;
    this.confirmAction('Veza s vozačkim profilom',
      driverId === null ? 'Odvojiti profil vozača? Nezavršeni nalozi mogu spriječiti odvajanje.'
        : 'Povezati odabrani profil? Korisnik će biti odjavljen sa postojećih sesija.',
      () => this.api.linkDriver(user.id, driverId), this.driverForm);
  }

  private loadDrivers(): void {
    this.isLoadingDrivers = true;
    this.driverError = null;
    this.driversSubscription = this.api.listLinkableDrivers().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: drivers => { this.drivers = drivers; this.isLoadingDrivers = false; },
      error: error => { this.driverError = getErrorMessage(error); this.isLoadingDrivers = false; }
    });
  }

  private confirmAction(title: string, message: string, action: () => Observable<void>, form?: FormGroup): void {
    if (this.isSaving) return;
    this.isSaving = true;
    this.actionError = null;
    this.dialogs.open({ type: DialogType.WARNING, title, message,
      buttons: [{ type: DialogButton.NO }, { type: DialogButton.YES, color: 'primary' }] })
      .pipe(tap(result => { if (result?.button !== DialogButton.YES) this.isSaving = false; }),
        filter(result => result?.button === DialogButton.YES), switchMap(() => action()),
        takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.saved('Izmjena je sačuvana.'),
        error: error => {
          this.isSaving = false;
          this.actionError = form ? applyServerErrors(form, error) : getErrorMessage(error);
          this.toaster.error(this.actionError);
        }
      });
  }

  private saved(message: string): void {
    this.isSaving = false;
    this.closeEditor();
    this.toaster.success(message);
    this.loadPagedData();
  }
}
