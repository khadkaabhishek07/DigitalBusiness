# Deployment & Production Guide

## Pre-Deployment Checklist

### Security
- [ ] Change JWT secret key (minimum 32 characters)
- [ ] Update database password
- [ ] Enable HTTPS/SSL
- [ ] Configure CORS for production domain only
- [ ] Setup environment variables
- [ ] Review all API keys (eSewa, ImgBB)
- [ ] Enable authentication on all protected endpoints
- [ ] Setup rate limiting

### Configuration
- [ ] Update eSewa to production credentials
- [ ] Update database connection string
- [ ] Configure email service (optional)
- [ ] Setup file storage (Azure Blob, AWS S3)
- [ ] Configure logging to production system
- [ ] Setup monitoring and alerts

### Testing
- [ ] Run all unit tests
- [ ] Test payment flow end-to-end
- [ ] Test image uploads with various formats
- [ ] Test error handling
- [ ] Load testing

## Environment Setup

### Step 1: Create Production Configuration

Create `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-prod-server;Database=DigitalBusiness;User Id=sa;Password=your-password;Encrypt=true;TrustServerCertificate=false;"
  },
  "JwtSettings": {
    "SecretKey": "your-very-long-secret-key-minimum-32-characters-unique-and-secure",
    "Issuer": "DigitalBusinessAPI",
    "Audience": "DigitalBusinessApp",
    "ExpirationMinutes": 10080
  },
  "EsewaSettings": {
    "MerchantCode": "YOUR_PRODUCTION_MERCHANT_CODE",
    "SecretKey": "YOUR_PRODUCTION_SECRET_KEY",
    "TestUrl": "https://uat.esewa.com.np/epay/main",
    "LiveUrl": "https://esewa.com.np/epay/main",
    "IsProduction": true
  },
  "ImgbbSettings": {
    "ApiKey": "YOUR_IMGBB_API_KEY"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Error"
    }
  },
  "AllowedHosts": "nepalibusiness.com,www.nepalibusiness.com"
}
```

### Step 2: Update Program.cs CORS for Production

```csharp
// Update CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins(
            "https://nepalibusiness.com",
            "https://www.nepalibusiness.com"
        )
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials();
    });
});

// Use in production
if (app.Environment.IsProduction())
{
    app.UseCors("Production");
}
else
{
    app.UseCors("AllowAll");
}
```

## Deployment Options

### Option 1: Azure App Service (Recommended)

#### Prerequisites
- Azure account
- Visual Studio or Azure CLI
- Application Insights (optional)

#### Steps

1. **Create Azure Resources**
   ```bash
   az group create --name DigitalBusinessRG --location eastus
   ```

2. **Create App Service Plan**
   ```bash
   az appservice plan create \
     --name DigitalBusinessPlan \
     --resource-group DigitalBusinessRG \
     --sku B1 \
     --is-linux
   ```

3. **Create Web App**
   ```bash
   az webapp create \
     --resource-group DigitalBusinessRG \
     --plan DigitalBusinessPlan \
     --name digitalbusiness-api \
     --runtime "DOTNETCORE|8.0"
   ```

4. **Create SQL Database**
   ```bash
   az sql server create \
     --name digitalbusiness-server \
     --resource-group DigitalBusinessRG \
     --admin-user sqladmin \
     --admin-password YourSecurePassword!

   az sql db create \
     --server digitalbusiness-server \
     --resource-group DigitalBusinessRG \
     --name DigitalBusiness
   ```

5. **Publish Application**
   ```bash
   dotnet publish -c Release
   az webapp deployment source config-zip \
     --resource-group DigitalBusinessRG \
     --name digitalbusiness-api \
     --src "bin/Release/net8.0/publish.zip"
   ```

6. **Configure Connection Strings**
   ```bash
   az webapp config connection-string set \
     --resource-group DigitalBusinessRG \
     --name digitalbusiness-api \
     --settings DefaultConnection="Server=tcp:digitalbusiness-server.database.windows.net,1433;Initial Catalog=DigitalBusiness;Persist Security Info=False;User ID=sqladmin;Password=YourPassword;MultipleActiveResultSets=False;Encrypt=True;Connection Timeout=30;"
   ```

7. **Set Application Settings**
   ```bash
   az webapp config appsettings set \
     --resource-group DigitalBusinessRG \
     --name digitalbusiness-api \
     --settings \
     JwtSettings__SecretKey="your-secret-key" \
     EsewaSettings__MerchantCode="production-code" \
     ImgbbSettings__ApiKey="your-imgbb-key"
   ```

### Option 2: AWS Elastic Beanstalk

#### Steps

1. **Install EB CLI**
   ```bash
   pip install awsebcli
   ```

2. **Initialize Application**
   ```bash
   eb init -p "dotnet 8" digitalbusiness
   ```

3. **Create Environment**
   ```bash
   eb create digitalbusiness-env
   ```

4. **Deploy**
   ```bash
   eb deploy
   ```

5. **Configure Environment Variables**
   ```bash
   eb setenv JwtSettings__SecretKey=your-secret-key
   eb setenv EsewaSettings__MerchantCode=production-code
   ```

### Option 3: Docker Deployment

