import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService, CompanyProfile } from '../../services/company.service';

@Component({
  selector: 'app-company-layout',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterOutlet],
  templateUrl: './company-layout.component.html',
  styleUrls: ['./company-layout.component.scss']
})
export class CompanyLayoutComponent implements OnInit {
  companyProfile: CompanyProfile | null = null;
  showAccountMenu = false;

  constructor(
    private authService: AuthService,
    private companyService: CompanyService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCompanyProfile();
  }

  loadCompanyProfile(): void {
    this.companyService.getProfile().subscribe({
      next: (profile) => {
        this.companyProfile = profile;
      },
      error: (err) => {
        console.error('Failed to load company profile in layout', err);
      }
    });
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  navigateToProfile(): void {
    this.showAccountMenu = false;
    this.router.navigate(['/company/settings/profile']);
  }

  navigateToSecurity(): void {
    this.showAccountMenu = false;
    this.router.navigate(['/company/settings/security']);
  }
}
