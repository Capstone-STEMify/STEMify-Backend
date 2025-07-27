"""
Data models for vector database and embedding system.
"""

from datetime import datetime
from enum import Enum
from typing import Any, Dict, List, Optional, Union
from uuid import UUID, uuid4

from pydantic import BaseModel, Field, validator


class EmbeddingModelType(str, Enum):
    """Supported embedding model types."""

    SENTENCE_TRANSFORMERS = "sentence-transformers"
    OPENAI = "openai"
    HUGGINGFACE = "huggingface"


class EmbeddingModel(BaseModel):
    """Configuration for embedding models."""

    id: str = Field(default_factory=lambda: str(uuid4()))
    name: str
    model_type: EmbeddingModelType
    model_path: str
    dimension: int
    max_sequence_length: int = 512
    version: str = "1.0.0"
    created_at: datetime = Field(default_factory=datetime.utcnow)
    is_active: bool = True
    metadata: Dict[str, Any] = Field(default_factory=dict)

    @validator("name")
    def validate_name(cls, v):
        if not v or not v.strip():
            raise ValueError("Model name cannot be empty")
        return v.strip()


class VectorDocument(BaseModel):
    """Document with vector embedding and metadata."""

    id: str = Field(default_factory=lambda: str(uuid4()))
    content: str
    embedding: Optional[List[float]] = None
    metadata: Dict[str, Any] = Field(default_factory=dict)
    source: Optional[str] = None
    course_id: Optional[int] = None
    lesson_id: Optional[int] = None
    topic: Optional[str] = None
    difficulty_level: Optional[str] = None
    content_type: Optional[str] = None
    created_at: datetime = Field(default_factory=datetime.utcnow)
    updated_at: datetime = Field(default_factory=datetime.utcnow)

    @validator("content")
    def validate_content(cls, v):
        if not v or not v.strip():
            raise ValueError("Document content cannot be empty")
        return v.strip()

    def update_metadata(self, **kwargs):
        """Update document metadata."""
        self.metadata.update(kwargs)
        self.updated_at = datetime.utcnow()


class SearchResult(BaseModel):
    """Result from similarity search."""

    document: VectorDocument
    similarity_score: float = Field(ge=0.0, le=1.0)
    distance: float = Field(ge=0.0)
    rank: int = Field(ge=1)

    class Config:
        arbitrary_types_allowed = True


class SearchConfig(BaseModel):
    """Configuration for similarity search."""

    top_k: int = Field(default=10, ge=1, le=100)
    similarity_threshold: float = Field(default=0.0, ge=0.0, le=1.0)
    include_metadata: bool = True
    metadata_filters: Dict[str, Any] = Field(default_factory=dict)
    rerank: bool = False
    rerank_top_k: int = Field(default=50, ge=1, le=200)

    @validator("top_k")
    def validate_top_k(cls, v, values):
        rerank_top_k = values.get("rerank_top_k", 50)
        if v > rerank_top_k:
            raise ValueError("top_k cannot be greater than rerank_top_k")
        return v


class BatchProcessingConfig(BaseModel):
    """Configuration for batch processing."""

    batch_size: int = Field(default=100, ge=1, le=1000)
    max_workers: int = Field(default=4, ge=1, le=16)
    chunk_overlap: int = Field(default=50, ge=0)
    enable_progress_tracking: bool = True
    save_intermediate_results: bool = False
    intermediate_save_interval: int = Field(default=1000, ge=100)

    @validator("chunk_overlap")
    def validate_chunk_overlap(cls, v, values):
        batch_size = values.get("batch_size", 100)
        if v >= batch_size:
            raise ValueError("chunk_overlap must be less than batch_size")
        return v


class VectorStoreConfig(BaseModel):
    """Configuration for vector store."""

    collection_name: str = "ai_teaching_assistant"
    persist_directory: str = "./chroma_db"
    embedding_function: Optional[str] = None
    distance_function: str = "cosine"  # cosine, l2, ip
    max_batch_size: int = Field(default=1000, ge=1)
    enable_persistence: bool = True

    @validator("collection_name")
    def validate_collection_name(cls, v):
        if not v or not v.strip():
            raise ValueError("Collection name cannot be empty")
        # Ensure valid collection name for Chroma
        import re

        if not re.match(r"^[a-zA-Z0-9_-]+$", v):
            raise ValueError(
                "Collection name must contain only alphanumeric characters, underscores, and hyphens"
            )
        return v.strip()


class EmbeddingStats(BaseModel):
    """Statistics for embedding operations."""

    total_documents: int = 0
    total_embeddings: int = 0
    average_embedding_time: float = 0.0
    last_updated: datetime = Field(default_factory=datetime.utcnow)
    model_version: str = "1.0.0"
    dimension: int = 384


class BatchProcessingResult(BaseModel):
    """Result from batch processing operation."""

    total_processed: int
    successful: int
    failed: int
    processing_time: float
    errors: List[str] = Field(default_factory=list)
    batch_id: str = Field(default_factory=lambda: str(uuid4()))
    started_at: datetime
    completed_at: datetime = Field(default_factory=datetime.utcnow)

    @property
    def success_rate(self) -> float:
        """Calculate success rate as percentage."""
        if self.total_processed == 0:
            return 0.0
        return (self.successful / self.total_processed) * 100.0
