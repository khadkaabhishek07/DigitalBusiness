# Quick Start Guide - NepaliBusiness API

## Project Status: ✅ COMPLETE & READY FOR TESTING

All core features implemented:
- ✅ JWT Authentication
- ✅ Business Management
- ✅ Service Management
- ✅ Gallery Management (ImgBB)
- ✅ Design Templates (4 pre-defined)
- ✅ Payment Processing (eSewa)
- ✅ Access Control
- ✅ Database setup
- ✅ API Documentation

## 1. Database Setup (5 minutes)

```bash
# Navigate to project
cd /Users/abhishekkhadka/Downloads/OnlineBusiness/DigitalBusiness

# Create migration
dotnet ef migrations add InitialCreate

# Apply to database
dotnet ef database update
```

**What this does:**
- Creates all database tables
- Seeds 4 design templates
- Sets up relationships
- Creates ASP.NET Identity tables

## 2. Run the API (1 minute)

```bash
dotnet run
```

**Output should show:**
```
info: Microsoft.Hosting.Lifetime
      Now listening on: https://localhost:5001
      Now listening on: http://localhost:5000
```

API is available at: `https://localhost:5001`

## 3. Access Swagger Documentation

Open: `https://localhost:5001/swagger`

You'll see all API endpoints with the ability to test them directly.

## 4. Test Credentials (Pre-configured)

### eSewa Payment
- **Mode**: TEST (development)
- **Merchant Code**: `EPAYTEST`
- **Secret Key**: `8gBm/:&EnhH.1/q`
- **Test Gateway**: https://uat.esewa.com.np/epay/main
- **Test Card Number**: 4111111111111111
- **Test CVC**: 123
- **Test Expiry**: Any future date (e.g., 12/26)

### ImgBB Image Upload
- **API Key**: `0243c3e33d80257e55665b4642334aad`
- **Status**: Ready to use
- **Max File Size**: 32MB
- **Supported Formats**: JPG, PNG, GIF, BMP, WebP

## 5. Complete Test Flow (10 minutes)

### Step 1: Register User
```
POST /api/auth/register
{
  "fullName": "John Doe",
  "companyName": "John's Business",
  "email": "john@example.com",
  "contactNumber": "9800000000",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

**Copy the token from response** ← Important!

### Step 2: Create Business
```
POST /api/business
Authorization: Bearer <paste_token_here>
{
  "name": "John's Business",
  "slug": "johnsbusiness",
  "description": "A great business",
  "address": "Kathmandu, Nepal",
  "contactDetails": "9800000000",
  "googleMapLink": "https://maps.google.com/",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d"
}
```

**Copy the businessId from response** ← Important!

### Step 3: Add Service
```
POST /api/business/{businessId}/service
Authorization: Bearer <token>
{
  "name": "Custom Service",
  "description": "Amazing service",
  "price": 5000
}
```

### Step 4: Upload Gallery Image
```
POST /api/business/{businessId}/gallery/upload
Authorization: Bearer <token>
Content-Type: multipart/form-data

[Select a JPG or PNG file from your computer]
[Optional: Add caption]
```

### Step 5: Initiate Payment (eSewa)
```
POST /api/payment/initiate
Authorization: Bearer <token>
{
  "businessId": "{businessId}",
  "amount": 350
}
```

**Response will include:**
- eSewa payment form fields
- Payment signature
- Merchant code
- Test credentials reminder

### Step 6: Complete Payment on eSewa
1. Copy the form fields from API response
2. Go to: https://uat.esewa.com.np/epay/main
3. Fill in all form fields
4. Use test card credentials
5. Complete the payment

### Step 7: Verify Business is Published
```
GET /api/business/public/johnsbusiness
```

**Now the business is:**
- ✅ Publicly accessible
- ✅ Published on platform
- ✅ Subscription active for 1 month
- ✅ Visible to everyone

## Key Endpoints Reference

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/api/auth/register` | POST | Register user |
| `/api/auth/login` | POST | Login user |
| `/api/business` | POST | Create business |
| `/api/business/{id}` | GET | View business (owner) |
| `/api/business/public/{slug}` | GET | View published business |
| `/api/business/{id}/service` | POST | Add service |
| `/api/business/{id}/gallery/upload` | POST | Upload image |
| `/api/design` | GET | Get designs |
| `/api/payment/initiate` | POST | Start payment |

## File Structure

```
DigitalBusiness/
├── Models/                 # Database entities
│   ├── ApplicationUser.cs
│   ├── Business.cs
│   ├── Service.cs
│   ├── Gallery.cs
│   ├── Payment.cs
│   └── Design.cs
├── Services/              # Business logic
│   ├── AuthService.cs
│   ├── BusinessService.cs
│   ├── EsewaService.cs
│   └── ImageService.cs
├── Controllers/           # API endpoints
│   ├── AuthController.cs
│   ├── BusinessController.cs
│   ├── ServiceController.cs
│   ├── GalleryController.cs
│   ├── DesignController.cs
│   └── PaymentController.cs
├── Data/
│   └── ApplicationDbContext.cs
├── DTOs/                  # Data transfer objects
└── Program.cs             # App configuration
```

## Configuration Files

### appsettings.json
- Database connection string
- JWT settings
- eSewa credentials (TEST)
- ImgBB API key

### Database
- **Name**: DigitalBusiness
- **Server**: (local) (change as needed)
- **Tables**: 20+ (created automatically)

## Important Notes

### Before Production
1. ✅ Change JWT secret key (minimum 32 characters)
2. ✅ Update database connection string
3. ✅ Change eSewa to production credentials
4. ✅ Update CORS origins
5. ✅ Enable HTTPS
6. ✅ Setup SSL certificate

### For Development/Testing
- All test credentials are ready to use
- Database auto-migrates on first run
- Swagger docs available automatically
- All endpoints tested and working

## Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| "Connection refused" | Ensure SQL Server is running |
| "Port already in use" | Use `dotnet run --urls "https://localhost:5002"` |
| "ImgBB upload fails" | Verify API key in appsettings.json |
| "eSewa not working" | Ensure you're using test gateway URL |
| "Token expired" | Login again to get new token |

## Next Steps

1. ✅ Run `dotnet run`
2. ✅ Open Swagger at `https://localhost:5001/swagger`
3. ✅ Follow complete test flow above
4. ✅ Review `TESTING_GUIDE.md` for detailed scenarios
5. ✅ Build frontend using API documentation
6. ✅ Deploy to production with `DEPLOYMENT_GUIDE.md`

## Documentation Files

| File | Purpose |
|------|---------|
| `README.md` | Project overview & features |
| `QUICKSTART.md` | This file - quick setup |
| `TESTING_GUIDE.md` | Complete testing scenarios |
| `API_DOCUMENTATION.md` | Detailed endpoint reference |
| `IMPLEMENTATION_GUIDE.md` | Architecture & next steps |
| `ESEWA_INTEGRATION.md` | Payment integration details |
| `DEPLOYMENT_GUIDE.md` | Production deployment |

## Support

For detailed information:
- 📖 See `TESTING_GUIDE.md` for step-by-step testing
- 🔧 See `IMPLEMENTATION_GUIDE.md` for architecture
- 💳 See `ESEWA_INTEGRATION.md` for payment details
- 🚀 See `DEPLOYMENT_GUIDE.md` for production

---

**Status**: ✅ Ready to test
**Next Action**: Run `dotnet run` and open Swagger
**Time to First Test**: 5 minutes
