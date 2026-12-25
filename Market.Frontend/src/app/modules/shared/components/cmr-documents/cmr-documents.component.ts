import {
  Component,
  DestroyRef,
  ElementRef,
  EventEmitter,
  Output,
  inject,
  Input,
  OnChanges,
  SimpleChanges,
  TemplateRef,
  ViewChild
} from '@angular/core';

import { ActivatedRoute } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { finalize, Subscription } from 'rxjs';
import { HttpEventType } from '@angular/common/http';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { FormControl } from '@angular/forms';
import { AuthFacadeService } from '../../../../core/services/auth/auth-facade.service';

import {
  TransportOrderStatus
} from '../../../../api-services/transport-orders/transport-orders-api.model';

import {
  CmrReviewStatus,
  GetCmrDocumentsResponse
} from '../../../../api-services/cmr-documents/cmr-documents-api.model';

import {
  CmrDocumentsApiService
} from '../../../../api-services/cmr-documents/cmr-documents-api.service';

import {
  getErrorMessage
} from '../../../../core/interceptors/error-logging-interceptor.service';

/**
 * Provides reusable CMR document management
 * for transport order details.
 */
@Component({
  selector: 'app-cmr-documents',
  standalone: false,
  templateUrl: './cmr-documents.component.html',
  styleUrl: './cmr-documents.component.scss'
})
export class CmrDocumentsComponent implements OnChanges {

  readonly linkedCmrId = Number(inject(ActivatedRoute).snapshot.queryParamMap.get('cmrId'));

  @ViewChild('linkedVersion')
  set linkedVersion(target: ElementRef<HTMLElement> | undefined) {
    target?.nativeElement.scrollIntoView({ block: 'center' });
  }

