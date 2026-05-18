namespace VetCDSS.Application.DTOs;

public record RiskAssessmentDto(
    Guid Id,
    Guid PrescriptionId,
    string OverallRiskLevel,
    List<string> Warnings,
    List<string> Contraindications,
    string? AIExplanation,
    decimal CalculatedDosage,
    DateTime AssessedAt
);
