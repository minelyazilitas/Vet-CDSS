namespace VetCDSS.Application.Services;

public class RiskExplanationService
{
    private readonly IAIExplanationService _aiService;

    public RiskExplanationService(IAIExplanationService aiService)
    {
        _aiService = aiService;
    }

    public async Task<string> ExplainAsync(RiskAssessmentDto dto, CancellationToken ct = default)
        => await _aiService.GenerateExplanationAsync(dto, ct);
}
