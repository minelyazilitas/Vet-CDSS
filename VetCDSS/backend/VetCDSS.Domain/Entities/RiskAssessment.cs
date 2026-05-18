namespace VetCDSS.Domain.Entities;

public class RiskAssessment
{
    public Guid Id { get; set; }
    public Guid PrescriptionId { get; set; }
    public Prescription Prescription { get; set; } = null!;
    public RiskLevel OverallRiskLevel { get; set; }
    public List<string> Warnings { get; set; } = new();
    public List<string> Contraindications { get; set; } = new();
    public string? AIExplanation { get; set; }
    public decimal CalculatedDosage { get; set; }
    public DateTime AssessedAt { get; set; } = DateTime.UtcNow;
}
