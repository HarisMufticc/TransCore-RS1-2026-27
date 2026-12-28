import { AppValidators } from '../../core/forms/validators';
import { DialogHelperService } from '../shared/services/dialog-helper.service';
import { AuthFacadeService } from '../../core/services/auth/auth-facade.service';
import { ActivatedRoute } from '@angular/router';
import { DialogButton, DialogType } from '../shared/models/dialog-config.model';
import {
  Component,
  DestroyRef,
  ElementRef,
  ViewChild,
  inject,
  OnInit
} from '@angular/core';

import {
  FormBuilder,
  Validators
} from '@angular/forms';

import {
  takeUntilDestroyed
} from '@angular/core/rxjs-interop';

import {
  EMPTY, switchMap,
  Observable,
  Subscription,
  finalize, map
} from 'rxjs';

import {
  TransportOrdersApiService
} from '../../api-services/transport-orders/transport-orders-api.service';

import {
  TransportOrderStatus,
  ListTransportOrdersQueryDto,
  ListTransportOrdersRequest,
  GetTransportOrderByIdQueryDto,
  AssignTransportOrderCommand, CreateTransportOrderCommand, GeoCoordinate, CalculateTransportRouteQueryDto
} from '../../api-services/transport-orders/transport-orders-api.model';

import {
  ListClientsQueryDto
} from '../../api-services/clients/clients-api.model';

import {
  BaseListPagedComponent
} from '../../core/components/base-classes/base-list-paged-component';

import { applyServerErrors } from '../../core/forms/server-errors';

import {
  getErrorMessage
} from '../../core/interceptors/error-logging-interceptor.service';

import { ToasterService } from '../../core/services/toaster.service';

