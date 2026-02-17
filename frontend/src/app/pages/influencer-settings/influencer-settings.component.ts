import { Component, OnInit, ViewChild, ElementRef, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, NavigationStart } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { InfluencerService } from '../../services/influencer.service';
import { FileUploadService } from '../../services/file-upload.service';
import { OAuthService } from '../../services/oauth.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-influencer-settings',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './influencer-settings.component.html',
  styleUrls: ['./influencer-settings.component.scss']
})
export class InfluencerSettingsComponent implements OnInit, OnDestroy {
  activeTab: 'profile' | 'social' | 'pricing' | 'preferences' | 'payout' | 'security' = 'profile';
  loading = false;
  successMessage = '';
  errorMessage = '';

  // Public Profile form
  profileForm = {
    username: '',
    bio: '',
    city: '',
    niches: [] as string[],
    contactPreference: 'email'
  };

  // Pricing form
  pricingForm = {
    storyPrice: 0,
    reelPrice: 0,
    postPrice: 0,
    packagePrice: 0,
    availability: {
      Monday: true,
      Tuesday: true,
      Wednesday: false,
      Thursday: true,
      Friday: true,
      Saturday: true,
      Sunday: false
    } as { [key: string]: boolean }
  };

  // Content Preferences
  contentPreferences = {
    excludedSectors: [] as string[],
    adDisclosurePreference: 'ad',
    allowVoiceUsage: true,
    allowFaceUsage: true,
    allowContentReuse: false
  };

  // Payout Settings
  payoutForm = {
    iban: '',
    accountHolderName: '',
    payoutFrequency: 'monthly',
    taxStatus: 'sole'
  };

  // Social Accounts
  socialAccounts: any[] = [];

