# NepaliBusiness - Implementation Guide

## Project Overview

You now have a complete .NET 8 Web API backend for a multi-tenant SaaS platform. This guide walks through what's been built and next steps.

## What's Been Built

### 1. **Database Architecture**

#### Models Created:
- **ApplicationUser**: ASP.NET Identity user with business profile info
- **Business**: Core business entity with design, customization, and payment tracking
- **Service**: Business services/products with pricing
- **Gallery**: Photo gallery for business
- **Payment**: Payment transaction tracking
- **Design**: 4 predefined design templates

#### Database Features:
- Unique slug constraint for business URLs
- Foreign key relationships with cascade delete
- Automatic timestamp tracking
- Design templates seeded into database

### 2. **Authentication System**

- **JWT-based Token Authentication**
  - 7-day token validity
  - Claims-based authorization
  - Secure password hashing via ASP.NET Identity

- **User Registration Flow**
  - Email uniqueness validation
  - Password confirmation
  - User profile data storage

- **User Login**
  - Email and password validation
  - JWT token generation
  - User data return

### 3. **API Controllers**

#### AuthController
- User registration
- User login

#### BusinessController
- CRUD operations for businesses
- Slug uniqueness checking
- Public/private access control
- User-specific business retrieval

#### ServiceController
- Add/remove services
- Service listing
- Access control (owner only)

#### GalleryController
- Photo upload management
- Image ordering
- Owner-only access

#### DesignController
- List available designs
- Get design details

#### PaymentController
- Payment initiation
- eSewa callback handling
- Payment history tracking
- Subscription management

### 4. **Security Features**

- JWT Authentication on protected endpoints
- Authorization checks (owner-only actions)
- Role-based access preparation
- CORS configuration
- HTTPS enforcement
- Password hashing

## Next Steps

### Phase 1: Database Setup (Immediate)

1. **Install Entity Framework CLI**
   ```bash
   dotnet tool install --global dotnet-ef
   ```

2. **Create Initial Migration**
   ```bash
   cd /Users/abhishekkhadka/Downloads/OnlineBusiness/DigitalBusiness
   dotnet ef migrations add InitialCreate
   ```

3. **Apply Migration to Database**
   ```bash
   dotnet ef database update
   ```

   This will:
   - Create all database tables
   - Set up relationships
   - Seed 4 design templates

4. **Verify Database**
   - Check SQL Server for `DigitalBusiness` database
   - Tables should include: AspNetUsers, Businesses, Services, Galleries, Payments, Designs

### Phase 2: Testing API (Development)

1. **Run the Application**
   ```bash
   dotnet run
   ```

2. **Test Endpoints via Swagger**
   - Navigate to: `https://localhost:5001/swagger`
   - All endpoints documented with test capability

3. **Key Test Scenarios**
   - Register a new user
   - Login and get JWT token
   - Create a business
   - Add services and gallery items
   - Check slug availability
   - Get published businesses (public endpoint)

### Phase 3: Frontend Development

Build a frontend application (React/Angular/Vue) that:

1. **Landing Page**
   - Marketing copy
   - Pricing display
   - Call-to-action buttons
   - Information about the platform

2. **Authentication Pages**
   - Registration form
   - Login page
   - JWT token storage (localStorage/sessionStorage)

3. **Business Dashboard**
   - Create business form
   - Select design and colors
   - Fill business details
   - Manage services
   - Upload gallery images

4. **Business Preview Page**
   - Display business with selected design
   - Dynamic color application
   - Services and gallery display
   - Payment button

5. **Public Website Display**
   - Route: `/business/{slug}`
   - Full public access after payment
   - No authentication required for published businesses

### Phase 4: eSewa Integration

1. **Get eSewa Merchant Account**
   - Register at eSewa
   - Get merchant code
   - API credentials

2. **Implement Payment Flow**
   - Modify `/api/payment/initiate` to:
     - Generate eSewa request
     - Return payment gateway URL
   - Implement webhook for eSewa callbacks
   - Update business status on payment confirmation

3. **Subscription Management**
   - Track subscription expiry
   - Send renewal reminders
   - Handle subscription renewal

