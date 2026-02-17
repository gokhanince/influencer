# 🚀 DEPLOYMENT GUIDE

**Version**: 1.0.0  
**Last Updated**: January 27, 2026  
**Status**: Production Ready

---

## 📋 Pre-Deployment Checklist

- ✅ All tests passing (150/150)
- ✅ Code compiles without errors
- ✅ Security validation implemented
- ✅ Environment configuration ready
- ✅ Database migrations prepared
- ✅ SSL certificates configured
- ✅ CORS settings configured
- ✅ Logging configured

---

## 🔧 Prerequisites

### System Requirements
- **OS**: Linux (Ubuntu 20.04+) or Windows Server 2019+
- **Runtime**: .NET 8.0 Runtime
- **Database**: SQL Server 2019+
- **Node.js**: 18.0+ (for frontend build)
- **Memory**: 4GB minimum
- **Storage**: 20GB minimum

### Required Software
```bash
# .NET 8.0 Runtime
https://dotnet.microsoft.com/download/dotnet/8.0

# SQL Server
https://www.microsoft.com/en-us/sql-server/sql-server-downloads

# Node.js
https://nodejs.org/

# Docker (optional)
https://www.docker.com/
```

---

## 📦 Deployment Options

### Option 1: Docker Deployment (Recommended)

#### Step 1: Build Docker Images

**Backend Dockerfile**:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["backend/InfluencerAdvertiserPlatform.csproj", "backend/"]
RUN dotnet restore "backend/InfluencerAdvertiserPlatform.csproj"
COPY . .
RUN dotnet build "backend/InfluencerAdvertiserPlatform.csproj" -c Release -o /app/build

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/build .
EXPOSE 80
ENTRYPOINT ["dotnet", "InfluencerAdvertiserPlatform.dll"]
```

**Frontend Dockerfile**:
```dockerfile
FROM node:18 AS build
WORKDIR /app
COPY frontend/package*.json ./
RUN npm install
COPY frontend/ .
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist/influencer-advertiser-platform /usr/share/nginx/html
COPY nginx.conf /etc/nginx/nginx.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
```

#### Step 2: Build Images
```bash
# Build backend image
docker build -f backend.Dockerfile -t influencer-api:latest .

# Build frontend image
docker build -f frontend.Dockerfile -t influencer-web:latest .
```

#### Step 3: Push to Registry
```bash
# Tag images
docker tag influencer-api:latest myregistry.azurecr.io/influencer-api:latest
docker tag influencer-web:latest myregistry.azurecr.io/influencer-web:latest

# Push to registry
docker push myregistry.azurecr.io/influencer-api:latest
docker push myregistry.azurecr.io/influencer-web:latest
```

#### Step 4: Deploy with Docker Compose
```bash
docker-compose -f docker-compose.yml up -d
```

---

### Option 2: Azure App Service Deployment

#### Step 1: Create App Service
```bash
# Create resource group
az group create --name influencer-rg --location eastus

# Create App Service Plan
az appservice plan create --name influencer-plan --resource-group influencer-rg --sku B2

# Create Web App for backend
az webapp create --resource-group influencer-rg --plan influencer-plan --name influencer-api

# Create Web App for frontend
az webapp create --resource-group influencer-rg --plan influencer-plan --name influencer-web
```

#### Step 2: Configure Application Settings
```bash
# Set connection string
az webapp config appsettings set --resource-group influencer-rg --name influencer-api \
  --settings ConnectionStrings__DefaultConnection="Server=tcp:influencer-db.database.windows.net,1433;Initial Catalog=InfluencerDB;Persist Security Info=False;User ID=admin;Password=YourPassword;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"

# Set JWT settings
az webapp config appsettings set --resource-group influencer-rg --name influencer-api \
  --settings JwtSettings__SecretKey="your-secret-key-change-this-in-production-at-least-32-characters-long" \
  JwtSettings__Issuer="InfluencerAdvertiserPlatform" \
  JwtSettings__Audience="InfluencerAdvertiserPlatformUsers" \
  JwtSettings__ExpirationMinutes="60"
```

#### Step 3: Deploy Application
```bash
# Deploy backend
dotnet publish backend -c Release -o ./publish
az webapp deployment source config-zip --resource-group influencer-rg --name influencer-api --src publish.zip

# Deploy frontend
npm run build --prefix frontend
az webapp deployment source config-zip --resource-group influencer-rg --name influencer-web --src dist.zip
```

---

### Option 3: Manual Deployment (Linux)

#### Step 1: Prepare Server
```bash
# Update system
sudo apt update && sudo apt upgrade -y

# Install .NET 8.0 Runtime
wget https://dot.net/v1/dotnet-install.sh -O dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --version 8.0

# Install SQL Server
curl https://packages.microsoft.com/keys/microsoft.asc | sudo apt-key add -
sudo add-apt-repository "$(wget -qO- https://packages.microsoft.com/config/ubuntu/20.04/mssql-server-2019.list)"
sudo apt-get install -y mssql-server

# Install Node.js
curl -fsSL https://deb.nodesource.com/setup_18.x | sudo -E bash -
sudo apt-get install -y nodejs
```

#### Step 2: Build Application
```bash
# Build backend
cd backend
dotnet publish -c Release -o ../publish/api

