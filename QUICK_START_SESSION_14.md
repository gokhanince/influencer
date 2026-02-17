# Quick Start - Session 14

## 🚀 System Status
- ✅ Backend: http://localhost:5002 (Running)
- ✅ Frontend: http://localhost:4200 (Running)
- ✅ Database: SQLite (influencer.db) - Migrated
- ✅ All endpoints working

## 🧪 Test Users

| Email | Password | Role |
|-------|----------|------|
| admin@example.com | admin123 | Admin |
| test@example.com | password123 | Influencer |
| company@test.com | password123 | Company |

## 📋 What's New in Session 14

1. **Database Migration** - Campaign schema updated with new columns
2. **CORS Fixed** - Middleware order corrected for proper preflight handling
3. **AdminController** - New endpoints for user search, analytics, complaints
4. **CampaignController** - New endpoint for reporting campaigns
5. **All Endpoints Tested** - Campaign creation verified working

## 🎯 Quick Test

### 1. Create Campaign (Company User)
```
POST http://localhost:5002/api/company/campaigns
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Test Campaign",
  "description": "Test Description",
  "targetCity": "Istanbul",
  "sector": "Technology",
  "totalBudget": 5000,
  "contentType": 0,  // 0=Post, 1=Story, 2=Reel, 3=Video
  "startDate": "2026-02-06T00:00:00",
  "endDate": "2026-03-07T00:00:00",
  "minFollowers": 1000,
  "cityFilter": "Istanbul",
  "mandatoryTags": ["#tech", "#innovation"],
  "captionTemplate": "Check this out!"
}
```

### 2. Get Admin Analytics
```
GET http://localhost:5002/api/admin/analytics/summary
Authorization: Bearer {admin_token}
```

### 3. Search Users
```
GET http://localhost:5002/api/admin/users?query=company
Authorization: Bearer {admin_token}
```

### 4. Report Campaign
```
POST http://localhost:5002/api/campaigns/{campaignId}/complaints
Authorization: Bearer {token}
Content-Type: application/json

{
  "reason": "Inappropriate content"
}
```

## 🔑 Important Notes

1. **ContentType** must be sent as a number (0-3), not a string
2. **JWT Token** is required for all protected endpoints
3. **CORS** is now properly configured - preflight requests work
4. **Database** is automatically migrated on startup
5. **All timestamps** are in UTC format

## 📱 Frontend Routes

- `/` - Home/Dashboard
- `/login` - Login page
- `/register` - Registration page
- `/company-dashboard` - Company dashboard
- `/influencer-dashboard` - Influencer dashboard
- `/admin/users` - Admin user search
- `/admin/analytics` - Admin analytics
- `/admin/complaints` - Admin complaints
- `/campaign-details` - Campaign details

## 🛠️ Troubleshooting

### Backend not responding
```bash
# Check if running
netstat -ano | findstr :5002

# Restart backend
cd backend
dotnet run
```

### Frontend not loading
```bash
# Check if running
netstat -ano | findstr :4200

# Restart frontend
cd frontend
npm start
```

### Database issues
```bash
# Reset database
rm backend/influencer.db

# Restart backend (will recreate database)
cd backend
dotnet run
```

## 📊 API Documentation

Swagger UI available at: http://localhost:5002/swagger/index.html

## ✅ Verification Checklist

- [ ] Backend running on port 5002
- [ ] Frontend running on port 4200
- [ ] Can login with test users
- [ ] Can create campaign
- [ ] Can view admin analytics
- [ ] Can search users
- [ ] Can report campaign
- [ ] Can view complaints

---

**Everything is ready to go!** 🎉

