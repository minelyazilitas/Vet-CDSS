namespace VetCDSS.Infrastructure.SeedData;

public static class AnimalSubtypeSeed
{
    public static IEnumerable<AnimalSubtype> GetSeedData() =>
    [
        new() { Id = Guid.NewGuid(), Name = "Golden Retriever", SpeciesId = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000001") },
        new() { Id = Guid.NewGuid(), Name = "German Shepherd", SpeciesId = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000001") },
        new() { Id = Guid.NewGuid(), Name = "Persian", SpeciesId = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000002") },
        new() { Id = Guid.NewGuid(), Name = "Siamese", SpeciesId = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000002") },
        new() { Id = Guid.NewGuid(), Name = "Thoroughbred", SpeciesId = Guid.Parse("a1a1a1a1-0000-0000-0000-000000000003") },
    ];
}
