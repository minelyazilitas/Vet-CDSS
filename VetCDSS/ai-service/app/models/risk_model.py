"""
Risk scoring model wrapper.
In production this would load a trained ML model (e.g., scikit-learn, PyTorch).
Currently implements a deterministic rule-based scoring as a placeholder.
"""
from dataclasses import dataclass


@dataclass
class RiskScore:
    level: str          # "None" | "Low" | "Moderate" | "High" | "Critical"
    score: float        # 0.0 – 1.0 normalised
    confidence: float   # 0.0 – 1.0


_LEVEL_MAP = {
    "none": ("None", 0.0),
    "low": ("Low", 0.25),
    "moderate": ("Moderate", 0.5),
    "high": ("High", 0.75),
    "critical": ("Critical", 1.0),
}


class RiskModel:
    """Wraps the risk-scoring logic. Swap `predict` with a real ML model call."""

    def predict(self, risk_level_str: str, warnings: list[str], contraindications: list[str]) -> RiskScore:
        key = risk_level_str.lower()
        label, score = _LEVEL_MAP.get(key, ("Low", 0.25))

        # Adjust confidence based on available signals
        signals = len(warnings) + len(contraindications) * 2
        confidence = min(0.5 + signals * 0.1, 0.95)

        return RiskScore(level=label, score=score, confidence=confidence)