  // Security
  passwordForm = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };

  // Niches options
  nichesOptions = ['Fashion', 'Beauty', 'Technology', 'Travel', 'Food', 'Fitness'];
  excludedSectorsOptions = ['Alcohol & Tobacco', 'Gambling', 'Political', 'Adult Content'];

  // File upload properties
  selectedFile: File | null = null;
  uploadProgress = 0;
  isUploading = false;
  profilePictureUrl = '';

  @ViewChild('profilePictureInput') profilePictureInput!: ElementRef;

  constructor(
    private authService: AuthService,
    private influencerService: InfluencerService,
    private fileUploadService: FileUploadService,
    private oauthService: OAuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadInfluencerSettings();
    this.router.events.pipe(
      filter(event => event instanceof NavigationStart)
    ).subscribe(() => {
      this.errorMessage = '';
      this.successMessage = '';
    });
  }

  ngOnDestroy(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }

  loadInfluencerSettings(): void {
    this.loading = true;
    this.influencerService.getInfluencerProfile().subscribe({
      next: (data: any) => {
        if (data.success) {
          // Update profile form
          this.profileForm = { ...this.profileForm, ...data.data };
          
          // Update pricing form with backend data or defaults
          if (data.data.pricing) {
            this.pricingForm = { 
              ...this.pricingForm, 
              ...data.data.pricing,
              availability: { ...this.pricingForm.availability, ...data.data.pricing.availability }
            };
          }
          
          // Update content preferences
          if (data.data.preferences) {
            this.contentPreferences = { ...this.contentPreferences, ...data.data.preferences };
          }
          
          // Update payout settings
          if (data.data.payout) {
            this.payoutForm = { ...this.payoutForm, ...data.data.payout };
          }
          
          this.socialAccounts = data.data.socialAccounts || [];
          this.profilePictureUrl = data.data.profilePictureUrl || '';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading settings:', err);
        this.loading = false;
      }
    });

    // Load social accounts separately
    this.influencerService.getSocialAccounts().subscribe({
      next: (response: any) => {
        if (response.success) {
          this.socialAccounts = response.data || [];
        }
      },
      error: (err) => {
        console.error('Error loading social accounts:', err);
      }
    });
  }

  saveProfileSettings(): void {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';
    
    // Validate required fields
    if (!this.profileForm.username || this.profileForm.username.trim() === '') {
      this.errorMessage = 'Kullanıcı adı gereklidir';
      this.loading = false;
      return;
    }
    
    this.influencerService.updateInfluencerProfile(this.profileForm).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Profile updated successfully!';
          setTimeout(() => {
            this.successMessage = '';
            this.router.navigate(['/influencer']);
          }, 2000);
        } else {
          this.errorMessage = response.message || 'Failed to update profile';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Profile update error:', err);
        this.errorMessage = 'Error updating profile';
        this.loading = false;
      }
    });
  }

  savePricingSettings(): void {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';
    
    // Validate pricing values
    if (this.pricingForm.storyPrice < 0 || this.pricingForm.reelPrice < 0 || 
        this.pricingForm.postPrice < 0 || this.pricingForm.packagePrice < 0) {
      this.errorMessage = 'Fiyatlar negatif olamaz';
      this.loading = false;
      return;
    }
    
    this.influencerService.updatePricing(this.pricingForm).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Pricing updated successfully!';
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to update pricing';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Pricing update error:', err);
        this.errorMessage = 'Error updating pricing';
        this.loading = false;
      }
    });
  }

  saveContentPreferences(): void {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';
    
    this.influencerService.updateContentPreferences(this.contentPreferences).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Preferences saved successfully!';
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to save preferences';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Preferences update error:', err);
        this.errorMessage = 'Error saving preferences';
        this.loading = false;
      }
    });
  }

  savePayoutSettings(): void {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';
    
    // Validate IBAN format (basic validation)
    if (this.payoutForm.iban && !this.payoutForm.iban.startsWith('TR')) {
      this.errorMessage = 'IBAN TR ile başlamalıdır';
      this.loading = false;
      return;
    }
    
    if (this.payoutForm.iban && this.payoutForm.iban.length < 26) {
      this.errorMessage = 'IBAN en az 26 karakter olmalıdır';
      this.loading = false;
      return;
    }
    
    this.influencerService.updatePayoutSettings(this.payoutForm).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Payout settings saved!';
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to save payout settings';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Payout settings update error:', err);
        this.errorMessage = 'Error saving payout settings';
        this.loading = false;
      }
    });
  }

  connectSocialAccount(platform: string): void {
    this.loading = true;
    this.errorMessage = '';
    
    // 1. Önce boş bir popup aç (Kullanıcı etkileşimi anında olmalı, aksi halde tarayıcı engeller)
    const popup = window.open(
      '/assets/oauth-popup.html',
      'oauth',
      'width=500,height=600,scrollbars=yes,resizable=yes'
    );

    if (!popup) {
      this.errorMessage = 'Popup engellendi! Lütfen tarayıcı ayarlarından popup izinlerini kontrol edin.';
      this.loading = false;
      return;
    }

    // 2. Authorization URL'yi backend'den al
    this.oauthService.getAuthorizationUrl(platform).subscribe({
      next: (response: any) => {
        // Backend 'authUrl' dönüyor, frontend 'authorizationUrl' bekliyor olabilir. Her ikisini de kontrol et.
        const authUrl = response.authUrl || response.authorizationUrl;
        
        if (response.success && authUrl) {
          // 3. Popup'a URL'yi gönder
          setTimeout(() => {
            if (popup && !popup.closed) {
              popup.postMessage({
                type: 'oauth_url',
                authorizationUrl: authUrl
              }, window.location.origin);
            }
          }, 500);

          // 4. Popup'tan gelecek mesajı dinle
          const messageHandler = (event: MessageEvent) => {
            if (event.origin === window.location.origin && event.data.type === 'oauth_callback') {
              if (event.data.code) {
                // Kod geldi, backend'e gönderip hesabı bağla
                this.oauthService.connectSocialAccount(platform, event.data.code).subscribe({
                  next: (connectResponse) => {
                    if (connectResponse.success) {
                      this.successMessage = `${platform} başarıyla bağlandı!`;
                      this.loadSocialAccounts();
                    } else {
                      this.errorMessage = connectResponse.message || 'Hesap bağlanamadı';
                    }
                    this.loading = false;
                  },
                  error: (err) => {
                    this.errorMessage = 'Sosyal medya hesabı bağlanırken hata oluştu';
                    this.loading = false;
                  }
                });
              } else if (event.data.error) {
                this.errorMessage = event.data.error;
                this.loading = false;
              }
              window.removeEventListener('message', messageHandler);
            }
          };

          window.addEventListener('message', messageHandler);

          // Popup kapanma kontrolü
          const checkClosed = setInterval(() => {
            if (popup.closed) {
              clearInterval(checkClosed);
              if (this.loading && !this.successMessage && !this.errorMessage) {
                this.loading = false;
                this.errorMessage = 'Bağlantı işlemi iptal edildi.';
              }
            }
          }, 1000);
        } else {
          popup.close();
          this.errorMessage = response.message || 'Yetkilendirme URL\'si alınamadı';
          this.loading = false;
        }
      },
      error: (err) => {
        if (popup) popup.close();
        this.errorMessage = 'OAuth başlatılırken hata oluştu. Lütfen tekrar deneyin.';
        this.loading = false;
      }
    });
  }

  loadSocialAccounts(): void {
    this.influencerService.getSocialAccounts().subscribe({
      next: (response: any) => {
        if (response.success) {
          this.socialAccounts = response.data || [];
        }
      },
      error: (err) => {
        console.error('Error loading social accounts:', err);
      }
    });
  }

  disconnectSocialAccount(platform: string): void {
    this.loading = true;
    this.influencerService.disconnectSocialAccount(platform).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.socialAccounts = this.socialAccounts.filter(acc => acc.platform !== platform);
          this.successMessage = `${platform} disconnected successfully!`;
          setTimeout(() => this.successMessage = '', 3000);
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Error disconnecting account';
        this.loading = false;
      }
    });
  }

  getSocialAccount(platform: string): any {
    return this.socialAccounts.find(acc => acc.platform === platform);
  }

  toggleNiche(niche: string): void {
    const index = this.profileForm.niches.indexOf(niche);
    if (index > -1) {
      this.profileForm.niches.splice(index, 1);
    } else {
      this.profileForm.niches.push(niche);
    }
  }

  toggleExcludedSector(sector: string): void {
    const index = this.contentPreferences.excludedSectors.indexOf(sector);
    if (index > -1) {
      this.contentPreferences.excludedSectors.splice(index, 1);
    } else {
      this.contentPreferences.excludedSectors.push(sector);
    }
  }

  toggleAvailability(day: string): void {
    if (this.pricingForm.availability && day in this.pricingForm.availability) {
      const dayKey = day as keyof typeof this.pricingForm.availability;
      this.pricingForm.availability[dayKey] = !this.pricingForm.availability[dayKey];
    }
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
    this.router.navigate(['/influencer']);
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  // File upload methods
  triggerFileInput(): void {
    this.profilePictureInput.nativeElement.click();
  }

  onFileSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      // Validate file
      if (!this.fileUploadService.validateFileSize(file, 5)) {
        this.errorMessage = 'Dosya boyutu 5MB\'dan küçük olmalıdır';
        setTimeout(() => this.errorMessage = '', 3000);
        return;
      }

      const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/gif', 'image/webp'];
      if (!this.fileUploadService.validateFileType(file, allowedTypes)) {
        this.errorMessage = 'Sadece PNG, JPG, GIF, WebP formatları kabul edilir';
        setTimeout(() => this.errorMessage = '', 3000);
        return;
      }

      this.selectedFile = file;
      this.uploadProfilePicture();
    }
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    event.stopPropagation();
    
    const files = event.dataTransfer?.files;
    if (files && files.length > 0) {
      const file = files[0];
      this.selectedFile = file;
      this.uploadProfilePicture();
    }
  }

  uploadProfilePicture(): void {
    if (!this.selectedFile) return;

    this.isUploading = true;
    this.uploadProgress = 0;

    this.fileUploadService.uploadWithProgress(this.selectedFile, 'profile-picture').subscribe({
      next: (progress) => {
        this.uploadProgress = progress;
      },
      complete: () => {
        // Final upload
        this.fileUploadService.uploadProfilePicture(this.selectedFile!).subscribe({
          next: (response) => {
            this.isUploading = false;
            this.successMessage = 'Profil fotoğrafı başarıyla yüklendi!';
            this.profilePictureUrl = response.filePath;
            this.selectedFile = null;
            this.uploadProgress = 0;
            setTimeout(() => this.successMessage = '', 3000);
          },
          error: (err) => {
            this.isUploading = false;
            this.errorMessage = 'Profil fotoğrafı yüklenemedi';
            this.selectedFile = null;
            this.uploadProgress = 0;
            setTimeout(() => this.errorMessage = '', 3000);
          }
        });
      },
      error: (err) => {
        this.isUploading = false;
        this.errorMessage = 'Profil fotoğrafı yüklenemedi';
        this.selectedFile = null;
        this.uploadProgress = 0;
        setTimeout(() => this.errorMessage = '', 3000);
      }
    });
  }
}
