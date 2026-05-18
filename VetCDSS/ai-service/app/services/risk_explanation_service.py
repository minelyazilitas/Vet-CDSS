from app.schemas.risk_request import RiskExplainRequest


class RiskExplanationService:
    async def generate_explanation(self, request: RiskExplainRequest) -> str:
        parts = [
            f"Risk Assessment Summary:",
            f"  Overall Risk Level: {request.overallRiskLevel}",
            f"  Calculated Dosage: {request.calculatedDosage:.2f}",
        ]

        if request.contraindications:
            parts.append(f"  Contraindications: {'; '.join(request.contraindications)}")

        if request.warnings:
            parts.append(f"  Warnings: {'; '.join(request.warnings)}")

        if request.clinicalNotes:
            parts.append(f"  Clinical Notes: {request.clinicalNotes}")

        return "\n".join(parts)
