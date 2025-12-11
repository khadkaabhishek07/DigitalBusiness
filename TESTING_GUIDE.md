# Testing Guide - NepaliBusiness API

## Setup

1. **Run the API**
   ```bash
   cd /Users/abhishekkhadka/Downloads/OnlineBusiness/DigitalBusiness
   dotnet run
   ```

2. **Access Swagger**
   - Open: `https://localhost:5001/swagger`

## Complete Testing Flow

### Phase 1: User Registration & Authentication

#### 1.1 Register a New User
```
POST /api/auth/register
Content-Type: application/json

{
  "fullName": "Simran Sharma",
  "companyName": "Simran Handicraft",
  "email": "simran@example.com",
  "contactNumber": "9800000000",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

**Expected Response (200 OK):**
```json
{
  "success": true,
  "message": "Registration successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "user-id-here",
    "fullName": "Simran Sharma",
    "email": "simran@example.com",
    "companyName": "Simran Handicraft",
    "contactNumber": "9800000000"
  }
}
```

**⚠️ Save the token** - You'll need it for subsequent requests.

#### 1.2 Login
```
POST /api/auth/login
Content-Type: application/json

{
  "email": "simran@example.com",
  "password": "SecurePassword123!"
}
```

**Expected Response (200 OK):**
```json
{
  "success": true,
  "message": "Login successful",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": "user-id-here",
    "fullName": "Simran Sharma",
    "email": "simran@example.com",
    "companyName": "Simran Handicraft",
    "contactNumber": "9800000000"
  }
}
```

---

### Phase 2: Design Selection

#### 2.1 Get Available Designs
```
GET /api/design
```

**Expected Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Modern",
    "description": "Clean and minimalist design",
    "previewImageUrl": "/designs/modern.jpg"
  },
  {
    "id": 2,
    "name": "Professional",
    "description": "Corporate and professional style",
    "previewImageUrl": "/designs/professional.jpg"
  },
  {
    "id": 3,
    "name": "Creative",
    "description": "Bold and creative design",
    "previewImageUrl": "/designs/creative.jpg"
  },
  {
    "id": 4,
    "name": "Elegant",
    "description": "Sophisticated and elegant design",
    "previewImageUrl": "/designs/elegant.jpg"
  }
]
```

---

### Phase 3: Create Business

#### 3.1 Check Slug Availability
```
GET /api/business/check-slug/simranhandicraft
```

**Expected Response (200 OK):**
```json
{
  "available": true
}
```

#### 3.2 Create Business Profile
```
POST /api/business
Authorization: Bearer <paste_your_token_here>
Content-Type: application/json

{
  "name": "Simran Handicraft",
  "slug": "simranhandicraft",
  "description": "Beautiful handmade crafts from Nepal. We offer traditional and contemporary designs in textiles, pottery, and jewelry.",
  "address": "Thamel, Kathmandu, Nepal",
  "contactDetails": "9800000000",
  "googleMapLink": "https://www.google.com/maps/place/Kathmandu/@27.7172,85.3240,13z",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d"
}
```

**Expected Response (201 Created):**
```json
{
  "id": "business-uuid-here",
  "name": "Simran Handicraft",
  "slug": "simranhandicraft",
  "description": "Beautiful handmade crafts from Nepal...",
  "address": "Thamel, Kathmandu, Nepal",
  "contactDetails": "9800000000",
  "googleMapLink": "https://www.google.com/maps/...",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d",
  "isPublished": false,
  "publishedAt": null,
  "isSubscriptionActive": false,
  "subscriptionExpiryDate": null,
  "services": [],
  "gallery": []
}
```

**⚠️ Save the business ID** - You'll need it for the next steps.

---

### Phase 4: Add Services

#### 4.1 Create First Service
```
POST /api/business/{businessId}/service
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Custom Embroidery",
  "description": "Beautiful hand embroidered items with traditional Nepali patterns",
  "price": 5000
}
```

**Expected Response (201 Created):**
```json
{
  "id": "service-uuid",
  "name": "Custom Embroidery",
  "description": "Beautiful hand embroidered items...",
  "price": 5000
}
```

#### 4.2 Create Second Service
```
POST /api/business/{businessId}/service
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "Pottery Crafting",
  "description": "Handmade pottery items using traditional techniques",
  "price": 3000
}
```

#### 4.3 Get All Services
```
GET /api/business/{businessId}/service
```

**Expected Response (200 OK):**
```json
[
  {
    "id": "service-uuid-1",
    "name": "Custom Embroidery",
    "description": "Beautiful hand embroidered items...",
    "price": 5000
  },
  {
    "id": "service-uuid-2",
    "name": "Pottery Crafting",
    "description": "Handmade pottery items...",
    "price": 3000
  }
]
```

---

### Phase 5: Upload Gallery Images

#### 5.1 Upload Image Using Form Data
```
POST /api/business/{businessId}/gallery/upload
Authorization: Bearer <token>
Content-Type: multipart/form-data

[Select a JPG/PNG file from your computer]
[Optional: Add caption in the form field]
```

