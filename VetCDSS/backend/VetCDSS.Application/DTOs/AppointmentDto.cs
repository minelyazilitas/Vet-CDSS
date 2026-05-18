namespace VetCDSS.Application.DTOs;

public record AppointmentDto(
    Guid Id,
    Guid AnimalId,
    string AnimalName,
    Guid VeterinarianId,
    string VeterinarianName,
    Guid? ClinicId,
    string? ClinicName,
    DateTime ScheduledAt,
    int DurationMinutes,
    string Reason,
    string Status,
    string? Notes,
    DateTime CreatedAt
);

public record CreateAppointmentDto(
    Guid AnimalId,
    Guid VeterinarianId,
    Guid? ClinicId,
    DateTime ScheduledAt,
    int DurationMinutes,
    string Reason,
    string? Notes
);
