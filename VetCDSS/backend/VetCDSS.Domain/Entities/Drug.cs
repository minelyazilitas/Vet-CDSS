namespace VetCDSS.Domain.Entities;

public class Drug
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ActiveIngredient { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal DefaultDosagePerKg { get; set; }
    public string DosageUnit { get; set; } = string.Empty;
    public ICollection<DrugRiskFactor> RiskFactors { get; set; } = new List<DrugRiskFactor>();
    public ICollection<DrugContraindication> Contraindications { get; set; } = new List<DrugContraindication>();
    public ICollection<DrugAgeRestriction> AgeRestrictions { get; set; } = new List<DrugAgeRestriction>();
    public ICollection<DrugOrganRisk> OrganRisks { get; set; } = new List<DrugOrganRisk>();
}
