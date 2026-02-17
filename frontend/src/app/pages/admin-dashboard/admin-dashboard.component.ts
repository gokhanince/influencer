import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AdminService } from '../../services/admin.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './admin-dashboard.component.html',
  styleUrls: ['./admin-dashboard.component.scss']
})
export class AdminDashboardComponent implements OnInit {
  activeTab: 'overview' | 'users' | 'campaigns' = 'overview';
  loading = false;
  error: string | null = null;
  successMessage: string | null = null;

  // Modal states
  showUserModal = false;
  showCampaignModal = false;

  // Forms
  userForm = {
    email: '',
    password: '',
    role: 'Influencer' as 'Influencer' | 'Company',
    username: '',
    companyName: ''
  };

  campaignForm = {
    companyId: '',
    title: '',
    description: '',
    targetCity: '',
    sector: '',
    totalBudget: 0,
    contentType: 'Post' as 'Post' | 'Story' | 'Reel' | 'Video',
    startDate: '',
    endDate: '',
    minFollowers: 1000
  };

  stats = {
    totalUsers: 0,
    totalCampaigns: 0,
    totalApplications: 0,
    totalRevenue: 0,
    activeCampaigns: 0,
    completedCampaigns: 0,
    totalInfluencers: 0,
    totalCompanies: 0,
    bannedUsers: 0,
    totalBudget: 0,
    totalPaid: 0
  };

  users: any[] = [];
  campaigns: any[] = [];
  companies: any[] = [];
  selectedCampaign: any = null;
  showCampaignDetailModal = false;

  constructor(
    private authService: AuthService,
    private router: Router,
    private adminService: AdminService
  ) {}

  ngOnInit(): void {
    this.loadAdminData();
  }

