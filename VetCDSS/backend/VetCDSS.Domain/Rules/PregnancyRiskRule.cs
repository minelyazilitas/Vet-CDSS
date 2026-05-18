namespace VetCDSS.Domain.Rules;

public class PregnancyRiskRule : IRule<DrugSuitabilityContext>
{
    public RuleResult Evaluate(DrugSuitabilityContext context)
    {
        if (!context.Animal.IsPregnant && !context.Animal.IsLactating)
            return new RuleResult(true, RiskLevel.None, "Animal is not pregnant or lactating.");

        var riskFactor = context.Drug.RiskFactors
            .FirstOrDefault(r => r.Factor.Contains("Pregnancy", StringComparison.OrdinalIgnoreCase)
                              || r.Factor.Contains("Lactation", StringComparison.OrdinalIgnoreCase));

        if (riskFactor is null)
            return new RuleResult(true, RiskLevel.Low, "No specific pregnancy/lactation risk data available.");

        return new RuleResult(riskFactor.RiskLevel < RiskLevel.High, riskFactor.RiskLevel,
            $"Pregnancy/Lactation risk: {riskFactor.Description}");
    }
}
