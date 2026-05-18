namespace VetCDSS.Application.DTOs;

public record DiseaseDto(
    Guid Id,
    string Name,
    string Description,
    Guid OrganSystemId,
    string OrganSystemName
);