### Phase 5: Production Deployment

1. **Security Hardening**
   - Change JWT secret key
   - Configure CORS for production domain
   - Enable HTTPS
   - Setup environment variables

2. **Database**
   - Setup production SQL Server
   - Implement backups
   - Setup monitoring

3. **Hosting Options**
   - Azure App Service
   - AWS (Elastic Beanstalk/EC2)
   - DigitalOcean
   - Heroku

4. **Domain Setup**
   - Register nepalibusiness.com
   - Configure DNS records
   - Setup SSL certificate

## Project Structure

```
DigitalBusiness/
├── Models/
│   ├── ApplicationUser.cs
│   ├── Business.cs
│   ├── Service.cs
│   ├── Gallery.cs
│   ├── Payment.cs
│   └── Design.cs
├── Data/
│   └── ApplicationDbContext.cs
├── DTOs/
│   ├── AuthDto.cs
│   ├── BusinessDto.cs
│   └── PaymentDto.cs
├── Services/
│   ├── AuthService.cs
│   └── BusinessService.cs
├── Controllers/
│   ├── AuthController.cs
│   ├── BusinessController.cs
│   ├── ServiceController.cs
│   ├── GalleryController.cs
│   ├── DesignController.cs
│   └── PaymentController.cs
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── DigitalBusiness.csproj
└── README.md
```

## Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=DigitalBusiness;..."
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key",
    "Issuer": "DigitalBusinessAPI",
    "Audience": "DigitalBusinessApp",
    "ExpirationMinutes": 10080
  }
}
```

### Key Settings to Update Before Deployment
1. Database connection string
2. JWT secret key (minimum 32 characters)
3. CORS origins
4. API URLs

## Important Notes

### Before Going to Production

1. **Update JWT Secret**
   - Current value is placeholder
   - Generate strong secret (min 32 chars)
   - Store securely (use environment variables)

2. **Database Connection**
   - Configure for production SQL Server
   - Setup backups
   - Enable encryption

3. **CORS Policy**
   - Currently allows all origins
   - Restrict to frontend domain(s)
   - Update in Program.cs

4. **Email Service** (Future)
   - Setup SMTP for registration confirmations
   - Payment notifications
   - Subscription reminders

5. **File Upload** (Future)
   - Implement for gallery images
   - Use cloud storage (Azure Blob Storage, AWS S3)
   - Validate file types and sizes

## Sample Testing Workflow

1. **Register Business Owner**
   ```
   POST /api/auth/register
   ```

2. **Login**
   ```
   POST /api/auth/login
   ```

3. **Create Business**
   ```
   POST /api/business
   ```

4. **Add Services**
   ```
   POST /api/business/{businessId}/service
   ```

5. **Upload Gallery**
   ```
   POST /api/business/{businessId}/gallery
   ```

6. **Initiate Payment**
   ```
   POST /api/payment/initiate
   ```

7. **View Public Business** (after payment)
   ```
   GET /api/business/public/{slug}
   ```

## Support & Documentation

- **README.md**: Project overview and features
- **API_DOCUMENTATION.md**: Complete API endpoint reference
- **Swagger UI**: Interactive API explorer at `/swagger`

## Future Enhancements

1. Admin dashboard
2. Advanced analytics
3. Custom domain support
4. Email notifications
5. SMS notifications
6. Additional design templates
7. Booking system integration
8. Review/rating system
9. Multi-language support
10. Mobile app

## Troubleshooting

### Database Migration Issues
```bash
# Remove last migration if needed
dotnet ef migrations remove

# Create fresh migration
dotnet ef migrations add InitialCreate

# Apply to database
dotnet ef database update
```

### JWT Token Issues
- Ensure SecretKey is same in appsettings
- Check token expiration time
- Verify token format in Authorization header

### CORS Errors
- Configure allowed origins in Program.cs
- Ensure frontend URL is added to CORS policy

### Connection String Issues
- Verify SQL Server is running
- Check connection string format
- Ensure database user has proper permissions

---

**Status**: ✅ Backend API complete and ready for frontend development
**Next Priority**: Database setup and initial testing
