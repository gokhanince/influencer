# System Testing Guide

## 🎯 Test Scenario

Complete workflow test from registration to payment.

---

## 📋 Test Steps

### Step 1: Access Frontend
1. Open browser: **http://localhost:4200**
2. You should see the Login page
3. ✅ Frontend is working

### Step 2: Login as Company
1. Click "Login here" link (or go to login page)
2. Enter credentials:
   - Email: `company@example.com`
   - Password: `Company@123456`
3. Click "Login"
4. ✅ Should redirect to Company Dashboard

### Step 3: View Company Dashboard
1. You should see:
   - Company name: "Tech Innovations Inc."
   - Sector: "Technology"
   - City: "Istanbul"
   - Balance: $50,000
   - "Create New Campaign" button
   - List of campaigns (if any)
2. ✅ Dashboard loads successfully

### Step 4: Create a Campaign
1. Click "Create New Campaign" button
2. Fill in campaign details:
   - Title: "Summer Tech Campaign"
   - Platform: "Instagram"
   - Target City: "Istanbul"
   - Sector: "Technology"
   - Total Budget: "10000"
   - Content Type: "Video"
   - Start Date: "2026-02-01"
   - End Date: "2026-03-01"
   - Min Followers: "10000"
   - City Filter: "Istanbul"
   - Mandatory Tags: "tech,innovation"
3. Click "Create"
4. ✅ Campaign should be created

### Step 5: Logout and Login as Influencer
1. Click "Logout" button
2. Login with influencer credentials:
   - Email: `influencer@example.com`
   - Password: `Influencer@123456`
3. ✅ Should redirect to Influencer Dashboard

### Step 6: View Influencer Dashboard
1. You should see:
   - Username: "tech_influencer"
   - Platform: "Instagram"
   - Followers: "150,000"
   - Engagement Rate: "4.5%"
   - Score: "8.5/10"
   - Available campaigns
   - My applications
2. ✅ Dashboard loads successfully

### Step 7: Apply to Campaign
1. In "Available Campaigns" section, find the campaign you created
2. Click "Apply Now"
3. Enter offered price: "2000"
4. Click "Apply"
5. ✅ Application should be created

### Step 8: Logout and Login as Company
1. Logout
2. Login as company again
3. Go to campaign details
4. View "Applications" section
5. ✅ Should see the influencer's application

### Step 9: Approve Application
1. In applications list, find the influencer's application
2. Click "Approve" button
3. ✅ Application status should change to "Approved"

### Step 10: Submit Content (as Influencer)
1. Logout and login as influencer
2. Go to "My Applications"
3. Find the approved application
4. Click "Submit Content"
5. Enter:
   - Post URL: "https://instagram.com/p/ABC123"
   - Screenshot URL: "https://example.com/screenshot.jpg"
6. Click "Submit"
7. ✅ Content submission should be created

### Step 11: Approve Content (as Company)
1. Logout and login as company
2. Go to campaign submissions
3. Find the influencer's submission
4. Review the content
5. Click "Approve"
6. ✅ Content should be approved and payment released

### Step 12: Check Admin Dashboard
1. Logout and login as admin:
   - Email: `admin@platform.com`
   - Password: `Admin@123456`
2. View:
   - All campaigns
   - All users
   - Audit logs
3. ✅ Admin dashboard should show all activities

---

## 🔍 API Testing (Using Swagger)

### Access Swagger UI
1. Open: **http://localhost:5000/swagger**
2. You should see all API endpoints

### Test Authentication Endpoints
1. **POST /auth/login**
   - Click "Try it out"
   - Enter credentials:
     ```json
     {
       "email": "company@example.com",
       "password": "Company@123456"
     }
     ```
   - Click "Execute"
   - ✅ Should return JWT token

2. **POST /auth/register**
   - Register a new user:
     ```json
     {
       "email": "newuser@example.com",
       "password": "Password@123",
       "role": "Influencer"
     }
     ```
   - ✅ Should return success and token

### Test Campaign Endpoints
1. **POST /campaign** - Create campaign
2. **GET /campaign/{id}** - Get campaign details
3. **GET /campaign/company/campaigns** - Get company campaigns
4. **PUT /campaign/{id}** - Update campaign
5. **POST /campaign/{id}/activate** - Activate campaign

