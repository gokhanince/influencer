import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, NavigationStart } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { InfluencerService } from '../../services/influencer.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-influencer-preferences',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './preferences.component.html',
  styleUrls: ['./preferences.component.scss']
})
export class InfluencerPreferencesComponent implements OnInit, OnDestroy {
  loading = false;
  errorMessage = '';
  successMessage = '';
  
  // Content Preferences
  contentPreferences = {
    excludedSectors: [] as string[],
    adDisclosurePreference: 'ad',
    allowVoiceUsage: true,
    allowFaceUsage: true,
    allowContentReuse: false
  };

  availableSectors = [
    'Alkollü İçecekler', 'Tütün Ürünleri', 'Bahis ve Kumar', 
    'Silah ve Askeri Ürünler', 'Yetişkin İçerikler', 'Politika',
    'Din ve İnanç', 'Sağlık ve İlaç', 'Finans ve Yatırım',
    'Eğitim', 'Teknoloji', 'Moda', 'Gıda', 'Seyahat'
  ];

  constructor(
    private authService: AuthService,
    private influencerService: InfluencerService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadPreferencesData();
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

  loadPreferencesData(): void {
    this.loading = true;
    this.influencerService.getInfluencerProfile().subscribe({
      next: (data: any) => {
        if (data.success && data.data.preferences) {
          this.contentPreferences = { ...this.contentPreferences, ...data.data.preferences };
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading preferences data:', err);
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

  toggleExcludedSector(sector: string): void {
    const index = this.contentPreferences.excludedSectors.indexOf(sector);
    if (index > -1) {
      this.contentPreferences.excludedSectors.splice(index, 1);
    } else {
      this.contentPreferences.excludedSectors.push(sector);
    }
  }
}
