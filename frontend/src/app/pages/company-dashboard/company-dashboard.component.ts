import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService, CompanyProfile } from '../../services/company.service';
import { CampaignService, Campaign } from '../../services/campaign.service';

@Component({
  selector: 'app-company-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './company-dashboard.component.html',
  styleUrls: ['./company-dashboard.component.scss']
})
export class CompanyDashboardComponent implements OnInit {
  companyProfile: CompanyProfile | null = null;
  campaigns: Campaign[] = [];
  loading = true;
  error: string | null = null;
  activeTab: 'overview' | 'campaigns' | 'applications' = 'overview';
  showAccountMenu = false;

  constructor(
    private authService: AuthService,
    private companyService: CompanyService,
    private campaignService: CampaignService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCompanyData();
  }

  loadCompanyData(): void {
    this.loading = true;
    this.error = null;

    this.companyService.getProfile().subscribe({
      next: (profile) => {
        this.companyProfile = profile;
        this.loadCampaigns();
      },
      error: (err) => {
        this.error = 'Failed to load company profile';
        this.loading = false;
        console.error(err);
      }
    });
  }

  loadCampaigns(): void {
    this.campaignService.getCompanyCampaigns().subscribe({
      next: (campaigns) => {
        this.campaigns = campaigns;
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to load campaigns';
        this.loading = false;
        console.error(err);
      }
    });
  }

  createCampaign(): void {
    this.router.navigate(['/company/create-campaign']);
  }

  viewCampaign(campaignId: string): void {
    this.router.navigate(['/company/campaign', campaignId]);
  }

  editCampaign(campaignId: string): void {
    this.router.navigate(['/company/campaign', campaignId]);
  }

  deleteCampaign(campaignId: string): void {
    if (confirm('Bu kampanyayı silmek istediğinizden emin misiniz?')) {
      this.campaignService.deleteCampaign(campaignId).subscribe({
        next: () => {
          this.campaigns = this.campaigns.filter(c => c.id !== campaignId);
          alert('Kampanya başarıyla silindi');
        },
        error: (err) => {
          console.error('Error deleting campaign:', err);
          alert('Kampanya silinirken hata oluştu');
        }
      });
    }
  }

  getActiveCampaignsCount(): number {
    return this.campaigns.filter(c => c.status === 'Active').length;
  }

  editProfile(): void {
    this.router.navigate(['/company/profile']);
  }

  closeAccountMenu(): void {
    this.showAccountMenu = false;
  }

  navigateToProfile(): void {
    this.showAccountMenu = false;
    this.router.navigate(['/company/settings']);
  }

  navigateToSecurity(): void {
    this.showAccountMenu = false;
    this.router.navigate(['/company/settings']);
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  getStatusColor(status: string): string {
    switch (status?.toLowerCase()) {
      case 'active':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-green-100 text-green-800';
      case 'pending':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-yellow-100 text-yellow-800';
      case 'completed':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-blue-100 text-blue-800';
      case 'cancelled':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800';
      default:
        return 'px-3 py-1 rounded-full text-xs font-medium bg-gray-100 text-gray-800';
    }
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: 'TRY'
    }).format(value);
  }
}
