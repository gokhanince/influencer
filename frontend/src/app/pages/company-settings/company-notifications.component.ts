import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-company-notifications',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './company-notifications.component.html',
  styleUrls: ['./company-notifications.component.scss']
})
export class CompanyNotificationsComponent implements OnInit {
  loading = false;
  successMessage = '';
  errorMessage = '';

  // Notification preferences
  notificationPreferences = {
    campaignApproved: true,
    influencerApplied: true,
    contentSubmitted: true,
    paymentCompleted: true,
    campaignExpired: false,
    newInfluencerMatch: false,
    weeklyReports: false,
    marketingEmails: false
  };

  constructor(
    private router: Router,
    private authService: AuthService,
    private companyService: CompanyService
  ) {}

  ngOnInit() {
    this.loadNotificationPreferences();
  }

  loadNotificationPreferences() {
    this.loading = true;
    // TODO: Implement notification preferences API call
    // this.companyService.getNotificationPreferences().subscribe({
    //   next: (data) => {
    //     this.notificationPreferences = {
    //       campaignApproved: data.campaignApproved ?? true,
    //       influencerApplied: data.influencerApplied ?? true,
    //       contentSubmitted: data.contentSubmitted ?? true,
    //       paymentCompleted: data.paymentCompleted ?? true,
    //       campaignExpired: data.campaignExpired ?? false,
    //       newInfluencerMatch: data.newInfluencerMatch ?? false,
    //       weeklyReports: data.weeklyReports ?? false,
    //       marketingEmails: data.marketingEmails ?? false
    //     };
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Bildirim tercihleri yüklenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary mock data
    setTimeout(() => {
      this.loading = false;
    }, 1000);
  }

  updateNotificationPreferences() {
    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    // TODO: Implement notification preferences API call
    // this.companyService.updateNotificationPreferences(this.notificationPreferences).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Bildirim tercihleri başarıyla güncellendi';
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Bildirim tercihleri güncellenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Bildirim tercihleri başarıyla güncellendi';
      this.loading = false;
    }, 1000);
  }

  resetToDefaults() {
    this.notificationPreferences = {
      campaignApproved: true,
      influencerApplied: true,
      contentSubmitted: true,
      paymentCompleted: true,
      campaignExpired: false,
      newInfluencerMatch: false,
      weeklyReports: false,
      marketingEmails: false
    };
    this.successMessage = '';
    this.errorMessage = '';
  }
}
