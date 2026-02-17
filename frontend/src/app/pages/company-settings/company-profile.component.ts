import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-company-profile',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './company-profile.component.html',
  styleUrls: ['./company-profile.component.scss']
})
export class CompanyProfileComponent implements OnInit {
  loading = false;
  successMessage = '';
  errorMessage = '';

  // Profile form
  profileForm = {
    companyName: '',
    brandName: '',
    sector: '',
    city: '',
    description: '',
    website: '',
    instagram: '',
    facebook: '',
    linkedin: ''
  };

  constructor(
    private router: Router,
    private authService: AuthService,
    private companyService: CompanyService
  ) {}

  ngOnInit() {
    this.loadProfile();
  }

  loadProfile() {
    this.loading = true;
    this.companyService.getCompanyProfile().subscribe({
      next: (data) => {
        this.profileForm = {
          companyName: data.companyName || '',
          brandName: data.brandName || '',
          sector: data.sector || '',
          city: data.city || '',
          description: data.description || '',
          website: data.website || '',
          instagram: data.instagram || '',
          facebook: data.facebook || '',
          linkedin: data.linkedin || ''
        };
        this.loading = false;
      },
      error: (error) => {
        this.errorMessage = 'Profil yüklenirken hata oluştu';
        this.loading = false;
      }
    });
  }

  updateProfile() {
    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    this.companyService.updateProfile(this.profileForm).subscribe({
      next: (response) => {
        this.successMessage = 'Profil başarıyla güncellendi';
        this.loading = false;
      },
      error: (error) => {
        this.errorMessage = 'Profil güncellenirken hata oluştu';
        this.loading = false;
      }
    });
  }

  cancel() {
    this.loadProfile();
    this.successMessage = '';
    this.errorMessage = '';
  }
}
