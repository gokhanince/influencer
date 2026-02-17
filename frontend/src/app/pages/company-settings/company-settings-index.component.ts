import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-company-settings-index',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './company-settings-index.component.html',
  styleUrls: ['./company-settings-index.component.scss']
})
export class CompanySettingsIndexComponent implements OnInit {
  loading = false;
  successMessage = '';
  errorMessage = '';

  constructor(
    private router: Router,
    private authService: AuthService,
    private companyService: CompanyService
  ) {}

  ngOnInit() {
    // Component initialization
  }

  navigateToProfile() {
    this.router.navigate(['/company/settings/profile']);
  }

  navigateToBilling() {
    this.router.navigate(['/company/settings/billing']);
  }

  navigateToPayment() {
    this.router.navigate(['/company/settings/payment']);
  }

  navigateToNotifications() {
    this.router.navigate(['/company/settings/notifications']);
  }

  navigateToTeam() {
    this.router.navigate(['/company/settings/team']);
  }

  navigateToSecurity() {
    this.router.navigate(['/company/settings/security']);
  }
}
