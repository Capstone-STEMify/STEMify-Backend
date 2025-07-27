"""Core package for business logic and AI components."""

from .auth import (
    JWTHandler,
    TokenData,
    get_current_user,
    get_optional_user,
    require_roles,
)
from .config import settings
from .exceptions import (
    AIAssistantException,
    AuthenticationError,
    AuthorizationError,
    ContentSafetyError,
    ExternalServiceError,
    ModelInferenceError,
    RetrievalError,
    ValidationError,
)
from .logging import configure_logging, get_logger

__all__ = [
    # Configuration
    "settings",
    # Logging
    "configure_logging",
    "get_logger",
    # Authentication
    "get_current_user",
    "get_optional_user",
    "require_roles",
    "TokenData",
    "JWTHandler",
    # Exceptions
    "AIAssistantException",
    "AuthenticationError",
    "AuthorizationError",
    "ValidationError",
    "ModelInferenceError",
    "RetrievalError",
    "ContentSafetyError",
    "ExternalServiceError",
]
