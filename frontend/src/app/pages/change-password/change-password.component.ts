import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-change-password',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './change-password.component.html',
  styleUrls: ['./change-password.component.scss']
})
export class ChangePasswordComponent {
  passwordForm = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };
  
  loading = false;
  successMessage = '';
  errorMessage = '';

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  updatePassword(): void {
    if (this.passwordForm.newPassword !== this.passwordForm.confirmPassword) {
      this.errorMessage = 'Yeni şifreler eşleşmiyor';
      setTimeout(() => this.errorMessage = '', 3000);
      return;
    }

    if (this.passwordForm.newPassword.length < 6) {
      this.errorMessage = 'Şifre en az 6 karakter olmalıdır';
      setTimeout(() => this.errorMessage = '', 3000);
      return;
    }

    this.loading = true;
    this.authService.changePassword(this.passwordForm.currentPassword, this.passwordForm.newPassword).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Şifre başarıyla güncellendi!';
          setTimeout(() => {
            this.successMessage = '';
            this.router.navigate(['/influencer']);
          }, 2000);
        } else {
          this.errorMessage = response.message || 'Şifre güncellenemedi';
        }
        this.loading = false;
      },
      error: (err) => {
        this.errorMessage = 'Şifre güncellenirken hata oluştu';
        this.loading = false;
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/influencer']);
  }
}
