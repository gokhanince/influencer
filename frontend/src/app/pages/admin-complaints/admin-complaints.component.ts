import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, NavigationStart } from '@angular/router';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-admin-complaints',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-complaints.component.html',
  styleUrls: ['./admin-complaints.component.scss']
})
export class AdminComplaintsComponent implements OnInit, OnDestroy {
  complaints: any[] = [];
  loading: boolean = false;
  errorMessage: string = '';
  successMessage: string = '';
  private destroy$ = new Subject<void>();

  constructor(private adminService: AdminService, private router: Router) {
    this.router.events
      .pipe(takeUntil(this.destroy$))
      .subscribe(event => {
        if (event instanceof NavigationStart) {
          this.errorMessage = '';
          this.successMessage = '';
        }
      });
  }

  ngOnInit(): void {
    this.loadComplaints();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadComplaints(): void {
    this.loading = true;
    this.errorMessage = '';
    this.adminService.getComplaints()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          this.complaints = response.complaints || [];
          this.loading = false;
        },
        error: (error) => {
          this.errorMessage = 'Şikayetler yüklenirken hata oluştu.';
          this.loading = false;
        }
      });
  }

  updateComplaintStatus(complaintId: string, status: string): void {
    this.adminService.updateComplaintStatus(complaintId, status)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          this.successMessage = `Şikayet durumu "${status}" olarak güncellendi.`;
          this.loadComplaints();
        },
        error: () => {
          this.errorMessage = 'Şikayet durumu güncellenirken hata oluştu.';
        }
      });
  }

  resolveComplaint(complaintId: string): void {
    this.updateComplaintStatus(complaintId, 'Resolved');
  }

  rejectComplaint(complaintId: string): void {
    this.updateComplaintStatus(complaintId, 'Rejected');
  }

  formatDate(date: string): string {
    return new Date(date).toLocaleDateString('tr-TR');
  }

  getStatusColor(status: string): string {
    switch (status?.toLowerCase()) {
      case 'pending':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-yellow-100 text-yellow-800';
      case 'resolved':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-green-100 text-green-800';
      case 'rejected':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800';
      default:
        return 'px-3 py-1 rounded-full text-xs font-medium bg-gray-100 text-gray-800';
    }
  }
}
