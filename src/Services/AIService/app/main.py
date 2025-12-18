"""
FastAPI application entry point for AI Service
"""

import logging
from app.api.http.routers import microbit_explain_error, microbit_analyze_project, events
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import JSONResponse

from app.api.http.routers import content_generation, recommendations, student, teacher, staff


logging.basicConfig(
       level=logging.INFO,
       format="%(asctime)s [%(name)s] %(levelname)s: %(message)s",
   )
app = FastAPI(
    title="STEMify AI Service",
    version="1.0.0",
    description="AI Service for STEMify platform",
)

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Health check endpoint
@app.get("/health")
async def health_check():
    """Health check endpoint for container orchestration."""
    return JSONResponse(content={"status": "healthy", "service": "ai-service"})

# HTTP routers
app.include_router(content_generation.router, prefix="/api/v1")
app.include_router(recommendations.router, prefix="/api/v1")
app.include_router(microbit_explain_error.router, prefix="/api/v1")
app.include_router(student.router)
app.include_router(teacher.router, prefix="/api/v1")
app.include_router(staff.router, prefix="/api/v1")
app.include_router(microbit_analyze_project.router, prefix="/api/v1")
app.include_router(events.router, prefix="/api/v1")