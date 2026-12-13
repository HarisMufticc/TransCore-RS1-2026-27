import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';
import { TransportOrderStatus } from '../transport-orders/transport-orders-api.model';

export interface ListDriverTransportsQueryDto {
  id: number;
  clientName: string;
  cargoDescription: string;
  loadingAddress: string;
  unloadingAddress: string;
  vehicleRegistrationPlate: string | null;
  vehicleBrand: string | null;
  vehicleModel: string | null;
  plannedStartAtUtc: string;
  plannedEndAtUtc: string;
  actualStartAtUtc: string | null;
  actualEndAtUtc: string | null;
  endingMileageKm: number | null;
  routeDistanceKm: number | null;
  status: TransportOrderStatus;
}

export class ListDriverTransportsRequest extends BasePagedQuery {
  search: string | null = null;
  status: TransportOrderStatus | null = null;
}

export type ListDriverTransportsResponse = PageResult<ListDriverTransportsQueryDto>;

export interface GetDriverTransportByIdResponse extends ListDriverTransportsQueryDto {
  loadingLatitude: number | null;
  loadingLongitude: number | null;
  unloadingLatitude: number | null;
  unloadingLongitude: number | null;
}

export interface CompleteDriverTransportCommand {
  endingMileageKm: number;
}