### Test Application Endpoints
1. **POST /campaignApplication/campaigns/{id}/apply** - Apply to campaign
2. **GET /campaignApplication/my-applications** - Get my applications
3. **PUT /campaignApplication/{id}/approve** - Approve application

### Test Content Submission Endpoints
1. **POST /contentSubmission/applications/{id}/submit** - Submit content
2. **GET /contentSubmission/{id}** - Get submission
3. **PUT /contentSubmission/{id}/approve** - Approve submission

### Test Admin Endpoints
1. **GET /admin/campaigns** - Get all campaigns
2. **GET /admin/users** - Get all users
3. **GET /admin/audit-logs** - Get audit logs

---

## ✅ Expected Results

### Frontend Tests
- [ ] Login page loads
- [ ] Login works with test credentials
- [ ] Dashboard displays correctly
- [ ] Campaign creation works
- [ ] Application submission works
- [ ] Content submission works
- [ ] Logout works

### Backend Tests
- [ ] All API endpoints respond
- [ ] Authentication returns JWT token
- [ ] Campaign endpoints work
- [ ] Application endpoints work
- [ ] Content submission endpoints work
- [ ] Admin endpoints work
- [ ] Error handling works

### Database Tests
- [ ] Test data is seeded
- [ ] Data persists after operations
- [ ] Audit logs are created
- [ ] Relationships are maintained

---

## 🐛 Troubleshooting

### Frontend not loading
```bash
# Check if frontend is running
# Terminal should show: "Angular Live Development Server is listening on localhost:4200"

# If not, restart:
cd frontend
npm start
```

### Backend API not responding
```bash
# Check if backend is running
# Terminal should show: "Now listening on: http://localhost:5000"

# If not, restart:
cd backend
dotnet run
```

### Login fails
- Check credentials are correct
- Check backend is running
- Check browser console for errors
- Check network tab in DevTools

### Campaign creation fails
- Check company has sufficient balance
- Check all required fields are filled
- Check backend logs for errors

### Content submission fails
- Check application is approved
- Check URLs are valid
- Check backend logs for validation errors

---

## 📊 Test Data

### Pre-seeded Users
1. **Admin**
   - Email: admin@platform.com
   - Password: Admin@123456
   - Role: Admin

2. **Company**
   - Email: company@example.com
   - Password: Company@123456
   - Role: Company
   - Balance: $50,000

3. **Influencer**
   - Email: influencer@example.com
   - Password: Influencer@123456
   - Role: Influencer
   - Followers: 150,000
   - Score: 8.5/10

---

## 🎯 Success Criteria

✅ **All tests pass if:**
1. Frontend loads without errors
2. Login works with test credentials
3. Dashboards display correctly
4. Campaign creation succeeds
5. Application workflow completes
6. Content submission works
7. Admin can view all data
8. API endpoints respond correctly
9. Audit logs are created
10. No console errors

---

## 📝 Test Report Template

```
Test Date: [DATE]
Tester: [NAME]
Environment: Development

Frontend Tests:
- Login: [PASS/FAIL]
- Dashboard: [PASS/FAIL]
- Campaign Creation: [PASS/FAIL]
- Application: [PASS/FAIL]
- Content Submission: [PASS/FAIL]

Backend Tests:
- API Response: [PASS/FAIL]
- Authentication: [PASS/FAIL]
- Campaign Endpoints: [PASS/FAIL]
- Application Endpoints: [PASS/FAIL]
- Admin Endpoints: [PASS/FAIL]

Database Tests:
- Data Seeding: [PASS/FAIL]
- Data Persistence: [PASS/FAIL]
- Audit Logs: [PASS/FAIL]

Overall Status: [PASS/FAIL]
Issues Found: [LIST]
```

---

## 🚀 Next Steps

After successful testing:
1. Document any issues found
2. Fix bugs if any
3. Run performance tests
4. Set up CI/CD pipeline
5. Deploy to staging
6. Deploy to production

---

**Happy Testing! 🎉**
