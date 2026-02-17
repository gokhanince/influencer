import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-company-settings',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './company-settings.component.html',
  styleUrls: ['./company-settings.component.scss']
})
export class CompanySettingsComponent implements OnInit {
  activeTab: 'profile' | 'billing' | 'payment' | 'notifications' | 'team' | 'security' = 'profile';
  loading = false;
  successMessage = '';
  errorMessage = '';
  Math = Math;
  showUserMenu = false;

  // Profile form
  profileForm = {
    companyName: '',
    brandName: '',
    sector: '',
    city: '',
    description: '',
    website: '',
    instagram: '',
    facebook: '',
    linkedin: ''
  };

  // Billing form
  billingForm = {
    companyType: '',
    taxOffice: '',
    taxId: '',
    isEInvoiceTaxpayer: false,
    billingAddress: ''
  };

  // Notification preferences
  notificationPreferences = {
    campaignApproved: true,
    influencerApplied: true,
    contentSubmitted: true,
    paymentCompleted: true,
    refundProcessed: true,
    channel: 'email'
  };

  // Team members
  teamMembers: any[] = [];
  newTeamMember = {
    email: '',
    role: 'Editör'
  };

  // Logo upload
  logoFile: File | null = null;
  logoPreview: string | null = null;

  // Payment Methods
  paymentMethods = {
    iban: 'TR** **** **** **** **** **** **',
    ibanFull: '',
    autoPaymentEnabled: false,
    autoPaymentThreshold: 1000,
    recentTransactions: [] as any[]
  };

  newIban = '';
  showIbanForm = false;

