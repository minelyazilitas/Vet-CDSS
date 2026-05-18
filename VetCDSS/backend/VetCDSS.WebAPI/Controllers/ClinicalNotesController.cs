using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClinicalNotesController : ControllerBase
{
    private readonly VetCDSSDbContext _db;

    public ClinicalNotesController(VetCDSSDbContext db) => _db = db;

    [HttpGet("animal/{animalId:guid}")]
    public async Task<IActionResult> GetByAnimal(Guid animalId, CancellationToken ct)
        => Ok(await _db.ClinicalNotes.Where(n => n.AnimalId == animalId)
                                     .Include(n => n.Veterinarian).ThenInclude(v => v.User)
                                     .OrderByDescending(n => n.RecordedAt)
                                     .ToListAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var note = await _db.ClinicalNotes.Include(n => n.Veterinarian).ThenInclude(v => v.User)
                                          .FirstOrDefaultAsync(n => n.Id == id, ct);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ClinicalNote note, CancellationToken ct)
    {
        note.Id = Guid.NewGuid();
        note.RecordedAt = DateTime.UtcNow;
        _db.ClinicalNotes.Add(note);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }
}
