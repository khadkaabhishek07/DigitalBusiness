using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalBusiness.Data;
using DigitalBusiness.DTOs;

namespace DigitalBusiness.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DesignController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DesignController> _logger;

    public DesignController(ApplicationDbContext context, ILogger<DesignController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDesigns()
    {
        var designs = await _context.Designs
            .Where(d => d.IsActive)
            .Select(d => new DesignDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                PreviewImageUrl = d.PreviewImageUrl
            })
            .ToListAsync();

        return Ok(designs);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDesignById(int id)
    {
        var design = await _context.Designs.FirstOrDefaultAsync(d => d.Id == id && d.IsActive);

        if (design == null)
            return NotFound(new { message = "Design not found" });

        var designDto = new DesignDto
        {
            Id = design.Id,
            Name = design.Name,
            Description = design.Description,
            PreviewImageUrl = design.PreviewImageUrl
        };

        return Ok(designDto);
    }
}
