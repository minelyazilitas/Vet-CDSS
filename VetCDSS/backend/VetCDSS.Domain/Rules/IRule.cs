namespace VetCDSS.Domain.Rules;

public interface IRule<T>
{
    RuleResult Evaluate(T context);
}

public record RuleResult(bool IsSatisfied, RiskLevel RiskLevel, string Message);
