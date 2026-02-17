# API Endpoints Documentation

## Base URL
- Development: `http://localhost:5000/api`
- Production: `https://api.example.com/api`

## Authentication Endpoints

### Register
- **POST** `/auth/register`
- **Body:**
```json
{
  "email": "user@example.com",
  "password": "Password@123",
  "role": "Company" // or "Influencer"
}
```
- **Response:** `{ "message": "User registered successfully", "token": "jwt_token" }`

### Login
- **POST** `/auth/login`
- **Body:**
```json
{
  "email": "user@example.com",
  "password": "Password@123"
}
```
- **Response:** `{ "message": "Login successful", "token": "jwt_token" }`

### Logout
- **POST** `/auth/logout`
- **Headers:** `Authorization: Bearer {token}`
- **Response:** `{ "message": "Logout successful" }`

### Refresh Token
- **POST** `/auth/refresh-token`
- **Body:**
```json
{
  "token": "old_jwt_token"
}
```
- **Response:** `{ "token": "new_jwt_token" }`

---

## Company Endpoints

### Get Company Profile
- **GET** `/companies/profile`
- **Headers:** `Authorization: Bearer {token}`
- **Response:** Company profile object

### Update Company Profile
- **PUT** `/companies/profile`
- **Headers:** `Authorization: Bearer {token}`
- **Body:**
```json
{
  "companyName": "Tech Corp",
  "sector": "Technology",
  "city": "Istanbul"
}
```

### Deposit Funds
- **POST** `/companies/deposit`
- **Headers:** `Authorization: Bearer {token}`
- **Body:**
```json
{
  "amount": 10000
}
```

### Get Balance
- **GET** `/companies/balance`
- **Headers:** `Authorization: Bearer {token}`

---

## Campaign Endpoints

### Create Campaign
- **POST** `/campaign`
- **Headers:** `Authorization: Bearer {token}`
- **Body:**
```json
{
  "title": "Summer Campaign",
  "targetCity": "Istanbul",
  "sector": "Technology",
  "totalBudget": 50000,
  "contentType": 0,
  "startDate": "2026-02-01T00:00:00Z",
  "endDate": "2026-03-01T00:00:00Z",
  "minFollowers": 10000,
  "cityFilter": "Istanbul",
  "mandatoryTags": ["tech", "innovation"],
  "captionTemplate": "Check out this amazing product!"
}
```

### Get Campaign
- **GET** `/campaign/{campaignId}`
- **Headers:** `Authorization: Bearer {token}`

### Get Company Campaigns
- **GET** `/campaign/company/campaigns`
- **Headers:** `Authorization: Bearer {token}`

### Update Campaign
- **PUT** `/campaign/{campaignId}`
- **Headers:** `Authorization: Bearer {token}`
- **Body:**
```json
{
  "title": "Updated Campaign",
  "targetCity": "Ankara",
  "sector": "Technology",
  "startDate": "2026-02-01T00:00:00Z",
  "endDate": "2026-03-01T00:00:00Z"
}
```

### Activate Campaign
- **POST** `/campaign/{campaignId}/activate`
- **Headers:** `Authorization: Bearer {token}`

### Close Campaign
- **POST** `/campaign/{campaignId}/close`
- **Headers:** `Authorization: Bearer {token}`

### Get Campaign Applications
- **GET** `/campaign/{campaignId}/applications`
- **Headers:** `Authorization: Bearer {token}`

### Get Matching Influencers
- **GET** `/campaign/{campaignId}/matching-influencers`
- **Headers:** `Authorization: Bearer {token}`

---

## Campaign Application Endpoints

### Apply to Campaign
- **POST** `/campaignApplication/campaigns/{campaignId}/apply`
- **Headers:** `Authorization: Bearer {token}`
- **Body:**
```json
{
  "offeredPrice": 5000
}
```

### Get Application
- **GET** `/campaignApplication/{id}`
- **Headers:** `Authorization: Bearer {token}`

### Get Campaign Applications
- **GET** `/campaignApplication/campaigns/{campaignId}/applications`
- **Headers:** `Authorization: Bearer {token}`

### Get My Applications
- **GET** `/campaignApplication/my-applications`
- **Headers:** `Authorization: Bearer {token}`

