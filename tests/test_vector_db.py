"""
Tests for vector database and embedding system.
"""

import asyncio
import shutil
import tempfile
from unittest.mock import AsyncMock, MagicMock, patch

import pytest

from src.ai_teaching_assistant.vector_db import (
    BatchProcessingConfig,
    BatchProcessor,
    EmbeddingManager,
    EmbeddingModel,
    SearchConfig,
    SimilaritySearcher,
    VectorDocument,
    VectorStore,
    VectorStoreConfig,
)
from src.ai_teaching_assistant.vector_db.models import EmbeddingModelType


class TestEmbeddingManager:
    """Test embedding manager functionality."""

    @pytest.fixture
    async def embedding_manager(self):
        """Create embedding manager for testing."""
        manager = EmbeddingManager()
        yield manager
        await manager.cleanup()

    @pytest.mark.asyncio
    async def test_initialize_default_model(self, embedding_manager):
        """Test default model initialization."""
        with patch("sentence_transformers.SentenceTransformer") as mock_st:
            mock_model = MagicMock()
            mock_st.return_value = mock_model

            model_config = await embedding_manager.initialize_default_model()

            assert model_config.name == "all-MiniLM-L6-v2"
            assert model_config.model_type == EmbeddingModelType.SENTENCE_TRANSFORMERS
            assert model_config.dimension == 384

    @pytest.mark.asyncio
    async def test_generate_embeddings_single(self, embedding_manager):
        """Test single text embedding generation."""
        with patch("sentence_transformers.SentenceTransformer") as mock_st:
            mock_model = MagicMock()
            mock_model.encode.return_value = [[0.1, 0.2, 0.3]]
            mock_st.return_value = mock_model

            await embedding_manager.initialize_default_model()

            embedding = await embedding_manager.generate_embeddings("test text")

            assert embedding == [0.1, 0.2, 0.3]
            mock_model.encode.assert_called_once()

    @pytest.mark.asyncio
    async def test_generate_embeddings_batch(self, embedding_manager):
        """Test batch embedding generation."""
        with patch("sentence_transformers.SentenceTransformer") as mock_st:
            mock_model = MagicMock()
            mock_model.encode.return_value = [[0.1, 0.2, 0.3], [0.4, 0.5, 0.6]]
            mock_st.return_value = mock_model

            await embedding_manager.initialize_default_model()

            embeddings = await embedding_manager.generate_embeddings(["text1", "text2"])

            assert len(embeddings) == 2
            assert embeddings[0] == [0.1, 0.2, 0.3]
            assert embeddings[1] == [0.4, 0.5, 0.6]

    @pytest.mark.asyncio
    async def test_compute_similarity(self, embedding_manager):
        """Test similarity computation."""
        with patch("sentence_transformers.SentenceTransformer") as mock_st:
            mock_model = MagicMock()
            # Return normalized vectors for predictable similarity
            mock_model.encode.return_value = [[1.0, 0.0], [0.0, 1.0]]
            mock_st.return_value = mock_model

            await embedding_manager.initialize_default_model()

            similarity = await embedding_manager.compute_similarity("text1", "text2")

            # Orthogonal vectors should have 0 similarity
            assert abs(similarity - 0.0) < 0.01


class TestVectorStore:
    """Test vector store functionality."""

    @pytest.fixture
    async def temp_dir(self):
        """Create temporary directory for testing."""
        temp_dir = tempfile.mkdtemp()
        yield temp_dir
        shutil.rmtree(temp_dir)

    @pytest.fixture
    async def vector_store(self, temp_dir):
        """Create vector store for testing."""
        config = VectorStoreConfig(
            persist_directory=temp_dir, collection_name="test_collection"
        )
        store = VectorStore(config)
        yield store
        await store.cleanup()

    @pytest.mark.asyncio
    async def test_initialize(self, vector_store):
        """Test vector store initialization."""
        with patch("chromadb.PersistentClient") as mock_client:
            mock_collection = MagicMock()
            mock_client_instance = MagicMock()
            mock_client_instance.create_collection.return_value = mock_collection
            mock_client.return_value = mock_client_instance

            with patch.object(
                vector_store.embedding_manager, "initialize_default_model"
            ):
                await vector_store.initialize()

                assert vector_store._initialized
                mock_client.assert_called_once()

    @pytest.mark.asyncio
    async def test_add_document(self, vector_store):
        """Test adding a single document."""
        document = VectorDocument(
            content="Test document content", metadata={"topic": "test"}, course_id=1
        )

        with patch.object(vector_store, "add_documents") as mock_add_docs:
            mock_add_docs.return_value = MagicMock(successful=1, failed=0)

            await vector_store.add_document(document)

            mock_add_docs.assert_called_once_with([document])

    @pytest.mark.asyncio
    async def test_search(self, vector_store):
        """Test document search."""
        with patch.object(vector_store, "initialize"):
            with patch.object(
                vector_store.embedding_manager, "generate_embeddings"
            ) as mock_embed:
                mock_embed.return_value = [0.1, 0.2, 0.3]

                mock_collection = MagicMock()
                mock_collection.query.return_value = {
                    "ids": [["doc1"]],
                    "documents": [["Test content"]],
                    "metadatas": [[{"topic": "test"}]],
                    "distances": [[0.1]],
                }
                vector_store._collection = mock_collection
                vector_store._initialized = True

                results = await vector_store.search("test query")

                assert len(results) == 1
                assert results[0].document.content == "Test content"
                assert results[0].similarity_score > 0.8  # 1.0 - 0.1 = 0.9


