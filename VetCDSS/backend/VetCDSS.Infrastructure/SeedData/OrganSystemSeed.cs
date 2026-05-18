namespace VetCDSS.Infrastructure.SeedData;

public static class OrganSystemSeed
{
    public static IEnumerable<OrganSystem> GetSeedData() =>
    [
        new() { Id = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000001"), Name = "Cardiovascular", Type = OrganSystemType.Cardiovascular },
        new() { Id = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000002"), Name = "Respiratory", Type = OrganSystemType.Respiratory },
        new() { Id = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000003"), Name = "Gastrointestinal", Type = OrganSystemType.Gastrointestinal },
        new() { Id = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000004"), Name = "Hepatic", Type = OrganSystemType.Hepatic },
        new() { Id = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000005"), Name = "Renal", Type = OrganSystemType.Renal },
    ];
}
