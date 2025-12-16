import asyncio
import logging
from typing import Optional

import asyncpg

logger = logging.getLogger(__name__)

_pool: Optional[asyncpg.Pool] = None
_pool_lock = asyncio.Lock()


async def get_pool(dsn: str) -> asyncpg.Pool:
    global _pool

    if _pool:
        return _pool

    async with _pool_lock:
        if _pool:
            return _pool

        try:
            _pool = await asyncpg.create_pool(dsn=dsn, min_size=1, max_size=5)
            logger.info("[Postgres] Connection pool created")
        except Exception as e:
            logger.error(f"[Postgres] Failed to create pool: {e}")
            raise

    return _pool

