"""
FastAPI application entry point for AI Service
"""

import logging
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware

from app.api.http.routers import content_generation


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

# HTTP routers
app.include_router(content_generation.router, prefix="/api/v1")