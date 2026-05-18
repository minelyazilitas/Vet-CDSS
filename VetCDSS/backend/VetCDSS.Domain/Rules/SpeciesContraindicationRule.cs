namespace VetCDSS.Domain.Rules;

public class SpeciesContraindicationRule : IRule<DrugSuitabilityContext>
{
    public RuleResult Evaluate(DrugSuitabilityContext context)
    {
        var contraindication = context.Drug.Contraindications
            .FirstOrDefault(c => c.SpeciesId == context.Animal.SpeciesId);

        if (contraindication is null)
            return new RuleResult(true, RiskLevel.None, "No species contraindication found.");

        var risk = contraindication.IsAbsolute ? RiskLevel.Critical : RiskLevel.High;
        return new RuleResult(false, risk, $"Contraindicated for species: {contraindication.Reason}");
    }
}
