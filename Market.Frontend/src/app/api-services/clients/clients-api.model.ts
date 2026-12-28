import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export interface ListClientsQueryDto {
  id: number;
  name: string;
  taxNumber: string | null;
  contactPerson: string | null;
  email: string | null;
  phoneNumber: string | null;
  city: string | null;
  country: string | null;
}

export class ListClientsRequest extends BasePagedQuery {
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
  search: string | null = null;
  city: string | null = null;
  country: string | null = null;
}

export type ListClientsResponse = PageResult<ListClientsQueryDto>;

export interface GetClientByIdQueryDto
  extends ListClientsQueryDto {
  address: string | null;
}

export interface CreateClientCommand {
  name: string;
  taxNumber: string | null;
  contactPerson: string | null;
  email: string | null;
  phoneNumber: string | null;
  address: string | null;
  city: string | null;
  country: string | null;
}

export interface UpdateClientCommand
  extends CreateClientCommand {}
