"""
Shared dependencies for HTTP API
Dependency injection for services
"""

from functools import lru_cache

from app.features.content_generation.service import ContentGenerationService


@lru_cache(maxsize=1)
def get_content_generation_service() -> ContentGenerationService:
    """
    Dependency for content generation service.

    Để FastAPI inject qua Depends mà không tạo lại instance nhiều lần.
    """
    return ContentGenerationService()