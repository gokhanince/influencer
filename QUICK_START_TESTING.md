# Quick Start Testing Guide

## 🚀 System Status: READY

Both backend and frontend are running and fully operational.

---

## 📍 Access Points

| Component | URL | Status |
|-----------|-----|--------|
| Frontend | http://localhost:4200 | ✅ Running |
| Backend API | http://localhost:5000 | ✅ Running |
| Swagger UI | http://localhost:5000/swagger | ✅ Available |
| Database | localhost:5432 | ✅ Connected |

---

## 🔐 Test Accounts

### Company
```
Email: company@example.com
Password: Company@123456
```

### Influencer
```
Email: influencer@example.com
Password: Influencer@123456
```

### Admin
```
Email: admin@platform.com
Password: Admin@123456
```

---

## ⚡ Quick Test (2 minutes)

### Step 1: Test Frontend Login
1. Open http://localhost:4200
2. Enter: `company@example.com` / `Company@123456`
3. Click Login
4. ✅ Should see company dashboard

### Step 2: Test API Directly
```powershell
$headers = @{"Content-Type"="application/json"}
$body = '{"email":"company@example.com","password":"Company@123456"}'
Invoke-WebRequest -Uri "http://localhost:5000/api/auth/login" `
  -Method POST -Headers $headers -Body $body
```
✅ Should return JWT token

### Step 3: Test All Roles
- Logout and login as influencer@example.com
- Logout and login as admin@platform.com
- ✅ All should work

---

## 🔍 What Was Fixed

| Issue | Fix | Status |
|-------|-----|--------|
| CORS errors | Middleware ordering | ✅ Fixed |
| Database connection | Config updated | ✅ Fixed |
| Missing tables | Migrations created | ✅ Fixed |
| Login response format | Added success field | ✅ Fixed |
| Password hashing | SHA256 implemented | ✅ Fixed |

---

## 📊 API Endpoints

### Authentication (5 endpoints)
- POST `/api/auth/login` - Login user
- POST `/api/auth/register` - Register user
- POST `/api/auth/logout` - Logout user
- POST `/api/auth/refresh-token` - Refresh JWT

### Campaigns (12 endpoints)
- GET `/api/campaign` - List campaigns
- POST `/api/campaign` - Create campaign
- GET `/api/campaign/{id}` - Get campaign
- PUT `/api/campaign/{id}` - Update campaign
- DELETE `/api/campaign/{id}` - Delete campaign
- And more...

### Other Controllers (29+ endpoints)
- Company management
- Influencer management
- Applications
- Content submissions
- Payments
- Escrow
- Admin functions
- Reporting

---

## 🛠️ Troubleshooting

### "Login failed" error
```
Check:
1. Backend running? http://localhost:5000/swagger
2. Browser console for CORS errors
3. Network tab for actual error response
```

### CORS error in console
```
This should NOT happen anymore.
If it does:
1. Restart backend: Stop process 22, start new one
2. Clear browser cache
3. Check Program.cs has UseCors() first
```

### Database error
```
Check:
1. PostgreSQL running on port 5432
2. Connection string in appsettings.Development.json
3. Migrations applied: dotnet ef database update
```

---

## 📝 Test Scenarios

### Scenario 1: Company Creates Campaign
1. Login as company
2. Navigate to "Create Campaign"
3. Fill in details
4. Submit
5. ✅ Campaign should appear in list

### Scenario 2: Influencer Applies
1. Login as influencer
2. View available campaigns
3. Click "Apply"
4. Submit application
5. ✅ Application should be pending

### Scenario 3: Admin Approves
1. Login as admin
2. View pending applications
3. Click "Approve"
4. ✅ Application should be approved

---

## 🔗 Important Files

| File | Purpose |
|------|---------|
| `backend/Program.cs` | CORS configuration |
| `backend/appsettings.Production.json` | Database connection |
| `backend/Controllers/AuthController.cs` | Login/Register endpoints |
| `frontend/src/app/services/auth.service.ts` | Frontend auth logic |
| `frontend/src/app/pages/login/login.component.ts` | Login form |

---

## ✅ Verification Checklist

Before testing, verify:
- [ ] Backend process running (Process 22)
- [ ] Frontend process running (Process 14)
- [ ] Can access http://localhost:4200
- [ ] Can access http://localhost:5000/swagger
- [ ] PostgreSQL running on port 5432
- [ ] No errors in backend console
- [ ] No errors in frontend console

---

## 🎯 Success Criteria

✅ **Login works** - No CORS errors, redirects to dashboard  
✅ **All roles work** - Company, Influencer, Admin all login  
✅ **API responds** - Swagger UI shows all endpoints  
✅ **Database works** - Data persists after refresh  
✅ **No errors** - Console clean, no exceptions  

---

## 📞 Need Help?

1. Check `SYSTEM_READY_FOR_TESTING.md` for detailed info
2. Check `TESTING_COMPLETE.md` for verification results
3. Check backend console for error details
4. Check browser console for frontend errors
5. Check network tab for API response details

---

**Ready to test?** Open http://localhost:4200 and login!

Generated: 2026-01-25
