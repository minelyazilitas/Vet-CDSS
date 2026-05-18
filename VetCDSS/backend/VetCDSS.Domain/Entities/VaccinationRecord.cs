namespace VetCDSS.Domain.Entities;

public class VaccinationRecord
{
    public Guid Id { get; set; }
    public Guid AnimalId { get; set; }
    public Animal Animal { get; set; } = null!;
    public string VaccineName { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string BatchNumber { get; set; } = string.Empty;
    public DateTime AdministeredAt { get; set; }
    public DateTime? NextDueAt { get; set; }
    public Guid? AdministeredByVetId { get; set; }
    public Veterinarian? AdministeredByVet { get; set; }
    public string? Notes { get; set; }
}
