import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { InfluencerService, InfluencerProfile } from '../../services/influencer.service';
import { CampaignService, Campaign } from '../../services/campaign.service';

@Component({
  selector: 'app-influencer-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './influencer-dashboard.component.html',
  styleUrls: ['./influencer-dashboard.component.scss']
})
export class InfluencerDashboardComponent implements OnInit, OnDestroy {
  influencerProfile: any = null;
  availableCampaigns: Campaign[] = [];
  myApplications: any[] = [];
  loading = true;
  error: string | null = null;
  activeTab: 'overview' | 'campaigns' | 'applications' | 'earnings' = 'overview';
  isProfileDropdownOpen = false;

  constructor(
    private authService: AuthService,
    private influencerService: InfluencerService,
    private campaignService: CampaignService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadInfluencerData();
  }

  loadInfluencerData(): void {
    this.loading = true;
    this.error = null;

    this.influencerService.getInfluencerProfile().subscribe({
      next: (response) => {
        if (response.success && response.data) {
          this.influencerProfile = response.data;
        }
        this.loadCampaigns();
        this.loadApplications();
      },
      error: (err) => {
        this.error = 'Failed to load influencer profile';
        this.loading = false;
        console.error(err);
      }
    });
  }

  loadCampaigns(): void {
    this.campaignService.getCampaigns().subscribe({
      next: (campaigns) => {
        this.availableCampaigns = campaigns;
      },
      error: (err) => {
        console.error('Failed to load campaigns', err);
      }
    });
  }

  loadApplications(): void {
    this.influencerService.getApplications().subscribe({
      next: (applications) => {
        this.myApplications = applications;
        this.loading = false;
      },
      error: (err) => {
        console.error('Failed to load applications', err);
        this.loading = false;
      }
    });
  }

  applyCampaign(campaignId: string): void {
    this.router.navigate(['/influencer/apply', campaignId]);
  }

  editProfile(): void {
    this.router.navigate(['/influencer/settings']);
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  toggleProfileDropdown(): void {
    this.isProfileDropdownOpen = !this.isProfileDropdownOpen;
  }

  closeProfileDropdown(): void {
    this.isProfileDropdownOpen = false;
  }

  ngOnDestroy(): void {
    // Cleanup document click listener if added
  }

  getStatusColor(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-green-100 text-green-800';
      case 'pending':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-yellow-100 text-yellow-800';
      case 'approved':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-blue-100 text-blue-800';
      case 'rejected':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800';
      default:
        return 'px-3 py-1 rounded-full text-xs font-medium bg-gray-100 text-gray-800';
    }
  }

  getStatusBadgeClass(status: string): string {
    switch (status?.toLowerCase()) {
      case 'pending':
        return 'bg-yellow-100 text-yellow-800';
      case 'approved':
        return 'bg-green-100 text-green-800';
      case 'rejected':
        return 'bg-red-100 text-red-800';
      case 'active':
        return 'bg-blue-100 text-blue-800';
      default:
        return 'bg-gray-100 text-gray-800';
    }
  }

  getPendingCount(): number {
    return this.myApplications.filter(app => app.status?.toLowerCase() === 'pending').length;
  }

  getApprovedCount(): number {
    return this.myApplications.filter(app => app.status?.toLowerCase() === 'approved').length;
  }

  formatDate(date: any): string {
    if (!date) return 'N/A';
    const d = new Date(date);
    return d.toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' });
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: 'TRY'
    }).format(value);
  }
}
