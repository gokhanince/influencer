import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';

export interface CompanyProfile {
  id: string;
  userId: string;
  companyName: string;
  sector: string;
  city: string;
  balance: number;
  createdAt: string;
}

export interface UpdateCompanyRequest {
  companyName: string;
  sector: string;
  city: string;
}

@Injectable({
  providedIn: 'root'
})
export class CompanyService {
  private apiUrl = `${environment.apiBaseUrl}/api/company`;

  constructor(private http: HttpClient) {}

  getProfile(): Observable<CompanyProfile> {
    return this.http.get<{ success: boolean, data: CompanyProfile }>(`${this.apiUrl}/profile`).pipe(
      map(response => response.data)
    );
  }

  updateProfile(profile: UpdateCompanyRequest): Observable<CompanyProfile> {
    return this.http.put<CompanyProfile>(`${this.apiUrl}/profile`, profile);
  }

  getCampaigns(): Observable<any[]> {
    return this.http.get<{ success: boolean, campaigns: any[] }>(`${this.apiUrl}/campaigns`).pipe(
      map(response => response.campaigns)
    );
  }

  getApplications(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/applications`);
  }

  getBalance(): Observable<{ balance: number }> {
    return this.http.get<{ balance: number }>(`${this.apiUrl}/balance`);
  }

  // Campaign endpoints
  createCampaign(data: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/campaigns`, data);
  }

  // Settings endpoints
  getCompanyProfile(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/settings/profile`);
  }

  updateCompanyProfile(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/profile`, data);
  }

  updateBillingInfo(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/billing`, data);
  }

  updateNotificationPreferences(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/notifications`, data);
  }

  getTeamMembers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/settings/team`);
  }

  addTeamMember(data: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/settings/team`, data);
  }

  removeTeamMember(memberId: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/settings/team/${memberId}`);
  }

  updateTeamMemberRole(memberId: string, role: string): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/team/${memberId}`, { role });
  }

  // Payment Methods endpoints
  getPaymentMethods(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/settings/payment`);
  }

  updatePaymentMethod(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/payment`, data);
  }

  updateAutoPayment(data: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/settings/payment/auto`, data);
  }

  getRecentTransactions(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/settings/transactions`);
  }
}
