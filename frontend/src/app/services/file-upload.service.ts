import { Injectable } from '@angular/core';
import { HttpClient, HttpEvent, HttpEventType } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../environments/environment';

export interface UploadResponse {
  message: string;
  filePath: string;
  fileName: string;
  fileSize: number;
}

export interface ValidationResponse {
  valid: boolean;
  message: string;
  fileName: string;
  fileSize: number;
  contentType: string;
}

@Injectable({
  providedIn: 'root'
})
export class FileUploadService {
  private apiUrl = `${environment.apiBaseUrl}/api/fileupload`;

  constructor(private http: HttpClient) {}

  /**
   * Upload profile picture
   */
  uploadProfilePicture(file: File): Observable<UploadResponse> {
    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post<UploadResponse>(`${this.apiUrl}/profile-picture`, formData);
  }

  /**
   * Upload campaign image
   */
  uploadCampaignImage(campaignId: string, file: File): Observable<UploadResponse> {
    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post<UploadResponse>(`${this.apiUrl}/campaign-image/${campaignId}`, formData);
  }

  /**
   * Upload content submission
   */
  uploadContentSubmission(submissionId: string, file: File): Observable<UploadResponse> {
    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post<UploadResponse>(`${this.apiUrl}/content-submission/${submissionId}`, formData);
  }

  /**
   * Delete file
   */
  deleteFile(filePath: string): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(`${this.apiUrl}?filePath=${encodeURIComponent(filePath)}`);
  }

  /**
   * Validate image file
   */
  validateImage(file: File): Observable<ValidationResponse> {
    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post<ValidationResponse>(`${this.apiUrl}/validate-image`, formData);
  }

  /**
   * Validate video file
   */
  validateVideo(file: File): Observable<ValidationResponse> {
    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post<ValidationResponse>(`${this.apiUrl}/validate-video`, formData);
  }

  /**
   * Upload with progress tracking
   */
  uploadWithProgress(file: File, endpoint: string): Observable<number> {
    const formData = new FormData();
    formData.append('file', file, file.name);

    return this.http.post(`${this.apiUrl}/${endpoint}`, formData, {
      reportProgress: true,
      observe: 'events'
    }).pipe(
      map((event: HttpEvent<any>) => {
        switch (event.type) {
          case HttpEventType.UploadProgress:
            return event.total ? Math.round((100 * event.loaded) / event.total) : 0;
          case HttpEventType.Response:
            return 100;
          default:
            return 0;
        }
      })
    );
  }

  /**
   * Validate file size
   */
  validateFileSize(file: File, maxSizeMB: number): boolean {
    const maxSizeBytes = maxSizeMB * 1024 * 1024;
    return file.size <= maxSizeBytes;
  }

  /**
   * Validate file type
   */
  validateFileType(file: File, allowedTypes: string[]): boolean {
    return allowedTypes.includes(file.type);
  }

  /**
   * Format file size
   */
  formatFileSize(bytes: number): string {
    if (bytes === 0) return '0 Bytes';

    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));

    return Math.round(bytes / Math.pow(k, i) * 100) / 100 + ' ' + sizes[i];
  }
}
