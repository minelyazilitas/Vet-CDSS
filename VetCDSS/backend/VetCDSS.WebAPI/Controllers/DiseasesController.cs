using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiseasesController : ControllerBase
{
    private readonly IDiseaseRepository _repo;

    public DiseasesController(IDiseaseRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _repo.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var disease = await _repo.GetByIdAsync(id, ct);
        return disease is null ? NotFound() : Ok(disease);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DiseaseDto dto, CancellationToken ct)
    {
        var disease = new Disease { Id = Guid.NewGuid(), Name = dto.Name, Description = dto.Description };
        var created = await _repo.AddAsync(disease, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
