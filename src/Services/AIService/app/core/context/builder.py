"""
Orchestrates Gather → Select → Structure → Compress to produce context bundles.
"""

from typing import Optional, Dict, Any
import logging

from app.core.context.gather import ContextGatherer
from app.core.context.selector import ContextSelector
from app.core.context.structurer import ContextStructurer
from app.core.context.compressor import ContextCompressor
from app.core.context.models import ContextBundle
from app.infrastructure.config.settings import settings

logger = logging.getLogger(__name__)


class JITContextBuilder:
    """
    Just-in-time context builder with token budget awareness.
    """

    def __init__(
        self,
        gatherer: ContextGatherer,
        selector: ContextSelector,
        structurer: ContextStructurer,
        compressor: ContextCompressor,
        token_budget: Optional[int] = None,
    ):
        self.gatherer = gatherer
        self.selector = selector
        self.structurer = structurer
        self.compressor = compressor
        self.token_budget = token_budget or settings.CONTEXT_MAX_TOKENS

    async def build(
        self,
        query: str,
        user_id: Optional[str] = None,
        top_k: int = 10,
    ) -> ContextBundle:
        """
        Build structured context within token budget.
        """
        candidates = await self.gatherer.gather(query=query, user_id=user_id, top_k=top_k)
        selected = self.selector.select(candidates)
        structured = self.structurer.structure(selected)
        compressed = self.compressor.compress(structured)

        total_tokens = self._estimate_tokens(compressed)

        notes = None
        if total_tokens > self.token_budget:
            notes = f"Context truncated to meet budget ({total_tokens} > {self.token_budget})."

        bundle = ContextBundle(
            items=[item for section in compressed.values() for item in section],
            total_tokens=total_tokens,
            token_budget=self.token_budget,
            notes=notes,
        )
        return bundle

    def _estimate_tokens(self, compressed: Dict[str, Any]) -> int:

        chars = 0
        for items in compressed.values():
            for item in items:
                chars += len(item.content)
        return chars // 4

