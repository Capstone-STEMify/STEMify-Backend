"""JWT authentication middleware and utilities."""

import time
from datetime import datetime, timedelta
from typing import Any, Dict, Optional

import jwt
from fastapi import Depends, HTTPException, Request, status
from fastapi.security import HTTPAuthorizationCredentials, HTTPBearer
from pydantic import BaseModel

from .config import settings
from .logging import get_logger

logger = get_logger(__name__)
security = HTTPBearer()


class TokenData(BaseModel):
    """Token data model."""

    user_id: str
    username: Optional[str] = None
    email: Optional[str] = None
    roles: list[str] = []
    exp: int
    iat: int


class JWTHandler:
    """JWT token handler for authentication."""

    def __init__(self):
        self.secret_key = settings.jwt_secret_key
        self.algorithm = settings.jwt_algorithm
        self.access_token_expire_minutes = settings.jwt_access_token_expire_minutes

    def create_access_token(self, data: Dict[str, Any]) -> str:
        """Create a new access token."""
        to_encode = data.copy()
        expire = datetime.utcnow() + timedelta(minutes=self.access_token_expire_minutes)
        to_encode.update({"exp": expire, "iat": datetime.utcnow()})

        encoded_jwt = jwt.encode(to_encode, self.secret_key, algorithm=self.algorithm)
        return encoded_jwt

    def verify_token(self, token: str) -> TokenData:
        """Verify and decode JWT token."""
        try:
            payload = jwt.decode(token, self.secret_key, algorithms=[self.algorithm])

            # Check if token is expired
            exp = payload.get("exp")
            if exp and datetime.utcfromtimestamp(exp) < datetime.utcnow():
                raise HTTPException(
                    status_code=status.HTTP_401_UNAUTHORIZED,
                    detail="Token has expired",
                    headers={"WWW-Authenticate": "Bearer"},
                )

            # Extract user data
            user_id = payload.get("sub")
            if not user_id:
                raise HTTPException(
                    status_code=status.HTTP_401_UNAUTHORIZED,
                    detail="Invalid token: missing user ID",
                    headers={"WWW-Authenticate": "Bearer"},
                )

            return TokenData(
                user_id=user_id,
                username=payload.get("username"),
                email=payload.get("email"),
                roles=payload.get("roles", []),
                exp=payload.get("exp", 0),
                iat=payload.get("iat", 0),
            )

        except jwt.ExpiredSignatureError:
            logger.warning("Token expired", token=token[:20] + "...")
            raise HTTPException(
                status_code=status.HTTP_401_UNAUTHORIZED,
                detail="Token has expired",
                headers={"WWW-Authenticate": "Bearer"},
            )
        except (jwt.ExpiredSignatureError, jwt.InvalidTokenError, jwt.DecodeError) as e:
            logger.warning("Invalid token", error=str(e), token=token[:20] + "...")
            raise HTTPException(
                status_code=status.HTTP_401_UNAUTHORIZED,
                detail="Could not validate credentials",
                headers={"WWW-Authenticate": "Bearer"},
            )


# Global JWT handler instance
jwt_handler = JWTHandler()


async def get_current_user(
    credentials: HTTPAuthorizationCredentials = Depends(security),
) -> TokenData:
    """Dependency to get current authenticated user."""
    token = credentials.credentials
    token_data = jwt_handler.verify_token(token)

    logger.info(
        "User authenticated",
        user_id=token_data.user_id,
        username=token_data.username,
        roles=token_data.roles,
    )

    return token_data


async def get_optional_user(request: Request) -> Optional[TokenData]:
    """Optional authentication - returns None if no valid token."""
    try:
        auth_header = request.headers.get("Authorization")
        if not auth_header or not auth_header.startswith("Bearer "):
            return None

        token = auth_header.split(" ")[1]
        return jwt_handler.verify_token(token)
    except Exception as e:
        logger.debug("Optional auth failed", error=str(e))
        return None


def require_roles(required_roles: list[str]):
    """Decorator to require specific roles."""

    def role_checker(current_user: TokenData = Depends(get_current_user)) -> TokenData:
        if not any(role in current_user.roles for role in required_roles):
            logger.warning(
                "Insufficient permissions",
                user_id=current_user.user_id,
                user_roles=current_user.roles,
                required_roles=required_roles,
            )
            raise HTTPException(
                status_code=status.HTTP_403_FORBIDDEN, detail="Insufficient permissions"
            )
        return current_user

    return role_checker
