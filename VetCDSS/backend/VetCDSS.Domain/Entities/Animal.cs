namespace VetCDSS.Domain.Entities;

public class Animal
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
    public Guid? AnimalSubtypeId { get; set; }
    public AnimalSubtype? AnimalSubtype { get; set; }
    public AnimalSex Sex { get; set; }
    public Age Age { get; set; } = null!;
    public Weight Weight { get; set; } = null!;
    public bool IsPregnant { get; set; }
    public bool IsLactating { get; set; }
    public ICollection<PatientCondition> Conditions { get; set; } = new List<PatientCondition>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
