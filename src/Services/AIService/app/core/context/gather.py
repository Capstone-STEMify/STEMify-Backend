"""
Context Gatherer - GSSC
Collects candidate context from memory and retrieval.
"""

from typing import List, Dict, Any, Optional
import logging

from app.core.context.models import ContextItem
from app.core.memory.memory_manager import MemoryManager
from app.core.rag.hybrid_retriever import HybridRetriever

logger = logging.getLogger(__name__)


class ContextGatherer:
    """
    Gather context from memory layers and hybrid retriever.
    """

    def __init__(
        self,
        memory_manager: MemoryManager,
        hybrid_retriever: HybridRetriever,
    ):
        self.memory_manager = memory_manager
        self.hybrid_retriever = hybrid_retriever

    async def gather(
        self,
        query: str,
        user_id: Optional[str] = None,
        top_k: int = 10,
    ) -> List[ContextItem]:
        """
        Gather candidate context items.
        """
        candidates: List[ContextItem] = []

        # Memory search (multi-layer)
        try:
            mem_results = await self.memory_manager.retrieve_memories(
                query=query,
                memory_types=None,
                limit=top_k,
                user_id=user_id,
            )
            for layer, items in mem_results.items():
                for item in items:
                    candidates.append(
                        ContextItem(
                            content=item.get("content", ""),
                            score=item.get("relevance_score", 0.5),
                            source=f"memory:{layer}",
                            metadata=item.get("metadata", {}),
                        )
                    )
        except Exception as e:
            logger.warning(f"[ContextGatherer] Memory gather failed: {e}")

        # Retrieval (vector + graph hybrid)
        try:
            retrieval_results = await self.hybrid_retriever.retrieve(query, top_k=top_k)
            for doc in retrieval_results:
                candidates.append(
                    ContextItem(
                        content=doc.get("content", ""),
                        score=doc.get("score", 0.0),
                        source="retrieval",
                        metadata={k: v for k, v in doc.items() if k != "content"},
                    )
                )
        except Exception as e:
            logger.warning(f"[ContextGatherer] Retrieval gather failed: {e}")

        return candidates

