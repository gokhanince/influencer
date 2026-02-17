# How to Add Settings Buttons to Dashboards

## Company Dashboard

### Option 1: Add to Header (Recommended)

In `frontend/src/app/pages/company-dashboard/company-dashboard.component.html`, find the header section and add:

```html
<button 
  routerLink="/company/settings" 
  class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition font-medium"
>
  ⚙️ Settings
</button>
```

### Option 2: Add to Sidebar Menu

Add to the navigation menu:

```html
<button 
  (click)="goToSettings()" 
  class="w-full text-left px-4 py-3 rounded-lg hover:bg-gray-50 transition font-medium text-gray-700"
>
  ⚙️ Settings
</button>
```

Then add to TypeScript:

```typescript
goToSettings(): void {
  this.router.navigate(['/company/settings']);
}
```

### Option 3: Add as Tab

Add to the tab navigation:

```html
<button
  (click)="activeTab = 'settings'"
  [class.bg-blue-50]="activeTab === 'settings'"
  [class.text-blue-600]="activeTab === 'settings'"
  class="px-4 py-2 rounded-lg hover:bg-gray-50 transition font-medium"
>
  ⚙️ Settings
</button>
```

---

## Influencer Dashboard

### Option 1: Add to Header (Recommended)

In `frontend/src/app/pages/influencer-dashboard/influencer-dashboard.component.html`, find the header section and add:

```html
<button 
  routerLink="/influencer/settings" 
  class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition font-medium"
>
  ⚙️ Settings
</button>
```

### Option 2: Add to Sidebar Menu

Add to the navigation menu:

```html
<button 
  (click)="goToSettings()" 
  class="w-full text-left px-4 py-3 rounded-lg hover:bg-gray-50 transition font-medium text-gray-700"
>
  ⚙️ Settings
</button>
```

Then add to TypeScript:

```typescript
goToSettings(): void {
  this.router.navigate(['/influencer/settings']);
}
```

### Option 3: Add as Tab

Add to the tab navigation:

```html
<button
  (click)="activeTab = 'settings'"
  [class.bg-blue-50]="activeTab === 'settings'"
  [class.text-blue-600]="activeTab === 'settings'"
  class="px-4 py-2 rounded-lg hover:bg-gray-50 transition font-medium"
>
  ⚙️ Settings
</button>
```

---

## Admin Dashboard

### Option 1: Add to Header

In `frontend/src/app/pages/admin-dashboard/admin-dashboard.component.html`, find the header section and add:

```html
<button 
  routerLink="/admin/settings" 
  class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition font-medium"
>
  ⚙️ Settings
</button>
```

---

## Complete Example: Company Dashboard Header

```html
<header class="bg-white shadow">
  <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex justify-between items-center">
    <div>
      <h1 class="text-3xl font-bold text-gray-900">Company Dashboard</h1>
      <p class="text-gray-600 mt-1">Manage your campaigns and applications</p>
    </div>
    <div class="flex gap-4">
      <button 
        routerLink="/company/settings" 
        class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition font-medium"
      >
        ⚙️ Settings
      </button>
      <button 
        (click)="onLogout()" 
        class="px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 transition font-medium"
      >
        Logout
      </button>
    </div>
  </div>
</header>
```

---

## Complete Example: Influencer Dashboard Header

```html
<header class="bg-white shadow">
  <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex justify-between items-center">
    <div>
      <h1 class="text-3xl font-bold text-gray-900">Influencer Dashboard</h1>
      <p class="text-gray-600 mt-1">Manage your campaigns and earnings</p>
    </div>
    <div class="flex gap-4">
      <button 
        routerLink="/influencer/settings" 
        class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition font-medium"
      >
        ⚙️ Settings
      </button>
      <button 
        (click)="onLogout()" 
        class="px-4 py-2 bg-red-600 text-white rounded-lg hover:bg-red-700 transition font-medium"
      >
        Logout
      </button>
    </div>
  </div>
</header>
```

---

## TypeScript Implementation

If using the navigation method, add to your component:

```typescript
import { Router } from '@angular/router';

export class CompanyDashboardComponent {
  constructor(private router: Router) {}

  goToSettings(): void {
    this.router.navigate(['/company/settings']);
  }

  onLogout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
```

---

## Styling Options

### Blue Button (Primary)
```html
<button class="px-4 py-2 bg-blue-600 text-white rounded-lg hover:bg-blue-700 transition font-medium">
  ⚙️ Settings
</button>
```

### Gray Button (Secondary)
```html
<button class="px-4 py-2 bg-gray-600 text-white rounded-lg hover:bg-gray-700 transition font-medium">
  ⚙️ Settings
</button>
```

### Outline Button
```html
<button class="px-4 py-2 border-2 border-blue-600 text-blue-600 rounded-lg hover:bg-blue-50 transition font-medium">
  ⚙️ Settings
</button>
```

### Icon Only
```html
<button routerLink="/company/settings" class="p-2 text-gray-600 hover:text-blue-600 transition text-2xl">
  ⚙️
</button>
```

---

## Navigation Flow

### Company User
1. Login → Company Dashboard
2. Click "Settings" → Company Settings Page
3. Update settings in tabs
4. Click "Back" → Return to Company Dashboard

### Influencer User
1. Login → Influencer Dashboard
2. Click "Settings" → Influencer Settings Page
3. Update settings in tabs
4. Click "Back" → Return to Influencer Dashboard

---

## Routes Reference

```typescript
// Already configured in app.routes.ts
{
  path: 'company/settings',
  component: CompanySettingsComponent,
  canActivate: [authGuard],
  data: { roles: ['Company'] }
},
{
  path: 'influencer/settings',
  component: InfluencerSettingsComponent,
  canActivate: [authGuard],
  data: { roles: ['Influencer'] }
}
```

---

## Testing

After adding the buttons:

1. **Company Dashboard**
   - Login as company@example.com
   - Click Settings button
   - Should navigate to `/company/settings`
   - All tabs should be functional

2. **Influencer Dashboard**
   - Login as influencer@example.com
   - Click Settings button
   - Should navigate to `/influencer/settings`
   - All tabs should be functional

3. **Back Navigation**
   - Click "Back" button in settings
   - Should return to dashboard

---

## Troubleshooting

### Button not appearing
- Check that `routerLink` is imported in component
- Verify route is configured in `app.routes.ts`
- Check that component is imported in dashboard

### Navigation not working
- Verify `RouterLink` is imported in component
- Check that route path matches exactly
- Verify auth guard is not blocking access

### Styling issues
- Ensure Tailwind CSS is configured
- Check that classes are spelled correctly
- Verify responsive classes are working

---

## Summary

✅ Settings buttons can be added to dashboards in multiple ways
✅ Routes are already configured
✅ Components are ready to use
✅ Navigation is fully functional
✅ Back button returns to dashboard
✅ Professional styling with Tailwind CSS

Choose the option that best fits your dashboard design and add the button to complete the integration!
