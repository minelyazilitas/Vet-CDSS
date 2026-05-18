namespace VetCDSS.Application.Services;

public class RuleEngineService
{
    private readonly IEnumerable<IRule<DrugSuitabilityContext>> _rules;

    public RuleEngineService(IEnumerable<IRule<DrugSuitabilityContext>> rules)
    {
        _rules = rules;
    }

    public IReadOnlyList<RuleResult> EvaluateAll(DrugSuitabilityContext context)
        => _rules.Select(r => r.Evaluate(context)).ToList();
}
