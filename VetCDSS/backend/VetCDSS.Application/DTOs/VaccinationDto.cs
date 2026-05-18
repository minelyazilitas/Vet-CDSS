namespace VetCDSS.Application.DTOs;

public record VaccinationDto(
    Guid Id,
    Guid AnimalId,
    string AnimalName,
    string VaccineName,
    string Manufacturer,
    string BatchNumber,
    DateTime AdministeredAt,
    DateTime? NextDueAt,
    Guid? AdministeredByVetId,
    string? AdministeredByVetName,
    string? Notes
);

public record CreateVaccinationDto(
    Guid AnimalId,
    string VaccineName,
    string Manufacturer,
    string BatchNumber,
    DateTime AdministeredAt,
    DateTime? NextDueAt,
    string? Notes
);
