namespace VetCDSS.Domain.Entities;

public class DrugOrganRisk
{
    public Guid Id { get; set; }
    public Guid DrugId { get; set; }
    public Drug Drug { get; set; } = null!;
    public Guid OrganSystemId { get; set; }
    public OrganSystem OrganSystem { get; set; } = null!;
    public RiskLevel RiskLevel { get; set; }
    public string Description { get; set; } = string.Empty;
}
