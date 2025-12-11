# eSewa Payment Integration Guide

## Overview

This guide explains how to integrate eSewa payment gateway with the NepaliBusiness platform.

## eSewa API Basics

### Payment Flow

1. User initiates payment request
2. Redirect user to eSewa payment page
3. User completes payment on eSewa
4. eSewa redirects back to your application with transaction details
5. Verify payment status and activate business

## Setup Requirements

### 1. Get Merchant Account

1. Register at: https://esewa.com.np/
2. Apply for merchant account
3. Get the following credentials:
   - **Merchant Code** (e.g., "EPAYTEST")
   - **Merchant Secret Key**
   - **Test/Live URLs**

### 2. Update Configuration

In `appsettings.json`:

```json
{
  "EsewaSettings": {
    "MerchantCode": "EPAYTEST",
    "SecretKey": "your-secret-key",
    "SuccessUrl": "https://nepalibusiness.com/api/payment/callback/success",
    "FailureUrl": "https://nepalibusiness.com/api/payment/callback/failure",
    "TestUrl": "https://uat.esewa.com.np/epay/main",
    "LiveUrl": "https://esewa.com.np/epay/main",
    "IsProduction": false
  }
}
```

## Implementation Steps

### Step 1: Install eSewa Package

```bash
dotnet add package HttpClient
```

### Step 2: Create eSewa Service

Create `Services/EsewaService.cs`:

```csharp
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace DigitalBusiness.Services;

public interface IEsewaService
{
    Task<EsewaPaymentResponse> InitiatePaymentAsync(EsewaPaymentRequest request);
    Task<bool> VerifyPaymentAsync(string refId);
}

public class EsewaService : IEsewaService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly ILogger<EsewaService> _logger;
    private readonly string _merchantCode;
    private readonly string _secretKey;
    private readonly string _esewaUrl;

    public EsewaService(IConfiguration configuration, HttpClient httpClient, ILogger<EsewaService> logger)
    {
        _configuration = configuration;
        _httpClient = httpClient;
        _logger = logger;
        
        var esewaSettings = _configuration.GetSection("EsewaSettings");
        _merchantCode = esewaSettings["MerchantCode"] ?? "EPAYTEST";
        _secretKey = esewaSettings["SecretKey"] ?? "";
        var isProduction = esewaSettings.GetValue<bool>("IsProduction", false);
        _esewaUrl = isProduction 
            ? esewaSettings["LiveUrl"] ?? "https://esewa.com.np/epay/main"
            : esewaSettings["TestUrl"] ?? "https://uat.esewa.com.np/epay/main";
    }

    public async Task<EsewaPaymentResponse> InitiatePaymentAsync(EsewaPaymentRequest request)
    {
        try
        {
            // Generate unique transaction UUID
            var uuid = Guid.NewGuid().ToString();
            
            // Generate signature
            var signature = GenerateSignature(
                amount: request.Amount,
                transactionUuid: uuid,
                productCode: request.ProductCode
            );

            return new EsewaPaymentResponse
            {
                TransactionUuid = uuid,
                PaymentUrl = _esewaUrl,
                MerchantCode = _merchantCode,
                Amount = request.Amount,
                TaxAmount = request.TaxAmount ?? 0,
                TotalAmount = request.Amount + (request.TaxAmount ?? 0),
                TransactionUuid = uuid,
                Description = request.Description,
                SuccessUrl = request.SuccessUrl,
                FailureUrl = request.FailureUrl,
                Signature = signature,
                SignedFieldNames = "total_amount,transaction_uuid,product_code"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initiating eSewa payment");
            throw;
        }
    }

    public async Task<bool> VerifyPaymentAsync(string refId)
    {
        try
        {
            // Create verification request to eSewa
            var verificationUrl = $"{_esewaUrl}?q={refId}";
            
            var response = await _httpClient.GetAsync(verificationUrl);
            var content = await response.Content.ReadAsStringAsync();
            
            // Parse eSewa response
            // Status: Success, Pending, or Failure
            
            _logger.LogInformation($"Payment verification response: {content}");
            
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying eSewa payment");
            return false;
        }
    }

    private string GenerateSignature(decimal amount, string transactionUuid, string productCode)
    {
        // eSewa signature format: total_amount,transaction_uuid,product_code
        var message = $"{amount},{ transactionUuid},{productCode}";
        
        // Create HMAC-SHA256 signature
        using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_secretKey)))
        {
            var signature = hmac.ComputeHash(Encoding.UTF8.GetBytes(message));
            return Convert.ToBase64String(signature);
        }
    }
}

public class EsewaPaymentRequest
{
    public decimal Amount { get; set; }
    public decimal? TaxAmount { get; set; }
    public string ProductCode { get; set; } = "BUSINESSSUBSCRIPTION";
    public string Description { get; set; } = "Business Subscription";
    public string SuccessUrl { get; set; } = "";
    public string FailureUrl { get; set; } = "";
}

public class EsewaPaymentResponse
{
    public string TransactionUuid { get; set; } = "";
    public string PaymentUrl { get; set; } = "";
    public string MerchantCode { get; set; } = "";
    public decimal Amount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string Description { get; set; } = "";
    public string SuccessUrl { get; set; } = "";
    public string FailureUrl { get; set; } = "";
    public string Signature { get; set; } = "";
    public string SignedFieldNames { get; set; } = "";
}
```

