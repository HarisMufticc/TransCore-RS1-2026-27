import { HttpClient, HttpEvent } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

import {
  GetCmrDocumentsResponse,
  UploadCmrDocumentResponse
} from './cmr-documents-api.model';

/**
 * Provides authenticated API operations for CMR documents.
 */
@Injectable({ providedIn: 'root' })
export class CmrDocumentsApiService {

  private readonly http = inject(HttpClient);

  private readonly baseUrl =
    environment.apiUrl + '/api/transport-orders';

  /**
   * Builds the document collection URL for a transport order.
   */
  private getDocumentsUrl(transportOrderId: number): string {
    return `${this.baseUrl}/${transportOrderId}/cmr-documents`;
  }

  /**
   * Retrieves all visible CMR document versions.
   */
  getDocuments(
    transportOrderId: number
  ): Observable<GetCmrDocumentsResponse[]> {
    return this.http.get<GetCmrDocumentsResponse[]>(
      this.getDocumentsUrl(transportOrderId)
    );
  }

  /**
   * Uploads a CMR document and reports actual HTTP progress events.
   */
  upload(
    transportOrderId: number,
    file: File
  ): Observable<HttpEvent<UploadCmrDocumentResponse>> {

    const formData = new FormData();

    formData.append('file', file, file.name);

    // Let the browser generate the multipart content type and boundary.
    return this.http.post<UploadCmrDocumentResponse>(
      this.getDocumentsUrl(transportOrderId),
      formData,
      {
        reportProgress: true,
        observe: 'events'
      }
    );
  }

  /**
   * Downloads the original document as binary content.
   */
  download(
    transportOrderId: number,
    documentId: number
  ): Observable<Blob> {
    return this.http.get(
      `${this.getDocumentsUrl(transportOrderId)}/${documentId}/download`,
      {
        responseType: 'blob'
      }
    );
  }

  /**
   * Retrieves an authorized JPEG or PNG image preview.
   */
  preview(
    transportOrderId: number,
    documentId: number
  ): Observable<Blob> {
    return this.http.get(
      `${this.getDocumentsUrl(transportOrderId)}/${documentId}/preview`,
      {
        responseType: 'blob'
      }
    );
  }
}