# Quick Start Guide

## 🚀 Start the Application (2 minutes)

### Option 1: Manual Start

**Terminal 1 - Backend:**
```bash
cd backend
dotnet run
```
✅ Backend ready at: `http://localhost:5000`

**Terminal 2 - Frontend:**
```bash
cd frontend
npm install  # First time only
npm start
```
✅ Frontend ready at: `http://localhost:4200`

### Option 2: Using npm scripts (if configured)
```bash
npm run dev  # Starts both backend and frontend
```

---

## 🔐 Login

Open http://localhost:4200 and login with:

### Admin Account
```
Email: admin@platform.com
Password: Admin@123456
```

### Company Account
```
Email: company@example.com
Password: Company@123456
```

### Influencer Account
```
Email: influencer@example.com
Password: Influencer@123456
```

---

## 📚 API Documentation

**Swagger UI:** http://localhost:5000/swagger

All API endpoints are documented with:
- Request/response examples
- Parameter descriptions
- Authentication requirements
- Error codes

---

## 🎯 Common Tasks

### Create a Campaign (as Company)
1. Login with company account
2. Go to Company Dashboard
3. Click "Create New Campaign"
4. Fill in campaign details
5. Set budget and requirements
6. Click "Create"

### Apply to Campaign (as Influencer)
1. Login with influencer account
2. Go to Influencer Dashboard
3. Browse "Available Campaigns"
4. Click "Apply Now"
5. Set your offered price
6. Submit application

### Approve Content (as Company)
1. Go to Company Dashboard
2. View campaign submissions
3. Review influencer content
4. Click "Approve" or "Reject"
5. Payment is released on approval

### View Reports (as Admin)
1. Login with admin account
2. Go to Admin Dashboard
3. View all campaigns and users
4. Check audit logs
5. Manage user access

---

## 🛠️ Development

### Backend Development
```bash
cd backend

# Run with hot reload
dotnet watch run

# Run tests
dotnet test

# Build for production
dotnet publish -c Release
```

### Frontend Development
```bash
cd frontend

# Run with hot reload
npm start

# Run tests
npm test

# Build for production
npm run build
```

---

## 🐛 Troubleshooting

### Backend won't start
```bash
# Check if port 5000 is in use
netstat -ano | findstr :5000

# Kill process using port 5000
taskkill /PID <PID> /F

# Try different port
dotnet run --urls "http://localhost:5001"
```

### Frontend won't start
```bash
# Clear npm cache
npm cache clean --force

# Reinstall dependencies
rm -r node_modules package-lock.json
npm install

# Try different port
ng serve --port 4300
```

### Database connection error
```bash
# Check PostgreSQL is running
# Update connection string in appsettings.Development.json
# Or use in-memory database for development
```

---

## 📁 Project Structure

```
influencer/
├── backend/                 # .NET 8 API
│   ├── Controllers/        # API endpoints
│   ├── Services/           # Business logic
│   ├── Models/             # Data models
│   ├── Data/               # Database context
│   ├── Middleware/         # Custom middleware
│   └── Program.cs          # Startup configuration
│
├── frontend/               # Angular 17 App
│   ├── src/
│   │   ├── app/
│   │   │   ├── pages/     # Page components
│   │   │   ├── services/  # HTTP services
│   │   │   ├── guards/    # Route guards
│   │   │   └── interceptors/
│   │   └── styles.scss    # Global styles
│   └── angular.json       # Angular config
│
├── docker-compose.yml     # Docker services
├── README.md              # Project overview
├── SETUP_INSTRUCTIONS.md  # Detailed setup
├── API_ENDPOINTS.md       # API documentation
├── FINAL_STATUS.md        # Project status
└── QUICK_START.md         # This file
```

---

## 🔗 Important URLs

| Service | URL | Purpose |
|---------|-----|---------|
| Frontend | http://localhost:4200 | Web application |
| Backend API | http://localhost:5000/api | REST API |
| Swagger UI | http://localhost:5000/swagger | API documentation |
| Health Check | http://localhost:5000/health | API status |

---

## 📊 API Quick Reference

### Authentication
```bash
# Register
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"Pass@123","role":"Company"}'

# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"user@example.com","password":"Pass@123"}'
```

### Create Campaign
```bash
curl -X POST http://localhost:5000/api/campaign \
  -H "Authorization: Bearer {token}" \
  -H "Content-Type: application/json" \
  -d '{
    "title":"Summer Campaign",
    "targetCity":"Istanbul",
    "sector":"Technology",
    "totalBudget":50000,
    "contentType":0,
    "startDate":"2026-02-01T00:00:00Z",
    "endDate":"2026-03-01T00:00:00Z",
    "minFollowers":10000,
    "cityFilter":"Istanbul",
    "mandatoryTags":["tech","innovation"]
  }'
```

---

## 💡 Tips & Tricks

1. **Use Swagger UI** for interactive API testing
2. **Check browser console** for frontend errors
3. **Use browser DevTools** to inspect network requests
4. **Enable logging** in appsettings.Development.json
5. **Use Postman** for advanced API testing
6. **Check audit logs** to track all actions
7. **Use test accounts** for development

---

## 🎓 Learning Resources

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Angular Documentation](https://angular.io/docs)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [JWT Authentication](https://jwt.io/)

---

## ✅ Checklist

Before deploying to production:

- [ ] Change JWT secret key
- [ ] Update database connection string
- [ ] Configure CORS for production domain
- [ ] Enable HTTPS
- [ ] Set up proper logging
- [ ] Configure email notifications
- [ ] Set up payment gateway
- [ ] Run security audit
- [ ] Load test the application
- [ ] Set up monitoring and alerts

---

## 📞 Need Help?

1. Check **SETUP_INSTRUCTIONS.md** for detailed setup
2. Review **API_ENDPOINTS.md** for API details
3. Check **FINAL_STATUS.md** for project status
4. Read **README.md** for project overview
5. Use Swagger UI at http://localhost:5000/swagger

---

**Happy coding! 🚀**