@Component({
  selector: 'app-transport-orders',
  standalone: false,
  templateUrl: './transport-orders.component.html',
  styleUrl: './transport-orders.component.scss'
})
export class TransportOrdersComponent
  extends BaseListPagedComponent<
    ListTransportOrdersQueryDto,
    ListTransportOrdersRequest
  >
  implements OnInit {

  private readonly dialogs = inject(DialogHelperService);
  readonly auth = inject(AuthFacadeService);
  isClosing = false;
  isCancelling = false;
  refreshingClosure = false;
  closureError = '';

  private readonly api = inject(TransportOrdersApiService);

  private readonly fb = inject(FormBuilder);

  private readonly toaster = inject(ToasterService);

  private readonly destroyRef = inject(DestroyRef);

  private listSubscription?: Subscription;
  private routeSubscription?: Subscription;
  private routeVersion = 0;
  loadingPoint: GeoCoordinate | null = null;
  unloadingPoint: GeoCoordinate | null = null;
  geometry: GeoCoordinate[] = [];
  routeResult: CalculateTransportRouteQueryDto | null = null;
  isRouteLoading = false;
  relationChanged = false;


  private readonly businessTimeZone = 'Europe/Sarajevo';

  private readonly dateFormatter = new Intl.DateTimeFormat(
    'en-GB',
    {
      timeZone: this.businessTimeZone,
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      hourCycle: 'h23'
    }
  );

  readonly displayedColumns = [
    'id',
    'clientName',
    'route',
    'plannedStartAtUtc',
    'routeDistanceKm',
    'agreedPrice',
    'status',
    'driver',
    'vehicle',
    'actions'
  ];

  readonly statuses = [
    { value: TransportOrderStatus.Draft, label: 'Nacrt' },
    { value: TransportOrderStatus.Planned, label: 'Planiran' },
    { value: TransportOrderStatus.Assigned, label: 'Dodijeljen' },
    { value: TransportOrderStatus.InProgress, label: 'U toku' },
    { value: TransportOrderStatus.Completed, label: 'Izvršen' },
    { value: TransportOrderStatus.Closed, label: 'Zatvoren' },
    { value: TransportOrderStatus.Cancelled, label: 'Otkazan' }
  ];

  readonly TransportOrderStatus = TransportOrderStatus;

  readonly filters = this.fb.group({
    search: this.fb.nonNullable.control(
      '',
      Validators.maxLength(200)
    ),

    clientId: this.fb.control<number | null>(null),

    status: this.fb.control<TransportOrderStatus | null>(null),

    plannedFrom: this.fb.nonNullable.control(''),

    plannedTo: this.fb.nonNullable.control('')
  });

  readonly form = this.fb.group({

    clientId: this.fb.control<number | null>(
      null,
      [Validators.required, Validators.min(1)]
    ),

    cargoDescription: this.fb.nonNullable.control(
      '',
      [
        Validators.required,
        Validators.maxLength(500),
        Validators.pattern(/\S/)
      ]
    ),

    loadingAddress: this.fb.nonNullable.control(
      '',
      [
        Validators.required,
        Validators.maxLength(250),
        Validators.pattern(/\S/)
      ]
    ),

    unloadingAddress: this.fb.nonNullable.control(
      '',
      [
        Validators.required,
        Validators.maxLength(250),
        Validators.pattern(/\S/)
      ]
    ),

    loadingLatitude: this.fb.control<number | null>(
      null,
      [Validators.min(-90), Validators.max(90)]
    ),

    loadingLongitude: this.fb.control<number | null>(
      null,
      [Validators.min(-180), Validators.max(180)]
    ),

    unloadingLatitude: this.fb.control<number | null>(
      null,
      [Validators.min(-90), Validators.max(90)]
    ),

    unloadingLongitude: this.fb.control<number | null>(
      null,
      [Validators.min(-180), Validators.max(180)]
    ),

    plannedStart: this.fb.nonNullable.control(
      '',
      Validators.required
    ),

    plannedEnd: this.fb.nonNullable.control(
      '',
      Validators.required
    ),

    agreedPrice: this.fb.nonNullable.control('', [Validators.required, AppValidators.money]),

    notes: this.fb.nonNullable.control(
      '',
      Validators.maxLength(500)
    )
  });

  selectedOrderId: number | null = null;

  selectedClient: ListClientsQueryDto | null = null;

  selectedFilterClient: ListClientsQueryDto | null = null;

  selectedOrder: GetTransportOrderByIdQueryDto | null = null;

  editorOpen = false;
  readonly steps = ['Klijent i teret', 'Relacija', 'Termini i cijena', 'Pregled i potvrda'];
  private readonly stepFields = [
    ['clientId', 'cargoDescription'],
    ['loadingAddress', 'unloadingAddress', 'loadingLatitude', 'loadingLongitude', 'unloadingLatitude', 'unloadingLongitude'],
    ['plannedStart', 'plannedEnd', 'agreedPrice', 'notes']
  ] as const;
  step = 0;
  preview: CreateTransportOrderCommand | null = null;

  get creating(): boolean {
    return !this.readOnly && this.selectedOrderId === null;
  }

  readOnly = false;

  isSaving = false;

  isLoadingDetails = false;

  formError: string | null = null;

  filterError: string | null = null;

  routeWarning: string | null = null;

  savedDistanceKm: number | null = null;

  filterClientResetKey = 0;

  assignmentOrder: GetTransportOrderByIdQueryDto | null = null;
  isPlanning = false;
  isAssigning = false;
  assignmentError: string | null = null;

  get isOrderActionBlocked(): boolean {
    return this.editorOpen || this.assignmentOrder !== null || this.isSaving ||
      this.isLoadingDetails || this.isPlanning || this.isAssigning || this.isCancelling;
  }

  canPlan(status: TransportOrderStatus): boolean { return status === TransportOrderStatus.Draft; }
  canAssign(status: TransportOrderStatus): boolean { return status === TransportOrderStatus.Planned; }

  canCancel(status: TransportOrderStatus): boolean {
    return (this.auth.isOwner() || this.auth.isDispatcher()) &&
      (status === TransportOrderStatus.Draft || status === TransportOrderStatus.Planned ||
        status === TransportOrderStatus.Assigned);
  }

  cancelOrder(order: ListTransportOrdersQueryDto): void {
    if (!this.canCancel(order.status) || this.isCancelling || this.refreshingClosure ||
        (this.editorOpen ? !this.readOnly || this.selectedOrder !== order || this.closureError : this.isOrderActionBlocked)) return;

    this.isCancelling = true;
    this.dialogs.open({
      type: DialogType.QUESTION,
      title: 'Otkazivanje naloga',
      message: `Želite li otkazati nalog #${order.id}? Ovu odluku nije moguće poništiti.`,
      buttons: [
        { type: DialogButton.CANCEL, label: 'Odustani' },
        { type: DialogButton.YES, label: 'Potvrdi otkazivanje', color: 'primary' }
      ]
    }).pipe(
      switchMap(result => result?.button === DialogButton.YES ? this.api.cancel(order.id) : EMPTY),
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.isCancelling = false)
    ).subscribe({
      next: () => {
        this.toaster.success('Transportni nalog je otkazan.');
        this.refreshOrder(order.id);
      },
      error: error => {
        this.toaster.error(error.status === 0
          ? 'Odgovor servera nije primljen. Provjerite status naloga.'
          : getErrorMessage(error));
        this.refreshOrder(order.id);
      }
    });
  }

  closeOrder(order: GetTransportOrderByIdQueryDto): void {
    if (this.isClosing || this.refreshingClosure || this.closureError || this.selectedOrder !== order ||
        !(this.auth.isOwner() || this.auth.isDispatcher()) ||
        order.status !== TransportOrderStatus.Completed || !order.canClose) return;

    this.isClosing = true;
    this.dialogs.open({
      type: DialogType.QUESTION,
      title: 'Zatvaranje naloga',
      message: `Želite li trajno zatvoriti nalog #${order.id}? Nakon zatvaranja izmjene više neće biti moguće.`,
      buttons: [
        { type: DialogButton.CANCEL, label: 'Odustani' },
        { type: DialogButton.YES, label: 'Potvrdi zatvaranje', color: 'primary' }
      ]
    }).pipe(
      switchMap(result => result?.button === DialogButton.YES ? this.api.close(order.id) : EMPTY),
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.isClosing = false)
    ).subscribe({
      next: () => {
        this.toaster.success('Transportni nalog je zatvoren.');
        this.refreshOrder(order.id);
      },
      error: error => {
        this.toaster.error(error.status === 0
          ? 'Odgovor servera nije primljen. Provjerite status naloga.'
          : getErrorMessage(error));
        this.refreshOrder(order.id);
      }
    });
  }

  refreshOrder(id: number): void {
    if (this.refreshingClosure) return;
    this.loadPagedData();
    if (this.selectedOrder?.id !== id) return;
    this.refreshingClosure = true;
    this.closureError = '';
    this.api.getById(id).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.refreshingClosure = false)
    ).subscribe({
      next: details => this.selectedOrder = details,
      error: error => this.closureError = getErrorMessage(error)
    });
  }

  planOrder(order: ListTransportOrdersQueryDto): void {
    if (this.isOrderActionBlocked || !this.canPlan(order.status)) return;
    this.isPlanning = true;
    this.dialogs.open({
      type: DialogType.QUESTION,
      title: 'Planiranje naloga',
      message: 'Planirati nalog #' + order.id + '? Nakon planiranja nacrt se više ne može uređivati.',
      buttons: [
        { type: DialogButton.CANCEL, label: 'Odustani' },
        { type: DialogButton.YES, label: 'Planiraj', color: 'primary' }
      ]
    }).pipe(
      switchMap(result => result?.button === DialogButton.YES ? this.api.plan(order.id) : EMPTY),
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.isPlanning = false)
    ).subscribe({
      next: () => {
        this.isPlanning = false;
        this.toaster.success('Nalog je planiran.');
        this.loadPagedData();
        this.loadOrderDetails(order.id, true, true);
      },
      error: error => { this.toaster.error(getErrorMessage(error)); this.loadPagedData(); }
    });
  }

  openAssignment(order: ListTransportOrdersQueryDto): void {
    if (this.isOrderActionBlocked || !this.canAssign(order.status)) return;
    this.isLoadingDetails = true;
    this.assignmentError = null;
    this.api.getById(order.id).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.isLoadingDetails = false)
    ).subscribe({
      next: details => {
        if (!this.canAssign(details.status)) {
          this.toaster.error('Nalog više nije planiran. Lista je osvježena.');
          this.loadPagedData();
        } else this.assignmentOrder = details;
      },
      error: error => this.toaster.error(getErrorMessage(error))
    });
  }

  closeAssignment(): void {
    if (this.isAssigning || this.isLoadingDetails) return;
    this.assignmentOrder = null;
    this.assignmentError = null;
  }

  assignResources(payload: AssignTransportOrderCommand): void {
    if (!this.assignmentOrder || this.isAssigning || this.isLoadingDetails) return;
    const id = this.assignmentOrder.id;
    this.isAssigning = true;
    this.assignmentError = null;
    this.api.assign(id, payload).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.isAssigning = false)
    ).subscribe({
      next: () => {
        this.isAssigning = false;
        this.assignmentOrder = null;
        this.toaster.success('Resursi su dodijeljeni transportnom nalogu.');
        this.loadPagedData();
        // A failed read after a successful write must not look like an assignment failure.
        this.loadOrderDetails(id, true, true);
      },
      error: error => {
        this.assignmentError = getErrorMessage(error);
        this.loadPagedData();
        this.refreshAssignment(id);
      }
    });
  }

  private refreshAssignment(id: number): void {
    this.isLoadingDetails = true;
    this.api.getById(id).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.isLoadingDetails = false)
    ).subscribe({
      next: order => {
        if (!this.canAssign(order.status)) {
          this.assignmentOrder = null;
          this.toaster.error('Status naloga je promijenjen. Forma za dodjelu je zatvorena; provjerite listu.');
        } else this.assignmentOrder = order;
      },
      error: error => {
        if (error.status === 404) this.assignmentOrder = null;
        this.toaster.error('Stanje naloga nije ponovo učitano. Osvježite listu prije novog pokušaja.');
      }
    });
  }

  constructor() {
    super();
    this.request = new ListTransportOrdersRequest();
  }

  private readonly orderRoute = inject(ActivatedRoute);

  @ViewChild('editor', { read: ElementRef })
  set editor(element: ElementRef<HTMLElement> | undefined) {
    if (element && (this.creating || (this.readOnly && this.orderRoute.snapshot.queryParamMap.has('orderId')))) {
      element.nativeElement.scrollIntoView({ block: 'start' });
    }
  }

  ngOnInit(): void {
    this.initList();
    const orderId = Number(this.orderRoute.snapshot.queryParamMap.get('orderId'));
    if (Number.isSafeInteger(orderId) && orderId > 0) this.loadOrderDetails(orderId, true);
    for (const name of ['loadingLatitude', 'loadingLongitude', 'unloadingLatitude', 'unloadingLongitude'] as const) {
      this.form.controls[name].valueChanges.pipe(takeUntilDestroyed(this.destroyRef))
        .subscribe(() => { this.clearRoute(); this.syncPoints(); });
    }
    for (const name of ['loadingAddress', 'unloadingAddress'] as const) {
      this.form.controls[name].valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
        const patch = name === 'loadingAddress'
          ? { loadingLatitude: null, loadingLongitude: null }
          : { unloadingLatitude: null, unloadingLongitude: null };
        this.form.patchValue(patch, { emitEvent: false });
        this.clearRoute();
        this.syncPoints();
      });
    }
  }

  // List and pagination

  protected override loadPagedData(): void {

    this.listSubscription?.unsubscribe();

    this.startLoading();

    this.listSubscription = this.api.list(this.request)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({

        next: result => {
          this.stopLoading();
          this.handlePageResult(result);
        },

        error: error => {
          this.stopLoading(getErrorMessage(error));
        }
      });
  }

  // Filters

  onFilterClientSelected(
    client: ListClientsQueryDto | null
  ): void {

    this.selectedFilterClient = client;

    this.filters.controls.clientId.setValue(
      client?.id ?? null
    );
  }

  applyFilters(): void {

    this.filterError = null;

    if (this.filters.invalid) {
      this.filters.markAllAsTouched();
      return;
    }

    const value = this.filters.getRawValue();

    let fromUtc: string | null = null;
    let toUtc: string | null = null;

    try {

      if (value.plannedFrom) {
        fromUtc = this.localToUtc(
          `${value.plannedFrom}T00:00`
        );
      }

      if (value.plannedTo) {
        const nextDay = this.nextCalendarDate(value.plannedTo);

        toUtc = this.localToUtc(
          `${nextDay}T00:00`
        );
      }

      if (
        fromUtc !== null &&
        toUtc !== null &&
        fromUtc >= toUtc
      ) {
        this.filterError =
          'Završni datum ne može biti prije početnog.';

        return;
      }

    } catch {
      this.filterError = 'Vremenski raspon nije ispravan.';
      return;
    }

    this.request.search = value.search.trim() || null;

    this.request.clientId = value.clientId;

    this.request.status = value.status;

    this.request.plannedFromUtc = fromUtc;

    this.request.plannedToUtc = toUtc;

    this.request.paging.page = 1;

    this.loadPagedData();
  }

  resetFilters(): void {

    this.filters.reset();

    this.selectedFilterClient = null;

    this.filterClientResetKey++;

    this.filterError = null;

    this.applyFilters();
  }

  // Client selection

  onClientSelected(
    client: ListClientsQueryDto | null
  ): void {

    if (this.readOnly || this.isSaving) {
      return;
    }

    this.selectedClient = client;

    this.form.controls.clientId.setValue(
      client?.id ?? null
    );

    this.form.controls.clientId.markAsTouched();
  }

  // Editor lifecycle

  openCreate(): void {

    if (
      this.isOrderActionBlocked
    ) {
      return;
    }

    this.resetEditor();

    this.editorOpen = true;
  }

  openEdit(order: ListTransportOrdersQueryDto): void {

    if (order.status !== TransportOrderStatus.Draft) {

      this.toaster.error(
        'Moguće je uređivati samo naloge u statusu nacrta.'
      );

      return;
    }

    this.loadOrderDetails(order.id, false);
  }

  openDetails(order: ListTransportOrdersQueryDto): void {

    this.loadOrderDetails(order.id, true);
  }

  private loadOrderDetails(
    id: number,
    readOnly: boolean,
    afterSave = false
  ): void {

    if (
      this.isOrderActionBlocked
    ) {
      return;
    }

    this.resetEditor();

    this.isLoadingDetails = true;

    this.api.getById(id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.isLoadingDetails = false)
      )
      .subscribe({

        next: details => {

          if (
            !readOnly &&
            details.status !== TransportOrderStatus.Draft
          ) {
            this.toaster.error(
              'Nalog više nije u statusu nacrta.'
            );

            this.loadPagedData();
            return;
          }

          this.selectedOrderId = details.id;

          this.selectedOrder = details;

          this.readOnly = readOnly;

          this.savedDistanceKm = details.routeDistanceKm;

          // Reconstruct the existing client selection.
          this.selectedClient = {
            id: details.clientId,
            name: details.clientName,
            taxNumber: null,
            contactPerson: null,
            email: null,
            phoneNumber: null,
            city: null,
            country: null
          };

          this.form.reset({

            clientId: details.clientId,

            cargoDescription: details.cargoDescription,

            loadingAddress: details.loadingAddress,
            unloadingAddress: details.unloadingAddress,

            loadingLatitude: details.loadingLatitude,
            loadingLongitude: details.loadingLongitude,

            unloadingLatitude: details.unloadingLatitude,
            unloadingLongitude: details.unloadingLongitude,

            plannedStart: this.utcToLocal(
              details.plannedStartAtUtc
            ),

            plannedEnd: this.utcToLocal(
              details.plannedEndAtUtc
            ),

            agreedPrice: String(details.agreedPrice),

            notes: details.notes ?? ''
          }, { emitEvent: false });
          this.syncPoints();

          if (this.readOnly) {
            this.form.disable({ emitEvent: false });
          }

          this.editorOpen = true;
          if (afterSave && details.routeDistanceKm === null) {
            this.routeWarning = 'Nalog je sačuvan bez cestovne udaljenosti. Provjerite markere; možete ponovo izračunati rutu.';
          }
          if (this.loadingPoint && this.unloadingPoint) this.calculateRoute();
        },

        error: error => {
          this.toaster.error(afterSave
            ? 'Nalog je sačuvan, ali detalji nisu ponovo učitani. Osvježite listu i otvorite nalog.'
            : getErrorMessage(error));
        }
      });
  }

  closeEditor(): void {

    if (this.isSaving || this.isLoadingDetails || this.isClosing || this.isCancelling || this.refreshingClosure) {
      return;
    }

    this.editorOpen = false;

    this.resetEditor();
  }

  private resetEditor(): void {
    this.step = 0;
    this.preview = null;
    this.closureError = '';

    this.form.enable({ emitEvent: false });

    this.form.reset(undefined, { emitEvent: false });
    this.clearRoute(false);
    this.relationChanged = false;
    this.syncPoints();

    this.selectedOrderId = null;

    this.selectedOrder = null;

    this.selectedClient = null;

    this.readOnly = false;

    this.formError = null;

    this.routeWarning = null;

    this.savedDistanceKm = null;
  }

  previousStep(): void {
    if (this.step === 0 || this.isSaving) return;
    this.preview = null;
    this.formError = null;
    this.step--;
  }

  nextStep(): void {
    if (!this.creating || this.isSaving || this.step >= this.stepFields.length) return;
    this.formError = null;
    const fields = this.stepFields[this.step];
    fields.forEach(name => this.form.controls[name].markAsTouched());
    if (fields.some(name => this.form.controls[name].invalid)) return;
    if (this.step === 1 && !this.validCoordinates()) return;
    if (this.step === 2) {
      this.preview = this.prepareOrder() ?? null;
      if (!this.preview) return;
    }
    this.step++;
  }

  private validCoordinates(): boolean {
    const value = this.form.getRawValue();

    if (
      (value.loadingLatitude === null) !==
      (value.loadingLongitude === null)
    ) {
      this.formError =
        'Potrebne su obje koordinate mjesta utovara.';

      return false;
    }

    if (
      (value.unloadingLatitude === null) !==
      (value.unloadingLongitude === null)
    ) {
      this.formError =
        'Potrebne su obje koordinate mjesta istovara.';

      return false;
    }
    return true;
  }

  private prepareOrder(): CreateTransportOrderCommand | undefined {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const value = this.form.getRawValue();
    if (value.clientId === null || !value.agreedPrice || !this.validCoordinates()) return;

    let plannedStartAtUtc: string;
    let plannedEndAtUtc: string;

    try {

      const original = this.selectedOrder;

      plannedStartAtUtc =
        original &&
        value.plannedStart === this.utcToLocal(
          original.plannedStartAtUtc
        )
          ? original.plannedStartAtUtc
          : this.localToUtc(value.plannedStart);

      plannedEndAtUtc =
        original &&
        value.plannedEnd === this.utcToLocal(
          original.plannedEndAtUtc
        )
          ? original.plannedEndAtUtc
          : this.localToUtc(value.plannedEnd);

    } catch {

      this.formError =
        'Odabrani termin nije ispravan ili je dvosmislen zbog promjene sata.';

      return;
    }

    if (
      Date.parse(plannedEndAtUtc) <=
      Date.parse(plannedStartAtUtc)
    ) {
      this.formError =
        'Planirani završetak mora biti nakon početka.';

      return;
    }

    return {

      clientId: value.clientId,

      cargoDescription: value.cargoDescription.trim(),

      loadingAddress: value.loadingAddress.trim(),

      unloadingAddress: value.unloadingAddress.trim(),

      loadingLatitude: value.loadingLatitude,
      loadingLongitude: value.loadingLongitude,

      unloadingLatitude: value.unloadingLatitude,
      unloadingLongitude: value.unloadingLongitude,

      plannedStartAtUtc,
      plannedEndAtUtc,

      agreedPrice: Number(value.agreedPrice.replace(',', '.')),

      notes: value.notes.trim() || null
    };
  }

  save(): void {
    if (!this.editorOpen || this.readOnly || this.isSaving || this.isLoadingDetails) return;
    if (this.creating && (this.step !== 3 || !this.preview)) return;
    this.formError = null;
    this.routeWarning = null;
    const payload = this.prepareOrder();
    if (!payload) return;
    const isEdit = this.selectedOrderId !== null;

    const request: Observable<{ id: number }> =
      this.selectedOrderId !== null
        ? this.api.update(this.selectedOrderId, payload).pipe(map(() => ({ id: this.selectedOrderId! })))
        : this.api.create(payload);

    this.isSaving = true;
    this.cancelRoute();
    this.form.disable({ emitEvent: false });

    request
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({

        next: result => {

          this.isSaving = false;

          this.closeEditor();

          this.toaster.success(
            isEdit
              ? 'Transportni nalog je uspješno izmijenjen.'
              : 'Transportni nalog je uspješno kreiran.'
          );

          this.loadPagedData();
          this.loadOrderDetails(result.id, true, true);
        },

        error: error => {

          this.isSaving = false;
          this.form.enable({ emitEvent: false });

          this.formError = applyServerErrors(
            this.form,
            error
          );
          for (const field of error.error?.errors ?? []) {
            const name = field.field === 'plannedStartAtUtc' ? 'plannedStart'
              : field.field === 'plannedEndAtUtc' ? 'plannedEnd' : null;
            if (name) {
              this.form.controls[name].setErrors({ server: field.message });
              this.form.controls[name].markAsTouched();
            }
          }
          if (this.creating) {
            const invalidStep = this.stepFields.findIndex(fields =>
              fields.some(name => this.form.controls[name].invalid));
            if (invalidStep >= 0) {
              this.preview = null;
              this.step = invalidStep;
            }
          }
        }
      });
  }

  // Route previews never overwrite the persisted distance.
  private cancelRoute(): void {
    this.routeVersion++;
    this.routeSubscription?.unsubscribe();
    this.isRouteLoading = false;
  }

  private clearRoute(changed = true): void {
    this.cancelRoute();
    this.geometry = [];
    this.routeResult = null;
    this.routeWarning = null;
    if (changed) this.relationChanged = true;
  }

  private syncPoints(): void {
    const value = this.form.getRawValue();
    const point = (latitude: number | null, longitude: number | null): GeoCoordinate | null =>
      latitude !== null && longitude !== null && Number.isFinite(latitude) && Number.isFinite(longitude)
        && Math.abs(latitude) <= 90 && Math.abs(longitude) <= 180 ? { latitude, longitude } : null;
    this.loadingPoint = point(value.loadingLatitude, value.loadingLongitude);
    this.unloadingPoint = point(value.unloadingLatitude, value.unloadingLongitude);
  }

  onPointChange(type: 'loading' | 'unloading', point: GeoCoordinate | null): void {
    if (this.readOnly || this.isSaving) return;
    this.form.patchValue(type === 'loading'
      ? { loadingLatitude: point?.latitude ?? null, loadingLongitude: point?.longitude ?? null }
      : { unloadingLatitude: point?.latitude ?? null, unloadingLongitude: point?.longitude ?? null },
      { emitEvent: false });
    this.form.markAsDirty();
    this.clearRoute();
    this.syncPoints();
  }

  calculateRoute(): void {
    if (this.isSaving || !this.editorOpen || !this.loadingPoint || !this.unloadingPoint) return;
    this.cancelRoute();
    const version = this.routeVersion;
    this.isRouteLoading = true;
    this.routeResult = null;
    this.geometry = [];
    this.routeSubscription = this.api.calculateRoute({
      loadingLatitude: this.loadingPoint.latitude, loadingLongitude: this.loadingPoint.longitude,
      unloadingLatitude: this.unloadingPoint.latitude, unloadingLongitude: this.unloadingPoint.longitude
    }).pipe(takeUntilDestroyed(this.destroyRef),
      finalize(() => { if (version === this.routeVersion) this.isRouteLoading = false; }))
      .subscribe({
        next: result => {
          if (version !== this.routeVersion || !this.editorOpen) return;
          this.routeResult = result;
          this.geometry = result.geometry;
        },
        error: error => {
          if (version !== this.routeVersion) return;
          this.routeWarning = getErrorMessage(error) + ' Nacrt možete sačuvati bez izračunate udaljenosti.';
        }
      });
  }

  // Status presentation

  getStatusLabel(status: TransportOrderStatus): string {

    return this.statuses.find(
      item => item.value === status
    )?.label ?? 'Nepoznat status';
  }

  canEdit(status: TransportOrderStatus): boolean {

    return status === TransportOrderStatus.Draft;
  }

  // Business time zone

  private utcToLocal(value: string): string {

    const date = new Date(value);

    const parts = this.dateFormatter.formatToParts(date);

    const get = (type: string): string =>
      parts.find(part => part.type === type)?.value ?? '';

    return `${get('year').padStart(4, '0')}-${get('month')}-${get('day')}` +
      `T${get('hour')}:${get('minute')}`;
  }

  private localToUtc(value: string): string {

    if (!/^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}$/.test(value)) {
      throw new Error('Invalid local date.');
    }

    const base = Date.parse(`${value}:00Z`);

    if (!Number.isFinite(base)) {
      throw new Error('Invalid local date.');
    }

    // Europe/Sarajevo uses UTC+1 or UTC+2 for modern dates.
    const possibleOffsets = [60, 120];

    const matchingDates = possibleOffsets
      .map(offset => new Date(
        base - offset * 60_000
      ))
      .filter(date =>
        this.utcToLocal(date.toISOString()) === value
      );

    if (matchingDates.length !== 1) {

      throw new Error(
        'Nonexistent or ambiguous business date.'
      );
    }

    return matchingDates[0].toISOString();
  }

  private nextCalendarDate(value: string): string {

    const date = new Date(`${value}T00:00:00Z`);

    if (
      !Number.isFinite(date.getTime()) ||
      date.toISOString().slice(0, 10) !== value
    ) {
      throw new Error('Invalid calendar date.');
    }

    date.setUTCDate(date.getUTCDate() + 1);

    return date.toISOString().slice(0, 10);
  }

  formatBusinessDate(value: string): string {
    const [date, time] = this.utcToLocal(value).split('T');
    const [year, month, day] = date.split('-');
    return `${day}.${month}.${year}. ${time}`;
  }
}
