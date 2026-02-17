# Dashboard Links Testing Guide

## System Status
- ✅ Backend: Running on `http://localhost:5002`
- ✅ Frontend: Running on `http://localhost:4200`
- ✅ Database: Connected
- ✅ All Routes: Configured
- ✅ Compilation: 0 errors

## Test Credentials

### Company Account
- Email: `company@example.com`
- Password: `Company@123456`

### Influencer Account
- Email: `influencer@example.com`
- Password: `Influencer@123456`

### Admin Account
- Email: `admin@example.com`
- Password: `Admin@123456`

---

## Test Case 1: Company Dashboard Navigation

### Prerequisites
1. Open browser to `http://localhost:4200`
2. Login with company credentials

### Test Steps

#### 1.1 Create New Campaign
1. Click "Create New Campaign" button in Quick Actions card
2. **Expected**: Navigate to `/company/create-campaign`
3. **Verify**: URL changes to `http://localhost:4200/company/create-campaign`

#### 1.2 View Campaign
1. In Campaigns tab, click "View" button on any campaign
2. **Expected**: Navigate to `/company/campaign/:id`
3. **Verify**: URL changes to `http://localhost:4200/company/campaign/[campaign-id]`

#### 1.3 Edit Profile
1. Click "Edit Profile" button in company profile card header
2. **Expected**: Navigate to `/company/profile`
3. **Verify**: URL changes to `http://localhost:4200/company/profile`
4. **Verify**: Company settings page loads

#### 1.4 Settings Navigation
1. Click settings icon (⚙️) in top navbar
2. **Expected**: Navigate to `/company/settings`
3. **Verify**: URL changes to `http://localhost:4200/company/settings`

#### 1.5 Tab Switching
1. Click "Campaigns" tab
2. **Expected**: Tab content switches to campaigns list
3. **Verify**: Campaign table displays with View/Edit/Delete buttons

---

## Test Case 2: Influencer Dashboard Navigation

### Prerequisites
1. Open browser to `http://localhost:4200`
2. Login with influencer credentials

### Test Steps

#### 2.1 Browse Campaigns
1. Click "Browse Campaigns" button in Quick Actions
2. **Expected**: Switch to "Available Campaigns" tab
3. **Verify**: Campaign grid displays with "Apply Now" buttons

#### 2.2 Apply to Campaign
1. In Available Campaigns tab, click "Apply Now" on any campaign
2. **Expected**: Navigate to `/influencer/apply/:id`
3. **Verify**: URL changes to `http://localhost:4200/influencer/apply/[campaign-id]`

#### 2.3 Update Profile
1. Click "Update Profile" button in Quick Actions
2. **Expected**: Navigate to `/influencer/profile`
3. **Verify**: URL changes to `http://localhost:4200/influencer/profile`
4. **Verify**: Influencer settings page loads

#### 2.4 Edit Profile (Header)
1. Click "Edit Profile" button in profile card header
2. **Expected**: Navigate to `/influencer/settings`
3. **Verify**: URL changes to `http://localhost:4200/influencer/settings`

#### 2.5 Settings Navigation
1. Click settings icon (⚙️) in top navbar
2. **Expected**: Navigate to `/influencer/settings`
3. **Verify**: URL changes to `http://localhost:4200/influencer/settings`

#### 2.6 Tab Switching
1. Click "My Applications" tab
2. **Expected**: Tab content switches to applications list
3. **Verify**: Applications table displays with status badges

---

## Test Case 3: Admin Dashboard Navigation

### Prerequisites
1. Open browser to `http://localhost:4200`
2. Login with admin credentials

### Test Steps

#### 3.1 Tab Navigation
1. Click "Users" tab
2. **Expected**: Tab content switches to user management
3. **Verify**: Users table displays with Edit/Delete buttons

#### 3.2 Campaigns Tab
1. Click "Campaigns" tab
2. **Expected**: Tab content switches to campaign management
3. **Verify**: Campaigns table displays with View/Approve/Reject buttons