### Step 3: Update PaymentController

Replace `/api/payment/initiate` with eSewa integration:

```csharp
[Authorize]
[HttpPost("initiate")]
public async Task<IActionResult> InitiatePayment([FromBody] InitiatePaymentDto dto)
{
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    if (string.IsNullOrEmpty(userId))
        return Unauthorized();

    var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == dto.BusinessId);
    
    if (business == null)
        return NotFound(new { message = "Business not found" });

    if (business.OwnerId != userId)
        return Forbid();

    // Create payment record
    var payment = new Payment
    {
        BusinessId = dto.BusinessId,
        Amount = dto.Amount,
        Status = PaymentStatus.Pending
    };

    _context.Payments.Add(payment);
    await _context.SaveChangesAsync();

    // Initiate eSewa payment
    var esewaRequest = new EsewaPaymentRequest
    {
        Amount = dto.Amount,
        TaxAmount = 0,
        ProductCode = "BUSINESSSUBSCRIPTION",
        Description = $"{business.Name} - Monthly Subscription",
        SuccessUrl = $"https://nepalibusiness.com/api/payment/callback/success?transactionId={payment.Id}",
        FailureUrl = $"https://nepalibusiness.com/api/payment/callback/failure?transactionId={payment.Id}"
    };

    var esewaResponse = await _esewaService.InitiatePaymentAsync(esewaRequest);

    return Ok(new
    {
        payment = new PaymentDto
        {
            Id = payment.Id,
            BusinessId = payment.BusinessId,
            TransactionId = esewaResponse.TransactionUuid,
            Amount = payment.Amount,
            Status = payment.Status.ToString(),
            CreatedAt = payment.CreatedAt
        },
        paymentUrl = esewaResponse.PaymentUrl,
        merchantCode = esewaResponse.MerchantCode,
        totalAmount = esewaResponse.TotalAmount,
        transactionUuid = esewaResponse.TransactionUuid,
        signature = esewaResponse.Signature,
        signedFieldNames = esewaResponse.SignedFieldNames,
        message = "Payment initiated. Redirecting to eSewa..."
    });
}
```

### Step 4: Add Callback Endpoints

```csharp
[HttpGet("callback/success")]
public async Task<IActionResult> PaymentSuccess(string transactionId, string refId)
{
    // Verify payment with eSewa
    var isVerified = await _esewaService.VerifyPaymentAsync(refId);
    
    if (!isVerified)
        return BadRequest(new { message = "Payment verification failed" });

    var payment = await _context.Payments.FirstOrDefaultAsync(p => p.Id == Guid.Parse(transactionId));
    
    if (payment == null)
        return NotFound(new { message = "Payment not found" });

    // Update payment status
    payment.Status = PaymentStatus.Completed;
    payment.CompletedAt = DateTime.UtcNow;
    payment.TransactionId = refId;

    // Activate business
    var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == payment.BusinessId);
    if (business != null)
    {
        business.IsPublished = true;
        business.PublishedAt = DateTime.UtcNow;
        business.IsSubscriptionActive = true;
        business.SubscriptionExpiryDate = DateTime.UtcNow.AddMonths(1);
    }

    await _context.SaveChangesAsync();

    // Redirect to success page on frontend
    return Redirect($"https://nepalibusiness.com/business/{business?.Slug}/payment-success");
}

[HttpGet("callback/failure")]
public async Task<IActionResult> PaymentFailure(string transactionId)
{
    var payment = await _context.Payments.FirstOrDefaultAsync(p => p.Id == Guid.Parse(transactionId));
    
    if (payment != null)
    {
        payment.Status = PaymentStatus.Failed;
        await _context.SaveChangesAsync();
    }

    // Redirect to failure page on frontend
    return Redirect("https://nepalibusiness.com/business/payment-failed");
}
```

