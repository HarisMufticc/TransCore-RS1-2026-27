import {
  booleanAttribute, Component, DestroyRef, EventEmitter, inject,
  Input, OnChanges, Output, SimpleChanges
} from '@angular/core';
import { FormControl } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { catchError, EMPTY, finalize, Subject, switchMap, timer } from 'rxjs';

import { ClientsApiService } from '../../../../api-services/clients/clients-api.service';
import {
  ListClientsQueryDto, ListClientsRequest
} from '../../../../api-services/clients/clients-api.model';

@Component({
  selector: 'app-client-autocomplete',
  standalone: false,
  templateUrl: './client-autocomplete.component.html',
  styleUrl: './client-autocomplete.component.scss'
})
export class ClientAutocompleteComponent implements OnChanges {
  @Input() label = 'Klijent';
  @Input() resetKey = 0;
  @Input({ transform: booleanAttribute }) required = false;
  @Input({ transform: booleanAttribute }) disabled = false;
  @Input() selectedClient: ListClientsQueryDto | null = null;
  @Output() readonly clientChange = new EventEmitter<ListClientsQueryDto | null>();

  private readonly api = inject(ClientsApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly searches = new Subject<string | null>();
  private selection: ListClientsQueryDto | null = null;

  readonly control = new FormControl<string | ListClientsQueryDto>('', {
    nonNullable: true,
    validators: control => this.required && typeof control.value === 'string'
      ? { selectionRequired: true }
      : null
  });

  clients: ListClientsQueryDto[] = [];
  isLoading = false;
  hasSearched = false;
  hasMoreResults = false;
  errorMessage: string | null = null;

  constructor() {
    this.searches.pipe(
      // Cancel the previous request immediately, including during the debounce delay.
      switchMap(search => {
        this.clients = [];
        this.hasSearched = false;
        this.hasMoreResults = false;
        this.errorMessage = null;
        this.isLoading = false;
        if (search === null || this.disabled) return EMPTY;

        const request = new ListClientsRequest();
        request.search = search.trim() || null;
        request.paging.page = 1;
        request.paging.pageSize = 10;
        this.isLoading = true;

        return timer(300).pipe(
          switchMap(() => this.api.list(request)),
          catchError(() => {
            this.errorMessage = 'Pretraga klijenata nije uspjela. Pokušajte ponovo.';
            return EMPTY;
          }),
          finalize(() => this.isLoading = false)
        );
      }),
      takeUntilDestroyed(this.destroyRef)
    ).subscribe(result => {
      this.clients = result.items.slice(0, 10);
      this.hasMoreResults = result.totalItems > this.clients.length || result.totalPages > 1;
      this.hasSearched = true;
    });

    this.control.valueChanges.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(value => {
      if (typeof value === 'string') {
        const hadSelection = this.selection !== null;
        this.selection = null;
        this.searches.next(value);
        // Text alone is not a client selection; invalidate the parent's ID immediately.
        if (hadSelection) this.clientChange.emit(null);
      } else {
        this.selection = value;
        this.searches.next(null);
        this.clientChange.emit(value);
      }
    });
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['selectedClient']) {
      this.selection = this.selectedClient;
      // A parent echoing null after typing must not erase the active search text.
      if (this.selectedClient !== null || typeof this.control.value !== 'string') {
        this.control.setValue(this.selectedClient ?? '', { emitEvent: false });
        this.searches.next(null);
      }
    }

    if (changes['resetKey'] && !changes['resetKey'].firstChange) {
      this.selection = this.selectedClient;
      this.control.reset(this.selectedClient ?? '', { emitEvent: false });
      this.searches.next(null);
    }
    if (changes['disabled']) {
      if (this.disabled) {
        this.control.disable({ emitEvent: false });
        this.searches.next(null);
      } else {
        this.control.enable({ emitEvent: false });
      }
    }
    this.control.updateValueAndValidity({ emitEvent: false });
  }

  readonly displayClient = (value: ListClientsQueryDto | string | null): string =>
    typeof value === 'string' ? value : value?.name ?? '';

  searchOnFocus(): void {
    if (!this.disabled && typeof this.control.value === 'string') {
      this.searches.next(this.control.value);
    }
  }

  clear(): void {
    if (this.disabled) return;
    this.control.setValue('');
    this.control.markAsTouched();
  }
}
