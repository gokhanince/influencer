import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface OAuthResponse {
  success: boolean;
  authorizationUrl?: string;
  message?: string;
}

export interface ConnectResponse {
  success: boolean;
  message: string;
  data?: {
    platform: string;
    username: string;
    followers: number;
    profileImageUrl: string;
  };
}

@Injectable({
  providedIn: 'root'
})
export class OAuthService {
  private apiUrl = `${environment.apiBaseUrl}/api/oauth`;

  constructor(private http: HttpClient) {}

  /**
   * Get OAuth authorization URL for social platform
   */
  getAuthorizationUrl(platform: string): Observable<OAuthResponse> {
    return this.http.get<OAuthResponse>(`${this.apiUrl}/authorize/${platform}`);
  }

  /**
   * Connect social account with authorization code
   */
  connectSocialAccount(platform: string, code: string): Observable<ConnectResponse> {
    return this.http.post<ConnectResponse>(`${this.apiUrl}/connect/${platform}`, { code });
  }

  /**
   * Disconnect social account
   */
  disconnectSocialAccount(platform: string): Observable<{ success: boolean; message: string }> {
    return this.http.delete<{ success: boolean; message: string }>(`${this.apiUrl}/disconnect/${platform}`);
  }

  /**
   * Open OAuth popup window
   */
  openOAuthPopup(authorizationUrl: string): Promise<{ code: string; error?: string }> {
    return new Promise((resolve) => {
      console.log('Opening OAuth popup with URL:', authorizationUrl);
      
      try {
        // Open popup with our custom HTML file
        const popup = window.open(
          '/assets/oauth-popup.html',
          'oauth',
          'width=500,height=600,scrollbars=yes,resizable=yes'
        );
        
        if (!popup) {
          console.error('Popup blocked by browser');
          // Fallback: try direct redirect
          window.location.href = authorizationUrl;
          resolve({ code: '', error: 'Popup blocked by browser. Redirecting to Instagram...' });
          return;
        }
        
        console.log('Popup opened successfully');
        
        // Send authorization URL to popup
        setTimeout(() => {
          if (popup && !popup.closed) {
            popup.postMessage({
              type: 'oauth_url',
              authorizationUrl: authorizationUrl
            }, window.location.origin);
          }
        }, 500);
        
        const checkClosed = setInterval(() => {
          if (popup?.closed) {
            console.log('Popup closed by user');
            clearInterval(checkClosed);
            resolve({ code: '', error: 'Popup closed by user' });
          }
        }, 1000);
        
        // Listen for messages from popup
        const messageHandler = (event: MessageEvent) => {
          console.log('Received message from popup:', event.data);
          
          if (event.origin === window.location.origin && event.data.type === 'oauth_callback') {
            console.log('OAuth callback received:', event.data);
            clearInterval(checkClosed);
            popup?.close();
            window.removeEventListener('message', messageHandler);
            resolve({ code: event.data.code });
          }
        };
        
        window.addEventListener('message', messageHandler);
        
        // Fallback: Check if popup was blocked after 5 seconds
        setTimeout(() => {
          if (popup && popup.closed === false) {
            console.log('Popup was blocked or failed to open');
            clearInterval(checkClosed);
            window.removeEventListener('message', messageHandler);
            // Fallback: try direct redirect
            window.location.href = authorizationUrl;
            resolve({ code: '', error: 'Popup was blocked. Redirecting to Instagram...' });
          }
        }, 5000);
        
      } catch (error) {
        console.error('Error opening popup:', error);
        // Fallback: try direct redirect
        window.location.href = authorizationUrl;
        resolve({ code: '', error: 'Failed to open popup. Redirecting to Instagram...' });
      }
    });
  }
}