### Step 5: Register in Program.cs

```csharp
// Add eSewa Service
builder.Services.AddScoped<IEsewaService, EsewaService>();
builder.Services.AddHttpClient<EsewaService>();
```

## Frontend Integration

### HTML Form for Payment

```html
<form action="https://uat.esewa.com.np/epay/main" method="POST">
    <input type="hidden" id="amount" name="amount" />
    <input type="hidden" id="tax_amount" name="tax_amount" value="0" />
    <input type="hidden" id="total_amount" name="total_amount" />
    <input type="hidden" id="transaction_uuid" name="transaction_uuid" />
    <input type="hidden" id="product_code" name="product_code" value="BUSINESSSUBSCRIPTION" />
    <input type="hidden" id="product_service_charge" name="product_service_charge" value="0" />
    <input type="hidden" id="product_delivery_charge" name="product_delivery_charge" value="0" />
    <input type="hidden" id="success_url" name="success_url" />
    <input type="hidden" id="failure_url" name="failure_url" />
    <input type="hidden" id="signed_field_names" name="signed_field_names" />
    <input type="hidden" id="signature" name="signature" />
    <input type="hidden" id="merchant_code" name="merchant_code" />
    
    <button type="submit" class="btn btn-primary">Pay with eSewa</button>
</form>
```

### JavaScript

```javascript
async function initiatePayment(businessId, amount) {
    const response = await fetch('/api/payment/initiate', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify({ businessId, amount })
    });

    const data = await response.json();

    // Populate form fields
    document.getElementById('amount').value = data.amount;
    document.getElementById('total_amount').value = data.totalAmount;
    document.getElementById('transaction_uuid').value = data.transactionUuid;
    document.getElementById('success_url').value = data.successUrl;
    document.getElementById('failure_url').value = data.failureUrl;
    document.getElementById('signature').value = data.signature;
    document.getElementById('signed_field_names').value = data.signedFieldNames;
    document.getElementById('merchant_code').value = data.merchantCode;

    // Submit form
    document.getElementById('esewaForm').submit();
}
```

## Testing

### 1. eSewa Test Credentials
- Merchant Code: `EPAYTEST`
- Secret: `8gBm/:&EnhH.1/q`

### 2. Test Card Details
- Card Number: 4111111111111111
- CVC: 123
- Expiry: Any future date

### 3. Test Amounts
- Success: Any amount
- Failure: Amount ending in certain digits (check eSewa docs)

## Important Notes

### Security

1. **Never expose secret key** in frontend code
2. **Always verify payments** on backend before updating business status
3. **Use HTTPS** in production
4. **Validate all inputs** from eSewa callbacks

### Production Deployment

1. Change credentials to production
2. Update URLs to production domain
3. Set `IsProduction: true` in configuration
4. Implement proper error logging
5. Monitor payment failures

### Handling Edge Cases

1. **Payment Timeout**: Redirect user back, allow retry
2. **Duplicate Payments**: Check transaction UUID
3. **Partial Failures**: Retry mechanism
4. **Expiry Dates**: Calculate correctly (30 days for monthly)

## Support

For eSewa integration issues:
- Consult: https://eSewa.com.np/developers
- Contact eSewa support team
- Reference your merchant account documentation

## Next Steps

1. ✅ Get merchant credentials
2. ✅ Implement eSewa service
3. ✅ Update payment controller
4. ✅ Create frontend payment form
5. ✅ Test with test credentials
6. ✅ Deploy to production with live credentials
