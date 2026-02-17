import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface PaginatedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface Campaign {
  id: string;
  title: string;
  sector: string;
  targetCity: string;
  totalBudget: number;
  status: string;
  createdAt: string;
  applications?: any[];
}

export interface SearchFilters {
  page?: number;
  pageSize?: number;
  sector?: string;
  city?: string;
  minBudget?: number;
  maxBudget?: number;
  sortBy?: string;
  ascending?: boolean;
  searchTerm?: string;
}

@Injectable({
  providedIn: 'root'
})
export class SearchService {
  private apiUrl = '/api/campaign';

  constructor(private http: HttpClient) { }

  /**
   * Search campaigns with filters and pagination
   */
  searchCampaigns(filters: SearchFilters): Observable<PaginatedResponse<Campaign>> {
    let params = new HttpParams();

    if (filters.page) params = params.set('page', filters.page.toString());
    if (filters.pageSize) params = params.set('pageSize', filters.pageSize.toString());
    if (filters.sector) params = params.set('sector', filters.sector);
    if (filters.city) params = params.set('city', filters.city);
    if (filters.minBudget) params = params.set('minBudget', filters.minBudget.toString());
    if (filters.maxBudget) params = params.set('maxBudget', filters.maxBudget.toString());
    if (filters.sortBy) params = params.set('sortBy', filters.sortBy);
    if (filters.ascending !== undefined) params = params.set('ascending', filters.ascending.toString());

    return this.http.get<PaginatedResponse<Campaign>>(`${this.apiUrl}/list`, { params });
  }

  /**
   * Get company campaigns with pagination
   */
  getCompanyCampaigns(filters: SearchFilters): Observable<PaginatedResponse<Campaign>> {
    let params = new HttpParams();

    if (filters.page) params = params.set('page', filters.page.toString());
    if (filters.pageSize) params = params.set('pageSize', filters.pageSize.toString());
    if (filters.sortBy) params = params.set('sortBy', filters.sortBy);
    if (filters.ascending !== undefined) params = params.set('ascending', filters.ascending.toString());

    return this.http.get<PaginatedResponse<Campaign>>(`${this.apiUrl}/company/list`, { params });
  }

  /**
   * Get unique sectors for filter dropdown
   */
  getSectors(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/sectors`);
  }

  /**
   * Get unique cities for filter dropdown
   */
  getCities(): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/cities`);
  }
}
