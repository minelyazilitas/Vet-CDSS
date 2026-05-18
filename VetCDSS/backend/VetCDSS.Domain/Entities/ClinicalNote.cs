namespace VetCDSS.Domain.Entities;

public class ClinicalNote
{
    public Guid Id { get; set; }
    public Guid AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;
    public Guid VeterinarianId { get; set; }
    public Veterinarian Veterinarian { get; set; } = null!;
    public string ChiefComplaint { get; set; } = string.Empty;
    public string History { get; set; } = string.Empty;
    public string PhysicalExamination { get; set; } = string.Empty;
    public string Assessment { get; set; } = string.Empty;
    public string Plan { get; set; } = string.Empty;
    public string? AIAnalysisSummary { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
}
