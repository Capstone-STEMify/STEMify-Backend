"""Main FastAPI application entry point."""

import time
from datetime import datetime
from typing import Optional

from fastapi import Depends, FastAPI, HTTPException, status
from fastapi.exceptions import RequestValidationError
from fastapi.middleware.cors import CORSMiddleware
from starlette.exceptions import HTTPException as StarletteHTTPException

from .core.auth import TokenData, get_current_user, get_optional_user
from .core.config import settings
from .core.exceptions import (
    AIAssistantException,
    ai_assistant_exception_handler,
    general_exception_handler,
    http_exception_handler,
    validation_exception_handler,
)
from .core.logging import configure_logging, get_logger
from .core.middleware import (
    LoggingMiddleware,
    RateLimitMiddleware,
    SecurityHeadersMiddleware,
)
from .models.requests import ChatMessageRequest, HealthCheckRequest
from .models.responses import ChatMessageResponse, HealthCheckResponse

# Configure logging
configure_logging()
logger = get_logger(__name__)

# Create FastAPI application
app = FastAPI(
    title=settings.app_name,
    description="Intelligent educational support using advanced AI techniques including LLMs, RAG, and vector databases",
    version=settings.app_version,
    docs_url="/docs" if settings.debug else None,
    redoc_url="/redoc" if settings.debug else None,
    openapi_url="/openapi.json" if settings.debug else None,
)

# Add middleware (order matters!)
app.add_middleware(LoggingMiddleware)
app.add_middleware(SecurityHeadersMiddleware)
app.add_middleware(RateLimitMiddleware, calls_per_minute=60)

# Configure CORS
app.add_middleware(
    CORSMiddleware,
    allow_origins=settings.cors_origins,
    allow_credentials=settings.cors_allow_credentials,
    allow_methods=settings.cors_allow_methods,
    allow_headers=settings.cors_allow_headers,
)

# Add exception handlers
app.add_exception_handler(AIAssistantException, ai_assistant_exception_handler)
app.add_exception_handler(HTTPException, http_exception_handler)
app.add_exception_handler(StarletteHTTPException, http_exception_handler)
app.add_exception_handler(RequestValidationError, validation_exception_handler)
app.add_exception_handler(Exception, general_exception_handler)


@app.on_event("startup")
async def startup_event():
    """Application startup event."""
    logger.info(
        "Starting AI Teaching Assistant",
        version=settings.app_version,
        debug=settings.debug,
        host=settings.host,
        port=settings.port,
    )


@app.on_event("shutdown")
async def shutdown_event():
    """Application shutdown event."""
    logger.info("Shutting down AI Teaching Assistant")


@app.get("/", response_model=dict, tags=["Root"])
async def root():
    """Root endpoint providing basic service information."""
    return {
        "message": "AI Teaching Assistant is running",
        "version": settings.app_version,
        "service": "ai-teaching-assistant",
        "timestamp": datetime.utcnow().isoformat(),
        "docs_url": "/docs" if settings.debug else None,
    }


@app.get("/health", response_model=HealthCheckResponse, tags=["Health"])
async def health_check_get(
    include_details: bool = False,
    current_user: Optional[TokenData] = Depends(get_optional_user),
):
    """Health check endpoint (GET)."""
    return await _health_check_impl(include_details, current_user)


@app.post("/health", response_model=HealthCheckResponse, tags=["Health"])
async def health_check_post(
    request: HealthCheckRequest,
    current_user: Optional[TokenData] = Depends(get_optional_user),
):
    """Health check endpoint (POST)."""
    return await _health_check_impl(request.include_details, current_user)


async def _health_check_impl(include_details: bool, current_user: Optional[TokenData]):
    """Health check implementation."""
    start_time = time.time()

    # Basic health info
    health_info = HealthCheckResponse(
        status="healthy",
        service="ai-teaching-assistant",
        version=settings.app_version,
        timestamp=datetime.utcnow().isoformat(),
    )

    # Add detailed information if requested and user is authenticated
    if include_details and current_user:
        details = {
            "uptime_seconds": time.time() - start_time,
            "environment": "development" if settings.debug else "production",
            "cors_origins": settings.cors_origins,
            "jwt_algorithm": settings.jwt_algorithm,
        }

        # Add service status checks (placeholder for actual implementations)
        try:
            details.update(
                {
                    "database": "not_implemented",  # Will be implemented in task 3
                    "redis": "not_implemented",  # Will be implemented in task 3
                    "vector_db": "not_implemented",  # Will be implemented in task 6
                    "model": "not_implemented",  # Will be implemented in task 8
                }
            )
        except Exception as e:
            logger.warning("Health check details failed", error=str(e))
            details["error"] = "Some health checks failed"

        health_info.details = details

    logger.info("Health check completed", user_authenticated=current_user is not None)
    return health_info


@app.post("/api/v1/auth/test", response_model=dict, tags=["Authentication"])
async def test_auth(current_user: TokenData = Depends(get_current_user)):
    """
    Test endpoint for JWT authentication.

    This endpoint requires a valid JWT token and returns user information.
    """
    logger.info("Authentication test successful", user_id=current_user.user_id)

    return {
        "message": "Authentication successful",
        "user_id": current_user.user_id,
        "username": current_user.username,
        "email": current_user.email,
        "roles": current_user.roles,
        "token_expires": current_user.exp,
        "timestamp": datetime.utcnow().isoformat(),
    }


@app.post("/api/v1/chat/message", response_model=dict, tags=["Chat"])
async def chat_message(
    request: ChatMessageRequest, current_user: TokenData = Depends(get_current_user)
):
    """
    Process a chat message (placeholder implementation).

    This endpoint will be fully implemented in later tasks when the chat engine,
    RAG pipeline, and model manager are built.
    """
    start_time = time.time()

    logger.info(
        "Chat message received",
        user_id=current_user.user_id,
        message_length=len(request.message),
        conversation_id=request.conversation_id,
        message_type=request.message_type,
    )

    # Placeholder response - will be replaced with actual AI processing
    processing_time = int((time.time() - start_time) * 1000)

    return {
        "id": "placeholder-message-id",
        "content": f"Thank you for your message: '{request.message[:50]}...'. This is a placeholder response that will be replaced with actual AI processing in future tasks.",
        "conversation_id": request.conversation_id or "new-conversation-id",
        "confidence_score": 0.0,
        "sources": [],
        "suggestions": [
            "This is a placeholder implementation",
            "Actual AI processing will be implemented in later tasks",
        ],
        "timestamp": datetime.utcnow().isoformat(),
        "processing_time_ms": processing_time,
    }


if __name__ == "__main__":
    import uvicorn

    uvicorn.run(
        app,
        host=settings.host,
        port=settings.port,
        log_level=settings.log_level.lower(),
        reload=settings.debug,
    )