**Expected Response (201 Created):**
```json
{
  "id": "gallery-uuid",
  "imageUrl": "https://i.ibb.co/abc123/image.jpg",
  "caption": "Beautiful embroidered textile",
  "displayOrder": 1
}
```

#### 5.2 Upload Multiple Images
- Repeat the upload process for additional images
- ImgBB will automatically assign display order

#### 5.3 Get Gallery
```
GET /api/business/{businessId}/gallery
```

**Expected Response (200 OK):**
```json
[
  {
    "id": "gallery-uuid-1",
    "imageUrl": "https://i.ibb.co/abc123/image1.jpg",
    "caption": "Beautiful embroidered textile",
    "displayOrder": 1
  },
  {
    "id": "gallery-uuid-2",
    "imageUrl": "https://i.ibb.co/def456/image2.jpg",
    "caption": "Handmade pottery",
    "displayOrder": 2
  }
]
```

---

### Phase 6: View Business (Before Payment)

#### 6.1 View as Owner
```
GET /api/business/{businessId}
Authorization: Bearer <token>
```

**Expected Response (200 OK):**
```json
{
  "id": "business-uuid",
  "name": "Simran Handicraft",
  "slug": "simranhandicraft",
  "description": "Beautiful handmade crafts from Nepal...",
  "address": "Thamel, Kathmandu, Nepal",
  "contactDetails": "9800000000",
  "googleMapLink": "https://www.google.com/maps/...",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d",
  "isPublished": false,
  "publishedAt": null,
  "isSubscriptionActive": false,
  "subscriptionExpiryDate": null,
  "services": [
    {
      "id": "service-uuid-1",
      "name": "Custom Embroidery",
      "description": "Beautiful hand embroidered items...",
      "price": 5000
    }
  ],
  "gallery": [
    {
      "id": "gallery-uuid-1",
      "imageUrl": "https://i.ibb.co/abc123/image1.jpg",
      "caption": "Beautiful embroidered textile",
      "displayOrder": 1
    }
  ]
}
```

#### 6.2 Try to Access as Public (Should be Forbidden)
```
GET /api/business/public/simranhandicraft
```

**Expected Response (404 Not Found):**
```json
{
  "message": "Business not found"
}
```

---

### Phase 7: Payment Processing (eSewa Integration)

#### 7.1 Initiate Payment
```
POST /api/payment/initiate
Authorization: Bearer <token>
Content-Type: application/json

{
  "businessId": "business-uuid-here",
  "amount": 350
}
```

**Expected Response (200 OK):**
```json
{
  "success": true,
  "payment": {
    "id": "payment-uuid",
    "businessId": "business-uuid",
    "transactionId": "transaction-uuid",
    "amount": 350,
    "status": "Pending",
    "createdAt": "2024-12-11T10:30:00Z",
    "completedAt": null
  },
  "esewaPaymentForm": {
    "action": "https://uat.esewa.com.np/epay/main",
    "fields": {
      "amount": "350.00",
      "tax_amount": "0.00",
      "total_amount": "350.00",
      "transaction_uuid": "transaction-uuid",
      "product_code": "BUSINESSSUBSCRIPTION",
      "product_service_charge": "0",
      "product_delivery_charge": "0",
      "success_url": "https://localhost:5001/api/payment/callback/success?transactionId=payment-uuid&refId=TESTREF",
      "failure_url": "https://localhost:5001/api/payment/callback/failure?transactionId=payment-uuid",
      "signed_field_names": "total_amount,transaction_uuid,product_code",
      "signature": "base64-encoded-signature",
      "merchant_code": "EPAYTEST"
    }
  },
  "message": "Payment initiated. Use test credentials to complete payment.",
  "testCredentials": {
    "note": "These are test credentials - use in test environment only",
    "cardNumber": "4111111111111111",
    "cvc": "123",
    "expiryMonth": "12",
    "expiryYear": "26"
  }
}
```

#### 7.2 Using eSewa Test Gateway

1. **Copy the form fields** from the response above
2. **Go to eSewa Test Site**: https://uat.esewa.com.np/epay/main
3. **Fill in the form with:**
   - **Total Amount**: 350 (or any amount)
   - **Transaction UUID**: (provided from API)
   - **Product Code**: BUSINESSSUBSCRIPTION
   - Other fields as provided

4. **Use Test Credentials:**
   - **Card Number**: 4111111111111111
   - **CVC**: 123
   - **Expiry**: Any future date (e.g., 12/26)

5. **Complete Payment** on eSewa

#### 7.3 Payment Success Callback
```
GET /api/payment/callback/success?transactionId={payment-id}&refId=TESTREF
```

**Expected Response (200 OK):**
```json
{
  "success": true,
  "message": "Payment completed successfully",
  "business": {
    "name": "Simran Handicraft",
    "slug": "simranhandicraft"
  }
}
```

---

### Phase 8: View Public Business (After Payment)

#### 8.1 Access Published Business
```
GET /api/business/public/simranhandicraft
```

