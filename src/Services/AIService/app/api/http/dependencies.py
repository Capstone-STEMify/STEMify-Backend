"""
Shared dependencies for HTTP API
Dependency injection for services
"""

from functools import lru_cache
from app.core.llm.client import LLMClient
from app.core.llm.providers.openai_provider import OpenAIProvider
from app.features.content_generation.service import ContentGenerationService
from app.infrastructure.config.settings import settings
from app.infrastructure.data.grpc_lesson_repository import GrpcLessonRepository
from app.infrastructure.data.mock_lesson_repository import MockLessonRepository
from app.core.data.lesson_repository import LessonRepository


@lru_cache(maxsize=1)
def get_lesson_repository() -> LessonRepository:
    """Provide lesson repository implementation."""
    if settings.RESOURCE_GRPC_ENDPOINT:
        return GrpcLessonRepository(
            endpoint=settings.RESOURCE_GRPC_ENDPOINT,
            fallback=MockLessonRepository(),
            use_tls=settings.RESOURCE_GRPC_USE_TLS,
            cert_path=settings.RESOURCE_GRPC_CERT_PATH,
            authority_override=settings.RESOURCE_GRPC_OVERRIDE_AUTHORITY,
        )
    return MockLessonRepository()


@lru_cache(maxsize=1)
def get_llm_client() -> LLMClient:
    """Provide configured LLM client for remote generation."""
    api_key = settings.DEEPSEEK_API_KEY or settings.OPENAI_API_KEY
    base_url = settings.DEEPSEEK_BASE_URL if settings.DEEPSEEK_API_KEY else settings.OPENAI_BASE_URL
    model = settings.DEEPSEEK_MODEL if settings.DEEPSEEK_API_KEY else settings.LLM_MODEL

    remote_provider = None
    if api_key:
        remote_provider = OpenAIProvider(
            model=model,
            api_key=api_key,
            base_url=base_url,
            temperature=settings.LLM_TEMPERATURE,
            max_tokens=settings.LLM_MAX_TOKENS,
        )

    return LLMClient(remote_provider=remote_provider)


@lru_cache(maxsize=1)
def get_content_generation_service() -> ContentGenerationService:
    """Dependency for content generation service."""
    return ContentGenerationService(
        lesson_repository=get_lesson_repository(),
        llm_client=get_llm_client(),
    )