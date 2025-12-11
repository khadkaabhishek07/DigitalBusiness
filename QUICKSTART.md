# Quick Start Guide

## 1. Database Setup (5 minutes)

```bash
# Navigate to project
cd /Users/abhishekkhadka/Downloads/OnlineBusiness/DigitalBusiness

# Create migration
dotnet ef migrations add InitialCreate

# Apply to database
dotnet ef database update
```

## 2. Run the API (1 minute)

```bash
dotnet run
```

API will be available at: `https://localhost:5001`

## 3. Test with Swagger

Open: `https://localhost:5001/swagger`

## 4. First Test Flow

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

**Copy the token from response**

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

### Step 4: Add Gallery Image
```
POST /api/business/{businessId}/gallery
Authorization: Bearer <token>
{
  "imageUrl": "https://example.com/image.jpg",
  "caption": "Beautiful product",
  "displayOrder": 1
}
```

### Step 5: View Public Business (After Payment)
```
GET /api/business/public/johnsbusiness
```

## Key Files

| File | Purpose |
|------|---------|
| `Program.cs` | App configuration, DI setup |
| `Models/` | Database entities |
| `Data/ApplicationDbContext.cs` | EF Core context |
| `Services/` | Business logic |
| `Controllers/` | API endpoints |
| `DTOs/` | Data transfer objects |
| `appsettings.json` | Configuration |

## Configuration

### Connection String
Edit `appsettings.json`:
```json
"DefaultConnection": "Server=YOUR_SERVER;Database=DigitalBusiness;Trusted_Connection=true;TrustServerCertificate=true;"
```

### JWT Secret
Edit `appsettings.json` (change in production):
```json
"SecretKey": "your-secret-key-minimum-32-characters-long"
```

## Important URLs

| Resource | URL |
|----------|-----|
| Swagger Docs | `https://localhost:5001/swagger` |
| API Base | `https://localhost:5001/api` |
| Health Check | `https://localhost:5001/healthz` |

## API Endpoint Groups

### Public Endpoints
- `GET /api/business/public/{slug}` - View published business
- `GET /api/business/published` - List all published
- `GET /api/design` - View designs
- `POST /api/auth/login` - Login
- `POST /api/auth/register` - Register

### Protected Endpoints (Require Token)
- `POST /api/business` - Create business
- `PUT /api/business/{id}` - Update business
- `DELETE /api/business/{id}` - Delete business
- `POST /api/business/{id}/service` - Add service
- `POST /api/business/{id}/gallery` - Add photo
- `POST /api/payment/initiate` - Start payment

## Common Issues & Solutions

### Issue: Connection String Error
**Solution**: Update SQL Server connection in `appsettings.json`

### Issue: Migration Failed
**Solution**: 
```bash
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Issue: Port Already in Use
**Solution**:
```bash
dotnet run --urls "https://localhost:5002"
```

### Issue: CORS Error in Frontend
**Solution**: Update CORS in `Program.cs` to your frontend URL

## Development Checklist

- [ ] Database migration applied
- [ ] API running on localhost
- [ ] Swagger accessible
- [ ] Can register user
- [ ] Can login and get token
- [ ] Can create business
- [ ] Can add services
- [ ] Can upload gallery
- [ ] Payment endpoint works

## Next Steps

1. ✅ Database setup
2. ✅ Run API
3. ✅ Test endpoints
4. → **Frontend development**
5. → eSewa integration
6. → Production deployment

---

**Helpful Documents**:
- `README.md` - Full project overview
- `API_DOCUMENTATION.md` - Complete API reference
- `IMPLEMENTATION_GUIDE.md` - Detailed next steps
- `ESEWA_INTEGRATION.md` - Payment setup
