namespace VetCDSS.Domain.Rules;

public class OrganRiskRule : IRule<DrugSuitabilityContext>
{
    public RuleResult Evaluate(DrugSuitabilityContext context)
    {
        var affectedOrganIds = context.Animal.Conditions
            .Where(c => c.IsActive)
            .Select(c => c.Disease.OrganSystemId)
            .ToHashSet();

        var risks = context.Drug.OrganRisks
            .Where(r => affectedOrganIds.Contains(r.OrganSystemId))
            .OrderByDescending(r => r.RiskLevel)
            .ToList();

        if (!risks.Any())
            return new RuleResult(true, RiskLevel.None, "No organ-drug interaction risk detected.");

        var highestRisk = risks.First();
        return new RuleResult(highestRisk.RiskLevel < RiskLevel.High, highestRisk.RiskLevel,
            $"Organ risk detected: {highestRisk.Description}");
    }
}
