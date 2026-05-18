using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnimalsController : ControllerBase
{
    private readonly IAnimalRepository _repo;

    public AnimalsController(IAnimalRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _repo.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var animal = await _repo.GetByIdAsync(id, ct);
        return animal is null ? NotFound() : Ok(animal);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AnimalDto dto, CancellationToken ct)
    {
        // mapping logic would be done via AutoMapper/Mapster
        var animal = new Animal { Id = Guid.NewGuid(), Name = dto.Name };
        var created = await _repo.AddAsync(animal, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _repo.DeleteAsync(id, ct);
        return NoContent();
    }
}
