import { UserRole } from '../../core/services/auth/user-role';
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export interface ListUsersQueryDto {
  id: number;
  firstname: string;
  lastname: string;
  email: string;
  address: string | null;
  city: string | null;
  role: UserRole;
  isEnabled: boolean;
  driverId: number | null;
  createdAtUtc: string;
}

export class ListUsersRequest extends BasePagedQuery {
  search: string | null = null;
  role: UserRole | null = null;
  isEnabled: boolean | null = null;
}

export type ListUsersResponse = PageResult<ListUsersQueryDto>;

export interface UpdateUserCommand {
  firstname: string;
  lastname: string;
  email: string;
  address: string | null;
  city: string | null;
}

export interface CreateUserCommand extends UpdateUserCommand {
  password: string;
  role: UserRole;
}

export interface ListLinkableDriversQueryDto {
  id: number;
  fullName: string;
}
