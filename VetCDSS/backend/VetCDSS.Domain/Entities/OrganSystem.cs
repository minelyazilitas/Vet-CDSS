namespace VetCDSS.Domain.Entities;

public class OrganSystem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public OrganSystemType Type { get; set; }
    public ICollection<Disease> Diseases { get; set; } = new List<Disease>();
    public ICollection<DrugOrganRisk> DrugOrganRisks { get; set; } = new List<DrugOrganRisk>();
}
