import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, NavigationStart } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-influencer-security',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './security.component.html',
  styleUrls: ['./security.component.scss']
})
export class InfluencerSecurityComponent implements OnInit, OnDestroy {
  loading = false;
  errorMessage = '';
  successMessage = '';
  
  passwordForm = {
    currentPassword: '',
    newPassword: '',
    confirmPassword: ''
  };

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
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

  updatePassword(): void {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';
    
    if (this.passwordForm.newPassword !== this.passwordForm.confirmPassword) {
      this.errorMessage = 'Passwords do not match';
      this.loading = false;
      return;
    }

    if (this.passwordForm.newPassword.length < 6) {
      this.errorMessage = 'Password must be at least 6 characters long';
      this.loading = false;
      return;
    }

    this.authService.changePassword(this.passwordForm.currentPassword, this.passwordForm.newPassword).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Password changed successfully!';
          this.passwordForm = { currentPassword: '', newPassword: '', confirmPassword: '' };
          setTimeout(() => this.successMessage = '', 3000);
        } else {
          this.errorMessage = response.message || 'Failed to change password';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Password change error:', err);
        this.errorMessage = 'Error changing password';
        this.loading = false;
      }
    });
  }
}
