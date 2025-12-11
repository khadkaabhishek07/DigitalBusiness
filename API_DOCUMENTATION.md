# API Documentation - NepaliBusiness Platform

## Base URL
```
https://localhost:5001/api
```

## Authentication
All protected endpoints require JWT token in the `Authorization` header:
```
Authorization: Bearer <jwt_token>
```

---

## Authentication Endpoints

### Register User
```http
POST /auth/register
Content-Type: application/json

{
  "fullName": "string",
  "companyName": "string",
  "email": "string",
  "contactNumber": "string",
  "password": "string",
  "confirmPassword": "string"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Registration successful",
  "token": "jwt_token_here",
  "user": {
    "id": "user_id",
    "fullName": "string",
    "email": "string",
    "companyName": "string",
    "contactNumber": "string"
  }
}
```

---

### Login User
```http
POST /auth/login
Content-Type: application/json

{
  "email": "string",
  "password": "string"
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "Login successful",
  "token": "jwt_token_here",
  "user": {
    "id": "user_id",
    "fullName": "string",
    "email": "string",
    "companyName": "string",
    "contactNumber": "string"
  }
}
```

---

## Business Endpoints

### Get Public Business by Slug
```http
GET /business/public/{slug}
```

**Example:**
```
GET /business/public/simranhandicraft
```

**Response (200 OK):**
```json
{
  "id": "uuid",
  "name": "Simran Handicraft",
  "slug": "simranhandicraft",
  "description": "Handmade crafts",
  "address": "Kathmandu, Nepal",
  "contactDetails": "9800000000",
  "googleMapLink": "https://maps.google.com/...",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d",
  "isPublished": true,
  "publishedAt": "2024-12-11T10:30:00Z",
  "isSubscriptionActive": true,
  "subscriptionExpiryDate": "2025-01-11T10:30:00Z",
  "services": [
    {
      "id": "uuid",
      "name": "Custom Handicraft",
      "description": "Custom made items",
      "price": 5000
    }
  ],
  "gallery": [
    {
      "id": "uuid",
      "imageUrl": "https://example.com/image.jpg",
      "caption": "Product image",
      "displayOrder": 1
    }
  ]
}
```

---

### Get All Published Businesses
```http
GET /business/published
```

**Response (200 OK):**
```json
[
  {
    "id": "uuid",
    "name": "Simran Handicraft",
    "slug": "simranhandicraft",
    "isPublished": true,
    ...
  },
  ...
]
```

---

### Get My Business
```http
GET /business/user/my-business
Authorization: Bearer <token>
```

**Response (200 OK):**
Same as public business endpoint

---

### Create Business
```http
POST /business
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "string",
  "slug": "string",
  "description": "string",
  "address": "string",
  "contactDetails": "string",
  "googleMapLink": "string",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d"
}
```

**Response (201 Created):**
Same as public business endpoint

---

### Update Business
```http
PUT /business/{id}
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "string (optional)",
  "description": "string (optional)",
  "address": "string (optional)",
  "contactDetails": "string (optional)",
  "googleMapLink": "string (optional)",
  "designId": 1,
  "logoColor": "#FF5733",
  "primaryColor": "#007bff",
  "secondaryColor": "#6c757d"
}
```

---

### Delete Business
```http
DELETE /business/{id}
Authorization: Bearer <token>
```

**Response (200 OK):**
```json
{
  "message": "Business deleted successfully"
}
```

---

### Check Slug Availability
```http
GET /business/check-slug/{slug}
```

**Response (200 OK):**
```json
{
  "available": true
}
```

---

## Services Endpoints

### Get Services
```http
GET /business/{businessId}/service
```

**Response (200 OK):**
```json
[
  {
    "id": "uuid",
    "name": "Custom Handicraft",
    "description": "Custom made items",
    "price": 5000
  }
]
```

---

### Create Service
```http
POST /business/{businessId}/service
Authorization: Bearer <token>
Content-Type: application/json

{
  "name": "string",
  "description": "string",
  "price": 0
}
```

**Response (201 Created):**
```json
{
  "id": "uuid",
  "name": "Custom Handicraft",
  "description": "Custom made items",
  "price": 5000
}
```

---

### Delete Service
```http
DELETE /business/{businessId}/service/{serviceId}
Authorization: Bearer <token>
```

---

## Gallery Endpoints

### Get Gallery
```http
GET /business/{businessId}/gallery
```

**Response (200 OK):**
```json
[
  {
    "id": "uuid",
    "imageUrl": "https://example.com/image.jpg",
    "caption": "Product image",
    "displayOrder": 1
  }
]
```

---

### Add Gallery Image
```http
POST /business/{businessId}/gallery
Authorization: Bearer <token>
Content-Type: application/json

{
  "imageUrl": "https://example.com/image.jpg",
  "caption": "Product image",
  "displayOrder": 1
}
```

---

### Delete Gallery Image
```http
DELETE /business/{businessId}/gallery/{galleryId}
Authorization: Bearer <token>
```

---

## Design Endpoints

### Get All Designs
```http
GET /design
```

**Response (200 OK):**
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

### Get Design by ID
```http
GET /design/{id}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "Modern",
  "description": "Clean and minimalist design",
  "previewImageUrl": "/designs/modern.jpg"
}
```

---

## Payment Endpoints

### Initiate Payment
```http
POST /payment/initiate
Authorization: Bearer <token>
Content-Type: application/json

{
  "businessId": "uuid",
  "amount": 350
}
```

**Response (200 OK):**
```json
{
  "payment": {
    "id": "uuid",
    "businessId": "uuid",
    "transactionId": "",
    "amount": 350,
    "status": "Pending",
    "createdAt": "2024-12-11T10:30:00Z",
    "completedAt": null
  },
  "message": "Payment initiated. Please complete payment on eSewa.",
  "esewaUrl": "https://esewa.com.np/epay/main"
}
```

---

### Payment Callback (from eSewa)
```http
POST /payment/callback
Content-Type: application/json

{
  "transactionId": "string",
  "status": "completed|failed",
  "businessId": "uuid"
}
```

**Response (200 OK):**
```json
{
  "message": "Payment callback processed"
}
```

---

### Get Payment History
```http
GET /payment/history/{businessId}
Authorization: Bearer <token>
```

**Response (200 OK):**
```json
[
  {
    "id": "uuid",
    "businessId": "uuid",
    "transactionId": "TXN12345",
    "amount": 350,
    "status": "Completed",
    "createdAt": "2024-12-11T10:30:00Z",
    "completedAt": "2024-12-11T10:35:00Z"
  }
]
```

---

## Error Responses

### 400 Bad Request
```json
{
  "message": "Invalid request data"
}
```

### 401 Unauthorized
```json
{
  "message": "Invalid credentials"
}
```

### 403 Forbidden
```json
{
  "message": "You do not have permission to access this resource"
}
```

### 404 Not Found
```json
{
  "message": "Resource not found"
}
```

### 500 Internal Server Error
```json
{
  "message": "An error occurred while processing your request"
}
```

---

## Status Codes

| Code | Description |
|------|-------------|
| 200 | Success |
| 201 | Created |
| 400 | Bad Request |
| 401 | Unauthorized |
| 403 | Forbidden |
| 404 | Not Found |
| 500 | Internal Server Error |
