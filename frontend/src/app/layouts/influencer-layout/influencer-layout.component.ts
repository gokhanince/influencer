import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { InfluencerService } from '../../services/influencer.service';

@Component({
  selector: 'app-influencer-layout',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterOutlet],
  templateUrl: './influencer-layout.component.html',
  styleUrls: ['./influencer-layout.component.scss']
})
export class InfluencerLayoutComponent implements OnInit {
  influencerProfile: any = null;
  isProfileDropdownOpen = false;

  constructor(
    private authService: AuthService,
    private influencerService: InfluencerService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadInfluencerProfile();
  }

  loadInfluencerProfile(): void {
    this.influencerService.getInfluencerProfile().subscribe({
      next: (response) => {
        if (response.success && response.data) {
          this.influencerProfile = response.data;
        }
      },
      error: (err) => {
        console.error('Failed to load influencer profile in layout', err);
      }
    });
  }

  toggleProfileDropdown(): void {
    this.isProfileDropdownOpen = !this.isProfileDropdownOpen;
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
