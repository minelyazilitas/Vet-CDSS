using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClinicsController : ControllerBase
{
    private readonly VetCDSSDbContext _db;

    public ClinicsController(VetCDSSDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _db.Clinics.Include(c => c.Veterinarians).ToListAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var clinic = await _db.Clinics.Include(c => c.Veterinarians).ThenInclude(v => v.User)
                                      .FirstOrDefaultAsync(c => c.Id == id, ct);
        return clinic is null ? NotFound() : Ok(clinic);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Clinic clinic, CancellationToken ct)
    {
        clinic.Id = Guid.NewGuid();
        clinic.CreatedAt = DateTime.UtcNow;
        _db.Clinics.Add(clinic);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
    }
}