class TestSimilaritySearcher:
    """Test similarity searcher functionality."""

    @pytest.fixture
    async def similarity_searcher(self):
        """Create similarity searcher for testing."""
        mock_vector_store = MagicMock()
        searcher = SimilaritySearcher(mock_vector_store)
        return searcher

    @pytest.mark.asyncio
    async def test_dense_search(self, similarity_searcher):
        """Test dense vector search."""
        mock_results = [MagicMock()]
        similarity_searcher.vector_store.search = AsyncMock(return_value=mock_results)

        results = await similarity_searcher.dense_search("test query")

        assert results == mock_results
        similarity_searcher.vector_store.search.assert_called_once()

    @pytest.mark.asyncio
    async def test_hybrid_search(self, similarity_searcher):
        """Test hybrid search combining dense and sparse."""
        # Mock dense and sparse search results
        dense_result = MagicMock()
        dense_result.document.id = "doc1"
        dense_result.similarity_score = 0.8
        dense_result.distance = 0.2

        sparse_result = MagicMock()
        sparse_result.document.id = "doc1"
        sparse_result.similarity_score = 0.6
        sparse_result.distance = 0.4

        with patch.object(similarity_searcher, "dense_search") as mock_dense:
            with patch.object(similarity_searcher, "sparse_search") as mock_sparse:
                mock_dense.return_value = [dense_result]
                mock_sparse.return_value = [sparse_result]

                results = await similarity_searcher.hybrid_search("test query")

                assert len(results) == 1
                # Hybrid score should be weighted combination
                expected_score = 0.7 * 0.8 + 0.3 * 0.6  # 0.56 + 0.18 = 0.74
                assert abs(results[0].similarity_score - expected_score) < 0.01


class TestBatchProcessor:
    """Test batch processor functionality."""

    @pytest.fixture
    async def batch_processor(self):
        """Create batch processor for testing."""
        mock_vector_store = MagicMock()
        processor = BatchProcessor(mock_vector_store)
        return processor

    @pytest.mark.asyncio
    async def test_process_documents(self, batch_processor):
        """Test batch document processing."""
        documents = [VectorDocument(content=f"Document {i}") for i in range(5)]

        # Mock successful batch processing
        mock_result = MagicMock()
        mock_result.successful = 5
        mock_result.failed = 0
        mock_result.errors = []

        batch_processor.vector_store.add_documents = AsyncMock(return_value=mock_result)

        config = BatchProcessingConfig(batch_size=2)
        result = await batch_processor.process_documents(documents, config)

        assert result.total_processed == 5
        assert result.successful == 15  # 3 batches * 5 successful each
        assert result.failed == 0

    @pytest.mark.asyncio
    async def test_process_documents_with_failures(self, batch_processor):
        """Test batch processing with some failures."""
        documents = [VectorDocument(content=f"Document {i}") for i in range(3)]

        # Mock mixed results
        mock_result = MagicMock()
        mock_result.successful = 2
        mock_result.failed = 1
        mock_result.errors = ["Error processing document"]

        batch_processor.vector_store.add_documents = AsyncMock(return_value=mock_result)

        result = await batch_processor.process_documents(documents)

        assert result.total_processed == 3
        assert result.successful == 2
        assert result.failed == 1
        assert len(result.errors) == 1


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


class TestSearchConfig:
    """Test search configuration model."""

    def test_default_config(self):
        """Test default configuration."""
        config = SearchConfig()

        assert config.top_k == 10
        assert config.similarity_threshold == 0.0
        assert config.include_metadata is True
        assert config.rerank is False

    def test_config_validation(self):
        """Test configuration validation."""
        # top_k should not exceed rerank_top_k
        with pytest.raises(ValueError):
            SearchConfig(top_k=100, rerank_top_k=50)

    def test_metadata_filters(self):
        """Test metadata filters."""
        config = SearchConfig(metadata_filters={"course_id": 1, "topic": "math"})

        assert config.metadata_filters["course_id"] == 1
        assert config.metadata_filters["topic"] == "math"


if __name__ == "__main__":
    pytest.main([__file__])
