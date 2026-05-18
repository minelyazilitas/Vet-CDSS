using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentsController : ControllerBase
{
    private readonly AppointmentService _appointmentService;
    private readonly IAppointmentRepository _repo;

    public AppointmentsController(AppointmentService appointmentService, IAppointmentRepository repo)
    {
        _appointmentService = appointmentService;
        _repo = repo;
    }

    [HttpGet("animal/{animalId:guid}")]
    public async Task<IActionResult> GetByAnimal(Guid animalId, CancellationToken ct)
        => Ok(await _repo.GetByAnimalIdAsync(animalId, ct));

    [HttpGet("veterinarian/{vetId:guid}")]
    public async Task<IActionResult> GetByVet(Guid vetId, CancellationToken ct)
        => Ok(await _repo.GetByVeterinarianIdAsync(vetId, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var appt = await _repo.GetByIdAsync(id, ct);
        return appt is null ? NotFound() : Ok(appt);
    }

    [HttpPost]
    public async Task<IActionResult> Schedule([FromBody] CreateAppointmentDto dto, CancellationToken ct)
    {
        var created = await _appointmentService.ScheduleAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct)
    {
        await _appointmentService.CancelAsync(id, ct);
        return NoContent();
    }
}
