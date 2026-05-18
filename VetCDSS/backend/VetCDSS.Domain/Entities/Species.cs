namespace VetCDSS.Domain.Entities;

public class Species
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ScientificName { get; set; } = string.Empty;
    public ICollection<AnimalSubtype> Subtypes { get; set; } = new List<AnimalSubtype>();
    public ICollection<Animal> Animals { get; set; } = new List<Animal>();
}
