/**
 * Represents the review status of a CMR document version.
 * Values must match the backend CmrReviewStatus enum.
 */
export enum CmrReviewStatus {
  PendingReview = 0,
  Accepted = 1,
  Rejected = 2
}

/**
 * Represents the metadata of a single CMR document version.
 */
export interface GetCmrDocumentsResponse {
  id: number;
  transportOrderId: number;
  versionNumber: number;

  originalFileName: string;
  contentType: string;
  fileSizeBytes: number;

  uploadedByUserId: number;
  uploadedByName: string;
  uploadedAtUtc: string;

  reviewStatus: CmrReviewStatus;

  reviewedByUserId: number | null;
  reviewedByName: string | null;
  reviewedAtUtc: string | null;
  rejectionReason: string | null;

  isLatestVersion: boolean;
}

/**
 * Represents the result of a successful CMR document submission.
 */
export interface UploadCmrDocumentResponse {
  id: number;
}

/** A CMR document awaiting dispatcher review. */
export interface PendingCmrDocumentDto {
  id: number;
  transportOrderId: number;
  versionNumber: number;
  originalFileName: string;
  uploadedAtUtc: string;
  uploadedByName: string;
}

/** Order and document identifiers are supplied in the URL. */
export interface RejectCmrDocumentCommand {
  rejectionReason: string;
}
