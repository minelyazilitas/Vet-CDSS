namespace VetCDSS.Domain.Entities;

public class MedicationRecord
{
    public Guid Id { get; set; }
    public Guid AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;
    public Guid DrugId { get; set; }
    public Drug Drug { get; set; } = null!;
    public Guid? PrescriptionId { get; set; }
    public Prescription? Prescription { get; set; }
    public decimal DosageAmount { get; set; }
    public string DosageUnit { get; set; } = string.Empty;
    public string Frequency { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public string? Notes { get; set; }
}
