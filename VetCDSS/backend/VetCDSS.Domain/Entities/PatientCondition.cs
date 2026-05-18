namespace VetCDSS.Domain.Entities;

public class PatientCondition
{
    public Guid Id { get; set; }
    public Guid AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;
    public Guid DiseaseId { get; set; }
    public Disease Disease { get; set; } = null!;
    public DateTime DiagnosedAt { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}
