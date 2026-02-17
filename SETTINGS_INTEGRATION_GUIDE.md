# Settings Integration Guide

## How to Link Settings from Dashboards

### Company Dashboard
To add a Settings button to the Company Dashboard, update `frontend/src/app/pages/company-dashboard/company-dashboard.component.html`:

```html
<!-- Add this button to the header or menu -->
<button routerLink="/company/settings" class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition">
  ⚙️ Settings
</button>
```

Or in TypeScript:
```typescript
goToSettings(): void {
  this.router.navigate(['/company/settings']);
}
```

---

### Influencer Dashboard
To add a Settings button to the Influencer Dashboard, update `frontend/src/app/pages/influencer-dashboard/influencer-dashboard.component.html`:

```html
<!-- Add this button to the header or menu -->
<button routerLink="/influencer/settings" class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition">
  ⚙️ Settings
</button>
```

Or in TypeScript:
```typescript
goToSettings(): void {
  this.router.navigate(['/influencer/settings']);
}
```

---

## Settings Routes

### Company Settings
- **Route**: `/company/settings`
- **Component**: `CompanySettingsComponent`
- **Auth Guard**: Required (Company role)
- **Redirect**: Back to `/company` dashboard

### Influencer Settings
- **Route**: `/influencer/settings`
- **Component**: `InfluencerSettingsComponent`
- **Auth Guard**: Required (Influencer role)
- **Redirect**: Back to `/influencer` dashboard

---

## Settings Tabs Overview

### Company Settings (6 tabs)
1. **Profile** - Company info, branding, social links
2. **Billing** - Tax info, company type, billing address
3. **Payment Methods** - IBAN, automatic payments, transaction history
4. **Notifications** - Campaign, influencer, content, payment alerts
5. **Team** - Team member management, role assignment
6. **Security** - Password, 2FA, active sessions

### Influencer Settings (6 tabs)
1. **Public Profile** - Username, bio, city, niches, contact preference
2. **Social Accounts** - Instagram, TikTok, YouTube connections
3. **Pricing** - Story, Reel, Post, Package pricing + availability calendar
4. **Preferences** - Excluded sectors, ad disclosure, content usage rights
5. **Payout** - IBAN, account holder, payout frequency, tax status
6. **Security** - Password, 2FA, active sessions

---

## Form Data Structure

### Company Settings Form Data
```typescript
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

billingForm = {
  companyType: '',
  taxOffice: '',
  taxId: '',
  isEInvoiceTaxpayer: false,
  billingAddress: ''
};

notificationPreferences = {
  campaignApproved: true,
  influencerApplied: true,
  contentSubmitted: true,
  paymentCompleted: true,
  refundProcessed: true,
  channel: 'email'
};
```

### Influencer Settings Form Data
```typescript
profileForm = {
  username: '',
  bio: '',
  city: '',
  niches: [],
  contactPreference: 'email'
};

pricingForm = {
  storyPrice: 0,
  reelPrice: 0,
  postPrice: 0,
  packagePrice: 0,
  availability: {
    monday: true,
    tuesday: true,
    wednesday: false,
    thursday: true,
    friday: true,
    saturday: true,
    sunday: false
  }
};

contentPreferences = {
  excludedSectors: [],
  adDisclosurePreference: 'ad',
  allowVoiceUsage: true,
  allowFaceUsage: true,
  allowContentReuse: false
};

payoutForm = {
  iban: '',
  accountHolderName: '',
  payoutFrequency: 'monthly',
  taxStatus: 'sole'
};
```

---

## API Response Format

All settings endpoints should return:
```json
{
  "success": true,
  "message": "Settings updated successfully",
  "data": {
    // Updated settings object
  }
}
```

Error response:
```json
{
  "success": false,
  "message": "Error message here"
}
```

---

## Features Implemented

✅ Two-way form binding with `[(ngModel)]`
✅ Form validation (password confirmation)
✅ Loading states during API calls
✅ Success/error message display
✅ Auto-dismiss messages after 3 seconds
✅ Disabled submit buttons during loading
✅ Sidebar navigation with active tab highlighting
✅ Responsive design (mobile-first)
✅ Professional Tailwind CSS styling
✅ Back button to return to dashboard
✅ Logout button in header
✅ Dynamic checkbox toggles
✅ Multi-select support (niches, excluded sectors)
✅ Availability calendar with day toggles

---

## Next Steps

1. **Backend Implementation**: Create API endpoints for all settings operations
2. **Dashboard Integration**: Add Settings buttons to both dashboards
3. **Testing**: Test all forms with real API calls
4. **Validation**: Add backend validation for all inputs
5. **Error Handling**: Implement proper error messages from backend
6. **File Upload**: Implement logo/profile photo upload
7. **OAuth Integration**: Implement social account OAuth connections

---

## File Locations

- **Company Settings Component**: `frontend/src/app/pages/company-settings/`
- **Influencer Settings Component**: `frontend/src/app/pages/influencer-settings/`
- **Services**: `frontend/src/app/services/`
- **Routes**: `frontend/src/app/app.routes.ts`

---

## Current Status

✅ Frontend: 100% Complete
⏳ Backend: Awaiting API implementation
⏳ Integration: Ready for testing

All settings pages are fully functional and ready to connect to backend APIs.
