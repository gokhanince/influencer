import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-company-security',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './company-security.component.html',
  styleUrls: ['./company-security.component.scss']
})
export class CompanySecurityComponent implements OnInit {
  loading = false;
  successMessage = '';
  errorMessage = '';

  // Password change form
  passwordForm = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };

  // Two-factor authentication
  twoFactorEnabled = false;

  constructor(
    private router: Router,
    private authService: AuthService,
    private companyService: CompanyService
  ) {}

  ngOnInit() {
    this.loadSecuritySettings();
  }

  loadSecuritySettings() {
    this.loading = true;
    // TODO: Implement security settings API call
    // this.companyService.getSecuritySettings().subscribe({
    //   next: (data) => {
    //     this.twoFactorEnabled = data.twoFactorEnabled || false;
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Güvenlik ayarları yüklenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary mock data
    setTimeout(() => {
      this.loading = false;
    }, 1000);
  }

  changePassword() {
    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    // Validate passwords
    if (this.passwordForm.newPassword !== this.passwordForm.confirmPassword) {
      this.errorMessage = 'Yeni şifreler eşleşmiyor';
      this.loading = false;
      return;
    }

    if (this.passwordForm.newPassword.length < 8) {
      this.errorMessage = 'Yeni şifre en az 8 karakter olmalıdır';
      this.loading = false;
      return;
    }

    // TODO: Implement change password API call
    // this.authService.changePassword({
    //   currentPassword: this.passwordForm.currentPassword,
    //   newPassword: this.passwordForm.newPassword
    // }).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Şifreniz başarıyla değiştirildi';
    //     this.resetPasswordForm();
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Şifre değiştirilirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Şifreniz başarıyla değiştirildi';
      this.resetPasswordForm();
      this.loading = false;
    }, 1000);
  }

  hasLowerCaseAndUpperCase(password: string): boolean {
    return /[a-z]/.test(password) && /[A-Z]/.test(password);
  }

  hasNumber(password: string): boolean {
    return /\d/.test(password);
  }

  hasSpecialChar(password: string): boolean {
    return /[^a-zA-Z\d]/.test(password);
  }

  toggleTwoFactor() {
    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    // TODO: Implement toggle 2FA API call
    // this.companyService.toggleTwoFactor().subscribe({
    //   next: (response) => {
    //     this.twoFactorEnabled = !this.twoFactorEnabled;
    //     this.successMessage = this.twoFactorEnabled ? 
    //       'İki faktörlü kimlik doğrulama etkinleştirildi' : 
    //       'İki faktörlü kimlik doğrulama devre dışı bırakıldı';
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'İki faktörlü kimlik doğrulama ayarlanırken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.twoFactorEnabled = !this.twoFactorEnabled;
      this.successMessage = this.twoFactorEnabled ? 
        'İki faktörlü kimlik doğrulama etkinleştirildi' : 
        'İki faktörlü kimlik doğrulama devre dışı bırakıldı';
      this.loading = false;
    }, 1000);
  }

  resetPasswordForm() {
    this.passwordForm = {
      currentPassword: '',
      newPassword: '',
      confirmPassword: ''
    };
  }

  getPasswordStrength(password: string): { strength: string; color: string } {
    if (!password) return { strength: 'Zayıf', color: '#dc3545' };
    
    let strength = 0;
    if (password.length >= 8) strength++;
    if (password.length >= 12) strength++;
    if (/[a-z]/.test(password) && /[A-Z]/.test(password)) strength++;
    if (/\d/.test(password)) strength++;
    if (/[^a-zA-Z\d]/.test(password)) strength++;

    switch (strength) {
      case 0:
      case 1:
        return { strength: 'Zayıf', color: '#dc3545' };
      case 2:
      case 3:
        return { strength: 'Orta', color: '#ffc107' };
      case 4:
      case 5:
        return { strength: 'Güçlü', color: '#28a745' };
      default:
        return { strength: 'Zayıf', color: '#dc3545' };
    }
  }
}
