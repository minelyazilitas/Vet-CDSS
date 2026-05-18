namespace VetCDSS.Application.Interfaces;

public interface IRiskAssessmentService
{
    Task<RiskAssessmentDto> AssessAsync(DrugSuitabilityCheckRequestDto request, CancellationToken ct = default);
}
