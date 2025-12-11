namespace DigitalBusiness.Models;

public class Business
{
    public Guid Id { get; set; } = Guid.NewGuid();
    
    public string Name { get; set; } = string.Empty;
    
    public string Slug { get; set; } = string.Empty; // nepalibusiness.com/{slug}
    
    public string OwnerId { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public string? Address { get; set; }
    
    public string? ContactDetails { get; set; }
    
    public string? GoogleMapLink { get; set; }
    
    // Design & Customization
    public int DesignId { get; set; } // 1-4 limited designs
    
    public string LogoColor { get; set; } = "#000000"; // Hex color for dynamic logo
    
    public string PrimaryColor { get; set; } = "#007bff"; // Primary theme color
    
    public string SecondaryColor { get; set; } = "#6c757d"; // Secondary theme color
    
    // Payment & Access
    public bool IsPublished { get; set; } = false; // Only visible after payment
    
    public DateTime? PublishedAt { get; set; }
    
    public decimal SubscriptionPrice { get; set; } = 350; // Rs. per month
    
    public bool IsSubscriptionActive { get; set; } = false;
    
    public DateTime? SubscriptionExpiryDate { get; set; }
    
    // Metadata
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ApplicationUser Owner { get; set; } = null!;
    
    public ICollection<Service> Services { get; set; } = new List<Service>();
    
    public ICollection<Gallery> Gallery { get; set; } = new List<Gallery>();
    
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
