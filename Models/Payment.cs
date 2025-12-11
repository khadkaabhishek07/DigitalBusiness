namespace DigitalBusiness.Models;

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid BusinessId { get; set; }
    
    public string TransactionId { get; set; } = string.Empty; // From eSewa
    
    public decimal Amount { get; set; }
    
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    
    public PaymentMethod Method { get; set; } = PaymentMethod.eSewa;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? CompletedAt { get; set; }
    
    // Navigation property
    public Business Business { get; set; } = null!;
}

public enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded
}

public enum PaymentMethod
{
    eSewa,
    Manual
}
