namespace VetCDSS.Application.DTOs;

public record DrugDto(
    Guid Id,
    string Name,
    string ActiveIngredient,
    string Description,
    decimal DefaultDosagePerKg,
    string DosageUnit
);
