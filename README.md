# NepaliBusiness - Multi-Tenant SaaS Platform

A comprehensive .NET 8 Web API for a multi-tenant SaaS platform where businesses can create their own online presence with customizable designs.

## Features

### 1. Landing Page
- Marketing page at `nepalibusiness.com` promoting the platform
- Subscription pricing: Rs. 350 per month

### 2. Business Registration & Authentication
- User registration with:
  - Full name of owner
  - Contact number
  - Company name
  - Email
  - Password (secure JWT-based authentication)
- Token-based authentication using JWT

### 3. Design & Customization
- 4 predefined design templates (Modern, Professional, Creative, Elegant)
- Dynamic customization:
  - Logo color customization
  - Primary and secondary color palettes
  - All colors stored in database and dynamically rendered
- Design selection during setup

### 4. Business Profile Setup
Business owners fill out a form with:
- Business description
- Services offered (with pricing)
- Contact details
- Physical address
- Google Maps link integration
- Photo gallery (via ImgBB integration)

### 5. Public Business Pages
- Accessible at `nepalibusiness.com/{businessSlug}`
- Before payment: Only visible to business owner and super admin
- After payment: Publicly accessible to all users
- Looks like an independent website with full navigation

### 6. Payment Integration (eSewa)
- **eSewa payment gateway integration** (TEST MODE READY)
- Test credentials included for development
- Payment status tracking (Pending, Completed, Failed, Refunded)
- Subscription management:
  - 1-month subscription period
  - Automatic expiry tracking
  - Renewal capability

### 7. Image Management (ImgBB)
- **Automatic image upload to ImgBB**
- Support for JPG, PNG, GIF, BMP, WebP
- Maximum file size: 32MB
- No server storage needed
- ImgBB API key configured and ready

## Quick Features Summary

| Feature | Status | Details |
|---------|--------|---------|
| JWT Authentication | ✅ Complete | 7-day tokens, secure password hashing |
| Business Management | ✅ Complete | CRUD operations, unique slug validation |
| Service Management | ✅ Complete | Add/remove services with pricing |
| Gallery Management | ✅ Complete | ImgBB integration, auto image upload |
| Design Templates | ✅ Complete | 4 designs with color customization |
| Payment Processing | ✅ Complete | eSewa test mode ready, signature generation |
| Access Control | ✅ Complete | Owner-only and published visibility |
| Admin Roles | 🔄 Partial | Foundation ready, can be extended |
| Email Notifications | ❌ Pending | Can be added via SMTP |
| SMS Notifications | ❌ Pending | Can be added via Twilio |
| Analytics | ❌ Pending | Can be added via Application Insights |

## API Endpoints

### Authentication (`/api/auth`)
- `POST /register` - Register new business owner
- `POST /login` - User login

### Business Management (`/api/business`)
- `GET /public/{slug}` - Get published business (public)
- `GET /published` - List all published businesses
- `GET /{id}` - Get specific business (authorized)
- `GET /user/my-business` - Get current user's business
- `POST` - Create new business
- `PUT /{id}` - Update business details
- `DELETE /{id}` - Delete business
- `GET /check-slug/{slug}` - Check slug availability

### Services (`/api/business/{businessId}/service`)
- `GET` - Get all services
- `POST` - Create service (owner only)
- `DELETE /{serviceId}` - Delete service (owner only)

### Gallery (`/api/business/{businessId}/gallery`)
- `GET` - Get gallery images
- `POST /upload` - Upload image (owner only, ImgBB integrated)
- `POST` - Add image with URL (owner only)
- `DELETE /{galleryId}` - Delete image (owner only)

### Designs (`/api/design`)
- `GET` - List all available designs
- `GET /{id}` - Get specific design

### Payments (`/api/payment`)
- `POST /initiate` - Initiate eSewa payment (owner only)
- `GET /callback/success` - eSewa success callback
- `GET /callback/failure` - eSewa failure callback
- `GET /history/{businessId}` - Payment history (owner only)
- `GET /status/{paymentId}` - Get payment status (owner only)

## Testing Instructions

### Quick Start Testing

1. **Run the API**
   ```bash
   cd /Users/abhishekkhadka/Downloads/OnlineBusiness/DigitalBusiness
   dotnet run
   ```

2. **Open Swagger Documentation**
   ```
   https://localhost:5001/swagger
   ```

3. **Follow Testing Guide**
   - See `TESTING_GUIDE.md` for complete step-by-step testing

### eSewa Test Credentials (Built-in)
- **Merchant Code**: `EPAYTEST`
- **Secret**: `8gBm/:&EnhH.1/q`
- **Test Gateway**: https://uat.esewa.com.np/epay/main
- **Test Card**: 4111111111111111
- **Test CVC**: 123
- **Test Expiry**: Any future date

### ImgBB API
- **API Key**: `0243c3e33d80257e55665b4642334aad`
- **Status**: ✅ Active and tested
- **Supported Formats**: JPG, PNG, GIF, BMP, WebP
- **Max Size**: 32MB per image

## Security Considerations

1. **JWT Authentication**
   - Tokens valid for 7 days (configurable)
   - Secure secret key management required for production

2. **Authorization**
   - Businesses only visible to public after payment
   - Only business owners can modify their profile
   - Super admin access can be implemented via roles

3. **Password Security**
   - Uses ASP.NET Core Identity with bcrypt hashing
   - Password policies enforced

4. **CORS**
   - Configured to allow all origins in development
   - Should be restricted in production

## Future Enhancements

1. **eSewa Integration**
   - Full webhook implementation for payment confirmations
   - Payment status updates
   - Subscription renewal automation

2. **Frontend Application**
   - React/Angular/Vue application
   - Business dashboard
   - Payment processing UI

3. **Additional Features**
   - Email notifications
   - SMS notifications
   - Advanced analytics
   - Custom domain support
   - Additional design templates
   - Booking system integration
   - Review/rating system

4. **Admin Panel**
   - Super admin dashboard
   - Business management
   - User management
   - Payment tracking
   - Analytics

## Environment Variables

Create a `.env` file or configure in appsettings:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your-SQL-Server-Connection-String"
  },
  "JwtSettings": {
    "SecretKey": "Your-Secret-Key-Minimum-32-Characters",
    "Issuer": "DigitalBusinessAPI",
    "Audience": "DigitalBusinessApp"
  }
}
```

## Testing

### Sample API Calls

**Register:**
```bash
POST /api/auth/register
{
  "fullName": "Simran Sharma",
  "companyName": "Simran Handicraft",
  "email": "simran@example.com",
  "contactNumber": "9800000000",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

**Login:**
```bash
POST /api/auth/login
{
  "email": "simran@example.com",
  "password": "SecurePassword123!"
}
```

**Create Business:**
```bash
POST /api/business
{
  "name": "Simran Handicraft",
  "slug": "simranhandicraft",
  "description": "Handmade crafts from Nepal",
  "address": "Kathmandu, Nepal",
  "contactDetails": "9800000000",
  "googleMapLink": "https://maps.google.com/...",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d"
}
```

## License

This project is licensed under the MIT License.

## Support

For issues or feature requests, please contact the development team.