  private readonly api = inject(CmrDocumentsApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly dialog = inject(MatDialog);
  private readonly auth = inject(AuthFacadeService);
  private reviewRequest?: Subscription;
  private reviewDialog?: MatDialogRef<unknown>;
  @ViewChild('decision') private decision!: TemplateRef<unknown>;
  @Output() reviewFinished = new EventEmitter<{ message: string; failed: boolean }>();
  reviewing = false;
  reviewMessage = '';
  reviewError = '';
  readonly reason = new FormControl('', {
    nonNullable: true,
    validators: control => {
      const value = control.value.trim();
      return !value ? { required: true } : value.length > 1000 ? { maxlength: true } : null;
    }
  });

  canReview(doc: GetCmrDocumentsResponse): boolean {
    return this.auth.isDispatcher() && this.transportStatus === TransportOrderStatus.Completed &&
      doc.transportOrderId === this.transportOrderId && doc.isLatestVersion &&
      doc.reviewStatus === CmrReviewStatus.PendingReview;
  }

  confirmReview(doc: GetCmrDocumentsResponse, reject: boolean): void {
    if (this.reviewing || this.reviewDialog || !this.canReview(doc)) return;
    this.reason.reset();
    const dialog = this.dialog.open(this.decision, {
      width: '460px', maxWidth: '94vw', data: { doc, reject }
    });
    this.reviewDialog = dialog;
    dialog.afterClosed().pipe(takeUntilDestroyed(this.destroyRef)).subscribe(confirmed => {
      if (this.reviewDialog !== dialog) return;
      this.reviewDialog = undefined;
      if (!confirmed || !this.canReview(doc) || (reject && this.reason.invalid)) return;

      this.reviewMessage = this.reviewError = '';
      this.reviewing = true;
      const request = reject
        ? this.api.reject(doc.transportOrderId, doc.id, { rejectionReason: this.reason.value.trim() })
        : this.api.accept(doc.transportOrderId, doc.id);
      this.reviewRequest = request.pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.reviewing = false)
      ).subscribe({
        next: () => {
          this.reviewMessage = reject ? 'CMR dokument je odbijen.' : 'CMR dokument je prihvaćen.';
          this.loadDocuments();
          this.reviewFinished.emit({ message: this.reviewMessage, failed: false });
        },
        error: error => {
          this.reviewError = error.status === 0
            ? 'Odluka nije potvrđena. Provjerite trenutno stanje dokumenta.'
            : getErrorMessage(error);
          this.loadDocuments();
          this.reviewFinished.emit({ message: this.reviewError, failed: true });
        }
      });
    });
  }
  private fileRequest?: Subscription;
  private previewDialog?: MatDialogRef<unknown>;
  @ViewChild('imagePreview') private imagePreview!: TemplateRef<unknown>;
  busyDocumentId: number | null = null;
  documentError = '';
  private readonly dateTime = new Intl.DateTimeFormat(['bs-BA', 'hr-HR', 'de-DE'], {
    timeZone: 'Europe/Sarajevo', day: '2-digit', month: '2-digit', year: 'numeric',
    hour: '2-digit', minute: '2-digit', hourCycle: 'h23'
  });
  private readonly size = new Intl.NumberFormat(['bs-BA', 'hr-HR', 'de-DE'], { maximumFractionDigits: 2 });

  constructor() {
    this.destroyRef.onDestroy(() => this.previewDialog?.close());
    this.destroyRef.onDestroy(() => this.reviewDialog?.close());
  }

  formatDate(value: string): string {
    return this.dateTime.format(new Date(value));
  }

  previewFailed(): void {
    this.documentError = 'Sliku nije moguće prikazati.';
    this.previewDialog?.close();
  }

  formatSize(bytes: number): string {
    if (bytes < 1024) return bytes + ' B';
    return bytes < 1048576
      ? this.size.format(bytes / 1024) + ' KiB'
      : this.size.format(bytes / 1048576) + ' MiB';
  }

  openDocument(item: GetCmrDocumentsResponse, preview = false): void {
    if (this.busyDocumentId !== null || item.transportOrderId !== this.transportOrderId) return;
    this.documentError = '';
    this.busyDocumentId = item.id;
    const request = preview
      ? this.api.preview(this.transportOrderId, item.id)
      : this.api.download(this.transportOrderId, item.id);

    this.fileRequest = request.pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.busyDocumentId = null)
    ).subscribe({
      next: blob => {
        if (blob.size !== item.fileSizeBytes ||
            (preview && !['image/jpeg', 'image/png'].includes(blob.type))) {
          this.documentError = 'Sadržaj dokumenta nije ispravan.';
          return;
        }
        const url = URL.createObjectURL(blob);
        if (preview) {
          this.previewDialog?.close();
          this.previewDialog = this.dialog.open(this.imagePreview, {
            data: { url, name: item.originalFileName },
            width: '800px', maxWidth: '94vw', ariaLabel: 'Pregled CMR dokumenta'
          });
          // Keep the URL alive until the dialog finishes closing, even on navigation.
          this.previewDialog.afterClosed().subscribe(() => URL.revokeObjectURL(url));
        } else {
          const link = document.createElement('a');
          link.href = url;
          link.download = item.originalFileName;
          link.click();
          // Let the browser start the download before releasing the URL.
          setTimeout(() => URL.revokeObjectURL(url), 1000);
        }
      },
      error: error => {
        this.documentError = error.error instanceof Blob
          ? 'Dokument nije moguće učitati. Pokušajte ponovo.'
          : getErrorMessage(error);
      }
    });
  }

  private documentsRequest?: Subscription;
  private uploadRequest?: Subscription;

  private readonly maxFileSizeBytes = 10 * 1024 * 1024;

  private readonly allowedExtensions = [
    '.pdf', '.jpg', '.jpeg', '.png'
  ];

  @Input({ required: true })
  transportOrderId!: number;

  @Input({ required: true })
  transportStatus!: TransportOrderStatus;

  @Input()
  allowUpload = false;

  readonly reviewStatus = CmrReviewStatus;

  documents: GetCmrDocumentsResponse[] = [];

  selectedFile: File | null = null;

  loading = false;

  uploading = false;
  uploadProgress: number | null = null;
  processingUpload = false;
  uploadError = '';
  uploadSuccess = '';

  documentsLoaded = false;

  error = '';

  fileError = '';

  /**
   * Reloads document history when the transport order changes.
   */
  ngOnChanges(changes: SimpleChanges): void {

    if (changes['transportOrderId']) {
      this.reviewRequest?.unsubscribe();
      this.reviewDialog?.close();
      this.reviewDialog = undefined;
      this.reviewMessage = this.reviewError = '';
      this.fileRequest?.unsubscribe();
      this.previewDialog?.close();
      this.documentError = '';
      this.uploadRequest?.unsubscribe();
      this.uploadRequest = undefined;
      this.uploading = false;
      this.resetUploadState();
      this.clearSelectedFile();
      this.loadDocuments();
    }

    if (!this.canUpload) {
      this.clearSelectedFile();
    }
  }

  /**
   * Retrieves document metadata for the current transport order.
   */
  loadDocuments(): void {

    // Cancel the previous request to prevent stale document data.
    this.documentsRequest?.unsubscribe();

    this.documents = [];
    this.documentsLoaded = false;
    this.error = '';
    this.loading = false;

    if (!Number.isInteger(this.transportOrderId) ||
        this.transportOrderId <= 0) {

      this.error = 'Neispravan transportni nalog.';
      return;
    }

    this.loading = true;

    this.documentsRequest = this.api
      .getDocuments(this.transportOrderId)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading = false)
      )
      .subscribe({
        next: documents => {

          this.documents = documents ?? [];
          this.documentsLoaded = true;
          this.loading = false;

          if (!this.canUpload) {
            this.clearSelectedFile();
          }
        },
        error: error => {
          this.error = getErrorMessage(error);
        }
      });
  }

  /**
   * Returns the latest visible CMR document version.
   */
  get latestDocument(): GetCmrDocumentsResponse | null {

    return this.documents.find(
      document => document.isLatestVersion
    ) ?? null;
  }

  /**
   * Determines whether document submission is currently available.
   * Backend authorization remains authoritative.
   */
  get canUpload(): boolean {

    if (!this.allowUpload ||
        this.loading ||
        !this.documentsLoaded ||
        this.uploading ||
        this.error) {

      return false;
    }

    if (this.transportStatus !== TransportOrderStatus.Completed) {
      return false;
    }

    if (this.documents.length === 0) {
      return true;
    }

    return this.latestDocument?.reviewStatus ===
      CmrReviewStatus.Rejected;
  }

  /**
   * Explains why document submission is unavailable.
   */
  get uploadRestrictionMessage(): string {

    if (!this.allowUpload ||
        this.loading ||
        !this.documentsLoaded ||
        this.uploading ||
        this.error) {

      return '';
    }

    if (this.transportStatus !== TransportOrderStatus.Completed) {
      return 'CMR dokumentaciju moguće je dostaviti nakon izvršenja transporta.';
    }

    if (this.latestDocument?.reviewStatus ===
        CmrReviewStatus.PendingReview) {

      return 'Dostavljeni dokument trenutno čeka pregled.';
    }

    if (this.latestDocument?.reviewStatus ===
        CmrReviewStatus.Accepted) {

      return 'CMR dokumentacija je prihvaćena.';
    }

    return '';
  }

  /**
   * Validates the selected file before submission.
   */
  onFileSelected(event: Event): void {

    const input = event.target as HTMLInputElement;

    const file = input.files?.[0] ?? null;

    if (!this.uploading) {
      this.resetUploadState();
    }
    this.clearSelectedFile();

    // Allow the same file to be selected again.
    input.value = '';

    if (!file || !this.canUpload) {
      return;
    }

    const extensionIndex = file.name.lastIndexOf('.');

    const extension = extensionIndex >= 0
      ? file.name.substring(extensionIndex).toLowerCase()
      : '';

    if (!this.allowedExtensions.includes(extension)) {
      this.fileError = 'Dozvoljeni formati su PDF, JPG i PNG.';
      return;
    }

    if (file.size <= 0) {
      this.fileError = 'Datoteka ne može biti prazna.';
      return;
    }

    if (file.size > this.maxFileSizeBytes) {
      this.fileError = 'Maksimalna veličina datoteke je 10 MiB.';
      return;
    }

    if (file.name.length > 255) {
      this.fileError = 'Naziv datoteke je predugačak.';
      return;
    }

    this.selectedFile = file;
  }

  private resetUploadState(): void {
    this.uploadProgress = null;
    this.processingUpload = false;
    this.uploadError = '';
    this.uploadSuccess = '';
  }

  /**
   * Tracks byte transfer separately from the server's final response.
   */
  uploadDocument(): void {
    if (!this.canUpload || !this.selectedFile) {
      return;
    }

    const orderId = this.transportOrderId;
    const file = this.selectedFile;
    this.resetUploadState();
    this.uploading = true;

    this.uploadRequest = this.api.upload(orderId, file)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => {
          this.uploading = false;
          this.processingUpload = false;
        })
      )
      .subscribe({
        next: event => {
          if (orderId !== this.transportOrderId) return;

          switch (event.type) {
            case HttpEventType.Sent:
              // A token refresh may restart the request.
              this.uploadProgress = null;
              this.processingUpload = false;
              break;

            case HttpEventType.UploadProgress:
              this.uploadProgress = event.total && event.total > 0
                ? Math.min(100, Math.floor(100 * event.loaded / event.total))
                : null;
              this.processingUpload = !!event.total && event.loaded >= event.total;
              break;

            case HttpEventType.Response:
              this.uploadProgress = 100;
              this.uploadSuccess = 'CMR dokument je uspješno dostavljen.';
              this.clearSelectedFile();
              this.loadDocuments();
              break;
          }
        },
        error: error => {
          if (orderId !== this.transportOrderId) return;

          this.uploadProgress = null;
          this.uploadError = error.status === 0
            ? 'Odgovor servera nije primljen. Provjerite najnoviju verziju u historiji prije ponovnog slanja.'
            : getErrorMessage(error);
          this.loadDocuments();
        }
      });
  }

  /**
   * Clears the selected document and its validation message.
   */
  clearSelectedFile(): void {

    this.selectedFile = null;
    this.fileError = '';
  }

  /**
   * Returns a localized label for the document review status.
   */
  getReviewStatusLabel(status: CmrReviewStatus): string {

    switch (status) {

      case CmrReviewStatus.PendingReview:
        return 'Na pregledu';

      case CmrReviewStatus.Accepted:
        return 'Prihvaćen';

      case CmrReviewStatus.Rejected:
        return 'Odbijen';

      default:
        return 'Nepoznat status';
    }
  }
}
