"""
Basic tests for vector database models and configuration.
"""

import os
import sys
import time
from datetime import datetime
from unittest.mock import MagicMock

import pytest

sys.path.insert(
    0,
    os.path.join(
        os.path.dirname(__file__), "..", "src", "ai_teaching_assistant", "vector_db"
    ),
)

from models import (
    BatchProcessingConfig,
    BatchProcessingResult,
    EmbeddingModel,
    EmbeddingModelType,
    EmbeddingStats,
    SearchConfig,
    SearchResult,
    VectorDocument,
    VectorStoreConfig,
)


class TestEmbeddingModel:
    """Test embedding model configuration."""

    def test_create_embedding_model(self):
        """Test creating an embedding model."""
        model = EmbeddingModel(
            name="test-model",
            model_type=EmbeddingModelType.SENTENCE_TRANSFORMERS,
            model_path="sentence-transformers/test-model",
            dimension=384,
        )

        assert model.name == "test-model"
        assert model.model_type == EmbeddingModelType.SENTENCE_TRANSFORMERS
        assert model.dimension == 384
        assert model.max_sequence_length == 512  # default
        assert model.is_active is True
        assert model.id is not None

    def test_validate_name(self):
        """Test name validation."""
        with pytest.raises(ValueError):
            EmbeddingModel(
                name="",
                model_type=EmbeddingModelType.SENTENCE_TRANSFORMERS,
                model_path="test",
                dimension=384,
            )

        with pytest.raises(ValueError):
            EmbeddingModel(
                name="   ",
                model_type=EmbeddingModelType.SENTENCE_TRANSFORMERS,
                model_path="test",
                dimension=384,
            )


class TestVectorDocument:
    """Test vector document model."""

    def test_create_document(self):
        """Test document creation."""
        doc = VectorDocument(
            content="Test content", metadata={"topic": "test"}, course_id=1, lesson_id=2
        )

        assert doc.content == "Test content"
        assert doc.metadata["topic"] == "test"
        assert doc.course_id == 1
        assert doc.lesson_id == 2
        assert doc.id is not None
        assert isinstance(doc.created_at, datetime)
        assert isinstance(doc.updated_at, datetime)

    def test_update_metadata(self):
        """Test metadata update."""
        doc = VectorDocument(content="Test")
        original_updated_at = doc.updated_at

        # Small delay to ensure timestamp difference
        import time

        time.sleep(0.01)

        doc.update_metadata(new_field="value")

        assert doc.metadata["new_field"] == "value"
        assert doc.updated_at > original_updated_at

    def test_validate_content(self):
        """Test content validation."""
        with pytest.raises(ValueError):
            VectorDocument(content="")

        with pytest.raises(ValueError):
            VectorDocument(content="   ")

    def test_document_with_embedding(self):
        """Test document with embedding."""
        embedding = [0.1, 0.2, 0.3]
        doc = VectorDocument(content="Test content", embedding=embedding)

        assert doc.embedding == embedding


class TestSearchResult:
    """Test search result model."""

    def test_create_search_result(self):
        """Test creating a search result."""
        doc = VectorDocument(content="Test content")
        result = SearchResult(
            document=doc, similarity_score=0.85, distance=0.15, rank=1
        )

        assert result.document == doc
        assert result.similarity_score == 0.85
        assert result.distance == 0.15
        assert result.rank == 1

    def test_similarity_score_validation(self):
        """Test similarity score validation."""
        doc = VectorDocument(content="Test")

        # Valid scores
        SearchResult(document=doc, similarity_score=0.0, distance=0.0, rank=1)
        SearchResult(document=doc, similarity_score=1.0, distance=0.0, rank=1)
        SearchResult(document=doc, similarity_score=0.5, distance=0.0, rank=1)

        # Invalid scores should raise validation error
        with pytest.raises(ValueError):
            SearchResult(document=doc, similarity_score=-0.1, distance=0.0, rank=1)

        with pytest.raises(ValueError):
            SearchResult(document=doc, similarity_score=1.1, distance=0.0, rank=1)


