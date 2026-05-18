namespace VetCDSS.Domain.Entities;

public class AnimalSubtype
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid SpeciesId { get; set; }
    public Species Species { get; set; } = null!;
}
