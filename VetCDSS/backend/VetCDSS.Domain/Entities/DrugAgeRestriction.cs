namespace VetCDSS.Domain.Entities;

public class DrugAgeRestriction
{
    public Guid Id { get; set; }
    public Guid DrugId { get; set; }
    public Drug Drug { get; set; } = null!;
    public LifeStage RestrictedLifeStage { get; set; }
    public string Reason { get; set; } = string.Empty;
    public RiskLevel RiskLevel { get; set; }
}
