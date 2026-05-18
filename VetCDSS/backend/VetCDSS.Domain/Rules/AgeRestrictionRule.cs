namespace VetCDSS.Domain.Rules;

public class AgeRestrictionRule : IRule<DrugSuitabilityContext>
{
    public RuleResult Evaluate(DrugSuitabilityContext context)
    {
        var lifeStage = DetermineLifeStage(context.Animal.Age.TotalMonths);
        var restriction = context.Drug.AgeRestrictions
            .FirstOrDefault(r => r.RestrictedLifeStage == lifeStage);

        if (restriction is null)
            return new RuleResult(true, RiskLevel.None, "No age restriction applies.");

        return new RuleResult(false, restriction.RiskLevel,
            $"Age restriction for {lifeStage}: {restriction.Reason}");
    }

    private static LifeStage DetermineLifeStage(int totalMonths) => totalMonths switch
    {
        < 1 => LifeStage.Neonatal,
        < 6 => LifeStage.Pediatric,
        < 12 => LifeStage.Juvenile,
        < 84 => LifeStage.Adult,
        < 120 => LifeStage.Senior,
        _ => LifeStage.Geriatric
    };
}
