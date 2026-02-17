# Setup Instructions

Complete guide to set up and run the Influencer-Advertiser Platform.

## Prerequisites

- .NET 8.0 SDK or later
- Node.js 18+ and npm
- PostgreSQL 12+
- Git
- Docker (optional, for containerized setup)

## Quick Start with Docker

### 1. Start PostgreSQL

```bash
docker-compose up -d
```

This will start PostgreSQL on `localhost:5432`

### 2. Backend Setup

```bash
cd backend
dotnet restore
dotnet ef database update
dotnet run
```

Backend will be available at `https://localhost:5001` or `http://localhost:5000`

### 3. Frontend Setup

```bash
cd frontend
npm install
npm start
```

Frontend will be available at `http://localhost:4200`

## Manual Setup (Without Docker)

### Backend Setup

#### 1. Install PostgreSQL

Download and install PostgreSQL from https://www.postgresql.org/download/

#### 2. Create Database

```bash
# Connect to PostgreSQL
psql -U postgres

# Create database
CREATE DATABASE influencerdb;
```

#### 3. Configure Connection String

Edit `backend/appsettings.Development.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=influencerdb;Username=postgres;Password=YOUR_PASSWORD"
}
```

#### 4. Run Migrations

```bash
cd backend
dotnet restore
dotnet ef database update
```

#### 5. Run Backend

```bash
dotnet run
```

### Frontend Setup

#### 1. Install Dependencies

```bash
cd frontend
npm install
```

#### 2. Configure API URL (if needed)

Edit `frontend/src/app/services/auth.service.ts` and update the API URL if your backend is running on a different port.

#### 3. Run Frontend

```bash
npm start
```

## Environment Configuration

### Backend Environment Variables

Copy `.env.example` to `.env` and update values:

```bash
cp backend/.env.example backend/.env
```

Edit `backend/.env`:

```
DB_HOST=localhost
DB_PORT=5432
DB_NAME=influencerdb
DB_USER=postgres
DB_PASSWORD=your_password
JWT_SECRET_KEY=your-secret-key-at-least-32-characters
```

### Frontend Environment Variables

Copy `.env.example` to `.env`:

```bash
cp frontend/.env.example frontend/.env
```

Edit `frontend/.env`:

```
NG_APP_API_URL=http://localhost:5000/api
```

## Default Test Credentials

After running migrations with seeding, you can login with:

### Admin Account
- Email: `admin@platform.com`
- Password: `Admin@123456`

### Company Account
- Email: `company@example.com`
- Password: `Company@123456`

### Influencer Account
- Email: `influencer@example.com`
- Password: `Influencer@123456`

## Verify Installation

### Backend Health Check

```bash
curl http://localhost:5000/health
```

### Frontend Access

Open browser and navigate to `http://localhost:4200`

### API Documentation

Swagger UI available at `http://localhost:5000/swagger`

## Troubleshooting

### Database Connection Error

**Problem**: `Connection refused` or `could not connect to server`

**Solution**:
1. Verify PostgreSQL is running
2. Check connection string in `appsettings.json`
3. Verify database credentials
4. Ensure database exists

### Port Already in Use

**Problem**: `Address already in use`

**Solution**:
- Backend: Change port in `launchSettings.json`
- Frontend: Use `ng serve --port 4300`

### CORS Error

**Problem**: `Access to XMLHttpRequest blocked by CORS policy`

**Solution**:
1. Verify frontend URL is in CORS policy in `Program.cs`
2. Check that backend is running
3. Verify API URL in frontend service

### Migration Error

**Problem**: `Unable to create migrations`

**Solution**:
```bash
cd backend
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Running Tests

### Backend Tests

```bash
cd backend
dotnet test
```

### Frontend Tests

```bash
cd frontend
npm test
```

## Building for Production

### Backend

```bash
cd backend
dotnet publish -c Release -o ./publish
```

### Frontend

```bash
cd frontend
npm run build
```

Output will be in `frontend/dist/`

## Docker Deployment

### Build Docker Images

```bash
# Backend
docker build -t influencer-platform-api:latest ./backend

# Frontend
docker build -t influencer-platform-web:latest ./frontend
```

### Run with Docker Compose

```bash
docker-compose up
```

## Additional Resources

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Angular Documentation](https://angular.io/docs)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)

## Support

For issues or questions, refer to the project README.md or contact the development team.
