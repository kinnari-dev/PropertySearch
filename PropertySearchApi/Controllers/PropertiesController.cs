using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PropertySearchApi.Data;
using PropertySearchApi.Models;

namespace PropertySearchApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly AppDbContext _context;

    public PropertiesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Property>>> GetProperties(
        [FromQuery] string? city,
        [FromQuery] string? type,
        [FromQuery] string? propertyType,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var query = _context.Properties.AsQueryable();

        if (!string.IsNullOrEmpty(city))
        {
            query = query.Where(p => p.City.ToLower() == city.ToLower());
        }

        if (!string.IsNullOrEmpty(type))
        {
            query = query.Where(p => p.Type.ToLower() == type.ToLower());
        }
        
        if (!string.IsNullOrEmpty(propertyType))
        {
             query = query.Where(p => p.PropertyType.ToLower() == propertyType.ToLower());
        }

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= maxPrice.Value);
        }

        return await query.ToListAsync();
    }
}
