import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export interface ListVehiclesQueryDto {
  id: number;
  registrationPlate: string;
  brand: string;
  model: string;
  registrationExpiryDate: string;
  isEnabled: boolean;
  isRegistrationExpired: boolean;
}

export class ListVehiclesRequest extends BasePagedQuery {
  search: string | null = null;
  isEnabled: boolean | null = null;
  isRegistrationExpired: boolean | null = null;
}

export type ListVehiclesResponse = PageResult<ListVehiclesQueryDto>;

export interface GetVehicleByIdQueryDto {
  id: number;
  registrationPlate: string;
  brand: string;
  model: string;
  registrationExpiryDate: string;
  isEnabled: boolean;
  isRegistrationExpired: boolean;
}

export interface CreateVehicleCommand {
  registrationPlate: string;
  brand: string;
  model: string;
  registrationExpiryDate: string;
}

export interface UpdateVehicleCommand extends CreateVehicleCommand {
  isEnabled: boolean;
}