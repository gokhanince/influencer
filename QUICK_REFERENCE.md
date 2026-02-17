# Settings Pages - Quick Reference Guide

## 🚀 Quick Start

### Access Settings Pages
- **Company**: http://localhost:4200/company/settings
- **Influencer**: http://localhost:4200/influencer/settings

### Test Credentials
```
Company: company@example.com / Company@123456
Influencer: influencer@example.com / Influencer@123456
```

---

## 📁 File Locations

### Components
```
frontend/src/app/pages/
├── company-settings/
│   ├── company-settings.component.ts
│   ├── company-settings.component.html
│   └── company-settings.component.scss
└── influencer-settings/
    ├── influencer-settings.component.ts
    ├── influencer-settings.component.html
    └── influencer-settings.component.scss
```

### Services
```
frontend/src/app/services/
├── company.service.ts (8 new methods)
├── influencer.service.ts (8 new methods)
└── auth.service.ts (1 new method)
```

### Routes
```
frontend/src/app/app.routes.ts
```

---

## 🔧 API Endpoints

### Company Settings
| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/api/company/settings/profile` | Load profile |
| PUT | `/api/company/settings/profile` | Save profile |
| PUT | `/api/company/settings/billing` | Save billing |
| PUT | `/api/company/settings/notifications` | Save notifications |
| GET | `/api/company/settings/team` | Load team |
| POST | `/api/company/settings/team` | Add member |
| DELETE | `/api/company/settings/team/{id}` | Remove member |
| PUT | `/api/company/settings/team/{id}` | Update role |

### Influencer Settings
| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/api/influencer/settings/profile` | Load profile |
| PUT | `/api/influencer/settings/profile` | Save profile |
| PUT | `/api/influencer/settings/pricing` | Save pricing |
| PUT | `/api/influencer/settings/preferences` | Save preferences |
| PUT | `/api/influencer/settings/payout` | Save payout |
| GET | `/api/influencer/settings/social-accounts` | Load accounts |
| POST | `/api/influencer/settings/social-accounts` | Connect account |
| DELETE | `/api/influencer/settings/social-accounts/{platform}` | Disconnect |

### Auth
| Method | Endpoint | Purpose |
|--------|----------|---------|
| POST | `/api/auth/change-password` | Change password |

---

## 📋 Company Settings Tabs

| Tab | Fields | Actions |
|-----|--------|---------|
| **Profile** | Company name, brand name, sector, city, description, website, logo, social links | Save |
| **Billing** | Company type, tax office, tax ID, e-invoice, billing address | Save |
| **Payment** | IBAN display, auto-payment toggle, transaction history | View only |
| **Notifications** | Campaign, influencer, content, payment checkboxes + channel | Save |
| **Team** | Team member list, role dropdown, remove button | Add/Remove |
| **Security** | Current password, new password, confirm password, 2FA, sessions | Update |

---

## 📋 Influencer Settings Tabs

| Tab | Fields | Actions |
|-----|--------|---------|
| **Profile** | Username, bio, city, niches, contact preference | Save |
| **Social** | Instagram/TikTok/YouTube connections, verification, followers | Connect/Disconnect |
| **Pricing** | Story/Reel/Post/Package prices, availability calendar | Save |
| **Preferences** | Excluded sectors, ad disclosure, usage rights | Save |
| **Payout** | IBAN, account holder, frequency, tax status | Save |
| **Security** | Current password, new password, confirm password, 2FA, sessions | Update |

---

## 🎯 Form Data Structure

### Company Profile Form
```typescript
{
  companyName: string,
  brandName: string,
  sector: string,
  city: string,
  description: string,
  website: string,
  instagram: string,
  facebook: string,
  linkedin: string
}
```

### Influencer Profile Form
```typescript
{
  username: string,
  bio: string,
  city: string,
  niches: string[],
  contactPreference: string
}
```

### Pricing Form
```typescript
{
  storyPrice: number,
  reelPrice: number,
  postPrice: number,
  packagePrice: number,
  availability: {
    monday: boolean,
    tuesday: boolean,
    wednesday: boolean,
    thursday: boolean,
    friday: boolean,
    saturday: boolean,
    sunday: boolean
  }
}
```

---

## 🔄 API Response Format

### Success Response
```json
{
  "success": true,
  "message": "Settings updated successfully",
  "data": {
    // Updated object
  }
}
```

### Error Response
```json
{
  "success": false,
  "message": "Error description"
}
```

---

## 🎨 Styling Classes

### Buttons
```html
<!-- Primary Button -->
<button class="px-6 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700">
  Save
</button>

<!-- Secondary Button -->
<button class="px-6 py-2 bg-gray-200 text-gray-900 rounded-lg hover:bg-gray-300">
  Cancel
</button>

<!-- Danger Button -->
<button class="px-6 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700">
  Delete
</button>

<!-- Success Button -->
<button class="px-6 py-2 bg-green-600 text-white rounded-lg hover:bg-green-700">
  Enable
</button>
```

