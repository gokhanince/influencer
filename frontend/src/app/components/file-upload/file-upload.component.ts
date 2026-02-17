import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FileUploadService } from '../../services/file-upload.service';

@Component({
  selector: 'app-file-upload',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './file-upload.component.html',
  styleUrls: ['./file-upload.component.scss']
})
export class FileUploadComponent {
  @Input() uploadType: 'profile' | 'campaign' | 'content' = 'profile';
  @Input() campaignId?: string;
  @Input() submissionId?: string;
  @Input() acceptedTypes: string = 'image/*';
  @Input() maxSizeMB: number = 5;
  @Input() buttonText: string = 'Upload File';
  @Input() showPreview: boolean = true;
  
  @Output() uploadSuccess = new EventEmitter<string>();
  @Output() uploadError = new EventEmitter<string>();

  selectedFile: File | null = null;
  previewUrl: string | null = null;
  uploading: boolean = false;
  uploadProgress: number = 0;
  error: string | null = null;

  constructor(private fileUploadService: FileUploadService) {}

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.error = null;

      // Validate file size
      if (!this.fileUploadService.validateFileSize(file, this.maxSizeMB)) {
        this.error = `File size exceeds ${this.maxSizeMB}MB limit`;
        return;
      }

      this.selectedFile = file;

      // Show preview for images
      if (this.showPreview && file.type.startsWith('image/')) {
        const reader = new FileReader();
        reader.onload = (e) => {
          this.previewUrl = (e.target?.result as string) || null;
        };
        reader.readAsDataURL(file);
      }
    }
  }

  uploadFile(): void {
    if (!this.selectedFile) {
      this.error = 'Please select a file first';
      return;
    }

    this.uploading = true;
    this.error = null;
    this.uploadProgress = 0;

    let uploadObservable;

    switch (this.uploadType) {
      case 'profile':
        uploadObservable = this.fileUploadService.uploadProfilePicture(this.selectedFile);
        break;
      case 'campaign':
        if (!this.campaignId) {
          this.error = 'Campaign ID is required';
          this.uploading = false;
          return;
        }
        uploadObservable = this.fileUploadService.uploadCampaignImage(this.campaignId, this.selectedFile);
        break;
      case 'content':
        if (!this.submissionId) {
          this.error = 'Submission ID is required';
          this.uploading = false;
          return;
        }
        uploadObservable = this.fileUploadService.uploadContentSubmission(this.submissionId, this.selectedFile);
        break;
      default:
        this.error = 'Invalid upload type';
        this.uploading = false;
        return;
    }

    uploadObservable.subscribe({
      next: (response) => {
        this.uploading = false;
        this.uploadProgress = 100;
        this.uploadSuccess.emit(response.filePath || '');
        this.reset();
      },
      error: (err) => {
        this.uploading = false;
        const errorMessage = err.error?.message || 'Upload failed';
        this.error = errorMessage;
        this.uploadError.emit(errorMessage);
      }
    });
  }

  reset(): void {
    this.selectedFile = null;
    this.previewUrl = null;
    this.uploadProgress = 0;
    this.error = null;
  }

  getFileSize(): string {
    return this.selectedFile ? this.fileUploadService.formatFileSize(this.selectedFile.size) : '';
  }
}
