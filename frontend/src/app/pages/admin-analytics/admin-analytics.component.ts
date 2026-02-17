import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, NavigationStart } from '@angular/router';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { AdminService } from '../../services/admin.service';

@Component({
  selector: 'app-admin-analytics',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-analytics.component.html',
  styleUrls: ['./admin-analytics.component.scss']
})
export class AdminAnalyticsComponent implements OnInit, OnDestroy {
  analytics: any = {
    overview: {
      totalUsers: 0,
      totalCampaigns: 0,
      totalApplications: 0,
      totalPayments: 0,
      activeCampaigns: 0,
      completedCampaigns: 0,
      totalInfluencers: 0,
      totalCompanies: 0,
      bannedUsers: 0,
      totalBudget: 0,
      totalPaid: 0
    },
    charts: {
      monthlyCampaigns: [],
      monthlyUsers: []
    }
  };
  loading: boolean = false;
  errorMessage: string = '';
  private destroy$ = new Subject<void>();

  constructor(private adminService: AdminService, private router: Router) {
    this.router.events
      .pipe(takeUntil(this.destroy$))
      .subscribe(event => {
        if (event instanceof NavigationStart) {
          this.errorMessage = '';
        }
      });
  }

  ngOnInit(): void {
    this.loadAnalytics();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  loadAnalytics(): void {
    this.loading = true;
    this.errorMessage = '';
    this.adminService.getAnalytics()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (response) => {
          this.analytics = response;
          this.loading = false;
        },
        error: (error) => {
          this.errorMessage = 'Analitik veriler yüklenirken hata oluştu.';
          this.loading = false;
        }
      });
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: 'TRY'
    }).format(value);
  }

  formatNumber(value: number): string {
    return new Intl.NumberFormat('tr-TR').format(value);
  }
}
