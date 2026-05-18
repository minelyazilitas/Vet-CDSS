namespace VetCDSS.Domain.Entities;

public class Disease
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid OrganSystemId { get; set; }
    public OrganSystem OrganSystem { get; set; } = null!;
    public ICollection<PatientCondition> PatientConditions { get; set; } = new List<PatientCondition>();
}
