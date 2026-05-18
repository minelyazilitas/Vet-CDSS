using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VaccinationsController : ControllerBase
{
    private readonly IVaccinationRepository _repo;
    private readonly VaccinationReminderService _reminderService;

    public VaccinationsController(IVaccinationRepository repo, VaccinationReminderService reminderService)
    {
        _repo = repo;
        _reminderService = reminderService;
    }

    [HttpGet("animal/{animalId:guid}")]
    public async Task<IActionResult> GetByAnimal(Guid animalId, CancellationToken ct)
        => Ok(await _repo.GetByAnimalIdAsync(animalId, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var record = await _repo.GetByIdAsync(id, ct);
        return record is null ? NotFound() : Ok(record);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVaccinationDto dto, CancellationToken ct)
    {
        var record = new VaccinationRecord
        {
            Id = Guid.NewGuid(),
            AnimalId = dto.AnimalId,
            VaccineName = dto.VaccineName,
            Manufacturer = dto.Manufacturer,
            BatchNumber = dto.BatchNumber,
            AdministeredAt = dto.AdministeredAt,
            NextDueAt = dto.NextDueAt,
            Notes = dto.Notes
        };
        var created = await _repo.AddAsync(record, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("animal/{animalId:guid}/upcoming")]
    public async Task<IActionResult> GetUpcoming(Guid animalId, [FromQuery] int days = 30, CancellationToken ct = default)
        => Ok(await _reminderService.GetUpcomingAsync(animalId, days, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _repo.DeleteAsync(id, ct);
        return NoContent();
    }
}
