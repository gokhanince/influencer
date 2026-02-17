# 📚 API DOCUMENTATION

**Version**: 1.0.0  
**Base URL**: `https://api.influencer-advertiser.com/api`  
**Authentication**: JWT Bearer Token  
**Content-Type**: `application/json`

---

## 🔐 Authentication

### Register
Create a new user account.

**Endpoint**: `POST /auth/register`

**Request Body**:
```json
{
  "email": "user@example.com",
  "password": "Password@123",
  "role": "Company" // or "Influencer"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Registration successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Error Response** (400 Bad Request):
```json
{
  "success": false,
  "message": "Validation failed",
  "errors": [
    "Email is not valid",
    "Password must be at least 8 characters..."
  ]
}
```

---

### Login
Authenticate user and get JWT token.

**Endpoint**: `POST /auth/login`

**Request Body**:
```json
{
  "email": "user@example.com",
  "password": "Password@123"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Login successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Error Response** (401 Unauthorized):
```json
{
  "success": false,
  "message": "Invalid email or password"
}
```

---

### Logout
Invalidate current JWT token.

**Endpoint**: `POST /auth/logout`

**Headers**:
```
Authorization: Bearer {token}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Logout successful"
}
```

---

### Refresh Token
Get a new JWT token using existing token.

**Endpoint**: `POST /auth/refresh-token`

**Request Body**:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Token refreshed",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

---

## 📋 Campaigns

### Get All Campaigns
Retrieve list of campaigns with pagination and filtering.

**Endpoint**: `GET /campaign`

**Query Parameters**:
- `page` (int): Page number (default: 1)
- `pageSize` (int): Items per page (default: 10)
- `searchTerm` (string): Search by title or description
- `city` (string): Filter by city
- `sector` (string): Filter by sector
- `minBudget` (decimal): Minimum budget
- `maxBudget` (decimal): Maximum budget
- `sortBy` (string): Sort field (title, budget, startDate)
- `sortOrder` (string): asc or desc

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "550e8400-e29b-41d4-a716-446655440000",
        "title": "Summer Campaign",
        "description": "Campaign description",
        "targetCity": "Istanbul",
        "sector": "Fashion",
        "totalBudget": 50000,
        "startDate": "2026-02-01T00:00:00Z",
        "endDate": "2026-03-01T00:00:00Z",
        "minFollowers": 10000,
        "contentType": 1,
        "status": "Active",
        "createdAt": "2026-01-27T10:00:00Z"
      }
    ],
    "totalCount": 25,
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 3
  }
}
```

---

### Create Campaign
Create a new campaign (Company only).

**Endpoint**: `POST /campaign`

**Headers**:
```
Authorization: Bearer {token}
```

**Request Body**:
```json
{
  "title": "Summer Campaign",
  "description": "Campaign description",
  "targetCity": "Istanbul",
  "sector": "Fashion",
  "totalBudget": 50000,
  "contentType": 1,
  "startDate": "2026-02-01T00:00:00Z",
  "endDate": "2026-03-01T00:00:00Z",
  "minFollowers": 10000,
  "cityFilter": "Istanbul,Ankara",
  "captionTemplate": "Check out our new collection!"
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "message": "Campaign created successfully",
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "Summer Campaign",
    "status": "Active"
  }
}
```

---

### Get Campaign Details
Retrieve specific campaign details.

**Endpoint**: `GET /campaign/{id}`

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "title": "Summer Campaign",
    "description": "Campaign description",
    "targetCity": "Istanbul",
    "sector": "Fashion",
    "totalBudget": 50000,
    "startDate": "2026-02-01T00:00:00Z",
    "endDate": "2026-03-01T00:00:00Z",
    "minFollowers": 10000,
    "contentType": 1,
    "status": "Active",
    "createdAt": "2026-01-27T10:00:00Z",
    "updatedAt": "2026-01-27T10:00:00Z"
  }
}
```