#### Create Dockerfile

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["DigitalBusiness.csproj", "."]
RUN dotnet restore "DigitalBusiness.csproj"
COPY . .
RUN dotnet build "DigitalBusiness.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DigitalBusiness.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 80
ENV ASPNETCORE_URLS=http://+:80
ENTRYPOINT ["dotnet", "DigitalBusiness.dll"]
```

#### Deploy to Docker Hub

```bash
docker build -t yourusername/digitalbusiness:latest .
docker push yourusername/digitalbusiness:latest
```

## Domain Configuration

### Step 1: Register Domain
- Register at domain registrar (GoDaddy, Namecheap, etc.)
- Domain: `nepalibusiness.com`

### Step 2: Configure DNS Records

#### For Azure App Service
```
Name: @
Type: A
Value: [Your App Service IP]

Name: www
Type: CNAME
Value: [Your App Service URL]
```

#### For AWS
```
Name: @
Type: A
Alias: [CloudFront or Load Balancer DNS]

Name: www
Type: CNAME
Value: [CloudFront or Load Balancer DNS]
```

### Step 3: SSL Certificate

#### Azure (Automatic)
Azure provides free SSL certificates for App Services

#### AWS (Let's Encrypt)
```bash
certbot certonly --dns-route53 -d nepalibusiness.com -d www.nepalibusiness.com
```

## Database Migration in Production

```bash
# Connect to production database
dotnet ef database update --connection "your-production-connection-string"
```

## Monitoring & Logging

### Setup Application Insights (Azure)

```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

### Enable Logging

Update `appsettings.Production.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    },
    "ApplicationInsights": {
      "LogLevel": {
        "Default": "Information"
      }
    }
  }
}
```

### Setup Alerts

In Azure Portal:
1. Go to your App Service
2. Alerts → New alert rule
3. Set conditions for HTTP errors, high CPU, etc.

## Backup Strategy

### Database Backups

#### Azure SQL Database
- Automatic daily backups (7-day retention)
- Upgrade to 35-day retention for production

#### Manual Backup
```bash
az sql db export \
  --server digitalbusiness-server \
  --name DigitalBusiness \
  --resource-group DigitalBusinessRG \
  --storage-key "storage-key" \
  --storage-uri "https://storage.blob.core.windows.net/backup.bacpac"
```

### Image Backups

ImgBB handles image storage - no backup needed on your server

## Performance Optimization

### 1. Enable Caching

```csharp
builder.Services.AddResponseCaching();

app.UseResponseCaching();
```

### 2. Database Indexes

Create indexes for frequently queried fields:

```sql
CREATE INDEX idx_business_slug ON Businesses(Slug);
CREATE INDEX idx_business_owner ON Businesses(OwnerId);
CREATE INDEX idx_gallery_business ON Galleries(BusinessId);
CREATE INDEX idx_service_business ON Services(BusinessId);
```

### 3. CDN for Static Assets

Setup CDN (Azure CDN, CloudFront) for:
- Design images
- Gallery thumbnails
- Frontend assets

## Monitoring Health

### Health Check Endpoint

Add to Program.cs:

```csharp
app.MapHealthChecks("/health");

builder.Services.AddHealthChecks()
    .AddDbContextCheck<ApplicationDbContext>()
    .AddUrlGroup(new Uri("https://api.imgbb.com"));
```

## Rollback Strategy

### Keep Previous Release

```bash
# Backup current version
cp -r /app/current /app/backups/v1.0

# Deploy new version
# If issues: restore from backup
cp -r /app/backups/v1.0 /app/current
```

## Scaling Considerations

### Database Scaling
- Monitor database CPU and memory
- Scale up if >80% utilization

### App Service Scaling
- Configure auto-scaling rules
- Monitor response time
- Add more instances during peak hours

## Security Hardening

### 1. Update Dependencies
```bash
dotnet list package --outdated
dotnet package update
```

### 2. Security Headers

Add to Program.cs:

```csharp
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
    await next();
});
```

### 3. Rate Limiting

```bash
dotnet add package AspNetCore.RateLimiting
```

## Maintenance Windows

### Scheduled Downtime
- Plan for 2-4 AM local time
- Notify users in advance
- Test all changes in staging first

### Database Maintenance
- Run consistency checks weekly
- Update statistics daily
- Monitor disk usage

## Disaster Recovery

### RTO (Recovery Time Objective): < 4 hours
### RPO (Recovery Point Objective): < 1 hour

### Recovery Procedures

1. **Database Restore**
   ```bash
   az sql db restore \
     --destination-name DigitalBusiness-restored \
     --server digitalbusiness-server \
     --resource-group DigitalBusinessRG \
     --restore-point-in-time "2024-12-11T10:00:00"
   ```

2. **Application Restore**
   - Deploy from last known good version
   - Verify health checks pass

3. **Data Verification**
   - Check data integrity
   - Verify recent payments processed correctly

## Support & Maintenance

### Regular Tasks
- [ ] Monitor error logs daily
- [ ] Review performance metrics weekly
- [ ] Update dependencies monthly
- [ ] Run security audits quarterly
- [ ] Test disaster recovery annually

### Contact Information
- Support Email: support@nepalibusiness.com
- Incident Response: incidents@nepalibusiness.com
- Emergency: +977-1-XXXXXXX

---

**Status**: Production-ready infrastructure
**Last Updated**: December 11, 2024
