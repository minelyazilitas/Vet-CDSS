from fastapi import FastAPI
from app.api.risk_routes import router as risk_router

app = FastAPI(
    title="VetCDSS AI Service",
    description="AI-powered risk explanation and clinical note analysis for veterinary CDSS",
    version="1.0.0",
)

app.include_router(risk_router, prefix="/api")


@app.get("/health")
async def health():
    return {"status": "healthy"}
