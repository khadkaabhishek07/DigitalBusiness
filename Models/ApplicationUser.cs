using Microsoft.AspNetCore.Identity;

namespace DigitalBusiness.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    
    public string? CompanyName { get; set; }
    
    public string? ContactNumber { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? UpdatedAt { get; set; }
    
    // Navigation properties
    public ICollection<Business> Businesses { get; set; } = new List<Business>();
}
