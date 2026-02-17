# Influencer-Advertiser Platform

A secure marketplace connecting companies with social media influencers for campaign management, content sharing, payments, and reporting.

## Project Structure

```
.
├── backend/                    # ASP.NET Core Web API
│   ├── Models/                # Data models
│   ├── Services/              # Business logic services
│   ├── Data/                  # Entity Framework DbContext
│   ├── Program.cs             # Application startup
│   └── appsettings.json       # Configuration
├── frontend/                  # Angular application
│   ├── src/
│   │   ├── app/
│   │   │   ├── pages/         # Page components
│   │   │   ├── services/      # Angular services
│   │   │   ├── guards/        # Route guards
│   │   │   ├── interceptors/  # HTTP interceptors
│   │   │   └── app.routes.ts  # Route configuration
│   │   └── index.html         # Main HTML file
│   └── angular.json           # Angular configuration
└── README.md                  # This file
```

## Prerequisites

- .NET 8.0 SDK
- Node.js 18+ and npm
- PostgreSQL 12+
- Angular CLI 17+

## Backend Setup

### 1. Install Dependencies

```bash
cd backend
dotnet restore
```

### 2. Configure Database

Update the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=influencer_advertiser_platform;Username=postgres;Password=postgres"
}
```

### 3. Create Database and Run Migrations

```bash
dotnet ef database update
```

### 4. Run the Backend

```bash
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`

## Frontend Setup

### 1. Install Dependencies

```bash
cd frontend
npm install
```

### 2. Configure API URL

Update the API URL in `src/app/services/auth.service.ts` if needed:

```typescript
private apiUrl = 'http://localhost:5000/api/auth';
```

### 3. Run the Frontend

```bash
npm start
```

The application will be available at `http://localhost:4200`

## Features

### Authentication & Authorization
- User registration and login
- JWT token-based authentication
- Role-based access control (Company, Influencer, Admin)

### Company Features
- Create and manage campaigns
- Set campaign rules and requirements
- Review influencer applications
- Approve/reject content submissions
- Track campaign performance

### Influencer Features
- Create and manage profile
- Browse available campaigns
- Apply to campaigns
- Submit content for approval
- Track payments

### Admin Features
- Manage all campaigns and users
- Resolve disputes
- Release payments manually
- Ban users
- View audit logs

### Core Infrastructure
- PostgreSQL database with Entity Framework Core
- Escrow account system for secure payments
- Comprehensive audit logging
- CORS configuration for frontend communication
- JWT authentication middleware

## API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - User login
- `POST /api/auth/logout` - User logout
- `POST /api/auth/refresh-token` - Refresh JWT token

### Company
- `GET /api/companies/profile` - Get company profile
- `PUT /api/companies/profile` - Update company profile
- `POST /api/companies/deposit` - Deposit funds
- `GET /api/companies/balance` - Get account balance

### Influencer
- `GET /api/influencers/profile` - Get influencer profile
- `PUT /api/influencers/profile` - Update influencer profile

### Campaigns
- `POST /api/campaigns` - Create campaign
- `GET /api/campaigns` - List campaigns
- `GET /api/campaigns/{id}` - Get campaign details
- `PUT /api/campaigns/{id}` - Update campaign

## Database Schema

The application uses the following main entities:
- **User** - User accounts with roles
- **CompanyProfile** - Company information and balance
- **InfluencerProfile** - Influencer metrics and scoring
- **Campaign** - Marketing campaigns
- **CampaignRule** - Campaign requirements
- **CampaignApplication** - Influencer applications
- **ContentSubmission** - Content proof and validation
- **EscrowAccount** - Secure payment holding
- **Payment** - Payment records
- **AuditLog** - Transaction audit trail

## Security Features

- Password hashing with BCrypt
- JWT token-based authentication
- CORS configuration
- IBAN encryption for payment information
- Comprehensive audit logging
- Role-based access control

## Development

### Running Tests

Backend:
```bash
cd backend
dotnet test
```

Frontend:
```bash
cd frontend
npm test
```

### Building for Production

Backend:
```bash
cd backend
dotnet publish -c Release
```

Frontend:
```bash
cd frontend
npm run build
```

## Configuration

### Backend Configuration (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=influencer_advertiser_platform;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-change-this-in-production",
    "Issuer": "InfluencerAdvertiserPlatform",
    "Audience": "InfluencerAdvertiserPlatformUsers",
    "ExpirationMinutes": 60
  }
}
```

## Troubleshooting

### Database Connection Issues
- Ensure PostgreSQL is running
- Verify connection string in appsettings.json
- Check database credentials

### CORS Issues
- Verify CORS policy in Program.cs
- Ensure frontend URL is in allowed origins
- Check browser console for specific errors

### Authentication Issues
- Verify JWT secret key is configured
- Check token expiration time
- Ensure token is being sent in Authorization header

## License

This project is part of the Influencer-Advertiser Platform specification.

## Support

For issues or questions, please refer to the specification documents in `.kiro/specs/influencer-advertiser-platform/`
