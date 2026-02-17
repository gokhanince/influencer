import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, NavigationStart } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { InfluencerService } from '../../services/influencer.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-influencer-payout',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './payout.component.html',
  styleUrls: ['./payout.component.scss']
})
export class InfluencerPayoutComponent implements OnInit, OnDestroy {
  loading = false;
  errorMessage = '';
  successMessage = '';
  
  // Payout Settings
  payoutForm = {
    iban: '',
    bankName: '',
    accountHolder: '',
    swiftCode: '',
    bankAddress: ''
  };

  constructor(
    private authService: AuthService,
    private influencerService: InfluencerService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadPayoutData();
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

  loadPayoutData(): void {
    this.loading = true;
    this.influencerService.getInfluencerProfile().subscribe({
      next: (data: any) => {
        if (data.success && data.data.payout) {
          this.payoutForm = { ...this.payoutForm, ...data.data.payout };
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading payout data:', err);
        this.loading = false;
      }
    });
  }

  savePayoutSettings(): void {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';
    
    // Validate IBAN format (basic validation)
    if (this.payoutForm.iban && !this.payoutForm.iban.startsWith('TR')) {
      this.errorMessage = 'IBAN TR ile başlamalıdır';
      this.loading = false;
      return;
    }
    
    if (this.payoutForm.iban && this.payoutForm.iban.length < 26) {
      this.errorMessage = 'IBAN en az 26 karakter olmalıdır';
      this.loading = false;
      return;
    }
    
    this.influencerService.updatePayoutSettings(this.payoutForm).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Payout settings saved!';
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to save payout settings';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Payout settings update error:', err);
        this.errorMessage = 'Error saving payout settings';
        this.loading = false;
      }
    });
  }
}
