"""Custom middleware for the FastAPI application."""

import time
from typing import Callable

from fastapi import Request, Response
from starlette.middleware.base import BaseHTTPMiddleware, RequestResponseEndpoint

from .logging import (
    extract_correlation_id_from_request,
    get_correlation_id,
    get_logger,
    set_correlation_id,
)

logger = get_logger(__name__)


class LoggingMiddleware(BaseHTTPMiddleware):
    """Middleware for request/response logging with correlation IDs."""

    async def dispatch(
        self, request: Request, call_next: RequestResponseEndpoint
    ) -> Response:
        # Extract or generate correlation ID
        correlation_id = extract_correlation_id_from_request(request)
        set_correlation_id(correlation_id)

        # Start timing
        start_time = time.time()

        # Log incoming request
        logger.info(
            "Request started",
            method=request.method,
            url=str(request.url),
            path=request.url.path,
            query_params=dict(request.query_params),
            user_agent=request.headers.get("user-agent"),
            client_ip=request.client.host if request.client else None,
        )

        # Process request
        try:
            response = await call_next(request)

            # Calculate processing time
            process_time = time.time() - start_time

            # Log response
            logger.info(
                "Request completed",
                method=request.method,
                url=str(request.url),
                path=request.url.path,
                status_code=response.status_code,
                process_time_ms=round(process_time * 1000, 2),
            )

            # Add correlation ID to response headers
            response.headers["X-Correlation-ID"] = correlation_id

            return response

        except Exception as e:
            # Calculate processing time for errors too
            process_time = time.time() - start_time

            # Log error
            logger.error(
                "Request failed",
                method=request.method,
                url=str(request.url),
                path=request.url.path,
                error=str(e),
                error_type=type(e).__name__,
                process_time_ms=round(process_time * 1000, 2),
            )

            # Re-raise the exception
            raise


class SecurityHeadersMiddleware(BaseHTTPMiddleware):
    """Middleware to add security headers."""

    async def dispatch(
        self, request: Request, call_next: RequestResponseEndpoint
    ) -> Response:
        response = await call_next(request)

        # Add security headers
        response.headers["X-Content-Type-Options"] = "nosniff"
        response.headers["X-Frame-Options"] = "DENY"
        response.headers["X-XSS-Protection"] = "1; mode=block"
        response.headers["Referrer-Policy"] = "strict-origin-when-cross-origin"
        response.headers["Content-Security-Policy"] = (
            "default-src 'self'; "
            "script-src 'self' 'unsafe-inline'; "
            "style-src 'self' 'unsafe-inline'; "
            "img-src 'self' data: https:; "
            "font-src 'self' https:; "
            "connect-src 'self' https:; "
            "frame-ancestors 'none';"
        )

        return response


class RateLimitMiddleware(BaseHTTPMiddleware):
    """Basic rate limiting middleware (placeholder for Redis-based implementation)."""

    def __init__(self, app, calls_per_minute: int = 60):
        super().__init__(app)
        self.calls_per_minute = calls_per_minute
        # In production, this would use Redis for distributed rate limiting
        self.request_counts = {}

    async def dispatch(
        self, request: Request, call_next: RequestResponseEndpoint
    ) -> Response:
        # Get client identifier (IP or user ID from token)
        client_id = request.client.host if request.client else "unknown"

        # For authenticated requests, use user ID
        auth_header = request.headers.get("Authorization")
        if auth_header and auth_header.startswith("Bearer "):
            try:
                # This is a simplified version - in production you'd decode the JWT
                client_id = (
                    f"user_{auth_header[-10:]}"  # Use last 10 chars as identifier
                )
            except Exception:
                pass

        current_time = int(time.time() / 60)  # Current minute
        key = f"{client_id}:{current_time}"

        # Check rate limit (simplified in-memory version)
        current_count = self.request_counts.get(key, 0)
        if current_count >= self.calls_per_minute:
            logger.warning(
                "Rate limit exceeded",
                client_id=client_id,
                current_count=current_count,
                limit=self.calls_per_minute,
            )

            from fastapi import HTTPException, status

            raise HTTPException(
                status_code=status.HTTP_429_TOO_MANY_REQUESTS,
                detail="Rate limit exceeded. Please try again later.",
            )

        # Increment counter
        self.request_counts[key] = current_count + 1

        # Clean up old entries (keep only current and previous minute)
        keys_to_remove = [
            k
            for k in self.request_counts.keys()
            if int(k.split(":")[1]) < current_time - 1
        ]
        for k in keys_to_remove:
            del self.request_counts[k]

        return await call_next(request)