---

### Update Campaign
Update campaign details (Company only).

**Endpoint**: `PUT /campaign/{id}`

**Headers**:
```
Authorization: Bearer {token}
```

**Request Body**:
```json
{
  "title": "Updated Campaign Title",
  "description": "Updated description",
  "totalBudget": 60000
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Campaign updated successfully"
}
```

---

### Delete Campaign
Delete a campaign (Company only).

**Endpoint**: `DELETE /campaign/{id}`

**Headers**:
```
Authorization: Bearer {token}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Campaign deleted successfully"
}
```

---

## 📝 Campaign Applications

### Submit Application
Submit application for a campaign (Influencer only).

**Endpoint**: `POST /campaign-application`

**Headers**:
```
Authorization: Bearer {token}
```

**Request Body**:
```json
{
  "campaignId": "550e8400-e29b-41d4-a716-446655440000",
  "offeredPrice": 5000
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "message": "Application submitted successfully",
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440001",
    "campaignId": "550e8400-e29b-41d4-a716-446655440000",
    "influencerId": "550e8400-e29b-41d4-a716-446655440002",
    "offeredPrice": 5000,
    "status": "Pending"
  }
}
```

---

### Get Applications
Get list of applications (Company or Influencer).

**Endpoint**: `GET /campaign-application`

**Query Parameters**:
- `campaignId` (string): Filter by campaign
- `status` (string): Filter by status (Pending, Accepted, Rejected)
- `page` (int): Page number
- `pageSize` (int): Items per page

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "550e8400-e29b-41d4-a716-446655440001",
        "campaignId": "550e8400-e29b-41d4-a716-446655440000",
        "influencerId": "550e8400-e29b-41d4-a716-446655440002",
        "influencerName": "John Influencer",
        "offeredPrice": 5000,
        "status": "Pending",
        "submittedAt": "2026-01-27T10:00:00Z"
      }
    ],
    "totalCount": 10,
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 1
  }
}
```

---

### Accept Application
Accept campaign application (Company only).

**Endpoint**: `PUT /campaign-application/{id}/accept`

**Headers**:
```
Authorization: Bearer {token}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Application accepted successfully"
}
```

---

### Reject Application
Reject campaign application (Company only).

**Endpoint**: `PUT /campaign-application/{id}/reject`

**Headers**:
```
Authorization: Bearer {token}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Application rejected successfully"
}
```

---

## 📤 File Upload

### Upload File
Upload image file for campaign or profile.

**Endpoint**: `POST /file-upload`

**Headers**:
```
Authorization: Bearer {token}
Content-Type: multipart/form-data
```

**Form Data**:
- `file` (file): Image file (JPG, PNG, WebP)
- `type` (string): campaign, profile, or content

**Response** (200 OK):
```json
{
  "success": true,
  "message": "File uploaded successfully",
  "data": {
    "fileName": "image_550e8400.jpg",
    "fileUrl": "https://api.influencer-advertiser.com/uploads/campaigns/image_550e8400.jpg",
    "fileSize": 102400
  }
}
```

---

## 💰 Payments

### Create Payment
Create payment for campaign application.

**Endpoint**: `POST /payment`

**Headers**:
```
Authorization: Bearer {token}
```

**Request Body**:
```json
{
  "applicationId": "550e8400-e29b-41d4-a716-446655440001",
  "amount": 5000,
  "paymentMethod": "CreditCard",
  "description": "Payment for campaign application"
}
```

**Response** (201 Created):
```json
{
  "success": true,
  "message": "Payment created successfully",
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440003",
    "amount": 5000,
    "status": "Pending",
    "createdAt": "2026-01-27T10:00:00Z"
  }
}
```

---

## 👤 Profiles

### Get Company Profile
Get company profile details.

**Endpoint**: `GET /company/{userId}`

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "userId": "550e8400-e29b-41d4-a716-446655440001",
    "companyName": "Tech Company",
    "description": "Leading tech company",
    "website": "https://techcompany.com",
    "phoneNumber": "+90 212 123 4567",
    "city": "Istanbul",
    "country": "Turkey",
    "profileImageUrl": "https://api.influencer-advertiser.com/uploads/profiles/company.jpg"
  }
}
```

