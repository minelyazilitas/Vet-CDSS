namespace VetCDSS.Application.DTOs;

public record AnimalDto(
    Guid Id,
    string Name,
    Guid SpeciesId,
    string SpeciesName,
    Guid? AnimalSubtypeId,
    string? AnimalSubtypeName,
    string Sex,
    int AgeYears,
    int AgeMonths,
    int AgeDays,
    decimal WeightKg,
    bool IsPregnant,
    bool IsLactating,
    DateTime CreatedAt
);
