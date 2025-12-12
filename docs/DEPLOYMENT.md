# Deployment Guide

Complete guide for deploying the Pharmacy Inventory Management System to production.

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [Backend Deployment](#backend-deployment)
3. [Frontend Deployment](#frontend-deployment)
4. [Database Setup](#database-setup)
5. [Environment Configuration](#environment-configuration)
6. [Security Considerations](#security-considerations)
7. [Monitoring & Logging](#monitoring--logging)
8. [Troubleshooting](#troubleshooting)

## Prerequisites

### Server Requirements

- **Operating System**: Windows Server, Linux (Ubuntu/Debian), or macOS
- **.NET Runtime**: .NET 8.0 Runtime (for production)
- **Node.js**: Not required for production (frontend is built)
- **Database**: MySQL 8.0+ server
- **Web Server**: IIS (Windows) or Nginx/Apache (Linux)

### Software to Install

1. **.NET 8.0 Runtime**

   - Download: https://dotnet.microsoft.com/download/dotnet/8.0
   - Install runtime (not SDK) for production

2. **MySQL Server**

   - Download: https://dev.mysql.com/downloads/mysql/
   - Or use cloud MySQL service (AWS RDS, Azure Database, etc.)

3. **Web Server**
   - **Windows**: IIS (included with Windows Server)
   - **Linux**: Nginx or Apache

## Backend Deployment

### Option 1: Self-Hosted (Kestrel)

#### Step 1: Build for Production

```bash
cd backend/PharmacyInventory.API
dotnet publish -c Release -o ./publish
```

This creates a production build in the `publish` directory.

#### Step 2: Configure appsettings.Production.json

Create `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_DB_SERVER;Database=smart_inventory_db;User=YOUR_DB_USER;Password=YOUR_DB_PASSWORD;Port=3306;"
  },
  "JwtSettings": {
    "SecretKey": "YOUR_PRODUCTION_SECRET_KEY_HERE",
    "Issuer": "PharmacyInventoryAPI",
    "Audience": "PharmacyInventoryClient",
    "ExpirationInMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

**Important**:

- Use strong secret key (at least 32 characters)
- Never commit production secrets to version control
- Use environment variables or secure key vault

#### Step 3: Run Migrations

```bash
cd publish
dotnet ef database update --connection "YOUR_CONNECTION_STRING"
```

Or use the compiled application:

```bash
dotnet PharmacyInventory.API.dll --migrate
```

#### Step 4: Run Application

```bash
dotnet PharmacyInventory.API.dll
```

Or use a process manager like **PM2** (Linux) or **NSSM** (Windows).

### Option 2: IIS (Windows)

#### Step 1: Install ASP.NET Core Hosting Bundle

Download and install: https://dotnet.microsoft.com/download/dotnet/8.0

#### Step 2: Create IIS Application

1. Open IIS Manager
2. Create new Application Pool
3. Set .NET CLR Version to "No Managed Code"
4. Create new Website
5. Point to published folder
6. Configure bindings (domain, port)

#### Step 3: Configure web.config

The `web.config` is auto-generated. Ensure it's configured correctly.

### Option 3: Docker

#### Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PharmacyInventory.API.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PharmacyInventory.API.dll"]
```

#### Build and Run

```bash
docker build -t pharmacy-api .
docker run -p 5000:80 -e ConnectionStrings__DefaultConnection="YOUR_CONNECTION_STRING" pharmacy-api
```

### Option 4: Cloud Platforms

#### Azure App Service

1. Create App Service in Azure Portal
2. Configure deployment from Git/VS Code
3. Set connection strings in Configuration
4. Deploy application

#### AWS Elastic Beanstalk

1. Create Elastic Beanstalk application
2. Upload application package
3. Configure environment variables
4. Deploy

## Frontend Deployment

### Step 1: Build for Production

```bash
cd frontend
npm install
npm run build
```

This creates an optimized build in the `dist/` directory.

### Step 2: Configure Environment Variables

Create `.env.production`:

```env
VITE_API_URL=https://api.yourdomain.com/api
```

Rebuild after setting environment variables:

```bash
npm run build
```

### Step 3: Deploy Static Files

#### Option 1: Static Web Hosting

Deploy `dist/` folder to:

- **Netlify**: Drag and drop `dist/` folder
- **Vercel**: Connect Git repository
- **GitHub Pages**: Push to `gh-pages` branch
- **Azure Static Web Apps**: Deploy via Azure Portal

#### Option 2: Web Server (Nginx)

```nginx
server {
    listen 80;
    server_name yourdomain.com;
    root /var/www/pharmacy-frontend/dist;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html;
    }

    location /api {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }
}
```

#### Option 3: IIS (Windows)

1. Create new website in IIS
2. Point to `dist` folder
3. Configure URL Rewrite for SPA routing
4. Set up reverse proxy for API (if needed)

### Step 4: Configure API URL

Ensure frontend points to production API:

- Update `VITE_API_URL` in `.env.production`
- Or configure proxy in web server

## Database Setup

### Production Database

#### Option 1: Self-Hosted MySQL

1. Install MySQL Server
2. Create database: `smart_inventory_db`
3. Create user with appropriate permissions
4. Configure firewall rules
5. Run migrations

#### Option 2: Cloud Database

**AWS RDS:**

1. Create RDS MySQL instance
2. Configure security groups
3. Get connection string
4. Update `appsettings.Production.json`

**Azure Database:**

1. Create Azure Database for MySQL
2. Configure firewall rules
3. Get connection string
4. Update configuration

### Run Migrations

```bash
cd backend/PharmacyInventory.API
dotnet ef database update --connection "YOUR_PRODUCTION_CONNECTION_STRING"
```

### Seed Data (Optional)

Production database seeding is disabled by default. To seed:

1. Modify `DbSeeder.cs` to allow production seeding
2. Or manually insert initial data

## Environment Configuration

### Backend Environment Variables

Set these environment variables or use `appsettings.Production.json`:

```bash
ConnectionStrings__DefaultConnection="Server=...;Database=...;User=...;Password=...;"
JwtSettings__SecretKey="YOUR_SECRET_KEY"
JwtSettings__Issuer="PharmacyInventoryAPI"
JwtSettings__Audience="PharmacyInventoryClient"
JwtSettings__ExpirationInMinutes=60
```

### Frontend Environment Variables

Set in `.env.production`:

```env
VITE_API_URL=https://api.yourdomain.com/api
```

## Security Considerations

### 1. HTTPS

**Always use HTTPS in production!**

- Obtain SSL certificate (Let's Encrypt, commercial)
- Configure web server for HTTPS
- Redirect HTTP to HTTPS
- Use HSTS headers

### 2. Secret Key

- Generate strong random secret key (32+ characters)
- Store in environment variables or secure key vault
- Never commit to version control
- Rotate periodically

### 3. Database Security

- Use strong database passwords
- Limit database user permissions
- Use SSL for database connections
- Restrict database access to application server only

### 4. CORS Configuration

Update CORS in `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

### 5. API Security

- Enable rate limiting
- Implement request validation
- Use API keys for external access (if needed)
- Monitor for suspicious activity

### 6. Environment Variables

- Never commit `.env` files
- Use secure key vaults (Azure Key Vault, AWS Secrets Manager)
- Rotate secrets regularly

## Monitoring & Logging

### Application Logging

Configure logging in `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    }
  }
}
```

### Log Aggregation

Consider using:

- **Application Insights** (Azure)
- **CloudWatch** (AWS)
- **ELK Stack** (Elasticsearch, Logstash, Kibana)
- **Serilog** with sinks

### Health Checks

Implement health check endpoint:

```csharp
app.MapHealthChecks("/health");
```

### Monitoring

Monitor:

- Application uptime
- Response times
- Error rates
- Database performance
- Server resources

## Troubleshooting

### Issue: Application Won't Start

**Check:**

1. .NET Runtime installed
2. Database connection string correct
3. Database server accessible
4. Ports not blocked by firewall
5. Logs for error messages

### Issue: Database Connection Fails

**Check:**

1. Database server running
2. Connection string correct
3. Firewall rules allow connection
4. Database user has permissions
5. SSL configuration (if using)

### Issue: Frontend Can't Connect to API

**Check:**

1. API URL correct in environment variables
2. CORS configured correctly
3. API server running
4. Network connectivity
5. Browser console for errors

### Issue: Migrations Fail

**Check:**

1. Database exists
2. User has CREATE/ALTER permissions
3. Connection string correct
4. EF Core tools installed
5. Migration files present

## Deployment Checklist

- [ ] Backend built for production
- [ ] Frontend built for production
- [ ] Database created and configured
- [ ] Migrations applied
- [ ] Environment variables set
- [ ] SSL certificates configured
- [ ] CORS configured
- [ ] Secret keys changed from default
- [ ] Database passwords strong
- [ ] Firewall rules configured
- [ ] Monitoring set up
- [ ] Logging configured
- [ ] Health checks implemented
- [ ] Backup strategy in place
- [ ] Documentation updated

## Post-Deployment

### 1. Verify Deployment

- Test all endpoints
- Verify authentication works
- Check database connectivity
- Test frontend functionality

### 2. Performance Testing

- Load testing
- Stress testing
- Database query optimization
- Caching implementation (if needed)

### 3. Backup Strategy

- Database backups (daily)
- Application backups
- Configuration backups
- Test restore procedures

### 4. Update Documentation

- Update API URLs
- Update connection strings (examples)
- Document deployment process
- Update troubleshooting guide

---

For more information:

- [Getting Started Guide](GETTING_STARTED.md)
- [Troubleshooting Guide](TROUBLESHOOTING.md)
- [API Documentation](API_DOCUMENTATION.md)
