using Microsoft.AspNetCore.Mvc;

namespace VetCDSS.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RiskAssessmentsController : ControllerBase
{
    private readonly DrugSuitabilityService _suitabilityService;

    public RiskAssessmentsController(DrugSuitabilityService suitabilityService)
        => _suitabilityService = suitabilityService;

    [HttpPost("check")]
    public async Task<IActionResult> Check(
        [FromBody] DrugSuitabilityCheckRequestDto request, CancellationToken ct)
    {
        var result = await _suitabilityService.CheckSuitabilityAsync(request, ct);
        return Ok(result);
    }
}
