using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OwnersController : ControllerBase
{
    private readonly VetCDSSDbContext _db;

    public OwnersController(VetCDSSDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _db.Owners.Include(o => o.User).Include(o => o.Animals).ToListAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var owner = await _db.Owners.Include(o => o.User).Include(o => o.Animals)
                                    .FirstOrDefaultAsync(o => o.Id == id, ct);
        return owner is null ? NotFound() : Ok(owner);
    }

    [HttpGet("{id:guid}/animals")]
    public async Task<IActionResult> GetAnimals(Guid id, CancellationToken ct)
    {
        var animals = await _db.Animals.Where(a => a.OwnerId == id)
                                       .Include(a => a.Species).ToListAsync(ct);
        return Ok(animals);
    }
}
