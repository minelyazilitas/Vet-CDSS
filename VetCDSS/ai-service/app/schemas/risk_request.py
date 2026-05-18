from pydantic import BaseModel
from typing import List, Optional
from datetime import datetime
import uuid


class RiskExplainRequest(BaseModel):
    id: uuid.UUID
    prescriptionId: uuid.UUID
    overallRiskLevel: str
    warnings: List[str]
    contraindications: List[str]
    aiExplanation: Optional[str] = None
    calculatedDosage: float
    assessedAt: datetime
    clinicalNotes: Optional[str] = None