  // Security
  passwordForm = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };

  constructor(
    private authService: AuthService,
    private companyService: CompanyService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCompanySettings();
  }

  loadCompanySettings(): void {
    this.loading = true;
    this.companyService.getCompanyProfile().subscribe({
      next: (data: any) => {
        if (data.success) {
          this.profileForm = { ...this.profileForm, ...data.data };
          this.billingForm = { ...this.billingForm, ...data.data };
          this.notificationPreferences = { ...this.notificationPreferences, ...data.data.notifications };
          this.teamMembers = data.data.teamMembers || [];
          
          // Load payment methods
          if (data.data.paymentMethods) {
            this.paymentMethods = { ...this.paymentMethods, ...data.data.paymentMethods };
          }
          
          // Load recent transactions
          this.loadRecentTransactions();
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading settings:', err);
        this.loading = false;
      }
    });
  }

  loadRecentTransactions(): void {
    this.companyService.getRecentTransactions().subscribe({
      next: (data: any) => {
        if (data.success) {
          this.paymentMethods.recentTransactions = data.data || [];
        }
      },
      error: (err) => {
        console.error('Error loading transactions:', err);
      }
    });
  }

  saveProfileSettings(): void {
    this.loading = true;
    this.companyService.updateCompanyProfile(this.profileForm).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Profile updated successfully!';
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to update profile';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Error updating profile';
        this.loading = false;
      }
    });
  }

  saveBillingSettings(): void {
    this.loading = true;
    this.companyService.updateBillingInfo(this.billingForm).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Billing information updated!';
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to update billing';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Error updating billing information';
        this.loading = false;
      }
    });
  }

  saveNotificationPreferences(): void {
    this.loading = true;
    this.companyService.updateNotificationPreferences(this.notificationPreferences).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Notification preferences saved!';
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to save preferences';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Error saving preferences';
        this.loading = false;
      }
    });
  }

  updatePassword(): void {
    if (this.passwordForm.newPassword !== this.passwordForm.confirmPassword) {
      this.errorMessage = 'Passwords do not match';
      return;
    }

    this.loading = true;
    this.authService.changePassword(this.passwordForm.currentPassword, this.passwordForm.newPassword).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Password updated successfully!';
          this.passwordForm = { currentPassword: '', newPassword: '', confirmPassword: '' };
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to update password';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Error updating password';
        this.loading = false;
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/company']);
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  // Logo Upload Handler
  onLogoSelected(event: any): void {
    const file: File = event.target.files[0];
    if (file) {
      this.logoFile = file;
      
      // Create preview
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.logoPreview = e.target.result;
      };
      reader.readAsDataURL(file);
      
      this.successMessage = 'Logo seçildi: ' + file.name;
      setTimeout(() => this.successMessage = '', 3000);
    }
  }

  // Drag and drop handler
  onLogoDragOver(event: any): void {
    event.preventDefault();
    event.stopPropagation();
    event.target.style.backgroundColor = '#e0e7ff';
  }

  onLogoDragLeave(event: any): void {
    event.preventDefault();
    event.stopPropagation();
    event.target.style.backgroundColor = '';
  }

  onLogoDrop(event: any): void {
    event.preventDefault();
    event.stopPropagation();
    event.target.style.backgroundColor = '';
    
    const files = event.dataTransfer.files;
    if (files.length > 0) {
      const file = files[0];
      if (file.type.startsWith('image/')) {
        this.logoFile = file;
        
        // Create preview
        const reader = new FileReader();
        reader.onload = (e: any) => {
          this.logoPreview = e.target.result;
        };
        reader.readAsDataURL(file);
        
        this.successMessage = 'Logo yüklendi: ' + file.name;
        setTimeout(() => this.successMessage = '', 3000);
      } else {
        this.errorMessage = 'Lütfen bir resim dosyası seçin';
      }
    }
  }

  // Team Management
  addTeamMember(): void {
    if (!this.newTeamMember.email || !this.newTeamMember.role) {
      this.errorMessage = 'Email ve rol gereklidir';
      return;
    }

    this.loading = true;
    this.companyService.addTeamMember(this.newTeamMember).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Takım üyesi başarıyla eklendi!';
          this.teamMembers.push({
            email: this.newTeamMember.email,
            role: this.newTeamMember.role,
            id: Math.random().toString()
          });
          this.newTeamMember = { email: '', role: 'Editör' };
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Takım üyesi eklenemedi';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Takım üyesi eklenirken hata oluştu';
        this.loading = false;
      }
    });
  }

  removeTeamMember(memberId: string): void {
    if (!confirm('Bu takım üyesini kaldırmak istediğinizden emin misiniz?')) {
      return;
    }

    this.loading = true;
    this.companyService.removeTeamMember(memberId).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Takım üyesi kaldırıldı!';
          this.teamMembers = this.teamMembers.filter(m => m.id !== memberId);
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Takım üyesi kaldırılamadı';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Takım üyesi kaldırılırken hata oluştu';
        this.loading = false;
      }
    });
  }

  updateTeamMemberRole(memberId: string, newRole: string): void {
    this.loading = true;
    this.companyService.updateTeamMemberRole(memberId, newRole).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Takım üyesi rolü güncellendi!';
          const member = this.teamMembers.find(m => m.id === memberId);
          if (member) {
            member.role = newRole;
          }
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Rol güncellenemedi';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Rol güncellenirken hata oluştu';
        this.loading = false;
      }
    });
  }

  // Payment Methods
  updateIban(): void {
    if (!this.newIban || this.newIban.trim().length === 0) {
      this.errorMessage = 'Lütfen geçerli bir IBAN girin';
      return;
    }

    const iban = this.newIban.trim().toUpperCase();
    
    // Validate IBAN format
    if (!iban.startsWith('TR')) {
      this.errorMessage = 'IBAN TR ile başlamalıdır';
      return;
    }

    if (iban.length < 20) {
      this.errorMessage = 'IBAN en az 20 karakter olmalıdır';
      return;
    }

    this.loading = true;
    this.companyService.updatePaymentMethod({ iban: iban }).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'IBAN başarıyla güncellendi!';
          this.paymentMethods.ibanFull = iban;
          this.paymentMethods.iban = this.maskIban(iban);
          this.newIban = '';
          this.showIbanForm = false;
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'IBAN güncellenemedi';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'IBAN güncellenirken hata oluştu';
        this.loading = false;
      }
    });
  }

  maskIban(iban: string): string {
    if (!iban || iban.length < 8) return iban;
    const visible = iban.substring(0, 4) + iban.substring(iban.length - 4);
    const masked = 'TR** **** **** **** **** **** **';
    return masked;
  }

  toggleAutoPayment(): void {
    this.loading = true;
    this.companyService.updateAutoPayment({
      enabled: this.paymentMethods.autoPaymentEnabled,
      threshold: this.paymentMethods.autoPaymentThreshold
    }).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = this.paymentMethods.autoPaymentEnabled 
            ? 'Otomatik ödeme etkinleştirildi!' 
            : 'Otomatik ödeme devre dışı bırakıldı!';
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Ayar güncellenemedi';
          this.paymentMethods.autoPaymentEnabled = !this.paymentMethods.autoPaymentEnabled;
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Ayar güncellenirken hata oluştu';
        this.paymentMethods.autoPaymentEnabled = !this.paymentMethods.autoPaymentEnabled;
        this.loading = false;
      }
    });
  }

  cancelIbanUpdate(): void {
    this.newIban = '';
    this.showIbanForm = false;
  }

  closeUserMenu(): void {
    this.showUserMenu = false;
  }
}