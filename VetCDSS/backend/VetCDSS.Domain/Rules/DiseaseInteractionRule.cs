namespace VetCDSS.Domain.Rules;

public class DiseaseInteractionRule : IRule<DrugSuitabilityContext>
{
    public RuleResult Evaluate(DrugSuitabilityContext context)
    {
        var activeConditions = context.Animal.Conditions
            .Where(c => c.IsActive)
            .Select(c => c.Disease.Name)
            .ToList();

        if (!activeConditions.Any())
            return new RuleResult(true, RiskLevel.None, "No active conditions to interact with.");

        // Placeholder — extend with disease-drug interaction DB
        return new RuleResult(true, RiskLevel.Low,
            $"Active conditions reviewed: {string.Join(", ", activeConditions)}");
    }
}
