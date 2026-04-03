// =============================================================================
// PURPOSE:
//   Sample "business" API: anonymous reads for catalog-style pages, plus admin
//   endpoints protected by the ManagingCatalog policy (Admin role only).
//
// CUSTOMIZE FOR A NEW PROJECT:
//   - Replace RootbeerDbContext/entity types with your domain or delete controller.
//   - Keep [Authorize(Policy = ...)] on any mutating or sensitive actions.
//   - Route prefix comes from [controller] name (Rootbeers -> /api/rootbeers).
// =============================================================================
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using RootkitAuth.API.Data;

namespace RootkitAuth.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RootbeersController(RootbeerDbContext dbContext) : ControllerBase
{
    // Public, paginated list—no auth required (typical product catalog).
    [HttpGet]
    public IActionResult GetRootbeers(
        [FromQuery] int pageSize = 10,
        [FromQuery] int pageNum = 1,
        [FromQuery] List<string>? containers = null)
    {
        pageSize = Math.Clamp(pageSize, 1, 50);
        pageNum = Math.Max(pageNum, 1);

        var query = dbContext.Rootbeers.AsNoTracking().AsQueryable();

        if (containers is { Count: > 0 })
        {
            query = query.Where(rootbeer =>
                rootbeer.Container != null && containers.Contains(rootbeer.Container));
        }

        var totalCount = query.Count();
        var rootbeers = query
            .OrderBy(rootbeer => rootbeer.RootbeerName)
            .Skip((pageNum - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Ok(new
        {
            rootbeers,
            totalCount
        });
    }

    [HttpGet("containers")]
    // Filter metadata for the catalog UI (still public).
    public IActionResult GetContainerTypes()
    {
        var containerTypes = dbContext.Rootbeers
            .AsNoTracking()
            .Where(rootbeer => !string.IsNullOrWhiteSpace(rootbeer.Container))
            .Select(rootbeer => rootbeer.Container!)
            .Distinct()
            .OrderBy(container => container)
            .ToList();

        return Ok(containerTypes);
    }

    [HttpGet("admin")]
    [Authorize(Policy = AuthPolicies.ManageCatalog)] // Requires authenticated user in Admin role.
    public async Task<IActionResult> GetRootbeersForAdmin()
    {
        var rootbeers = await dbContext.Rootbeers
            .AsNoTracking()
            .OrderBy(rootbeer => rootbeer.RootbeerName)
            .ToListAsync();

        return Ok(rootbeers);
    }
    
    [HttpPost]
    [Authorize(Policy = AuthPolicies.ManageCatalog)]
    // Cookie auth: browser must send Identity cookie (fetch with credentials from SPA).
    public async Task<IActionResult> CreateRootbeer([FromBody] Rootbeer rootbeer)
    {
        var nextRootbeerId = (dbContext.Rootbeers.Max(rb => (int?)rb.RootbeerID) ?? 0) + 1;
        rootbeer.RootbeerID = nextRootbeerId;
        dbContext.Rootbeers.Add(rootbeer);
        await dbContext.SaveChangesAsync();
        return Created($"/api/rootbeers/{rootbeer.RootbeerID}", rootbeer);
    }
}
