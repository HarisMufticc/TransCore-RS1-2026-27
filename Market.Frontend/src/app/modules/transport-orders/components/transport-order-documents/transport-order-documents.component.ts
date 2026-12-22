import { Component, inject, Input, OnChanges, OnDestroy } from '@angular/core';
import { finalize, Subscription } from 'rxjs';
import { TransportOrdersApiService } from '../../../../api-services/transport-orders/transport-orders-api.service';
import { getErrorMessage } from '../../../../core/interceptors/error-logging-interceptor.service';

@Component({
  selector: 'app-transport-order-documents',
  standalone: false,
  templateUrl: './transport-order-documents.component.html',
  styleUrl: './transport-order-documents.component.scss'
})
export class TransportOrderDocumentsComponent implements OnChanges, OnDestroy {
  @Input({ required: true }) orderId!: number;
  private readonly api = inject(TransportOrdersApiService);
  private requests = new Subscription();
  qrUrl = '';
  qrError = '';
  pdfError = '';
  loadingQr = false;
  downloading = false;

  ngOnChanges(): void {
    this.release();
    this.requests = new Subscription();
    this.pdfError = '';
    this.loadQr();
  }

  ngOnDestroy(): void {
    this.release();
  }

  private release(): void {
    this.requests.unsubscribe();
    if (this.qrUrl) URL.revokeObjectURL(this.qrUrl);
    this.qrUrl = '';
  }

  loadQr(): void {
    if (this.loadingQr || this.qrUrl) return;
    this.loadingQr = true;
    this.qrError = '';
    this.requests.add(this.api.getQrCode(this.orderId).pipe(
      finalize(() => this.loadingQr = false)
    ).subscribe({
      next: blob => {
        if (blob.type !== 'image/png' || !blob.size) {
          this.qrError = 'QR kod nije ispravan.';
          return;
        }
        this.qrUrl = URL.createObjectURL(blob);
      },
      error: error => this.qrError = getErrorMessage(error)
    }));
  }

  download(): void {
    if (this.downloading) return;
    this.pdfError = '';
    this.downloading = true;
    this.requests.add(this.api.downloadPdf(this.orderId).pipe(
      finalize(() => this.downloading = false)
    ).subscribe({
      next: blob => {
        if (blob.type !== 'application/pdf' || !blob.size) {
          this.pdfError = 'PDF dokument nije ispravan.';
          return;
        }
        const url = URL.createObjectURL(blob);
        try {
          const link = document.createElement('a');
          link.href = url;
          link.download = `transportni-nalog-${this.orderId}.pdf`;
          link.click();
        } finally {
          // Allow the browser to start the download before releasing the URL.
          setTimeout(() => URL.revokeObjectURL(url), 1000);
        }
      },
      error: error => this.pdfError = getErrorMessage(error)
    }));
  }
}
