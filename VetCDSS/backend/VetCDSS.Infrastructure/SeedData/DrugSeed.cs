namespace VetCDSS.Infrastructure.SeedData;

public static class DrugSeed
{
    public static IEnumerable<Drug> GetSeedData() =>
    [
        new() { Id = Guid.NewGuid(), Name = "Amoxicillin", ActiveIngredient = "Amoxicillin trihydrate", Description = "Broad-spectrum penicillin antibiotic", DefaultDosagePerKg = 10m, DosageUnit = "mg" },
        new() { Id = Guid.NewGuid(), Name = "Meloxicam", ActiveIngredient = "Meloxicam", Description = "NSAID for pain and inflammation", DefaultDosagePerKg = 0.1m, DosageUnit = "mg" },
        new() { Id = Guid.NewGuid(), Name = "Furosemide", ActiveIngredient = "Furosemide", Description = "Loop diuretic", DefaultDosagePerKg = 2m, DosageUnit = "mg" },
        new() { Id = Guid.NewGuid(), Name = "Prednisolone", ActiveIngredient = "Prednisolone", Description = "Corticosteroid immunosuppressant", DefaultDosagePerKg = 1m, DosageUnit = "mg" },
    ];
}
