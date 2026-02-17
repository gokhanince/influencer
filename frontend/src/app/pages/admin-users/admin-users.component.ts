import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, NavigationStart } from '@angular/router';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-users.component.html',
  styleUrls: ['./admin-users.component.scss']
})
export class AdminUsersComponent implements OnInit, OnDestroy {
  users: any[] = [];
  searchQuery: string = '';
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
    this.loadUsers();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadUsers(): void {
    this.loading = true;
    this.errorMessage = '';
    this.adminService.getAllUsers()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          this.users = response.users || [];
          this.loading = false;
        },
        error: (error) => {
          this.errorMessage = 'Kullanıcılar yüklenirken hata oluştu.';
          this.loading = false;
        }
      });
  }

  search(): void {
    if (!this.searchQuery.trim()) {
      this.loadUsers();
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.adminService.searchUsers(this.searchQuery)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          this.users = response.users || [];
          this.loading = false;
        },
        error: (error) => {
          this.errorMessage = 'Arama sırasında hata oluştu.';
          this.loading = false;
        }
      });
  }

  viewUser(userId: string): void {
    // TODO: Navigate to user detail page
  }

  suspendUser(userId: string): void {
    const reason = prompt('Askıya alma nedeni:');
    if (!reason) return;

    this.adminService.suspendUser(userId, reason)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.successMessage = 'Kullanıcı başarıyla askıya alındı.';
          this.loadUsers();
        },
        error: () => {
          this.errorMessage = 'Kullanıcı askıya alınırken hata oluştu.';
        }
      });
  }

  unsuspendUser(userId: string): void {
    this.adminService.unsuspendUser(userId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.successMessage = 'Kullanıcı başarıyla etkinleştirildi.';
          this.loadUsers();
        },
        error: () => {
          this.errorMessage = 'Kullanıcı etkinleştirilirken hata oluştu.';
        }
      });
  }

  viewPayments(userId: string): void {
    // TODO: Navigate to user payments page
  }

  viewCampaigns(userId: string): void {
    // TODO: Navigate to user campaigns page
  }
}
