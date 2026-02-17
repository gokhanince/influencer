import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, NavigationStart } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { InfluencerService } from '../../services/influencer.service';
import { OAuthService } from '../../services/oauth.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-influencer-social',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './social.component.html',
  styleUrls: ['./social.component.scss']
})
export class InfluencerSocialComponent implements OnInit, OnDestroy {
  loading = false;
  errorMessage = '';
  successMessage = '';
  socialAccounts: any[] = [];

  constructor(
    private authService: AuthService,
    private influencerService: InfluencerService,
    private oauthService: OAuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadSocialAccounts();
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

  loadSocialAccounts(): void {
    this.loading = true;
    this.influencerService.getSocialAccounts().subscribe({
      next: (response: any) => {
        if (response.success) {
          this.socialAccounts = response.data || [];
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading social accounts:', err);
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
        const authUrl = response.authUrl || response.authorizationUrl || response.data?.authUrl || response.data?.authorizationUrl;
        
        if (authUrl) {
          // 3. Popup'a OAuth URL'yi gönder
          popup.postMessage({ type: 'OAUTH_URL', url: authUrl }, '*');
          
          // 4. Callback'i dinle
          const messageHandler = (event: MessageEvent) => {
            if (event.data.type === 'OAUTH_CALLBACK') {
              popup.close();
              window.removeEventListener('message', messageHandler);
              
              if (event.data.success) {
                // 5. Backend'e access token'ı göndererek hesabı bağla
                this.influencerService.connectSocialAccount(platform, event.data.code).subscribe({
                  next: (connectResponse: any) => {
                    if (connectResponse.success) {
                      this.successMessage = `${platform} connected successfully!`;
                      this.loadSocialAccounts(); // Hesap listesini yenile
                      setTimeout(() => this.successMessage = '', 3000);
                    } else {
                      this.errorMessage = connectResponse.message || `Failed to connect ${platform}`;
                    }
                  },
                  error: (err) => {
                    console.error('Social account connection error:', err);
                    this.errorMessage = `Error connecting ${platform}`;
                  }
                });
              } else {
                this.errorMessage = event.data.error || `Failed to authenticate ${platform}`;
              }
              this.loading = false;
            }
          };
          
          window.addEventListener('message', messageHandler);
          
          // Timeout için 5 dakika sonra dinlemeyi bırak
          setTimeout(() => {
            window.removeEventListener('message', messageHandler);
            if (!popup.closed) {
              popup.close();
              this.loading = false;
            }
          }, 300000);
        } else {
          popup.close();
          this.errorMessage = 'Authorization URL not received from server';
          this.loading = false;
        }
      },
      error: (err) => {
        console.error('OAuth URL error:', err);
        popup.close();
        this.errorMessage = 'Error initiating OAuth flow';
        this.loading = false;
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
        console.error('Error disconnecting account:', err);
        this.errorMessage = 'Error disconnecting account';
        this.loading = false;
      }
    });
  }

  getSocialAccount(platform: string): any {
    return this.socialAccounts.find(acc => acc.platform === platform);
  }
}
