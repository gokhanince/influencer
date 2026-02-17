import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export interface Campaign {
  id: string;
  title: string;
  description?: string;
  targetCity: string;
  sector: string;
  totalBudget: number;
  contentType: string;
  startDate: string;
  endDate: string;
  minFollowers: number;
  status: string;
  createdAt: string;
  companyId: string;
}

export interface CreateCampaignRequest {
  title: string;
  targetCity: string;
  sector: string;
  totalBudget: number;
  contentType: number;
  startDate: string;
  endDate: string;
  minFollowers: number;
  cityFilter?: string;
  mandatoryTags?: string[];
  captionTemplate?: string;
}

@Injectable({
  providedIn: 'root'
})
export class CampaignService {
  private apiUrl = 'http://localhost:5002/api/company';

  constructor(private http: HttpClient) {}

  getCampaigns(): Observable<Campaign[]> {
    return this.http.get<Campaign[]>(`http://localhost:5002/api/public/campaigns`);
  }

  getCampaignById(id: string): Observable<Campaign> {
    return this.http.get<{ success: boolean, campaign: Campaign }>(`${this.apiUrl}/campaigns/${id}`).pipe(
      map(response => response.campaign)
    );
  }

  createCampaign(campaign: CreateCampaignRequest): Observable<Campaign> {
    return this.http.post<Campaign>(`${this.apiUrl}/campaigns`, campaign);
  }

  updateCampaign(id: string, campaign: Partial<CreateCampaignRequest>): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/campaigns/${id}`, campaign);
  }

  deleteCampaign(id: string): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/campaigns/${id}`);
  }

  getCompanyCampaigns(): Observable<Campaign[]> {
    return this.http.get<{ campaigns: Campaign[] }>(`${this.apiUrl}/campaigns`).pipe(
      map(response => response.campaigns || [])
    );
  }
}
