import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export interface ListDriversQueryDto {
  id: number;
  firstName: string;
  lastName: string;
  phoneNumber: string | null;
  drivingLicenseNumber: string | null;
  isEnabled: boolean;
  hasUserAccount: boolean;
}

export class ListDriversRequest extends BasePagedQuery {
  search: string | null = null;
  isEnabled: boolean | null = null;
  hasUserAccount: boolean | null = null;
}

export type ListDriversResponse = PageResult<ListDriversQueryDto>;

export interface GetDriverByIdQueryDto {
  id: number;
  firstName: string;
  lastName: string;
  phoneNumber: string | null;
  drivingLicenseNumber: string | null;
  isEnabled: boolean;
  hasUserAccount: boolean;
}

export interface CreateDriverCommand {
  firstName: string;
  lastName: string;
  phoneNumber: string | null;
  drivingLicenseNumber: string | null;
}

export interface UpdateDriverCommand extends CreateDriverCommand {
  isEnabled: boolean;
}
