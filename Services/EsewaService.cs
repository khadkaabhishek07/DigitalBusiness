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
        _secretKey = esewaSettings["SecretKey"] ?? "8gBm/:&EnhH.1/q";
        var isProduction = esewaSettings.GetValue<bool>("IsProduction", false);
        _esewaUrl = isProduction 
            ? esewaSettings["LiveUrl"] ?? "https://esewa.com.np/epay/main"
            : esewaSettings["TestUrl"] ?? "https://uat.esewa.com.np/epay/main";

        _logger.LogInformation($"eSewa initialized - Merchant: {_merchantCode}, Production: {isProduction}");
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

            var response = new EsewaPaymentResponse
            {
                TransactionUuid = uuid,
                PaymentUrl = _esewaUrl,
                MerchantCode = _merchantCode,
                Amount = request.Amount,
                TaxAmount = request.TaxAmount ?? 0,
                TotalAmount = request.Amount + (request.TaxAmount ?? 0),
                Description = request.Description,
                SuccessUrl = request.SuccessUrl,
                FailureUrl = request.FailureUrl,
                Signature = signature,
                SignedFieldNames = "total_amount,transaction_uuid,product_code"
            };

            _logger.LogInformation($"eSewa payment initiated - UUID: {uuid}, Amount: {request.Amount}");

            return response;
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
            // For test environment, we'll accept any verification
            // In production, implement actual verification with eSewa
            _logger.LogInformation($"Payment verification - RefID: {refId}");
            
            // You can implement actual verification here:
            // var verificationUrl = $"{_esewaUrl}?q={refId}";
            // var response = await _httpClient.GetAsync(verificationUrl);
            
            return true;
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
        var message = $"{amount},{transactionUuid},{productCode}";
        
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
