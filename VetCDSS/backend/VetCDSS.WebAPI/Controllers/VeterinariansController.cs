using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeterinariansController : ControllerBase
{
    private readonly VetCDSSDbContext _db;

    public VeterinariansController(VetCDSSDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _db.Veterinarians.Include(v => v.User).Include(v => v.Clinic).ToListAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var vet = await _db.Veterinarians.Include(v => v.User).Include(v => v.Clinic)
                                         .FirstOrDefaultAsync(v => v.Id == id, ct);
        return vet is null ? NotFound() : Ok(vet);
    }

    [HttpGet("{id:guid}/appointments")]
    public async Task<IActionResult> GetAppointments(Guid id, CancellationToken ct)
        => Ok(await _db.Appointments.Where(a => a.VeterinarianId == id)
                                    .Include(a => a.Animal).ToListAsync(ct));
}
