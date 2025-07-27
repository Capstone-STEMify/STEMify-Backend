"""
Advanced similarity search with hybrid search capabilities.
"""

import asyncio
import logging
import time
from typing import Dict, List, Optional, Tuple

from ..core.config import get_settings
from ..core.exceptions import AIAssistantError
from .embedding_manager import EmbeddingManager
from .models import SearchConfig, SearchResult, VectorDocument
from .vector_store import VectorStore

logger = logging.getLogger(__name__)


class SimilaritySearchError(AIAssistantError):
    """Raised when similarity search operations fail."""

    pass


class SimilaritySearcher:
    """
    Advanced similarity search with hybrid search capabilities.

    Features:
    - Dense vector similarity search
    - Sparse keyword search (BM25-like)
    - Hybrid search combining both approaches
    - Re-ranking for improved relevance
    - Query expansion and preprocessing
    """

    def __init__(self, vector_store: VectorStore):
        self.settings = get_settings()
        self.vector_store = vector_store
        self.embedding_manager = vector_store.embedding_manager

    async def dense_search(
        self, query: str, config: Optional[SearchConfig] = None
    ) -> List[SearchResult]:
        """Perform dense vector similarity search."""
        try:
            config = config or SearchConfig()

            # Use vector store's search method
            results = await self.vector_store.search(query, config)

            logger.debug(f"Dense search returned {len(results)} results")
            return results

        except Exception as e:
            logger.error(f"Dense search failed: {e}")
            raise SimilaritySearchError(f"Dense search failed: {e}")

    async def sparse_search(
        self, query: str, config: Optional[SearchConfig] = None
    ) -> List[SearchResult]:
        """
        Perform sparse keyword search (simplified BM25-like).
        Note: This is a basic implementation. For production, consider using
        Elasticsearch or similar for proper BM25 scoring.
        """
        try:
            config = config or SearchConfig()

            # Get all documents (this is inefficient for large collections)
            # In production, you'd use a proper text search engine
            all_results = await self.vector_store.search(
                query,
                SearchConfig(
                    top_k=1000,  # Get more documents for keyword filtering
                    similarity_threshold=0.0,
                    metadata_filters=config.metadata_filters,
                ),
            )

            # Simple keyword matching and scoring
            query_terms = set(query.lower().split())
            scored_results = []

            for result in all_results:
                content_terms = set(result.document.content.lower().split())

                # Calculate simple overlap score
                overlap = len(query_terms.intersection(content_terms))
                if overlap > 0:
                    # Simple BM25-like scoring
                    score = overlap / len(query_terms)

                    # Update similarity score with keyword score
                    result.similarity_score = score
                    scored_results.append(result)

            # Sort by keyword score
            scored_results.sort(key=lambda x: x.similarity_score, reverse=True)

            # Apply top_k limit
            scored_results = scored_results[: config.top_k]

            # Update ranks
            for i, result in enumerate(scored_results):
                result.rank = i + 1

            logger.debug(f"Sparse search returned {len(scored_results)} results")
            return scored_results

        except Exception as e:
            logger.error(f"Sparse search failed: {e}")
            raise SimilaritySearchError(f"Sparse search failed: {e}")

    async def hybrid_search(
        self,
        query: str,
        config: Optional[SearchConfig] = None,
        dense_weight: float = 0.7,
        sparse_weight: float = 0.3,
    ) -> List[SearchResult]:
        """
        Perform hybrid search combining dense and sparse results.

        Args:
            query: Search query
            config: Search configuration
            dense_weight: Weight for dense search results (0.0 to 1.0)
            sparse_weight: Weight for sparse search results (0.0 to 1.0)
        """
        try:
            config = config or SearchConfig()

            # Normalize weights
            total_weight = dense_weight + sparse_weight
            if total_weight > 0:
                dense_weight /= total_weight
                sparse_weight /= total_weight
            else:
                dense_weight = 0.7
                sparse_weight = 0.3

            # Perform both searches concurrently
            dense_task = asyncio.create_task(self.dense_search(query, config))
            sparse_task = asyncio.create_task(self.sparse_search(query, config))

            dense_results, sparse_results = await asyncio.gather(
                dense_task, sparse_task
            )

            # Combine results using weighted scoring
            combined_scores = {}

            # Add dense results
            for result in dense_results:
                doc_id = result.document.id
                combined_scores[doc_id] = {
                    "document": result.document,
                    "dense_score": result.similarity_score,
                    "sparse_score": 0.0,
                    "distance": result.distance,
                }

            # Add sparse results
            for result in sparse_results:
                doc_id = result.document.id
                if doc_id in combined_scores:
                    combined_scores[doc_id]["sparse_score"] = result.similarity_score
                else:
                    combined_scores[doc_id] = {
                        "document": result.document,
                        "dense_score": 0.0,
                        "sparse_score": result.similarity_score,
                        "distance": result.distance,
                    }

            # Calculate hybrid scores
            hybrid_results = []
            for doc_id, scores in combined_scores.items():
                hybrid_score = (
                    dense_weight * scores["dense_score"]
                    + sparse_weight * scores["sparse_score"]
                )

                # Filter by threshold
                if hybrid_score >= config.similarity_threshold:
                    result = SearchResult(
                        document=scores["document"],
                        similarity_score=hybrid_score,
                        distance=scores["distance"],
                        rank=0,  # Will be set after sorting
                    )
                    hybrid_results.append(result)

            # Sort by hybrid score
            hybrid_results.sort(key=lambda x: x.similarity_score, reverse=True)

            # Apply top_k limit
            hybrid_results = hybrid_results[: config.top_k]

            # Update ranks
            for i, result in enumerate(hybrid_results):
                result.rank = i + 1

            logger.debug(f"Hybrid search returned {len(hybrid_results)} results")
            return hybrid_results

        except Exception as e:
            logger.error(f"Hybrid search failed: {e}")
            raise SimilaritySearchError(f"Hybrid search failed: {e}")

    async def search_with_reranking(
        self,
        query: str,
        config: Optional[SearchConfig] = None,
        rerank_model: Optional[str] = None,
    ) -> List[SearchResult]:
        """
        Perform search with re-ranking for improved relevance.
        Note: This is a placeholder for cross-encoder re-ranking.
        """
        try:
            config = config or SearchConfig()

            if not config.rerank:
                # If re-ranking is disabled, use regular search
                return await self.dense_search(query, config)

            # Get more results for re-ranking
            initial_config = SearchConfig(
                top_k=config.rerank_top_k,
                similarity_threshold=0.0,  # Lower threshold for initial retrieval
                metadata_filters=config.metadata_filters,
                rerank=False,  # Disable re-ranking for initial search
            )

            initial_results = await self.dense_search(query, initial_config)

            if not initial_results:
                return []

            # Simple re-ranking based on query-document similarity
            # In production, you'd use a cross-encoder model here
            reranked_results = await self._simple_rerank(query, initial_results)

            # Apply final top_k and threshold
            final_results = []
            for result in reranked_results:
                if (
                    result.similarity_score >= config.similarity_threshold
                    and len(final_results) < config.top_k
                ):
                    result.rank = len(final_results) + 1
                    final_results.append(result)

            logger.debug(f"Re-ranking returned {len(final_results)} results")
            return final_results

        except Exception as e:
            logger.error(f"Search with re-ranking failed: {e}")
            raise SimilaritySearchError(f"Search with re-ranking failed: {e}")

    async def _simple_rerank(
        self, query: str, results: List[SearchResult]
    ) -> List[SearchResult]:
        """Simple re-ranking based on content similarity."""
        try:
            # Extract documents for re-ranking
            documents = [result.document.content for result in results]

            # Generate embeddings for query and documents
            all_texts = [query] + documents
            embeddings = await self.embedding_manager.generate_embeddings(all_texts)

            query_embedding = embeddings[0]
            doc_embeddings = embeddings[1:]

            # Calculate similarities
            import numpy as np

            query_vec = np.array(query_embedding)

            reranked_results = []
            for i, (result, doc_embedding) in enumerate(zip(results, doc_embeddings)):
                doc_vec = np.array(doc_embedding)

                # Cosine similarity
                similarity = np.dot(query_vec, doc_vec) / (
                    np.linalg.norm(query_vec) * np.linalg.norm(doc_vec)
                )

                # Update similarity score
                result.similarity_score = float(similarity)
                reranked_results.append(result)

            # Sort by new similarity scores
            reranked_results.sort(key=lambda x: x.similarity_score, reverse=True)

            return reranked_results

        except Exception as e:
            logger.error(f"Simple re-ranking failed: {e}")
            return results  # Return original results if re-ranking fails

    async def search_similar_documents(
        self, document: VectorDocument, config: Optional[SearchConfig] = None
    ) -> List[SearchResult]:
        """Find documents similar to a given document."""
        try:
            # Use document content as query
            return await self.dense_search(document.content, config)

        except Exception as e:
            logger.error(f"Similar document search failed: {e}")
            raise SimilaritySearchError(f"Similar document search failed: {e}")

    async def multi_query_search(
        self,
        queries: List[str],
        config: Optional[SearchConfig] = None,
        aggregation_method: str = "max",  # max, mean, sum
    ) -> List[SearchResult]:
        """
        Perform search with multiple queries and aggregate results.

        Args:
            queries: List of search queries
            config: Search configuration
            aggregation_method: How to aggregate scores (max, mean, sum)
        """
        try:
            config = config or SearchConfig()

            # Perform searches for all queries concurrently
            search_tasks = [
                asyncio.create_task(self.dense_search(query, config))
                for query in queries
            ]

            all_results = await asyncio.gather(*search_tasks)

            # Aggregate results
            aggregated_scores = {}

            for results in all_results:
                for result in results:
                    doc_id = result.document.id

                    if doc_id not in aggregated_scores:
                        aggregated_scores[doc_id] = {
                            "document": result.document,
                            "scores": [],
                            "distance": result.distance,
                        }

                    aggregated_scores[doc_id]["scores"].append(result.similarity_score)

            # Calculate final scores
            final_results = []
            for doc_id, data in aggregated_scores.items():
                scores = data["scores"]

                if aggregation_method == "max":
                    final_score = max(scores)
                elif aggregation_method == "mean":
                    final_score = sum(scores) / len(scores)
                elif aggregation_method == "sum":
                    final_score = sum(scores)
                else:
                    final_score = max(scores)  # Default to max

                if final_score >= config.similarity_threshold:
                    result = SearchResult(
                        document=data["document"],
                        similarity_score=final_score,
                        distance=data["distance"],
                        rank=0,  # Will be set after sorting
                    )
                    final_results.append(result)

            # Sort and limit results
            final_results.sort(key=lambda x: x.similarity_score, reverse=True)
            final_results = final_results[: config.top_k]

            # Update ranks
            for i, result in enumerate(final_results):
                result.rank = i + 1

            logger.debug(f"Multi-query search returned {len(final_results)} results")
            return final_results

        except Exception as e:
            logger.error(f"Multi-query search failed: {e}")
            raise SimilaritySearchError(f"Multi-query search failed: {e}")

    async def get_search_suggestions(
        self, partial_query: str, max_suggestions: int = 5
    ) -> List[str]:
        """
        Get search suggestions based on partial query.
        This is a simple implementation - in production you'd use a proper
        suggestion system.
        """
        try:
            # Simple approach: find documents containing the partial query
            # and extract common phrases
            config = SearchConfig(top_k=20, similarity_threshold=0.1)

            results = await self.dense_search(partial_query, config)

            # Extract potential suggestions from document content
            suggestions = set()
            partial_lower = partial_query.lower()

            for result in results:
                content = result.document.content.lower()
                words = content.split()

                # Find phrases containing the partial query
                for i, word in enumerate(words):
                    if partial_lower in word:
                        # Extract surrounding context
                        start = max(0, i - 2)
                        end = min(len(words), i + 3)
                        phrase = " ".join(words[start:end])

                        if len(phrase.split()) <= 5:  # Limit phrase length
                            suggestions.add(phrase)

                        if len(suggestions) >= max_suggestions * 2:
                            break

                if len(suggestions) >= max_suggestions * 2:
                    break

            # Return top suggestions
            return list(suggestions)[:max_suggestions]

        except Exception as e:
            logger.error(f"Failed to get search suggestions: {e}")
            return []
