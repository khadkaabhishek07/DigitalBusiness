using Microsoft.EntityFrameworkCore;
using DigitalBusiness.Data;
using DigitalBusiness.DTOs;
using DigitalBusiness.Models;

namespace DigitalBusiness.Services;

public interface IBusinessService
{
    Task<BusinessDto?> GetBusinessBySlugAsync(string slug);
    Task<BusinessDto?> GetBusinessByIdAsync(Guid id);
    Task<List<BusinessDto>> GetPublishedBusinessesAsync();
    Task<BusinessDto> CreateBusinessAsync(string userId, CreateBusinessDto dto);
    Task<BusinessDto> UpdateBusinessAsync(Guid id, string userId, UpdateBusinessDto dto);
    Task<bool> DeleteBusinessAsync(Guid id, string userId);
    Task<bool> IsSlugUniqueAsync(string slug);
    Task<BusinessDto?> GetUserBusinessAsync(string userId);
}

public class BusinessService : IBusinessService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BusinessService> _logger;

    public BusinessService(ApplicationDbContext context, ILogger<BusinessService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<BusinessDto?> GetBusinessBySlugAsync(string slug)
    {
        var business = await _context.Businesses
            .Include(b => b.Services)
            .Include(b => b.Gallery)
            .FirstOrDefaultAsync(b => b.Slug == slug);

        if (business == null)
            return null;

        return MapToDto(business);
    }

    public async Task<BusinessDto?> GetBusinessByIdAsync(Guid id)
    {
        var business = await _context.Businesses
            .Include(b => b.Services)
            .Include(b => b.Gallery)
            .FirstOrDefaultAsync(b => b.Id == id);

        return business == null ? null : MapToDto(business);
    }

    public async Task<List<BusinessDto>> GetPublishedBusinessesAsync()
    {
        var businesses = await _context.Businesses
            .Where(b => b.IsPublished)
            .Include(b => b.Services)
            .Include(b => b.Gallery)
            .ToListAsync();

        return businesses.Select(MapToDto).ToList();
    }

    public async Task<BusinessDto> CreateBusinessAsync(string userId, CreateBusinessDto dto)
    {
        // Validate slug is unique
        if (!await IsSlugUniqueAsync(dto.Slug))
            throw new InvalidOperationException("This business URL is already taken.");

        var business = new Business
        {
            OwnerId = userId,
            Name = dto.Name,
            Slug = dto.Slug.ToLower(),
            Description = dto.Description,
            Address = dto.Address,
            ContactDetails = dto.ContactDetails,
            GoogleMapLink = dto.GoogleMapLink,
            DesignId = dto.DesignId,
            LogoColor = dto.LogoColor,
            PrimaryColor = dto.PrimaryColor,
            SecondaryColor = dto.SecondaryColor,
            CreatedAt = DateTime.UtcNow
        };

        _context.Businesses.Add(business);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Business created: {business.Id} for user {userId}");

        return MapToDto(business);
    }

    public async Task<BusinessDto> UpdateBusinessAsync(Guid id, string userId, UpdateBusinessDto dto)
    {
        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == id);

        if (business == null)
            throw new InvalidOperationException("Business not found.");

        if (business.OwnerId != userId)
            throw new UnauthorizedAccessException("You do not have permission to update this business.");

        if (!string.IsNullOrEmpty(dto.Name))
            business.Name = dto.Name;

        if (!string.IsNullOrEmpty(dto.Description))
            business.Description = dto.Description;

        if (!string.IsNullOrEmpty(dto.Address))
            business.Address = dto.Address;

        if (!string.IsNullOrEmpty(dto.ContactDetails))
            business.ContactDetails = dto.ContactDetails;

        if (!string.IsNullOrEmpty(dto.GoogleMapLink))
            business.GoogleMapLink = dto.GoogleMapLink;

        if (dto.DesignId.HasValue)
            business.DesignId = dto.DesignId.Value;

        if (!string.IsNullOrEmpty(dto.LogoColor))
            business.LogoColor = dto.LogoColor;

        if (!string.IsNullOrEmpty(dto.PrimaryColor))
            business.PrimaryColor = dto.PrimaryColor;

        if (!string.IsNullOrEmpty(dto.SecondaryColor))
            business.SecondaryColor = dto.SecondaryColor;

        business.UpdatedAt = DateTime.UtcNow;

        _context.Businesses.Update(business);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Business updated: {id}");

        return MapToDto(business);
    }

    public async Task<bool> DeleteBusinessAsync(Guid id, string userId)
    {
        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == id);

        if (business == null)
            return false;

        if (business.OwnerId != userId)
            throw new UnauthorizedAccessException("You do not have permission to delete this business.");

        _context.Businesses.Remove(business);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Business deleted: {id}");

        return true;
    }

    public async Task<bool> IsSlugUniqueAsync(string slug)
    {
        return !await _context.Businesses.AnyAsync(b => b.Slug == slug.ToLower());
    }

    public async Task<BusinessDto?> GetUserBusinessAsync(string userId)
    {
        var business = await _context.Businesses
            .Include(b => b.Services)
            .Include(b => b.Gallery)
            .FirstOrDefaultAsync(b => b.OwnerId == userId);

        return business == null ? null : MapToDto(business);
    }

    private static BusinessDto MapToDto(Business business)
    {
        return new BusinessDto
        {
            Id = business.Id,
            Name = business.Name,
            Slug = business.Slug,
            Description = business.Description,
            Address = business.Address,
            ContactDetails = business.ContactDetails,
            GoogleMapLink = business.GoogleMapLink,
            DesignId = business.DesignId,
            LogoColor = business.LogoColor,
            PrimaryColor = business.PrimaryColor,
            SecondaryColor = business.SecondaryColor,
            IsPublished = business.IsPublished,
            PublishedAt = business.PublishedAt,
            IsSubscriptionActive = business.IsSubscriptionActive,
            SubscriptionExpiryDate = business.SubscriptionExpiryDate,
            Services = business.Services.Select(s => new ServiceDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Price = s.Price
            }).ToList(),
            Gallery = business.Gallery.Select(g => new GalleryDto
            {
                Id = g.Id,
                ImageUrl = g.ImageUrl,
                Caption = g.Caption,
                DisplayOrder = g.DisplayOrder
            }).ToList()
        };
    }
}
