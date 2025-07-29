"""Custom exceptions and error handlers."""

from datetime import datetime
from typing import Any, Dict, Optional

from fastapi import HTTPException, Request, status
from fastapi.exceptions import RequestValidationError
from fastapi.responses import JSONResponse
from starlette.exceptions import HTTPException as StarletteHTTPException

from ..models.responses import ErrorResponse, ResponseStatus
from .logging import get_correlation_id, get_logger

logger = get_logger(__name__)


class AIAssistantException(Exception):
    """Base exception for AI Assistant errors."""

    def __init__(
        self,
        message: str,
        error_code: str = "AI_ASSISTANT_ERROR",
        details: Optional[Dict[str, Any]] = None,
        status_code: int = status.HTTP_500_INTERNAL_SERVER_ERROR,
    ):
        self.message = message
        self.error_code = error_code
        self.details = details or {}
        self.status_code = status_code
        super().__init__(message)


AIAssistantError = AIAssistantException


class AuthenticationError(AIAssistantException):
    """Authentication related errors."""

    def __init__(
        self,
        message: str = "Authentication failed",
        details: Optional[Dict[str, Any]] = None,
    ):
        super().__init__(
            message=message,
            error_code="AUTHENTICATION_ERROR",
            details=details,
            status_code=status.HTTP_401_UNAUTHORIZED,
        )


class AuthorizationError(AIAssistantException):
    """Authorization related errors."""

    def __init__(
        self,
        message: str = "Insufficient permissions",
        details: Optional[Dict[str, Any]] = None,
    ):
        super().__init__(
            message=message,
            error_code="AUTHORIZATION_ERROR",
            details=details,
            status_code=status.HTTP_403_FORBIDDEN,
        )


class ValidationError(AIAssistantException):
    """Validation related errors."""

    def __init__(self, message: str, details: Optional[Dict[str, Any]] = None):
        super().__init__(
            message=message,
            error_code="VALIDATION_ERROR",
            details=details,
            status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
        )


class ModelInferenceError(AIAssistantException):
    """Model inference related errors."""

    def __init__(
        self,
        message: str = "Model inference failed",
        details: Optional[Dict[str, Any]] = None,
    ):
        super().__init__(
            message=message,
            error_code="MODEL_INFERENCE_ERROR",
            details=details,
            status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
        )


class RetrievalError(AIAssistantException):
    """Document retrieval related errors."""

    def __init__(
        self,
        message: str = "Document retrieval failed",
        details: Optional[Dict[str, Any]] = None,
    ):
        super().__init__(
            message=message,
            error_code="RETRIEVAL_ERROR",
            details=details,
            status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
        )


class ContentSafetyError(AIAssistantException):
    """Content safety related errors."""

    def __init__(
        self,
        message: str = "Content violates safety policies",
        details: Optional[Dict[str, Any]] = None,
    ):
        super().__init__(
            message=message,
            error_code="CONTENT_SAFETY_ERROR",
            details=details,
            status_code=status.HTTP_400_BAD_REQUEST,
        )


class ExternalServiceError(AIAssistantException):
    """External service integration errors."""

    def __init__(
        self,
        message: str = "External service error",
        details: Optional[Dict[str, Any]] = None,
    ):
        super().__init__(
            message=message,
            error_code="EXTERNAL_SERVICE_ERROR",
            details=details,
            status_code=status.HTTP_503_SERVICE_UNAVAILABLE,
        )


def create_error_response(
    error_code: str,
    message: str,
    details: Optional[Dict[str, Any]] = None,
    status_code: int = status.HTTP_500_INTERNAL_SERVER_ERROR,
) -> JSONResponse:
    """Create a standardized error response."""

    error_response = ErrorResponse(
        status=ResponseStatus.ERROR,
        error_code=error_code,
        message=message,
        details=details,
        timestamp=datetime.utcnow().isoformat(),
        correlation_id=get_correlation_id(),
    )

    # Convert to dict and ensure JSON serializable
    response_data = error_response.model_dump()
    
    # Ensure timestamp is string
    if isinstance(response_data.get('timestamp'), datetime):
        response_data['timestamp'] = response_data['timestamp'].isoformat()

    return JSONResponse(status_code=status_code, content=response_data)


async def ai_assistant_exception_handler(
    request: Request, exc: AIAssistantException
) -> JSONResponse:
    """Handler for custom AI Assistant exceptions."""

    logger.error(
        "AI Assistant exception",
        error_code=exc.error_code,
        message=exc.message,
        details=exc.details,
        path=request.url.path,
        method=request.method,
    )

    return create_error_response(
        error_code=exc.error_code,
        message=exc.message,
        details=exc.details,
        status_code=exc.status_code,
    )


async def http_exception_handler(request: Request, exc: HTTPException) -> JSONResponse:
    """Handler for FastAPI HTTP exceptions."""

    logger.warning(
        "HTTP exception",
        status_code=exc.status_code,
        detail=exc.detail,
        path=request.url.path,
        method=request.method,
    )

    return create_error_response(
        error_code="HTTP_ERROR", message=str(exc.detail), status_code=exc.status_code
    )


async def validation_exception_handler(
    request: Request, exc: RequestValidationError
) -> JSONResponse:
    """Handler for request validation errors."""

    logger.warning(
        "Validation error",
        errors=exc.errors(),
        path=request.url.path,
        method=request.method,
    )

    # Format validation errors
    error_details = {
        "validation_errors": [
            {
                "field": ".".join(str(loc) for loc in error["loc"]),
                "message": error["msg"],
                "type": error["type"],
            }
            for error in exc.errors()
        ]
    }

    return create_error_response(
        error_code="VALIDATION_ERROR",
        message="Request validation failed",
        details=error_details,
        status_code=status.HTTP_422_UNPROCESSABLE_ENTITY,
    )


async def general_exception_handler(request: Request, exc: Exception) -> JSONResponse:
    """Handler for unexpected exceptions."""

    logger.error(
        "Unexpected exception",
        error=str(exc),
        error_type=type(exc).__name__,
        path=request.url.path,
        method=request.method,
        exc_info=True,
    )

    return create_error_response(
        error_code="INTERNAL_SERVER_ERROR",
        message="An unexpected error occurred. Please try again later.",
        details={"error_type": type(exc).__name__}
        if logger.isEnabledFor(10)
        else None,  # DEBUG level
        status_code=status.HTTP_500_INTERNAL_SERVER_ERROR,
    )