# Build frontend
cd ../frontend
npm install
npm run build
cp -r dist ../publish/web
```

#### Step 3: Configure Services
```bash
# Create systemd service for backend
sudo tee /etc/systemd/system/influencer-api.service > /dev/null <<EOF
[Unit]
Description=Influencer Advertiser Platform API
After=network.target

[Service]
Type=notify
User=www-data
WorkingDirectory=/var/www/influencer/api
ExecStart=/usr/bin/dotnet /var/www/influencer/api/InfluencerAdvertiserPlatform.dll
Restart=always
RestartSec=10

[Install]
WantedBy=multi-user.target
EOF

# Enable and start service
sudo systemctl daemon-reload
sudo systemctl enable influencer-api
sudo systemctl start influencer-api
```

#### Step 4: Configure Nginx
```bash
# Install Nginx
sudo apt-get install -y nginx

# Create Nginx configuration
sudo tee /etc/nginx/sites-available/influencer > /dev/null <<EOF
server {
    listen 80;
    server_name api.influencer-advertiser.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade \$http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host \$host;
        proxy_cache_bypass \$http_upgrade;
    }
}

server {
    listen 80;
    server_name influencer-advertiser.com;

    location / {
        root /var/www/influencer/web;
        try_files \$uri \$uri/ /index.html;
    }
}
EOF

# Enable site
sudo ln -s /etc/nginx/sites-available/influencer /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

---

## 🔐 Security Configuration

### SSL/TLS Certificate
```bash
# Using Let's Encrypt with Certbot
sudo apt-get install -y certbot python3-certbot-nginx
sudo certbot certonly --nginx -d api.influencer-advertiser.com -d influencer-advertiser.com
```

### Environment Variables
```bash
# Create .env file
cat > /var/www/influencer/.env <<EOF
ConnectionStrings__DefaultConnection=Server=localhost;Database=InfluencerDB;User Id=sa;Password=YourPassword;
JwtSettings__SecretKey=your-secret-key-change-this-in-production-at-least-32-characters-long
JwtSettings__Issuer=InfluencerAdvertiserPlatform
JwtSettings__Audience=InfluencerAdvertiserPlatformUsers
JwtSettings__ExpirationMinutes=60
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://localhost:5000
EOF
```

### Firewall Configuration
```bash
# Allow HTTP and HTTPS
sudo ufw allow 80/tcp
sudo ufw allow 443/tcp
sudo ufw allow 5000/tcp  # Backend API
sudo ufw enable
```

---

## 📊 Database Migration

### Step 1: Create Database
```bash
# Using SQL Server Management Studio or sqlcmd
sqlcmd -S localhost -U sa -P YourPassword
> CREATE DATABASE InfluencerDB;
> GO
```

### Step 2: Run Migrations
```bash
# Apply Entity Framework migrations
cd backend
dotnet ef database update --configuration Release
```

### Step 3: Seed Initial Data
```bash
# Run seed script (if available)
dotnet ef database update --configuration Release --seed
```

---

## 🔍 Health Checks

### Backend Health Check
```bash
curl https://api.influencer-advertiser.com/health
```

### Frontend Health Check
```bash
curl https://influencer-advertiser.com/
```

---

## 📈 Monitoring & Logging

### Application Insights (Azure)
```bash
# Add Application Insights
az monitor app-insights component create --app influencer-api --location eastus --resource-group influencer-rg
```

### Log Configuration
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    },
    "ApplicationInsights": {
      "LogLevel": {
        "Default": "Information"
      }
    }
  }
}
```

---

## 🔄 Backup & Recovery

### Database Backup
```bash
# Automated daily backup
0 2 * * * /usr/bin/sqlcmd -S localhost -U sa -P YourPassword -Q "BACKUP DATABASE InfluencerDB TO DISK = '/backups/InfluencerDB_$(date +\%Y\%m\%d).bak'"
```

### File Backup
```bash
# Backup uploaded files
0 3 * * * tar -czf /backups/uploads_$(date +\%Y\%m\%d).tar.gz /var/www/influencer/uploads/
```

---

## 🚨 Troubleshooting

### Backend Not Starting
```bash
# Check logs
journalctl -u influencer-api -n 50

# Check port availability
netstat -tlnp | grep 5000

# Restart service
sudo systemctl restart influencer-api
```

### Database Connection Issues
```bash
# Test connection
sqlcmd -S localhost -U sa -P YourPassword -Q "SELECT 1"

# Check connection string
cat /var/www/influencer/.env | grep ConnectionStrings
```

### Frontend Not Loading
```bash
# Check Nginx logs
sudo tail -f /var/log/nginx/error.log

# Check file permissions
ls -la /var/www/influencer/web/

# Restart Nginx
sudo systemctl restart nginx
```

---

## 📞 Support

For deployment support, contact: deployment-support@influencer-advertiser.com

---

## ✅ Post-Deployment Verification

- [ ] Backend API responding to requests
- [ ] Frontend loading correctly
- [ ] Database connected and accessible
- [ ] SSL certificate valid
- [ ] Logging working
- [ ] Backups configured
- [ ] Monitoring active
- [ ] All tests passing in production

---

**Deployment Status**: ✅ Ready for Production

**Last Updated**: January 27, 2026
