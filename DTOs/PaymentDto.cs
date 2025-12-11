namespace DigitalBusiness.DTOs;

public class PaymentDto
{
    public Guid Id { get; set; }
    
    public Guid BusinessId { get; set; }
    
    public string TransactionId { get; set; } = string.Empty;
    
    public decimal Amount { get; set; }
    
    public string Status { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; }
    
    public DateTime? CompletedAt { get; set; }
}

public class InitiatePaymentDto
{
    public Guid BusinessId { get; set; }
    
    public decimal Amount { get; set; }
}

public class PaymentCallbackDto
{
    public string TransactionId { get; set; } = string.Empty;
    
    public string Status { get; set; } = string.Empty;
    
    public Guid BusinessId { get; set; }
}

public class DesignDto
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public string PreviewImageUrl { get; set; } = string.Empty;
}
