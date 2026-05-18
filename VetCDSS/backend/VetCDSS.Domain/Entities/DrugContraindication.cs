namespace VetCDSS.Domain.Entities;

public class DrugContraindication
{
    public Guid Id { get; set; }
    public Guid DrugId { get; set; }
    public Drug Drug { get; set; } = null!;
    public Guid? SpeciesId { get; set; }
    public Species? Species { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsAbsolute { get; set; }
}
