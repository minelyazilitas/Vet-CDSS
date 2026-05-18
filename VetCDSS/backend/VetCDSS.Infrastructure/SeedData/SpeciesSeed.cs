namespace VetCDSS.Infrastructure.SeedData;

public static class SpeciesSeed
{
    public static IEnumerable<Species> GetSeedData() =>
    [
        new() { Id = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000001"), Name = "Dog", ScientificName = "Canis lupus familiaris" },
        new() { Id = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000002"), Name = "Cat", ScientificName = "Felis catus" },
        new() { Id = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000003"), Name = "Horse", ScientificName = "Equus ferus caballus" },
        new() { Id = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000004"), Name = "Rabbit", ScientificName = "Oryctolagus cuniculus" },
        new() { Id = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000005"), Name = "Bird", ScientificName = "Aves sp." },
    ];
}
