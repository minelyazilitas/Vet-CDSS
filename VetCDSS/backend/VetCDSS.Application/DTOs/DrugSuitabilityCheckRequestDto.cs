namespace VetCDSS.Application.DTOs;

public record DrugSuitabilityCheckRequestDto(
    Guid AnimalId,
    Guid DrugId,
    string? ClinicalNotes
);
