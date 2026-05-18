using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DrugsController : ControllerBase
{
    private readonly IDrugRepository _repo;

    public DrugsController(IDrugRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct) => Ok(await _repo.GetAllAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var drug = await _repo.GetByIdAsync(id, ct);
        return drug is null ? NotFound() : Ok(drug);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DrugDto dto, CancellationToken ct)
    {
        var drug = new Drug { Id = Guid.NewGuid(), Name = dto.Name, ActiveIngredient = dto.ActiveIngredient };
        var created = await _repo.AddAsync(drug, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
