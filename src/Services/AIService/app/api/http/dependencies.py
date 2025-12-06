"""
Shared dependencies for HTTP API
Dependency injection for services
"""

from functools import lru_cache
from typing import Optional

from app.core.llm.client import LLMClient
from app.core.llm.providers.openai_provider import OpenAIProvider
from app.core.rag.ingestion_pipeline import IngestionPipeline
from app.core.rag.document_processor import DocumentProcessor
from app.core.embedding.pipeline import EmbeddingPipeline
from app.core.graph.builder import GraphBuilder
from app.core.graph.client import GraphClient
from app.core.graph.monitor import GraphMonitor
from app.core.vector_store.client import VectorStoreClient
from app.features.content_generation.service import ContentGenerationService
from app.features.recommendations.service import RecommendationsService
from app.features.microbit_explain_error.service import MicrobitExplainErrorService
from app.infrastructure.config.settings import settings
from app.infrastructure.data.grpc_lesson_repository import GrpcLessonRepository
from app.infrastructure.data.mock_lesson_repository import MockLessonRepository
from app.infrastructure.data.grpc_classroom_repository import GrpcClassroomRepository
from app.infrastructure.data.mock_classroom_repository import MockClassroomRepository
from app.core.data.lesson_repository import LessonRepository
from app.core.data.classroom_repository import ClassroomRepository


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
    """
    Priority: DeepSeek 
    """
    import logging
    logger = logging.getLogger(__name__)
    
    # Check DeepSeek
    use_deepseek = (
        settings.DEEPSEEK_API_KEY is not None 
        and settings.DEEPSEEK_API_KEY.strip() != ""
    )
    
    if use_deepseek:
        api_key = settings.DEEPSEEK_API_KEY
        base_url = settings.DEEPSEEK_BASE_URL
        model = settings.DEEPSEEK_MODEL
        logger.info(
            "Using DeepSeek provider",
            extra={"base_url": base_url, "model": model}
        )
    else:
        # Fallback to OpenAI
        use_openai = (
            settings.OPENAI_API_KEY is not None 
            and settings.OPENAI_API_KEY.strip() != ""
        )
        
        if use_openai:
            api_key = settings.OPENAI_API_KEY
            base_url = settings.OPENAI_BASE_URL
            model = settings.LLM_MODEL
            logger.info(
                "Using OpenAI provider",
                extra={"base_url": base_url, "model": model}
            )
        else:
            logger.warning("No LLM API key configured. LLM features will be unavailable.")
            api_key = None
            base_url = None
            model = None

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


@lru_cache(maxsize=1)
def get_ingestion_pipeline() -> Optional[IngestionPipeline]:
    """
    Provide ingestion pipeline for RAG-based analysis.
    Returns None if RAG features are disabled or unavailable.
    """
    try:
        document_processor = DocumentProcessor()
        embedding_pipeline = EmbeddingPipeline()
        graph_client = GraphClient()
        monitor = GraphMonitor(
            log_level=settings.GRAPH_MONITOR_LOG_LEVEL,
            enable_detection=settings.GRAPH_CONFLICT_DETECTION,
        )
        graph_builder = GraphBuilder(graph_client, monitor)
        vector_store = VectorStoreClient()
        
        return IngestionPipeline(
            document_processor=document_processor,
            embedding_pipeline=embedding_pipeline,
            graph_builder=graph_builder,
            vector_store=vector_store,
            graph_client=graph_client,
        )
    except Exception as e:
        # RAG is optional
        import logging
        logger = logging.getLogger(__name__)
        logger.warning(f"Failed to initialize ingestion pipeline: {e}. Continuing without RAG.")
        return None


@lru_cache(maxsize=1)
def get_classroom_repository() -> ClassroomRepository:
    """Provide classroom repository implementation."""
    if settings.CLASSROOM_GRPC_ENDPOINT:
        # GrpcClassroomRepository uses fallback internally, so we pass None
        # The repository will use its own fallback mechanism
        return GrpcClassroomRepository(
            endpoint=settings.CLASSROOM_GRPC_ENDPOINT,
            fallback=None,  # Will use internal fallback to mock data
            use_tls=settings.CLASSROOM_GRPC_USE_TLS,
            cert_path=settings.CLASSROOM_GRPC_CERT_PATH,
            authority_override=settings.CLASSROOM_GRPC_OVERRIDE_AUTHORITY,
        )
    return MockClassroomRepository()


@lru_cache(maxsize=1)
def get_recommendations_service() -> RecommendationsService:
    """Dependency for recommendations service."""
    ingestion_pipeline = get_ingestion_pipeline()
    classroom_repository = get_classroom_repository()
    return RecommendationsService(
        llm_client=get_llm_client(),
        classroom_repository=classroom_repository,
        ingestion_pipeline=ingestion_pipeline,
    )

@lru_cache(maxsize=1)
def get_microbit_explain_error_service() -> MicrobitExplainErrorService:
    """Dependency for microbit explain error service."""
    return MicrobitExplainErrorService(
        llm_client=get_llm_client(),
    )