class TestSearchConfig:
    """Test search configuration model."""

    def test_default_config(self):
        """Test default configuration."""
        config = SearchConfig()

        assert config.top_k == 10
        assert config.similarity_threshold == 0.0
        assert config.include_metadata is True
        assert config.rerank is False
        assert config.rerank_top_k == 50
        assert config.metadata_filters == {}

    def test_config_validation(self):
        """Test configuration validation."""
        # Valid configuration
        SearchConfig(top_k=5, rerank_top_k=10)

        # top_k should not exceed rerank_top_k
        with pytest.raises(ValueError):
            SearchConfig(top_k=100, rerank_top_k=50)

    def test_metadata_filters(self):
        """Test metadata filters."""
        config = SearchConfig(metadata_filters={"course_id": 1, "topic": "math"})

        assert config.metadata_filters["course_id"] == 1
        assert config.metadata_filters["topic"] == "math"


class TestBatchProcessingConfig:
    """Test batch processing configuration."""

    def test_default_config(self):
        """Test default configuration."""
        config = BatchProcessingConfig()

        assert config.batch_size == 100
        assert config.max_workers == 4
        assert config.chunk_overlap == 50
        assert config.enable_progress_tracking is True
        assert config.save_intermediate_results is False

    def test_config_validation(self):
        """Test configuration validation."""
        # Valid configuration
        BatchProcessingConfig(batch_size=200, chunk_overlap=50)

        # chunk_overlap should be less than batch_size
        with pytest.raises(ValueError):
            BatchProcessingConfig(batch_size=100, chunk_overlap=100)

        with pytest.raises(ValueError):
            BatchProcessingConfig(batch_size=100, chunk_overlap=150)


class TestVectorStoreConfig:
    """Test vector store configuration."""

    def test_default_config(self):
        """Test default configuration."""
        config = VectorStoreConfig()

        assert config.collection_name == "ai_teaching_assistant"
        assert config.persist_directory == "./chroma_db"
        assert config.distance_function == "cosine"
        assert config.max_batch_size == 1000
        assert config.enable_persistence is True

    def test_collection_name_validation(self):
        """Test collection name validation."""
        # Valid names
        VectorStoreConfig(collection_name="test_collection")
        VectorStoreConfig(collection_name="test-collection")
        VectorStoreConfig(collection_name="test123")

        # Invalid names
        with pytest.raises(ValueError):
            VectorStoreConfig(collection_name="")

        with pytest.raises(ValueError):
            VectorStoreConfig(collection_name="   ")


class TestEmbeddingStats:
    """Test embedding statistics model."""

    def test_default_stats(self):
        """Test default statistics."""
        stats = EmbeddingStats()

        assert stats.total_documents == 0
        assert stats.total_embeddings == 0
        assert stats.average_embedding_time == 0.0
        assert stats.model_version == "1.0.0"
        assert stats.dimension == 384
        assert isinstance(stats.last_updated, datetime)


class TestBatchProcessingResult:
    """Test batch processing result model."""

    def test_create_result(self):
        """Test creating a batch processing result."""
        import time

        start_time = time.time()

        result = BatchProcessingResult(
            total_processed=100,
            successful=95,
            failed=5,
            processing_time=10.5,
            started_at=start_time,
        )

        assert result.total_processed == 100
        assert result.successful == 95
        assert result.failed == 5
        assert result.processing_time == 10.5
        assert result.success_rate == 95.0
        assert result.errors == []
        assert result.batch_id is not None

    def test_success_rate_calculation(self):
        """Test success rate calculation."""
        result = BatchProcessingResult(
            total_processed=100,
            successful=80,
            failed=20,
            processing_time=5.0,
            started_at=time.time(),
        )

        assert result.success_rate == 80.0

        # Test zero division
        result_zero = BatchProcessingResult(
            total_processed=0,
            successful=0,
            failed=0,
            processing_time=0.0,
            started_at=time.time(),
        )

        assert result_zero.success_rate == 0.0

    def test_with_errors(self):
        """Test result with errors."""
        errors = ["Error 1", "Error 2"]
        result = BatchProcessingResult(
            total_processed=10,
            successful=8,
            failed=2,
            processing_time=2.0,
            errors=errors,
            started_at=time.time(),
        )

        assert result.errors == errors
        assert len(result.errors) == 2


if __name__ == "__main__":
    pytest.main([__file__])
