namespace VetCDSS.Domain.Rules;

public class WeightDosageRule : IRule<DrugSuitabilityContext>
{
    public RuleResult Evaluate(DrugSuitabilityContext context)
    {
        var weight = context.Animal.Weight.ToKilograms();
        if (weight <= 0)
            return new RuleResult(false, RiskLevel.High, "Invalid animal weight.");

        var calculatedDose = weight * context.Drug.DefaultDosagePerKg;
        return new RuleResult(true, RiskLevel.None,
            $"Calculated dosage: {calculatedDose:F2} {context.Drug.DosageUnit}");
    }
}
