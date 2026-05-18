namespace VetCDSS.Domain.Entities;

public class DrugRiskFactor
{
    public Guid Id { get; set; }
    public Guid DrugId { get; set; }
    public Drug Drug { get; set; } = null!;
    public string Factor { get; set; } = string.Empty;
    public RiskLevel RiskLevel { get; set; }
    public string Description { get; set; } = string.Empty;
}