---

### Update Company Profile
Update company profile (Company only).

**Endpoint**: `PUT /company`

**Headers**:
```
Authorization: Bearer {token}
```

**Request Body**:
```json
{
  "companyName": "Updated Company Name",
  "description": "Updated description",
  "website": "https://newwebsite.com",
  "phoneNumber": "+90 212 987 6543",
  "city": "Ankara",
  "country": "Turkey"
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Profile updated successfully"
}
```

---

### Get Influencer Profile
Get influencer profile details.

**Endpoint**: `GET /influencer/{userId}`

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "id": "550e8400-e29b-41d4-a716-446655440000",
    "userId": "550e8400-e29b-41d4-a716-446655440001",
    "fullName": "John Influencer",
    "bio": "Fashion and lifestyle influencer",
    "instagramHandle": "@johninfluencer",
    "instagramFollowers": 150000,
    "tiktokHandle": "@johninfluencer",
    "tiktokFollowers": 200000,
    "youtubeChannel": "John Influencer",
    "youtubeSubscribers": 50000,
    "hourlyRate": 500,
    "dailyRate": 2000,
    "city": "Istanbul",
    "country": "Turkey",
    "profileImageUrl": "https://api.influencer-advertiser.com/uploads/profiles/influencer.jpg"
  }
}
```

---

### Update Influencer Profile
Update influencer profile (Influencer only).

**Endpoint**: `PUT /influencer`

**Headers**:
```
Authorization: Bearer {token}
```

**Request Body**:
```json
{
  "fullName": "Updated Name",
  "bio": "Updated bio",
  "instagramHandle": "@newhandle",
  "instagramFollowers": 200000,
  "hourlyRate": 600,
  "dailyRate": 2500
}
```

**Response** (200 OK):
```json
{
  "success": true,
  "message": "Profile updated successfully"
}
```

---

## 📊 Reporting

### Get Dashboard Statistics
Get dashboard statistics (Admin only).

**Endpoint**: `GET /reporting/dashboard`

**Headers**:
```
Authorization: Bearer {token}
```

**Response** (200 OK):
```json
{
  "success": true,
  "data": {
    "totalUsers": 150,
    "totalCampaigns": 45,
    "totalApplications": 320,
    "totalRevenue": 500000,
    "activeUsers": 120,
    "pendingApplications": 25,
    "completedCampaigns": 30
  }
}
```

---

## ❌ Error Responses

### 400 Bad Request
```json
{
  "success": false,
  "message": "Validation failed",
  "errors": ["Field is required", "Invalid format"]
}
```

### 401 Unauthorized
```json
{
  "success": false,
  "message": "Unauthorized access"
}
```

### 403 Forbidden
```json
{
  "success": false,
  "message": "Access denied"
}
```

### 404 Not Found
```json
{
  "success": false,
  "message": "Resource not found"
}
```

### 500 Internal Server Error
```json
{
  "success": false,
  "message": "An error occurred while processing your request"
}
```

---

## 🔑 Authentication Headers

All authenticated endpoints require:
```
Authorization: Bearer {jwt_token}
```

---

## 📝 Pagination

Paginated endpoints return:
```json
{
  "items": [...],
  "totalCount": 100,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 10
}
```

---

## 🔄 Rate Limiting

- **Limit**: 1000 requests per hour
- **Header**: `X-RateLimit-Remaining`

---

## 📞 Support

For API support, contact: api-support@influencer-advertiser.com

---

**Last Updated**: January 27, 2026  
**API Version**: 1.0.0
