from pydantic import BaseModel


class RiskExplainResponse(BaseModel):
    explanation: str