### Approve Application
- **PUT** `/campaignApplication/{id}/approve`
- **Headers:** `Authorization: Bearer {token}`

### Reject Application
- **PUT** `/campaignApplication/{id}/reject`
- **Headers:** `Authorization: Bearer {token}`

### Get Matching Influencers
- **GET** `/campaignApplication/campaigns/{campaignId}/matching-influencers`
- **Headers:** `Authorization: Bearer {token}`

---

## Content Submission Endpoints

### Submit Content
- **POST** `/contentSubmission/applications/{applicationId}/submit`
- **Headers:** `Authorization: Bearer {token}`
- **Body:**
```json
{
  "postUrl": "https://instagram.com/p/ABC123",
  "screenshotUrl": "https://example.com/screenshot.jpg"
}
```

### Get Submission
- **GET** `/contentSubmission/{id}`
- **Headers:** `Authorization: Bearer {token}`

### Get Application Submissions
- **GET** `/contentSubmission/applications/{applicationId}/submissions`
- **Headers:** `Authorization: Bearer {token}`

### Get Campaign Submissions
- **GET** `/contentSubmission/campaigns/{campaignId}/submissions`
- **Headers:** `Authorization: Bearer {token}`

### Get My Submissions
- **GET** `/contentSubmission/my-submissions`
- **Headers:** `Authorization: Bearer {token}`

### Approve Submission
- **PUT** `/contentSubmission/{id}/approve`
- **Headers:** `Authorization: Bearer {token}`

### Reject Submission
- **PUT** `/contentSubmission/{id}/reject`
- **Headers:** `Authorization: Bearer {token}`
- **Body:**
```json
{
  "rejectionReason": "Content does not meet requirements"
}
```

---

## Influencer Endpoints

### Get Influencer Profile
- **GET** `/influencer/profile`
- **Headers:** `Authorization: Bearer {token}`

### Update Influencer Profile
- **PUT** `/influencer/profile`
- **Headers:** `Authorization: Bearer {token}`
- **Body:**
```json
{
  "username": "tech_influencer",
  "followers": 150000,
  "avgViews": 25000,
  "engagement": 4.5,
  "city": "Istanbul",
  "niche": "Technology"
}
```

---

## Reporting Endpoints

### Generate Campaign Report
- **GET** `/reporting/campaign/{campaignId}`
- **Headers:** `Authorization: Bearer {token}`

### Get Influencer Metrics
- **GET** `/reporting/campaign/{campaignId}/influencer-metrics`
- **Headers:** `Authorization: Bearer {token}`

---

## Admin Endpoints

### Get All Campaigns
- **GET** `/admin/campaigns`
- **Headers:** `Authorization: Bearer {token}` (Admin only)

### Get All Users
- **GET** `/admin/users`
- **Headers:** `Authorization: Bearer {token}` (Admin only)

### Ban User
- **PUT** `/admin/users/{userId}/ban`
- **Headers:** `Authorization: Bearer {token}` (Admin only)

### Unban User
- **PUT** `/admin/users/{userId}/unban`
- **Headers:** `Authorization: Bearer {token}` (Admin only)

### Release Payment
- **PUT** `/admin/payments/{paymentId}/release`
- **Headers:** `Authorization: Bearer {token}` (Admin only)

### Get Audit Logs
- **GET** `/admin/audit-logs?skip=0&take=100`
- **Headers:** `Authorization: Bearer {token}` (Admin only)

### Get User Audit Logs
- **GET** `/admin/users/{userId}/audit-logs`
- **Headers:** `Authorization: Bearer {token}` (Admin only)

---

## Test Credentials

### Admin
- Email: `admin@platform.com`
- Password: `Admin@123456`

### Company
- Email: `company@example.com`
- Password: `Company@123456`

### Influencer
- Email: `influencer@example.com`
- Password: `Influencer@123456`

---

## Error Responses

All error responses follow this format:
```json
{
  "message": "Error description"
}
```

Common HTTP Status Codes:
- `200 OK` - Success
- `201 Created` - Resource created
- `400 Bad Request` - Invalid input
- `401 Unauthorized` - Authentication required
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found
- `500 Internal Server Error` - Server error

---

## Swagger UI

Access the interactive API documentation at:
- Development: `http://localhost:5000/swagger`
- Production: `https://api.example.com/swagger`
