"""
Microbit Analyze Project API Router
HTTP endpoints for analyzing micro:bit projects
"""

import logging

from fastapi import APIRouter, Depends, HTTPException
from app.api.http.dependencies import get_microbit_analyze_project_service
from app.features.microbit_analyze_project.models import (
    MicrobitAnalyzeProjectRequest,
    MicrobitAnalyzeProjectResponse,
)
from app.features.microbit_analyze_project.service import MicrobitAnalyzeProjectService

router = APIRouter(prefix="/microbit", tags=["microbit"])
logger = logging.getLogger(__name__)


@router.post(
    "/analyze-project", 
    response_model=MicrobitAnalyzeProjectResponse, 
    summary="Analyze a micro:bit project"
)
async def analyze_microbit_project(
    body: MicrobitAnalyzeProjectRequest,
    service: MicrobitAnalyzeProjectService = Depends(get_microbit_analyze_project_service),
) -> MicrobitAnalyzeProjectResponse:
    """
    Analyze a micro:bit project and provide comprehensive feedback.
    
    This endpoint accepts a complete micro:bit project (including blocks, TypeScript, 
    and metadata) and returns detailed analysis, suggestions, and learning points.
    
    **Analysis Types:**
    - `comprehensive`: Full project analysis with all sections
    - `specific_question`: Answer specific question(s) about the project
    
    **Languages Supported:**
    - `vi`: Vietnamese
    - `en`: English
    
    **Example Request (Comprehensive):**
    ```json
    {
      "project_files": {
        "README.md": "",
        "main.blocks": "<xml>...</xml>",
        "main.ts": "basic.forever(function () { ... })",
        "pxt.json": {
          "name": "My Project",
          "dependencies": {"core": "*"}
        }
      },
      "language": "vi",
      "analysis_type": "comprehensive"
    }
    ```
    
    **Example Request (Multiple Questions):**
    ```json
    {
      "project_files": { ... },
      "question": [
        "Does this code use loops correctly?",
        "What improvements can be made to the timing?",
        "Is the LED display logic efficient?"
      ],
      "language": "en",
      "analysis_type": "specific_question"
    }
    ```
    
    **Response for Multiple Questions:**
    When multiple questions are provided, the response includes:
    - `analysis`: Combined text of all Q&A pairs
    - `answers`: Array of `QuestionAnswer` objects with individual question-answer pairs
    """
    try:
        return await service.analyze_project(body)
    except Exception as e:
        logger.error(f"Error analyzing micro:bit project: {e}", exc_info=True)
        raise HTTPException(
            status_code=500, 
            detail=f"Failed to analyze project: {str(e)}"
        )