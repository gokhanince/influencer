import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface InfluencerProfile {
  id: string;
  userId: string;
  platform: string;
  username: string;
  followerCount: number;
  avgViews: number;
  engagementRate: number;
  city: string;
  niche: string;
  score: number;
  isBlacklisted: boolean;
  createdAt: string;
  profilePictureUrl?: string;
}

export interface UpdateInfluencerRequest {
  platform: string;
  username: string;
  followerCount: number;
  avgViews: number;
  engagementRate: number;
  city: string;
  niche: string;
}

@Injectable({
  providedIn: 'root'
})
export class InfluencerService {
  private apiUrl = `${environment.apiBaseUrl}/api/influencer`;

  constructor(private http: HttpClient) {}

  getProfile(): Observable<InfluencerProfile> {
    return this.http.get<InfluencerProfile>(`${this.apiUrl}/profile`);
  }

  updateProfile(profile: UpdateInfluencerRequest): Observable<InfluencerProfile> {
    return this.http.put<InfluencerProfile>(`${this.apiUrl}/profile`, profile);
  }

  getApplications(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/applications`);
  }

  getSubmissions(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/submissions`);
  }

  getEarnings(): Observable<{ totalEarnings: number }> {
    return this.http.get<{ totalEarnings: number }>(`${this.apiUrl}/earnings`);
  }

  getCampaigns(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/campaigns`);
  }

  // Settings endpoints
  updateInfluencerProfile(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/profile`, data);
  }

  updatePricing(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/pricing`, data);
  }

  updateContentPreferences(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/preferences`, data);
  }


  updatePayoutSettings(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/payout`, data);
  }

  getSocialAccounts(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/settings/social-accounts`);
  }

  connectSocialAccount(platform: string, accessToken: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/settings/social-accounts`, { platform, accessToken });
  }

  disconnectSocialAccount(platform: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/settings/social-accounts/${platform}`);
  }
}
