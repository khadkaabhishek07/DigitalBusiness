namespace DigitalBusiness.Models;

public class Gallery
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public Guid BusinessId { get; set; }
    
    public string ImageUrl { get; set; } = string.Empty;
    
    public string? Caption { get; set; }
    
    public int DisplayOrder { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public Business Business { get; set; } = null!;
}
