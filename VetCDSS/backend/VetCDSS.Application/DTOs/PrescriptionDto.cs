namespace VetCDSS.Application.DTOs;

public record PrescriptionDto(
    Guid Id,
    Guid AnimalId,
    string AnimalName,
    Guid DrugId,
    string DrugName,
    decimal DosageAmount,
    string DosageUnit,
    string Frequency,
    int DurationDays,
    string Status,
    string? Notes,
    DateTime CreatedAt
);

public record CreatePrescriptionDto(
    Guid AnimalId,
    Guid DrugId,
    decimal DosageAmount,
    string DosageUnit,
    string Frequency,
    int DurationDays,
    string? Notes
);
