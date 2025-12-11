using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DigitalBusiness.DTOs;
using DigitalBusiness.Services;

namespace DigitalBusiness.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BusinessController : ControllerBase
{
    private readonly IBusinessService _businessService;
    private readonly ILogger<BusinessController> _logger;

    public BusinessController(IBusinessService businessService, ILogger<BusinessController> logger)
    {
        _businessService = businessService;
        _logger = logger;
    }

    [HttpGet("public/{slug}")]
    public async Task<IActionResult> GetPublicBusiness(string slug)
    {
        var business = await _businessService.GetBusinessBySlugAsync(slug);

        if (business == null || !business.IsPublished)
            return NotFound(new { message = "Business not found" });

        return Ok(business);
    }

    [HttpGet("published")]
    public async Task<IActionResult> GetPublishedBusinesses()
    {
        var businesses = await _businessService.GetPublishedBusinessesAsync();
        return Ok(businesses);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetBusiness(Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var business = await _businessService.GetBusinessByIdAsync(id);

        if (business == null)
            return NotFound(new { message = "Business not found" });

        return Ok(business);
    }

    [Authorize]
    [HttpGet("user/my-business")]
    public async Task<IActionResult> GetMyBusiness()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var business = await _businessService.GetUserBusinessAsync(userId);

        if (business == null)
            return NotFound(new { message = "You don't have a business yet" });

        return Ok(business);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateBusiness([FromBody] CreateBusinessDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var business = await _businessService.CreateBusinessAsync(userId, dto);
            return CreatedAtAction(nameof(GetBusiness), new { id = business.Id }, business);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBusiness(Guid id, [FromBody] UpdateBusinessDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var business = await _businessService.UpdateBusinessAsync(id, userId, dto);
            return Ok(business);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBusiness(Guid id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        try
        {
            var result = await _businessService.DeleteBusinessAsync(id, userId);

            if (!result)
                return NotFound(new { message = "Business not found" });

            return Ok(new { message = "Business deleted successfully" });
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
    }

    [HttpGet("check-slug/{slug}")]
    public async Task<IActionResult> CheckSlugAvailability(string slug)
    {
        var isUnique = await _businessService.IsSlugUniqueAsync(slug);
        return Ok(new { available = isUnique });
    }
}
