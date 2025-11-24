"""
Content Generation API Router
HTTP endpoints for AI content generation (lesson sections, etc.)
"""

from fastapi import APIRouter, Depends

from app.api.http.dependencies import get_content_generation_service
from app.features.content_generation.models import (
    LessonSectionRequest,
    LessonSectionResponse,
)
from app.features.content_generation.service import ContentGenerationService

router = APIRouter(prefix="/content", tags=["content-generation"])


@router.post(
    "/lesson-section/mock",
    response_model=LessonSectionResponse,
    summary="Generate a new lesson section from mock lesson data (DeepSeek)",
)
async def generate_mock_lesson_section(
    body: LessonSectionRequest,
    service: ContentGenerationService = Depends(get_content_generation_service),
) -> LessonSectionResponse:
    """
    Generate ONE new lesson section based on mock lesson data and existing sections.

    - Dùng mock data từ `get_mock_lec_sec_data`
    - Gọi DeepSeek (OpenAI-compatible) theo config trong settings
    - Trả về JSON cấu trúc: title, durationMinutes, description
    """
    return await service.generate_mock_lesson_section(body)