**Expected Response (200 OK):**
```json
{
  "id": "business-uuid",
  "name": "Simran Handicraft",
  "slug": "simranhandicraft",
  "description": "Beautiful handmade crafts from Nepal...",
  "address": "Thamel, Kathmandu, Nepal",
  "contactDetails": "9800000000",
  "googleMapLink": "https://www.google.com/maps/...",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d",
  "isPublished": true,
  "publishedAt": "2024-12-11T10:35:00Z",
  "isSubscriptionActive": true,
  "subscriptionExpiryDate": "2025-01-11T10:35:00Z",
  "services": [...],
  "gallery": [...]
}
```

#### 8.2 Get All Published Businesses
```
GET /api/business/published
```

**Expected Response (200 OK):**
```json
[
  {
    "id": "business-uuid",
    "name": "Simran Handicraft",
    "slug": "simranhandicraft",
    "isPublished": true,
    ...
  }
]
```

---

### Phase 9: Update Business Details

#### 9.1 Update Business Information
```
PUT /api/business/{businessId}
Authorization: Bearer <token>
Content-Type: application/json

{
  "description": "Updated description with more details about our handicrafts",
  "contactDetails": "9800000001",
  "primaryColor": "#ff5733",
  "secondaryColor": "#3333ff"
}
```

**Expected Response (200 OK):**
```json
{
  "id": "business-uuid",
  "name": "Simran Handicraft",
  "description": "Updated description...",
  "contactDetails": "9800000001",
  "primaryColor": "#ff5733",
  "secondaryColor": "#3333ff",
  ...
}
```

---

### Phase 10: Payment History

#### 10.1 Get Payment History
```
GET /api/payment/history/{businessId}
Authorization: Bearer <token>
```

**Expected Response (200 OK):**
```json
[
  {
    "id": "payment-uuid",
    "businessId": "business-uuid",
    "transactionId": "TESTREF",
    "amount": 350,
    "status": "Completed",
    "createdAt": "2024-12-11T10:30:00Z",
    "completedAt": "2024-12-11T10:35:00Z"
  }
]
```

#### 10.2 Get Specific Payment Status
```
GET /api/payment/status/{paymentId}
Authorization: Bearer <token>
```

---

## Image Upload Testing

### Test File Requirements
- **Format**: JPG, PNG, GIF, BMP, WebP
- **Size**: Maximum 32MB
- **Minimum**: At least 1x1 pixel

### Sample Image URLs (for manual testing)
If you don't have images, you can:
1. Use test image URLs
2. Upload real images from your computer
3. Or use placeholder services

### Example Image Upload Response
```json
{
  "id": "gallery-uuid",
  "imageUrl": "https://i.ibb.co/abc123/filename.jpg",
  "thumbUrl": "https://i.ibb.co/abc123/filename_t.jpg",
  "caption": "Your caption here",
  "displayOrder": 1
}
```

---

## Error Scenarios to Test

### 1. Invalid Token
```
POST /api/business
Authorization: Bearer invalid-token
```

**Expected Response (401 Unauthorized)**

### 2. Duplicate Slug
```
POST /api/business
Authorization: Bearer <token>
{
  "slug": "simranhandicraft",
  ...
}
```

**Expected Response (400 Bad Request):**
```json
{
  "message": "This business URL is already taken."
}
```

### 3. Unauthorized Access
```
DELETE /api/business/{other-users-business-id}
Authorization: Bearer <your-token>
```

**Expected Response (403 Forbidden)**

### 4. Invalid File Upload
```
POST /api/business/{businessId}/gallery/upload
Authorization: Bearer <token>
[Upload a PDF or EXE file]
```

**Expected Response (400 Bad Request):**
```json
{
  "message": "File type not allowed"
}
```

---

## Quick Testing Checklist

- [ ] Register user
- [ ] Login and get token
- [ ] View available designs
- [ ] Create business
- [ ] Check slug availability
- [ ] Add services
- [ ] Upload gallery images
- [ ] View private business
- [ ] Initiate payment
- [ ] Complete eSewa payment
- [ ] View published business
- [ ] Update business details
- [ ] Get payment history
- [ ] Test error scenarios

---

## Troubleshooting

### Issue: "Connection refused" when running API
**Solution**: Ensure SQL Server is running and update connection string in `appsettings.json`

### Issue: ImgBB upload fails with "Invalid API Key"
**Solution**: Verify the API key is correct in `appsettings.json`

### Issue: eSewa form submission fails
**Solution**: Ensure all required fields are filled correctly and signature is properly generated

### Issue: Token expires
**Solution**: Login again to get a new token (valid for 7 days)

---

## Production Deployment Checklist

- [ ] Change JWT secret key
- [ ] Update database connection string
- [ ] Update CORS origins
- [ ] Change eSewa to production mode
- [ ] Setup SSL certificate
- [ ] Configure email notifications
- [ ] Enable logging
- [ ] Setup monitoring

---

**API Status**: ✅ Ready for testing
**Next Step**: Run `dotnet run` and test with Swagger
