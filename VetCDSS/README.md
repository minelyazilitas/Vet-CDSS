# VetCDSS — Veterinary Clinical Decision Support System

A full-stack, AI-assisted clinical decision support system for veterinary medicine.

## Architecture

| Layer | Technology |
|-------|-----------|
| **Frontend** | React (Vite) |
| **Backend API** | ASP.NET Core 8 Web API (Clean Architecture) |
| **AI Service** | Python + FastAPI |
| **Database** | SQL Server 2022 |
| **Orchestration** | Docker Compose |

## Project Structure

```
VetCDSS/
├── backend/
│   ├── VetCDSS.WebAPI          # API controllers, middleware, DI
│   ├── VetCDSS.Application     # DTOs, interfaces, services
│   ├── VetCDSS.Domain          # Entities, enums, value objects, rules
│   └── VetCDSS.Infrastructure  # EF Core, repositories, external clients
├── frontend/
│   └── vet-cdss-ui             # React UI
└── ai-service/                 # FastAPI AI explanation service
```

## Quick Start

```bash
docker-compose up --build
```

| Service   | URL                        |
|-----------|----------------------------|
| Frontend  | http://localhost:3000       |
| API       | http://localhost:5000       |
| Swagger   | http://localhost:5000/swagger |
| AI Service| http://localhost:8000/docs  |

## Key Features

- 🐾 **Animal Management** — species, subtypes, patient conditions
- 💊 **Drug Suitability Checking** — rule-based + AI-assisted
- 📋 **Prescription Tracking** — status workflow
- ⚠️ **Risk Assessment** — species, age, organ, pregnancy rules
- 🤖 **AI Explanations** — natural language risk summaries
