class ClinicalNoteAnalysisService:
    async def extract_conditions(self, clinical_notes: str) -> list[str]:
        """
        Analyze free-text clinical notes and extract mentioned conditions.
        In production this would use an NLP/LLM model.
        """
        keywords = {
            "kidney": "Chronic Kidney Disease",
            "liver": "Hepatitis",
            "heart": "Dilated Cardiomyopathy",
            "asthma": "Asthma",
            "bowel": "Inflammatory Bowel Disease",
        }
        found = [v for k, v in keywords.items() if k.lower() in clinical_notes.lower()]
        return found
