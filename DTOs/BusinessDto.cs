namespace DigitalBusiness.DTOs;

public class CreateBusinessDto
{
    public string Name { get; set; } = string.Empty;
    
    public string Slug { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public string? Address { get; set; }
    
    public string? ContactDetails { get; set; }
    
    public string? GoogleMapLink { get; set; }
    
    public int DesignId { get; set; }
    
    public string LogoColor { get; set; } = "#000000";
    
    public string PrimaryColor { get; set; } = "#007bff";
    
    public string SecondaryColor { get; set; } = "#6c757d";
}

public class UpdateBusinessDto
{
    public string? Name { get; set; }
    
    public string? Description { get; set; }
    
    public string? Address { get; set; }
    
    public string? ContactDetails { get; set; }
    
    public string? GoogleMapLink { get; set; }
    
    public int? DesignId { get; set; }
    
    public string? LogoColor { get; set; }
    
    public string? PrimaryColor { get; set; }
    
    public string? SecondaryColor { get; set; }
}

public class BusinessDto
{
    public Guid Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string Slug { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public string? Address { get; set; }
    
    public string? ContactDetails { get; set; }
    
    public string? GoogleMapLink { get; set; }
    
    public int DesignId { get; set; }
    
    public string LogoColor { get; set; } = string.Empty;
    
    public string PrimaryColor { get; set; } = string.Empty;
    
    public string SecondaryColor { get; set; } = string.Empty;
    
    public bool IsPublished { get; set; }
    
    public DateTime? PublishedAt { get; set; }
    
    public bool IsSubscriptionActive { get; set; }
    
    public DateTime? SubscriptionExpiryDate { get; set; }
    
    public List<ServiceDto> Services { get; set; } = new();
    
    public List<GalleryDto> Gallery { get; set; } = new();
}

public class ServiceDto
{
    public Guid Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public decimal? Price { get; set; }
}

public class CreateServiceDto
{
    public string Name { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public decimal? Price { get; set; }
}

public class GalleryDto
{
    public Guid Id { get; set; }
    
    public string ImageUrl { get; set; } = string.Empty;
    
    public string? Caption { get; set; }
    
    public int DisplayOrder { get; set; }
}

public class CreateGalleryDto
{
    public string ImageUrl { get; set; } = string.Empty;
    
    public string? Caption { get; set; }
    
    public int DisplayOrder { get; set; }
}
