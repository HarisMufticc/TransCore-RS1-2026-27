import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { CmrReviewStatus } from '../cmr-documents/cmr-documents-api.model';
import { PageResult } from '../../core/models/paging/page-result';

export enum TransportOrderStatus {
  Draft = 0,
  Planned = 1,
  Assigned = 2,
  InProgress = 3,
  Completed = 4,
  Closed = 5,
  Cancelled = 6
}

export interface ListTransportOrdersQueryDto {
  id: number;

  clientId: number;
  clientName: string;

  driverId: number | null;
  driverFullName: string | null;

  vehicleId: number | null;
  vehicleRegistrationPlate: string | null;
  vehicleBrand: string | null;
  vehicleModel: string | null;

  cargoDescription: string;

  loadingAddress: string;
  unloadingAddress: string;

  plannedStartAtUtc: string;
  plannedEndAtUtc: string;

  routeDistanceKm: number | null;
  agreedPrice: number;

  status: TransportOrderStatus;

  createdAtUtc: string;
}

export class ListTransportOrdersRequest extends BasePagedQuery {
  search: string | null = null;

  clientId: number | null = null;

  status: TransportOrderStatus | null = null;

  plannedFromUtc: string | null = null;
  plannedToUtc: string | null = null;
}

export type ListTransportOrdersResponse =
  PageResult<ListTransportOrdersQueryDto>;

export interface GetTransportOrderFinancialSummaryQueryDto {
  transportOrderId: number;
  agreedPrice: number;
  totalExpenses: number;
  financialResult: number;
  currency: string;
}

export interface GetTransportOrderByIdQueryDto
  extends ListTransportOrdersQueryDto {

  latestCmrReviewStatus: CmrReviewStatus | null;
  canClose: boolean;
  closureBlockReason: string | null;
  closedByUserId: number | null;
  closedAtUtc: string | null;
  cancelledByUserId: number | null;
  cancelledAtUtc: string | null;

  loadingLatitude: number | null;
  loadingLongitude: number | null;

  unloadingLatitude: number | null;
  unloadingLongitude: number | null;

  notes: string | null;

  createdByUserId: number;
}

export interface CreateTransportOrderCommand {
  clientId: number;

  cargoDescription: string;

  loadingAddress: string;
  unloadingAddress: string;

  loadingLatitude: number | null;
  loadingLongitude: number | null;

  unloadingLatitude: number | null;
  unloadingLongitude: number | null;

  plannedStartAtUtc: string;
  plannedEndAtUtc: string;

  agreedPrice: number;

  notes: string | null;
}

export interface UpdateTransportOrderCommand
  extends CreateTransportOrderCommand {}

export interface AssignTransportOrderCommand {
  driverId: number;
  vehicleId: number;
}

export interface CalculateTransportRouteQuery {
  loadingLatitude: number;
  loadingLongitude: number;

  unloadingLatitude: number;
  unloadingLongitude: number;
}

export interface GeoCoordinate {
  latitude: number;
  longitude: number;
}

export interface CalculateTransportRouteQueryDto {
  distanceKm: number;
  durationSeconds: number;

  geometry: GeoCoordinate[];
}