#### 3.3 Overview Tab
1. Click "Overview" tab
2. **Expected**: Tab content switches back to overview
3. **Verify**: Stats cards and activity timeline display

---

## Test Case 4: Route Guards & Authorization

### Prerequisites
1. Test that routes are protected by auth guard

### Test Steps

#### 4.1 Unauthorized Access
1. Open browser to `http://localhost:4200/company` (without login)
2. **Expected**: Redirect to `/login`
3. **Verify**: Login page displays

#### 4.2 Role-Based Access
1. Login as influencer
2. Try to access `/company` directly
3. **Expected**: Redirect to `/login` or show error
4. **Verify**: Cannot access company dashboard

#### 4.3 Admin Access
1. Login as admin
2. Try to access `/company` directly
3. **Expected**: Redirect to `/login` or show error
4. **Verify**: Cannot access company dashboard

---

## Test Case 5: Logout Functionality

### Prerequisites
1. Login to any dashboard

### Test Steps

#### 5.1 Company Logout
1. Click "Logout" button in top navbar
2. **Expected**: Redirect to `/login`
3. **Verify**: Login page displays
4. **Verify**: Session is cleared

#### 5.2 Influencer Logout
1. Click "Logout" button in top navbar
2. **Expected**: Redirect to `/login`
3. **Verify**: Login page displays

#### 5.3 Admin Logout
1. Click "Logout" button in top navbar
2. **Expected**: Redirect to `/login`
3. **Verify**: Login page displays

---

## Test Case 6: Responsive Design

### Prerequisites
1. Login to any dashboard

### Test Steps

#### 6.1 Mobile View
1. Open DevTools (F12)
2. Toggle device toolbar (Ctrl+Shift+M)
3. Select mobile device (iPhone 12)
4. **Expected**: Layout adapts to mobile
5. **Verify**: Navigation buttons are accessible

#### 6.2 Tablet View
1. Select tablet device (iPad)
2. **Expected**: Layout adapts to tablet
3. **Verify**: Navigation buttons are accessible

#### 6.3 Desktop View
1. Return to desktop view
2. **Expected**: Full layout displays
3. **Verify**: All elements visible and accessible

---

## Test Case 7: Error Handling

### Prerequisites
1. Login to any dashboard

### Test Steps

#### 7.1 Network Error
1. Open DevTools Network tab
2. Throttle to "Offline"
3. Try to navigate to a new page
4. **Expected**: Error message displays
5. **Verify**: User can retry or navigate back

#### 7.2 Invalid Route
1. Manually type invalid URL: `http://localhost:4200/invalid-route`
2. **Expected**: Redirect to login or show 404
3. **Verify**: Application doesn't crash

---

## Expected Results Summary

| Feature | Status | Notes |
|---------|--------|-------|
| Company Dashboard | ✅ | All links working |
| Influencer Dashboard | ✅ | All links working |
| Admin Dashboard | ✅ | Tab switching working |
| Route Guards | ✅ | Auth protection active |
| Logout | ✅ | Session cleared |
| Responsive Design | ✅ | Mobile/Tablet/Desktop |
| Error Handling | ✅ | Graceful degradation |

---

## Troubleshooting

### Issue: Routes not working
**Solution**: 
1. Clear browser cache (Ctrl+Shift+Delete)
2. Restart frontend: `ng serve`
3. Check console for errors (F12)

### Issue: Login fails
**Solution**:
1. Verify backend is running on port 5002
2. Check database connection
3. Verify credentials are correct

### Issue: 404 errors
**Solution**:
1. Check route configuration in `app.routes.ts`
2. Verify component imports
3. Check for typos in route paths

### Issue: Auth guard blocking access
**Solution**:
1. Verify user role matches route requirements
2. Check token in localStorage
3. Try logging out and back in

---

## Performance Metrics

- Page load time: < 2 seconds
- Navigation time: < 500ms
- API response time: < 1 second

---

## Sign-Off

- **Tested By**: [Your Name]
- **Date**: [Date]
- **Status**: ✅ PASSED / ❌ FAILED
- **Notes**: [Any additional notes]
