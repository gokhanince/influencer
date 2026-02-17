import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SearchFilters } from '../../services/search.service';

@Component({
  selector: 'app-search-filter',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './search-filter.component.html',
  styleUrls: ['./search-filter.component.scss']
})
export class SearchFilterComponent implements OnInit {
  @Output() filtersChanged = new EventEmitter<SearchFilters>();

  filters: SearchFilters = {
    page: 1,
    pageSize: 10,
    sector: '',
    city: '',
    minBudget: undefined,
    maxBudget: undefined,
    sortBy: 'createdAt',
    ascending: false,
    searchTerm: ''
  };

  sectors = ['Tech', 'Fashion', 'Beauty', 'Food', 'Travel', 'Fitness', 'Entertainment'];
  cities = ['Istanbul', 'Ankara', 'Izmir', 'Antalya', 'Bursa', 'Gaziantep'];
  sortOptions = [
    { value: 'createdAt', label: 'Date' },
    { value: 'budget', label: 'Budget' },
    { value: 'applications', label: 'Applications' }
  ];

  ngOnInit(): void {
    this.onFilterChange();
  }

  onFilterChange(): void {
    this.filters.page = 1; // Reset to first page when filters change
    this.filtersChanged.emit(this.filters);
  }

  onPageChange(page: number): void {
    this.filters.page = page;
    this.filtersChanged.emit(this.filters);
  }

  onPageSizeChange(): void {
    this.filters.page = 1;
    this.filtersChanged.emit(this.filters);
  }

  resetFilters(): void {
    this.filters = {
      page: 1,
      pageSize: 10,
      sector: '',
      city: '',
      minBudget: undefined,
      maxBudget: undefined,
      sortBy: 'createdAt',
      ascending: false,
      searchTerm: ''
    };
    this.onFilterChange();
  }

  toggleSortOrder(): void {
    this.filters.ascending = !this.filters.ascending;
    this.onFilterChange();
  }
}
