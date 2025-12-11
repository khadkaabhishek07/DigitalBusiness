using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalBusiness.Data;
using DigitalBusiness.DTOs;
using DigitalBusiness.Models;

namespace DigitalBusiness.Controllers;

[ApiController]
[Route("api/business/{businessId}/[controller]")]
public class ServiceController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ServiceController> _logger;

    public ServiceController(ApplicationDbContext context, ILogger<ServiceController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetServices(Guid businessId)
    {
        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        // Check if user is authorized to view (published or owner)
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!business.IsPublished && (userId != business.OwnerId))
            return Forbid();

        var services = await _context.Services
            .Where(s => s.BusinessId == businessId)
            .Select(s => new ServiceDto
            {
                Id = s.Id,
                Name = s.Name,
                Description = s.Description,
                Price = s.Price
            })
            .ToListAsync();

        return Ok(services);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateService(Guid businessId, [FromBody] CreateServiceDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        if (business.OwnerId != userId)
            return Forbid();

        var service = new Service
        {
            BusinessId = businessId,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price
        };

        _context.Services.Add(service);
        await _context.SaveChangesAsync();

        var serviceDto = new ServiceDto
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            Price = service.Price
        };

        return CreatedAtAction(nameof(GetServices), new { businessId }, serviceDto);
    }

    [Authorize]
    [HttpDelete("{serviceId}")]
    public async Task<IActionResult> DeleteService(Guid businessId, Guid serviceId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var business = await _context.Businesses.FirstOrDefaultAsync(b => b.Id == businessId);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        if (business.OwnerId != userId)
            return Forbid();

        var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == serviceId && s.BusinessId == businessId);

        if (service == null)
            return NotFound(new { message = "Service not found" });

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Service deleted successfully" });
    }
}
