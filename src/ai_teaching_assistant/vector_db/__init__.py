"""
Vector database and embedding system for AI Teaching Assistant.

This module provides:
- Vector database management using Chroma
- Embedding generation using sentence-transformers
- Similarity search with configurable parameters
- Batch processing for large document collections
- Model versioning and management
"""

from .batch_processor import BatchProcessor
from .embedding_manager import EmbeddingManager
from .models import (
    BatchProcessingConfig,
    EmbeddingModel,
    SearchConfig,
    SearchResult,
    VectorDocument,
)
from .similarity_search import SimilaritySearcher
from .vector_store import VectorStore

__all__ = [
    "EmbeddingManager",
    "VectorStore",
    "SimilaritySearcher",
    "BatchProcessor",
    "EmbeddingModel",
    "VectorDocument",
    "SearchResult",
    "SearchConfig",
    "BatchProcessingConfig",
]
