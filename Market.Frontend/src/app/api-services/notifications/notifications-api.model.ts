import { PageResult } from '../../core/models/paging/page-result';

export enum NotificationType {
  CmrSubmitted = 1,
  CmrRejected = 2,
  VehicleRegistrationExpiring = 3
}

export interface NotificationDto {
  id: number;
  type: NotificationType;
  title: string;
  message: string;
  createdAtUtc: string;
  readAtUtc: string | null;
  isRead: boolean;
  transportOrderId: number | null;
  cmrDocumentId: number | null;
  vehicleId: number | null;
  registrationExpiryDate: string | null;
}

export type ListNotificationsResponse = PageResult<NotificationDto>;
export interface UnreadCountDto { unreadCount: number; }
