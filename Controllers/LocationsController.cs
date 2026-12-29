using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace EverAfter.Web.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = "DoarMiriMobile")]
public class LocationsController : ControllerBase
{
    private readonly EverAfterWebContext _context;

    public LocationsController(EverAfterWebContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetLocations()
    {
        var locations = await _context.Location
            .AsNoTracking()
            .OrderBy(l => l.Name)
            .Select(l => new
            {
                l.ID,
                l.Name,
                l.Address,
                l.City,
                l.Capacity,
                l.Price
            })
            .ToListAsync();

        return Ok(locations);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetLocation(int id)
    {
        var location = await _context.Location
            .AsNoTracking()
            .Where(l => l.ID == id)
            .Select(l => new
            {
                l.ID,
                l.Name,
                l.Address,
                l.City,
                l.Capacity,
                l.Price
            })
            .FirstOrDefaultAsync();

        if (location == null)
        {
            return NotFound("Locația nu a fost găsită.");
        }

        return Ok(location);
    }
}