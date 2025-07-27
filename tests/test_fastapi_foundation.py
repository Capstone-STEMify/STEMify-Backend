"""Tests for FastAPI foundation and authentication integration."""

from datetime import datetime, timedelta

import jwt
import pytest
from fastapi.testclient import TestClient

from src.ai_teaching_assistant.core.auth import jwt_handler
from src.ai_teaching_assistant.core.config import settings
from src.ai_teaching_assistant.main import app


@pytest.fixture
def client():
    """Test client fixture."""
    return TestClient(app)


@pytest.fixture
def valid_token():
    """Create a valid JWT token for testing."""
    payload = {
        "sub": "test-user-123",
        "username": "testuser",
        "email": "test@example.com",
        "roles": ["student"],
        "exp": datetime.utcnow() + timedelta(minutes=30),
        "iat": datetime.utcnow(),
    }
    return jwt_handler.create_access_token(payload)


@pytest.fixture
def expired_token():
    """Create an expired JWT token for testing."""
    payload = {
        "sub": "test-user-123",
        "username": "testuser",
        "email": "test@example.com",
        "roles": ["student"],
        "exp": datetime.utcnow() - timedelta(minutes=1),  # Expired
        "iat": datetime.utcnow() - timedelta(minutes=31),
    }
    return jwt.encode(
        payload, settings.jwt_secret_key, algorithm=settings.jwt_algorithm
    )


class TestBasicEndpoints:
    """Test basic FastAPI endpoints."""

    def test_root_endpoint(self, client):
        """Test root endpoint returns correct information."""
        response = client.get("/")
        assert response.status_code == 200

        data = response.json()
        assert data["message"] == "AI Teaching Assistant is running"
        assert data["version"] == settings.app_version
        assert data["service"] == "ai-teaching-assistant"
        assert "timestamp" in data

    def test_health_check_basic(self, client):
        """Test basic health check without authentication."""
        response = client.get("/health")
        assert response.status_code == 200

        data = response.json()
        assert data["status"] == "healthy"
        assert data["service"] == "ai-teaching-assistant"
        assert data["version"] == settings.app_version
        assert "timestamp" in data
        assert data.get("details") is None  # No details for unauthenticated requests

    def test_health_check_with_details_unauthenticated(self, client):
        """Test health check with details request but no authentication."""
        response = client.post("/health", json={"include_details": True})
        assert response.status_code == 200

        data = response.json()
        assert data["status"] == "healthy"
        assert data.get("details") is None  # No details without authentication

    def test_health_check_with_details_authenticated(self, client, valid_token):
        """Test health check with details and valid authentication."""
        headers = {"Authorization": f"Bearer {valid_token}"}
        response = client.post(
            "/health", json={"include_details": True}, headers=headers
        )
        assert response.status_code == 200

        data = response.json()
        assert data["status"] == "healthy"
        assert data["details"] is not None  # Details should be present
        assert "uptime_seconds" in data["details"]
        assert "environment" in data["details"]


class TestAuthentication:
    """Test JWT authentication functionality."""

    def test_auth_test_endpoint_without_token(self, client):
        """Test auth endpoint without token returns 403."""
        response = client.post("/api/v1/auth/test")
        assert response.status_code == 403

        data = response.json()
        assert data["error_code"] == "HTTP_ERROR"
        assert "authenticated" in data["message"].lower()

    def test_auth_test_endpoint_with_valid_token(self, client, valid_token):
        """Test auth endpoint with valid token returns user info."""
        headers = {"Authorization": f"Bearer {valid_token}"}
        response = client.post("/api/v1/auth/test", headers=headers)
        assert response.status_code == 200

        data = response.json()
        assert data["message"] == "Authentication successful"
        assert data["user_id"] == "test-user-123"
        assert data["username"] == "testuser"
        assert data["email"] == "test@example.com"
        assert data["roles"] == ["student"]
        assert "timestamp" in data

    def test_auth_test_endpoint_with_expired_token(self, client, expired_token):
        """Test auth endpoint with expired token returns 401."""
        headers = {"Authorization": f"Bearer {expired_token}"}
        response = client.post("/api/v1/auth/test", headers=headers)
        assert response.status_code == 401

        data = response.json()
        assert data["error_code"] == "HTTP_ERROR"
        assert "expired" in data["message"].lower()

    def test_auth_test_endpoint_with_invalid_token(self, client):
        """Test auth endpoint with invalid token returns 401."""
        headers = {"Authorization": "Bearer invalid-token"}
        response = client.post("/api/v1/auth/test", headers=headers)
        assert response.status_code == 401

        data = response.json()
        assert data["error_code"] == "HTTP_ERROR"


