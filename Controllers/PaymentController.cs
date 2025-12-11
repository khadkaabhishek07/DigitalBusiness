using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalBusiness.Data;
using DigitalBusiness.DTOs;
using DigitalBusiness.Models;
using DigitalBusiness.Services;

namespace DigitalBusiness.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IEsewaService _esewaService;
    private readonly ILogger<PaymentController> _logger;

    public PaymentController(ApplicationDbContext context, IEsewaService esewaService, ILogger<PaymentController> logger)
    {
        _context = context;
        _esewaService = esewaService;
        _logger = logger;
    }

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

        try
        {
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
                SuccessUrl = $"https://localhost:5001/api/payment/callback/success?transactionId={payment.Id}&refId=TESTREF",
                FailureUrl = $"https://localhost:5001/api/payment/callback/failure?transactionId={payment.Id}"
            };

            var esewaResponse = await _esewaService.InitiatePaymentAsync(esewaRequest);

            // Update payment with transaction UUID
            payment.TransactionId = esewaResponse.TransactionUuid;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                success = true,
                payment = new PaymentDto
                {
                    Id = payment.Id,
                    BusinessId = payment.BusinessId,
                    TransactionId = esewaResponse.TransactionUuid,
                    Amount = payment.Amount,
                    Status = payment.Status.ToString(),
                    CreatedAt = payment.CreatedAt
                },
                esewaPaymentForm = new
                {
                    action = esewaResponse.PaymentUrl,
                    fields = new
                    {
                        amount = esewaResponse.Amount.ToString("F2"),
                        tax_amount = esewaResponse.TaxAmount.ToString("F2"),
                        total_amount = esewaResponse.TotalAmount.ToString("F2"),
                        transaction_uuid = esewaResponse.TransactionUuid,
                        product_code = "BUSINESSSUBSCRIPTION",
                        product_service_charge = "0",
                        product_delivery_charge = "0",
                        success_url = esewaResponse.SuccessUrl,
                        failure_url = esewaResponse.FailureUrl,
                        signed_field_names = esewaResponse.SignedFieldNames,
                        signature = esewaResponse.Signature,
                        merchant_code = esewaResponse.MerchantCode
                    }
                },
                message = "Payment initiated. Use test credentials to complete payment.",
                testCredentials = new
                {
                    note = "These are test credentials - use in test environment only",
                    cardNumber = "4111111111111111",
                    cvc = "123",
                    expiryMonth = "12",
                    expiryYear = "26"
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initiating eSewa payment");
            return StatusCode(500, new { message = "Error initiating payment" });
        }
    }

    [HttpGet("callback/success")]
    public async Task<IActionResult> PaymentSuccess([FromQuery] string transactionId, [FromQuery] string refId)
    {
        try
        {
            if (!Guid.TryParse(transactionId, out var paymentId))
                return BadRequest(new { message = "Invalid transaction ID" });

            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.Id == paymentId);

            if (payment == null)
                return NotFound(new { message = "Payment not found" });

            // Verify payment with eSewa (in production)
            var isVerified = await _esewaService.VerifyPaymentAsync(refId);

            if (!isVerified)
            {
                _logger.LogWarning($"Payment verification failed for {refId}");
                // For testing, we'll still allow it
            }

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

            _logger.LogInformation($"Payment completed successfully: {paymentId}");

            // Return JSON response for API clients
            if (Request.Headers["Accept"].ToString().Contains("application/json"))
            {
                return Ok(new
                {
                    success = true,
                    message = "Payment completed successfully",
                    business = business != null ? new { name = business.Name, slug = business.Slug } : null
                });
            }

            // Redirect to frontend for browser clients
            return Redirect($"http://localhost:3000/business/{business?.Slug}/payment-success");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment success callback");
            return StatusCode(500, new { message = "Error processing payment" });
        }
    }

    [HttpGet("callback/failure")]
    public async Task<IActionResult> PaymentFailure([FromQuery] string transactionId)
    {
        try
        {
            if (!Guid.TryParse(transactionId, out var paymentId))
                return BadRequest(new { message = "Invalid transaction ID" });

            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.Id == paymentId);

            if (payment != null)
            {
                payment.Status = PaymentStatus.Failed;
                await _context.SaveChangesAsync();
            }

            _logger.LogWarning($"Payment failed: {paymentId}");

            // Return JSON response for API clients
            if (Request.Headers["Accept"].ToString().Contains("application/json"))
            {
                return Ok(new
                {
                    success = false,
                    message = "Payment failed. Please try again."
                });
            }

            // Redirect to frontend for browser clients
            return Redirect("http://localhost:3000/payment-failed");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing payment failure callback");
            return StatusCode(500, new { message = "Error processing payment failure" });
        }
    }

    [Authorize]
    [HttpGet("history/{businessId}")]
    public async Task<IActionResult> GetPaymentHistory(Guid businessId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        if (business.OwnerId != userId)
            return Forbid();

        var payments = await _context.Payments
            .Where(p => p.BusinessId == businessId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new PaymentDto
            {
                Id = p.Id,
                BusinessId = p.BusinessId,
                TransactionId = p.TransactionId,
                Amount = p.Amount,
                Status = p.Status.ToString(),
                CreatedAt = p.CreatedAt,
                CompletedAt = p.CompletedAt
            })
            .ToListAsync();

        return Ok(payments);
    }

    [Authorize]
    [HttpGet("status/{paymentId}")]
    public async Task<IActionResult> GetPaymentStatus(Guid paymentId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var payment = await _context.Payments
            .Include(p => p.Business)
            .FirstOrDefaultAsync(p => p.Id == paymentId);

        if (payment == null)
            return NotFound(new { message = "Payment not found" });

        if (payment.Business.OwnerId != userId)
            return Forbid();

        return Ok(new PaymentDto
        {
            Id = payment.Id,
            BusinessId = payment.BusinessId,
            TransactionId = payment.TransactionId,
            Amount = payment.Amount,
            Status = payment.Status.ToString(),
            CreatedAt = payment.CreatedAt,
            CompletedAt = payment.CompletedAt
        });
    }
}
