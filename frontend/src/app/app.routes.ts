import { Routes } from '@angular/router';
import { InfluencerDashboardComponent } from './pages/influencer-dashboard/influencer-dashboard.component';
import { InfluencerLayoutComponent } from './layouts/influencer-layout/influencer-layout.component';
import { authGuard } from './guards/auth.guard';
import { LoginComponent } from './pages/login/login.component';
import { RegisterComponent } from './pages/register/register.component';
import { InfluencerSettingsIndexComponent } from './pages/influencer-settings/index.component';
import { InfluencerProfileComponent } from './pages/influencer-settings/profile.component';
import { InfluencerSocialComponent } from './pages/influencer-settings/social.component';
import { InfluencerPricingComponent } from './pages/influencer-settings/pricing.component';
import { InfluencerPreferencesComponent } from './pages/influencer-settings/preferences.component';
import { InfluencerPayoutComponent } from './pages/influencer-settings/payout.component';
import { InfluencerSecurityComponent } from './pages/influencer-settings/security.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  {
    path: 'influencer',
    component: InfluencerLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: '', component: InfluencerDashboardComponent },
      {
        path: 'settings',
        children: [
          { path: '', component: InfluencerSettingsIndexComponent },
          { path: 'profile', component: InfluencerProfileComponent },
          { path: 'social', component: InfluencerSocialComponent },
          { path: 'pricing', component: InfluencerPricingComponent },
          { path: 'preferences', component: InfluencerPreferencesComponent },
          { path: 'payout', component: InfluencerPayoutComponent },
          { path: 'security', component: InfluencerSecurityComponent }
        ]
      }
    ]
  },
  { path: '', redirectTo: '/influencer', pathMatch: 'full' },
  { path: '**', redirectTo: '/influencer' }
];
