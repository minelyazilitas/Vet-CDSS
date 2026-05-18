namespace VetCDSS.Infrastructure.SeedData;

public static class DiseaseSeed
{
    public static IEnumerable<Disease> GetSeedData() =>
    [
        new() { Id = Guid.NewGuid(), Name = "Chronic Kidney Disease", Description = "Progressive kidney damage", OrganSystemId = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000005") },
        new() { Id = Guid.NewGuid(), Name = "Hepatitis", Description = "Liver inflammation", OrganSystemId = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000004") },
        new() { Id = Guid.NewGuid(), Name = "Dilated Cardiomyopathy", Description = "Heart muscle disease", OrganSystemId = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000001") },
        new() { Id = Guid.NewGuid(), Name = "Asthma", Description = "Chronic airway inflammation", OrganSystemId = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000002") },
        new() { Id = Guid.NewGuid(), Name = "Inflammatory Bowel Disease", Description = "Chronic gut inflammation", OrganSystemId = Guid.Parse("b2b2b2b2-0000-0000-0000-000000000003") },
    ];
}
