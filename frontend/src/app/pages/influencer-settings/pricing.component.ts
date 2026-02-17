import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, NavigationStart } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { InfluencerService } from '../../services/influencer.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-influencer-pricing',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './pricing.component.html',
  styleUrls: ['./pricing.component.scss']
})
export class InfluencerPricingComponent implements OnInit, OnDestroy {
  loading = false;
  errorMessage = '';
  successMessage = '';
  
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

  constructor(
    private authService: AuthService,
    private influencerService: InfluencerService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadPricingData();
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

  loadPricingData(): void {
    this.loading = true;
    this.influencerService.getInfluencerProfile().subscribe({
      next: (data: any) => {
        if (data.success && data.data.pricing) {
          this.pricingForm = { 
            ...this.pricingForm, 
            ...data.data.pricing,
            availability: { ...this.pricingForm.availability, ...data.data.pricing.availability }
          };
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading pricing data:', err);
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

  toggleAvailability(day: string): void {
    if (this.pricingForm.availability && day in this.pricingForm.availability) {
      const dayKey = day as keyof typeof this.pricingForm.availability;
      this.pricingForm.availability[dayKey] = !this.pricingForm.availability[dayKey];
    }
  }
}
