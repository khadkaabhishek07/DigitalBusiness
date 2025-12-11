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
[Route("api/business/{businessId}/[controller]")]
public class GalleryController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IImageService _imageService;
    private readonly ILogger<GalleryController> _logger;

    public GalleryController(ApplicationDbContext context, IImageService imageService, ILogger<GalleryController> logger)
    {
        _context = context;
        _imageService = imageService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetGallery(Guid businessId)
    {
        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        // Check if user is authorized to view
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!business.IsPublished && (userId != business.OwnerId))
            return Forbid();

        var gallery = await _context.Galleries
            .Where(g => g.BusinessId == businessId)
            .OrderBy(g => g.DisplayOrder)
            .Select(g => new GalleryDto
            {
                Id = g.Id,
                ImageUrl = g.ImageUrl,
                Caption = g.Caption,
                DisplayOrder = g.DisplayOrder
            })
            .ToListAsync();

        return Ok(gallery);
    }

    [Authorize]
    [HttpPost("upload")]
    public async Task<IActionResult> UploadImage(Guid businessId, IFormFile file, [FromForm] string? caption)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        if (business.OwnerId != userId)
            return Forbid();

        try
        {
            // Upload image to ImgBB
            var uploadResult = await _imageService.UploadImageAsync(file);

            if (!uploadResult.Success)
                return BadRequest(new { message = "Image upload failed" });

            // Get max display order
            var maxOrder = await _context.Galleries
                .Where(g => g.BusinessId == businessId)
                .MaxAsync(g => (int?)g.DisplayOrder) ?? 0;

            // Create gallery entry
            var galleryImage = new Gallery
            {
                BusinessId = businessId,
                ImageUrl = uploadResult.ImageUrl,
                Caption = caption ?? "",
                DisplayOrder = maxOrder + 1
            };

            _context.Galleries.Add(galleryImage);
            await _context.SaveChangesAsync();

            var galleryDto = new GalleryDto
            {
                Id = galleryImage.Id,
                ImageUrl = galleryImage.ImageUrl,
                Caption = galleryImage.Caption,
                DisplayOrder = galleryImage.DisplayOrder
            };

            return CreatedAtAction(nameof(GetGallery), new { businessId }, galleryDto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image");
            return StatusCode(500, new { message = "Error uploading image" });
        }
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddImage(Guid businessId, [FromBody] CreateGalleryDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        if (business.OwnerId != userId)
            return Forbid();

        var galleryImage = new Gallery
        {
            BusinessId = businessId,
            ImageUrl = dto.ImageUrl,
            Caption = dto.Caption,
            DisplayOrder = dto.DisplayOrder
        };

        _context.Galleries.Add(galleryImage);
        await _context.SaveChangesAsync();

        var galleryDto = new GalleryDto
        {
            Id = galleryImage.Id,
            ImageUrl = galleryImage.ImageUrl,
            Caption = galleryImage.Caption,
            DisplayOrder = galleryImage.DisplayOrder
        };

        return CreatedAtAction(nameof(GetGallery), new { businessId }, galleryDto);
    }

    [Authorize]
    [HttpDelete("{galleryId}")]
    public async Task<IActionResult> DeleteImage(Guid businessId, Guid galleryId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        if (business.OwnerId != userId)
            return Forbid();

        var gallery = await _context.Galleries.FirstOrDefaultAsync(g => g.Id == galleryId && g.BusinessId == businessId);

        if (gallery == null)
            return NotFound(new { message = "Gallery image not found" });

        _context.Galleries.Remove(gallery);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Image deleted successfully" });
    }
}
