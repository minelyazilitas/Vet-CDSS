using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrescriptionsController : ControllerBase
{
    private readonly IPrescriptionRepository _repo;

    public PrescriptionsController(IPrescriptionRepository repo) => _repo = repo;

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var p = await _repo.GetByIdAsync(id, ct);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpGet("animal/{animalId:guid}")]
    public async Task<IActionResult> GetByAnimal(Guid animalId, CancellationToken ct)
        => Ok(await _repo.GetByAnimalIdAsync(animalId, ct));
}
