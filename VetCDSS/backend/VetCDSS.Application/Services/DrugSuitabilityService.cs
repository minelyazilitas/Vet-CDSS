namespace VetCDSS.Application.Services;

public class DrugSuitabilityService
{
    private readonly IAnimalRepository _animalRepo;
    private readonly IDrugRepository _drugRepo;
    private readonly RuleEngineService _ruleEngine;
    private readonly IAIExplanationService _aiExplanation;

    public DrugSuitabilityService(
        IAnimalRepository animalRepo,
        IDrugRepository drugRepo,
        RuleEngineService ruleEngine,
        IAIExplanationService aiExplanation)
    {
        _animalRepo = animalRepo;
        _drugRepo = drugRepo;
        _ruleEngine = ruleEngine;
        _aiExplanation = aiExplanation;
    }

    public async Task<RiskAssessmentDto> CheckSuitabilityAsync(
        DrugSuitabilityCheckRequestDto request, CancellationToken ct = default)
    {
        var animal = await _animalRepo.GetByIdAsync(request.AnimalId, ct)
            ?? throw new KeyNotFoundException($"Animal {request.AnimalId} not found.");

        var drug = await _drugRepo.GetByIdAsync(request.DrugId, ct)
            ?? throw new KeyNotFoundException($"Drug {request.DrugId} not found.");

        var results = _ruleEngine.EvaluateAll(new DrugSuitabilityContext(animal, drug));

        var assessment = BuildAssessment(results, drug, animal);
        assessment = assessment with
        {
            AIExplanation = await _aiExplanation.GenerateExplanationAsync(assessment, ct)
        };

        return assessment;
    }

    private static RiskAssessmentDto BuildAssessment(
        IEnumerable<RuleResult> results, Drug drug, Animal animal)
    {
        var ruleResults = results.ToList();
        var overallRisk = ruleResults.Max(r => r.RiskLevel);
        var warnings = ruleResults.Where(r => r.RiskLevel >= RiskLevel.Moderate)
                                  .Select(r => r.Message).ToList();
        var contraindications = ruleResults.Where(r => !r.IsSatisfied)
                                           .Select(r => r.Message).ToList();
        var dosage = animal.Weight.ToKilograms() * drug.DefaultDosagePerKg;

        return new RiskAssessmentDto(
            Guid.NewGuid(), Guid.Empty,
            overallRisk.ToString(), warnings, contraindications,
            null, dosage, DateTime.UtcNow);
    }
}
