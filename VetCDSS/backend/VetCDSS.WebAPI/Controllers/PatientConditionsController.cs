using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientConditionsController : ControllerBase
{
    private readonly VetCDSSDbContext _db;

    public PatientConditionsController(VetCDSSDbContext db) => _db = db;

    [HttpGet("animal/{animalId:guid}")]
    public async Task<IActionResult> GetByAnimal(Guid animalId, CancellationToken ct)
    {
        var conditions = await _db.PatientConditions
            .Include(c => c.Disease)
            .Where(c => c.AnimalId == animalId)
            .ToListAsync(ct);
        return Ok(conditions);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] PatientCondition condition, CancellationToken ct)
    {
        condition.Id = Guid.NewGuid();
        _db.PatientConditions.Add(condition);
        await _db.SaveChangesAsync(ct);
        return Ok(condition);
    }
}
