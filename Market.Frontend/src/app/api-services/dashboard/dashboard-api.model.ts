import { TransportOrderStatus } from '../transport-orders/transport-orders-api.model';
import { CmrReviewStatus } from '../cmr-documents/cmr-documents-api.model';

export interface GetDashboardResponse {
  totalOrders: number;
  statusCounts: { status: TransportOrderStatus; count: number }[];
  upcomingDepartures: {
    transportOrderId: number;
    status: TransportOrderStatus;
    plannedStartAtUtc: string;
    clientName: string;
    loadingAddress: string;
    unloadingAddress: string;
    driverId: number | null;
    driverFullName: string | null;
    vehicleId: number | null;
    vehicleRegistrationPlate: string | null;
  }[];
  registrationWarnings: {
    vehicleId: number;
    registrationPlate: string;
    brand: string;
    model: string;
    registrationExpiryDate: string;
  }[];
  cmrWarnings: {
    transportOrderId: number;
    clientName: string;
    latestCmrReviewStatus: CmrReviewStatus | null;
  }[];
}
