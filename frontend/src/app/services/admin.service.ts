import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private apiUrl = `${environment.apiBaseUrl}/api/admin`;

  constructor(private http: HttpClient) {}

  // Users Management
  getAllUsers(query?: string): Observable<any> {
    let params = new HttpParams();
    if (query) {
      params = params.set('query', query);
    }
    return this.http.get<any>(`${this.apiUrl}/users`, { params });
  }

  createUser(user: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/users`, user);
  }

  searchUsers(query: string): Observable<any> {
    return this.getAllUsers(query);
  }

  banUser(userId: string): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/users/${userId}/ban`, {});
  }

  unbanUser(userId: string): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/users/${userId}/unban`, {});
  }

  suspendUser(userId: string, reason: string): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/users/${userId}/suspend`, { reason });
  }

  unsuspendUser(userId: string): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/users/${userId}/unsuspend`, {});
  }

  // Campaigns Management
  getAllCampaigns(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/campaigns`);
  }

  createCampaign(campaign: any): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/campaigns`, campaign);
  }

  approveCampaign(campaignId: string): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/campaigns/${campaignId}/approve`, {});
  }

  rejectCampaign(campaignId: string): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/campaigns/${campaignId}/reject`, {});
  }

  pauseCampaign(campaignId: string): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/campaigns/${campaignId}/pause`, {});
  }

  activateCampaign(campaignId: string): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/campaigns/${campaignId}/activate`, {});
  }

  cancelCampaign(campaignId: string): Observable<any> {
    return this.http.patch<any>(`${this.apiUrl}/campaigns/${campaignId}/cancel`, {});
  }

  // Analytics
  getAnalytics(): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/analytics`);
  }

  getAnalyticsSummary(): Observable<any> {
    return this.getAnalytics();
  }

  // Complaints Management
  getComplaints(skip: number = 0, take: number = 50): Observable<any> {
    let params = new HttpParams()
      .set('skip', skip.toString())
      .set('take', take.toString());
    return this.http.get<any>(`${this.apiUrl}/complaints`, { params });
  }

  updateComplaintStatus(complaintId: string, status: string, adminNote?: string): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/complaints/${complaintId}/status`, {
      status,
      adminNote
    });
  }

  // Payments Management
  releasePayment(paymentId: string): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/payments/${paymentId}/release`, {});
  }

  // Audit Logs
  getAuditLogs(skip: number = 0, take: number = 100): Observable<any> {
    let params = new HttpParams()
      .set('skip', skip.toString())
      .set('take', take.toString());
    return this.http.get<any>(`${this.apiUrl}/audit-logs`, { params });
  }

  getUserAuditLogs(userId: string): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/audit-logs/user/${userId}`);
  }
}