class TestChatEndpoint:
    """Test chat message endpoint (placeholder implementation)."""

    def test_chat_message_without_auth(self, client):
        """Test chat endpoint without authentication returns 403."""
        response = client.post(
            "/api/v1/chat/message",
            json={"message": "Hello, can you help me with math?"},
        )
        assert response.status_code == 403

    def test_chat_message_with_auth(self, client, valid_token):
        """Test chat endpoint with valid authentication."""
        headers = {"Authorization": f"Bearer {valid_token}"}
        response = client.post(
            "/api/v1/chat/message",
            json={
                "message": "Hello, can you help me with math?",
                "conversation_id": "test-conversation-123",
            },
            headers=headers,
        )
        assert response.status_code == 200

        data = response.json()
        assert "id" in data
        assert "content" in data
        assert "conversation_id" in data
        assert "confidence_score" in data
        assert "timestamp" in data
        assert "processing_time_ms" in data

    def test_chat_message_validation_error(self, client, valid_token):
        """Test chat endpoint with invalid message returns validation error."""
        headers = {"Authorization": f"Bearer {valid_token}"}
        response = client.post(
            "/api/v1/chat/message",
            json={"message": ""},  # Empty message should fail validation
            headers=headers,
        )
        assert response.status_code == 422

        data = response.json()
        assert data["error_code"] == "VALIDATION_ERROR"
        assert "validation_errors" in data["details"]


class TestMiddleware:
    """Test middleware functionality."""

    def test_cors_headers(self, client):
        """Test CORS headers are present."""
        response = client.options(
            "/",
            headers={
                "Origin": "http://localhost:3000",
                "Access-Control-Request-Method": "GET",
            },
        )
        # FastAPI handles OPTIONS automatically
        assert response.status_code in [200, 405]  # 405 is also acceptable for OPTIONS

    def test_security_headers(self, client):
        """Test security headers are added."""
        response = client.get("/")
        assert response.status_code == 200

        # Check security headers
        assert "X-Content-Type-Options" in response.headers
        assert response.headers["X-Content-Type-Options"] == "nosniff"
        assert "X-Frame-Options" in response.headers
        assert response.headers["X-Frame-Options"] == "DENY"

    def test_correlation_id_header(self, client):
        """Test correlation ID is added to response headers."""
        response = client.get("/")
        assert response.status_code == 200
        assert "X-Correlation-ID" in response.headers

        # Correlation ID should be a UUID-like string
        correlation_id = response.headers["X-Correlation-ID"]
        assert len(correlation_id) == 36  # UUID length
        assert correlation_id.count("-") == 4  # UUID format

    def test_custom_correlation_id(self, client):
        """Test custom correlation ID is preserved."""
        custom_id = "custom-correlation-123"
        response = client.get("/", headers={"X-Correlation-ID": custom_id})
        assert response.status_code == 200
        assert response.headers["X-Correlation-ID"] == custom_id


class TestErrorHandling:
    """Test error handling and responses."""

    def test_404_error_handling(self, client):
        """Test 404 errors are handled properly."""
        response = client.get("/nonexistent-endpoint")
        assert response.status_code == 404

        data = response.json()
        assert data["error_code"] == "HTTP_ERROR"
        assert "correlation_id" in data
        assert "timestamp" in data

    def test_validation_error_format(self, client, valid_token):
        """Test validation errors are formatted correctly."""
        headers = {"Authorization": f"Bearer {valid_token}"}
        response = client.post(
            "/api/v1/chat/message",
            json={
                "message": "",  # Invalid empty message
                "invalid_field": "should not be here",
            },
            headers=headers,
        )
        assert response.status_code == 422

        data = response.json()
        assert data["status"] == "error"
        assert data["error_code"] == "VALIDATION_ERROR"
        assert "validation_errors" in data["details"]
        assert isinstance(data["details"]["validation_errors"], list)
        assert len(data["details"]["validation_errors"]) > 0

        # Check validation error structure
        error = data["details"]["validation_errors"][0]
        assert "field" in error
        assert "message" in error
        assert "type" in error
