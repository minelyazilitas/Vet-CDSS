namespace VetCDSS.Domain.Entities;

public class Prescription
{
    public Guid Id { get; set; }
    public Guid AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;
    public Guid DrugId { get; set; }
    public Drug Drug { get; set; } = null!;
    public Dosage Dosage { get; set; } = null!;
    public string Frequency { get; set; } = string.Empty;
    public int DurationDays { get; set; }
    public PrescriptionStatus Status { get; set; }
    public string? Notes { get; set; }
    public RiskAssessment? RiskAssessment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