  loadAdminData(): void {
    this.loading = true;
    this.error = null;

    // Load analytics data
    this.adminService.getAnalytics().subscribe({
      next: (data) => {
        if (data && data.overview) {
          this.stats = { ...this.stats, ...data.overview };
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading admin analytics:', err);
        this.error = 'Failed to load analytics data';
        this.loading = false;
      }
    });

    // Load users data
    this.adminService.getAllUsers().subscribe({
      next: (data) => {
        if (data && data.users) {
          this.users = data.users;
          // Extract companies for campaign creation
          this.companies = data.users.filter((u: any) => u.role === 'Company');
        }
      },
      error: (err) => {
        console.error('Error loading users:', err);
      }
    });

    // Load campaigns data
    this.adminService.getAllCampaigns().subscribe({
      next: (data) => {
        if (data && data.campaigns) {
          this.campaigns = data.campaigns;
        }
      },
      error: (err) => {
        console.error('Error loading campaigns:', err);
      }
    });
  }

  // User Management
  openUserModal(): void {
    this.showUserModal = true;
    this.resetUserForm();
  }

  closeUserModal(): void {
    this.showUserModal = false;
    this.resetUserForm();
  }

  resetUserForm(): void {
    this.userForm = {
      email: '',
      password: '',
      role: 'Influencer',
      username: '',
      companyName: ''
    };
  }

  createUser(): void {
    if (!this.userForm.email || !this.userForm.password) {
      this.error = 'Email and password are required';
      return;
    }

    this.loading = true;
    this.adminService.createUser(this.userForm).subscribe({
      next: (response) => {
        if (response.success) {
          this.successMessage = 'User created successfully!';
          this.closeUserModal();
          this.loadAdminData();
        } else {
          this.error = response.message || 'Failed to create user';
        }
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Error creating user';
        this.loading = false;
      }
    });
  }

  // Campaign Management
  openCampaignModal(): void {
    this.showCampaignModal = true;
    this.resetCampaignForm();
  }

  closeCampaignModal(): void {
    this.showCampaignModal = false;
    this.resetCampaignForm();
  }

  resetCampaignForm(): void {
    this.campaignForm = {
      companyId: '',
      title: '',
      description: '',
      targetCity: '',
      sector: '',
      totalBudget: 0,
      contentType: 'Post',
      startDate: '',
      endDate: '',
      minFollowers: 1000
    };
  }

  createCampaign(): void {
    if (!this.campaignForm.companyId || !this.campaignForm.title) {
      this.error = 'Company and title are required';
      return;
    }

    this.loading = true;
    this.adminService.createCampaign(this.campaignForm).subscribe({
      next: (response) => {
        if (response.success) {
          this.successMessage = 'Campaign created successfully!';
          this.closeCampaignModal();
          this.loadAdminData();
        } else {
          this.error = response.message || 'Failed to create campaign';
        }
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Error creating campaign';
        this.loading = false;
      }
    });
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
      case 'paused':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-orange-100 text-orange-800';
      case 'approved':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-blue-100 text-blue-800';
      case 'rejected':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800';
      case 'banned':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-red-100 text-red-800';
      case 'completed':
        return 'px-3 py-1 rounded-full text-xs font-medium bg-gray-100 text-gray-800';
      case 'closed':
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

  banUser(userId: string): void {
    if (confirm('Are you sure you want to ban this user?')) {
      this.adminService.banUser(userId).subscribe({
        next: () => {
          this.loadAdminData();
        },
        error: (err) => {
          console.error('Error banning user:', err);
        }
      });
    }
  }

  unbanUser(userId: string): void {
    if (confirm('Are you sure you want to unban this user?')) {
      this.adminService.unbanUser(userId).subscribe({
        next: () => {
          this.loadAdminData();
        },
        error: (err) => {
          console.error('Error unbanning user:', err);
        }
      });
    }
  }

  clearMessages(): void {
    this.error = null;
    this.successMessage = null;
  }

  // Campaign Approval
  viewCampaignDetails(campaign: any): void {
    this.selectedCampaign = campaign;
    this.showCampaignDetailModal = true;
  }

  closeCampaignDetailModal(): void {
    this.showCampaignDetailModal = false;
    this.selectedCampaign = null;
  }

  approveCampaign(campaignId: string): void {
    if (confirm('Bu kampanyayı onaylamak istediğinizden emin misiniz?')) {
      this.loading = true;
      this.adminService.approveCampaign(campaignId).subscribe({
        next: (response) => {
          if (response.success) {
            this.successMessage = 'Kampanya başarıyla onaylandı';
            this.closeCampaignDetailModal();
            this.loadAdminData();
          } else {
            this.error = response.message || 'Kampanya onaylanırken hata oluştu';
          }
          this.loading = false;
        },
        error: (err) => {
          this.error = 'Kampanya onaylanırken hata oluştu';
          this.loading = false;
        }
      });
    }
  }

  rejectCampaign(campaignId: string): void {
    if (confirm('Bu kampanyayı reddetmek istediğinizden emin misiniz?')) {
      this.loading = true;
      this.adminService.rejectCampaign(campaignId).subscribe({
        next: (response) => {
          if (response.success) {
            this.successMessage = 'Kampanya başarıyla reddedildi';
            this.closeCampaignDetailModal();
            this.loadAdminData();
          } else {
            this.error = response.message || 'Kampanya reddedilirken hata oluştu';
          }
          this.loading = false;
        },
        error: (err) => {
          this.error = 'Kampanya reddedilirken hata oluştu';
          this.loading = false;
        }
      });
    }
  }

  pauseCampaign(campaignId: string): void {
    if (confirm('Bu kampanyayı pasife almak istediğinizden emin misiniz? Şikayet durumunda müdahale edebilirsiniz.')) {
      this.loading = true;
      this.adminService.pauseCampaign(campaignId).subscribe({
        next: (response) => {
          if (response.success) {
            this.successMessage = 'Kampanya başarıyla pasife alındı';
            this.closeCampaignDetailModal();
            this.loadAdminData();
          } else {
            this.error = response.message || 'Kampanya pasife alınırken hata oluştu';
          }
          this.loading = false;
        },
        error: (err) => {
          this.error = 'Kampanya pasife alınırken hata oluştu';
          this.loading = false;
        }
      });
    }
  }

  activateCampaign(campaignId: string): void {
    if (confirm('Bu kampanyayı aktif etmek istediğinizden emin misiniz?')) {
      this.loading = true;
      this.adminService.activateCampaign(campaignId).subscribe({
        next: (response) => {
          if (response.success) {
            this.successMessage = 'Kampanya başarıyla aktif edildi';
            this.closeCampaignDetailModal();
            this.loadAdminData();
          } else {
            this.error = response.message || 'Kampanya aktif edilirken hata oluştu';
          }
          this.loading = false;
        },
        error: (err) => {
          this.error = 'Kampanya aktif edilirken hata oluştu';
          this.loading = false;
        }
      });
    }
  }

  cancelCampaign(campaignId: string): void {
    if (confirm('Bu kampanyayı iptal etmek istediğinizden emin misiniz? Bu işlem geri alınamaz!')) {
      this.loading = true;
      this.adminService.cancelCampaign(campaignId).subscribe({
        next: (response) => {
          if (response.success) {
            this.successMessage = 'Kampanya başarıyla iptal edildi';
            this.closeCampaignDetailModal();
            this.loadAdminData();
          } else {
            this.error = response.message || 'Kampanya iptal edilirken hata oluştu';
          }
          this.loading = false;
        },
        error: (err) => {
          this.error = 'Kampanya iptal edilirken hata oluştu';
          this.loading = false;
        }
      });
    }
  }
}
