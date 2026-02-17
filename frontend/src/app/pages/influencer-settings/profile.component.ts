import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, NavigationStart } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { InfluencerService } from '../../services/influencer.service';
import { FileUploadService } from '../../services/file-upload.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-influencer-profile',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss']
})
export class InfluencerProfileComponent implements OnInit, OnDestroy {
  loading = false;
  errorMessage = '';
  successMessage = '';
  profilePictureUrl = '';
  
  profileForm = {
    platform: 'instagram',
    username: '',
    followerCount: 0,
    avgViews: 0,
    engagementRate: 0,
    city: '',
    niche: '',
    bio: '',
    niches: [] as string[]
  };

  availableNiches = [
    'Fashion', 'Beauty', 'Travel', 'Food', 'Fitness', 
    'Technology', 'Gaming', 'Lifestyle', 'Music', 'Art',
    'Photography', 'Sports', 'Health', 'Education', 'Entertainment'
  ];

  constructor(
    private authService: AuthService,
    private influencerService: InfluencerService,
    private fileUploadService: FileUploadService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadProfileData();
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

  loadProfileData(): void {
    this.loading = true;
    this.influencerService.getInfluencerProfile().subscribe({
      next: (data: any) => {
        if (data.success) {
          this.profileForm = { ...this.profileForm, ...data.data };
          this.profilePictureUrl = data.data.profilePictureUrl || '';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading profile:', err);
        this.loading = false;
      }
    });
  }

  saveProfileSettings(): void {
    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';
    
    // Validate required fields
    if (!this.profileForm.username || this.profileForm.username.trim() === '') {
      this.errorMessage = 'Kullanıcı adı gereklidir';
      this.loading = false;
      return;
    }
    
    this.influencerService.updateInfluencerProfile(this.profileForm).subscribe({
      next: (response: any) => {
        if (response.success) {
          this.successMessage = 'Profile updated successfully!';
          setTimeout(() => {
            this.successMessage = '';
            this.router.navigate(['/influencer']);
          }, 2000);
        } else {
          this.errorMessage = response.message || 'Failed to update profile';
        }
        this.loading = false;
      },
      error: (err) => {
        console.error('Profile update error:', err);
        this.errorMessage = 'Error updating profile';
        this.loading = false;
      }
    });
  }

  toggleNiche(niche: string): void {
    const index = this.profileForm.niches.indexOf(niche);
    if (index > -1) {
      this.profileForm.niches.splice(index, 1);
    } else {
      this.profileForm.niches.push(niche);
    }
  }

  onProfilePictureChange(event: any): void {
    const file = event.target.files[0];
    if (file) {
      this.loading = true;
      this.fileUploadService.uploadProfilePicture(file).subscribe({
        next: (response: any) => {
          if (response.success) {
            this.profilePictureUrl = response.data.url;
            this.successMessage = 'Profile picture updated!';
            setTimeout(() => this.successMessage = '', 3000);
          } else {
            this.errorMessage = response.message || 'Failed to upload profile picture';
          }
          this.loading = false;
        },
        error: (err) => {
          console.error('Profile picture upload error:', err);
          this.errorMessage = 'Error uploading profile picture';
          this.loading = false;
        }
      });
    }
  }
}
