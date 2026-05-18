namespace VetCDSS.Application.Interfaces;

public interface IAIExplanationService
{
    Task<string> GenerateExplanationAsync(RiskAssessmentDto assessment, CancellationToken ct = default);
}
