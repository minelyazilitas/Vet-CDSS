from fastapi import APIRouter
from app.schemas.risk_request import RiskExplainRequest
from app.schemas.risk_response import RiskExplainResponse
from app.services.risk_explanation_service import RiskExplanationService

router = APIRouter()
_service = RiskExplanationService()


@router.post("/explain", response_model=RiskExplainResponse)
async def explain_risk(request: RiskExplainRequest) -> RiskExplainResponse:
    explanation = await _service.generate_explanation(request)
    return RiskExplainResponse(explanation=explanation)