### Messages
```html
<!-- Success Message -->
<div class="p-4 bg-green-50 border border-green-200 rounded-lg text-green-800">
  {{ successMessage }}
</div>

<!-- Error Message -->
<div class="p-4 bg-red-50 border border-red-200 rounded-lg text-red-800">
  {{ errorMessage }}
</div>
```

---

## 🔐 Authentication

### Routes Protected By
- Auth Guard: `authGuard`
- Role Check: `data: { roles: ['Company'] }` or `data: { roles: ['Influencer'] }`

### Token Storage
- Stored in: `localStorage.token`
- Used in: HTTP Authorization header

---

## 🧪 Testing Checklist

### Company Settings
- [ ] Login as company user
- [ ] Navigate to /company/settings
- [ ] Update profile tab
- [ ] Update billing tab
- [ ] View payment methods
- [ ] Update notifications
- [ ] Manage team members
- [ ] Change password
- [ ] Click back button

### Influencer Settings
- [ ] Login as influencer user
- [ ] Navigate to /influencer/settings
- [ ] Update profile tab
- [ ] Connect social accounts
- [ ] Set pricing and availability
- [ ] Update content preferences
- [ ] Update payout settings
- [ ] Change password
- [ ] Click back button

---

## 🐛 Debugging

### Check Console
```javascript
// In browser console
localStorage.getItem('token') // Check token
```

### Check Network
- Open DevTools → Network tab
- Look for API calls to `/api/company/settings/*` or `/api/influencer/settings/*`
- Check response status and data

### Check Component State
```typescript
// In component
console.log(this.profileForm);
console.log(this.loading);
console.log(this.successMessage);
console.log(this.errorMessage);
```

---

## 📱 Responsive Breakpoints

- **Mobile**: < 768px (1 column)
- **Tablet**: 768px - 1024px (2 columns)
- **Desktop**: > 1024px (3 columns)

---

## ⚡ Performance Tips

1. **Lazy Load Settings**
   - Settings pages load only when accessed
   - Reduces initial bundle size

2. **Efficient Form Binding**
   - Two-way binding with `[(ngModel)]`
   - Minimal re-renders

3. **API Optimization**
   - Single API call per form submission
   - Batch updates where possible

4. **Caching**
   - Consider caching settings data
   - Implement cache invalidation

---

## 🔗 Navigation

### From Dashboard to Settings
```typescript
// In dashboard component
goToSettings(): void {
  this.router.navigate(['/company/settings']);
  // or
  this.router.navigate(['/influencer/settings']);
}
```

### From Settings Back to Dashboard
```typescript
// In settings component
goBack(): void {
  this.router.navigate(['/company']);
  // or
  this.router.navigate(['/influencer']);
}
```

---

## 📞 Support

### Documentation Files
- `SETTINGS_IMPLEMENTATION_COMPLETE.md` - Full implementation details
- `SETTINGS_INTEGRATION_GUIDE.md` - Integration instructions
- `SETTINGS_PAGES_FINAL_SUMMARY.md` - Project summary
- `ADD_SETTINGS_BUTTONS_TO_DASHBOARDS.md` - Dashboard integration
- `IMPLEMENTATION_CHECKLIST.md` - Complete checklist

### Common Issues

**Issue**: Settings page not loading
- **Solution**: Check auth guard, verify token, check route configuration

**Issue**: Form not submitting
- **Solution**: Check API endpoint, verify form data, check network tab

**Issue**: Styling not applied
- **Solution**: Check Tailwind CSS configuration, verify class names

**Issue**: Navigation not working
- **Solution**: Check RouterLink import, verify route path, check auth guard

---

## 🎯 Key Metrics

- **Components**: 2 (Company + Influencer)
- **Tabs**: 12 total (6 per component)
- **Form Fields**: 50+ total
- **API Endpoints**: 17 total
- **Service Methods**: 17 new methods
- **Routes**: 2 new routes
- **Lines of Code**: ~2000+ (TypeScript + HTML)

---

## ✅ Status

| Component | Status |
|-----------|--------|
| Frontend | ✅ Complete |
| Components | ✅ Complete |
| Services | ✅ Complete |
| Routes | ✅ Complete |
| Styling | ✅ Complete |
| Documentation | ✅ Complete |
| Backend | ⏳ Pending |
| Testing | ⏳ Pending |
| Deployment | ⏳ Pending |

---

## 🚀 Next Steps

1. **Backend**: Implement API endpoints
2. **Testing**: Test all forms and validations
3. **Integration**: Add buttons to dashboards
4. **Deployment**: Deploy to production

---

**Last Updated**: January 25, 2026
**Version**: 1.0.0
**Status**: ✅ READY FOR BACKEND INTEGRATION
