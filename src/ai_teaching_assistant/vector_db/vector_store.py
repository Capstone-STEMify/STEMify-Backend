"""
Vector store implementation using Chroma for efficient similarity search.
"""

import asyncio
import logging
import os
import time
from typing import Dict, List, Optional, Union

import chromadb
from chromadb.config import Settings
from chromadb.utils import embedding_functions

from ..core.config import get_settings
from ..core.exceptions import AIAssistantError
from .embedding_manager import EmbeddingManager
from .models import (
    BatchProcessingResult,
    SearchConfig,
    SearchResult,
    VectorDocument,
    VectorStoreConfig,
)

logger = logging.getLogger(__name__)


class VectorStoreError(AIAssistantError):
    """Raised when vector store operations fail."""

    pass


class VectorStore:
    """
    Vector store using Chroma for efficient similarity search and storage.

    Features:
    - Persistent storage with Chroma
    - Metadata filtering capabilities
    - Batch operations for large datasets
    - Configurable similarity search
    - Automatic embedding generation
    """

    def __init__(self, config: Optional[VectorStoreConfig] = None):
        self.settings = get_settings()
        self.config = config or VectorStoreConfig()
        self.embedding_manager = EmbeddingManager()

        # Initialize Chroma client
        self._client = None
        self._collection = None
        self._initialized = False

    async def initialize(self) -> None:
        """Initialize the vector store."""
        try:
            if self._initialized:
                return

            logger.info("Initializing vector store...")

            # Create persist directory if it doesn't exist
            os.makedirs(self.config.persist_directory, exist_ok=True)

            # Initialize Chroma client
            if self.config.enable_persistence:
                self._client = chromadb.PersistentClient(
                    path=self.config.persist_directory,
                    settings=Settings(anonymized_telemetry=False, allow_reset=True),
                )
            else:
                self._client = chromadb.Client()

            # Initialize embedding manager
            await self.embedding_manager.initialize_default_model()

            # Get or create collection
            try:
                self._collection = self._client.get_collection(
                    name=self.config.collection_name
                )
                logger.info(
                    f"Loaded existing collection: {self.config.collection_name}"
                )
            except Exception:
                # Collection doesn't exist, create it
                self._collection = self._client.create_collection(
                    name=self.config.collection_name,
                    metadata={"hnsw:space": self.config.distance_function},
                )
                logger.info(f"Created new collection: {self.config.collection_name}")

            self._initialized = True
            logger.info("Vector store initialized successfully")

        except Exception as e:
            logger.error(f"Failed to initialize vector store: {e}")
            raise VectorStoreError(f"Failed to initialize vector store: {e}")

    async def add_document(self, document: VectorDocument) -> None:
        """Add a single document to the vector store."""
        await self.add_documents([document])

    async def add_documents(
        self, documents: List[VectorDocument]
    ) -> BatchProcessingResult:
        """Add multiple documents to the vector store."""
        try:
            if not self._initialized:
                await self.initialize()

            start_time = time.time()
            successful = 0
            failed = 0
            errors = []

            # Process documents in batches
            batch_size = min(self.config.max_batch_size, len(documents))

            for i in range(0, len(documents), batch_size):
                batch = documents[i : i + batch_size]

                try:
                    # Generate embeddings for documents that don't have them
                    texts_to_embed = []
                    docs_needing_embeddings = []

                    for doc in batch:
                        if doc.embedding is None:
                            texts_to_embed.append(doc.content)
                            docs_needing_embeddings.append(doc)

                    if texts_to_embed:
                        embeddings = await self.embedding_manager.generate_embeddings(
                            texts_to_embed, batch_size=32
                        )

                        # Assign embeddings to documents
                        for doc, embedding in zip(docs_needing_embeddings, embeddings):
                            doc.embedding = embedding

                    # Prepare data for Chroma
                    ids = [doc.id for doc in batch]
                    embeddings_list = [doc.embedding for doc in batch]
                    documents_list = [doc.content for doc in batch]
                    metadatas = []

                    for doc in batch:
                        metadata = doc.metadata.copy()
                        metadata.update(
                            {
                                "source": doc.source,
                                "course_id": doc.course_id,
                                "lesson_id": doc.lesson_id,
                                "topic": doc.topic,
                                "difficulty_level": doc.difficulty_level,
                                "content_type": doc.content_type,
                                "created_at": doc.created_at.isoformat(),
                                "updated_at": doc.updated_at.isoformat(),
                            }
                        )
                        # Remove None values
                        metadata = {k: v for k, v in metadata.items() if v is not None}
                        metadatas.append(metadata)

                    # Add to Chroma collection
                    self._collection.add(
                        ids=ids,
                        embeddings=embeddings_list,
                        documents=documents_list,
                        metadatas=metadatas,
                    )

                    successful += len(batch)
                    logger.debug(f"Added batch of {len(batch)} documents")

                except Exception as e:
                    failed += len(batch)
                    error_msg = f"Failed to add batch starting at index {i}: {e}"
                    errors.append(error_msg)
                    logger.error(error_msg)

            processing_time = time.time() - start_time

            result = BatchProcessingResult(
                total_processed=len(documents),
                successful=successful,
                failed=failed,
                processing_time=processing_time,
                errors=errors,
                started_at=start_time,
            )

            logger.info(
                f"Added {successful}/{len(documents)} documents in {processing_time:.2f}s"
            )

            return result

        except Exception as e:
            logger.error(f"Failed to add documents: {e}")
            raise VectorStoreError(f"Failed to add documents: {e}")

    async def search(
        self, query: str, config: Optional[SearchConfig] = None
    ) -> List[SearchResult]:
        """Search for similar documents."""
        try:
            if not self._initialized:
                await self.initialize()

            config = config or SearchConfig()

            # Generate query embedding
            query_embedding = await self.embedding_manager.generate_embeddings(query)

            # Prepare where clause for metadata filtering
            where_clause = None
            if config.metadata_filters:
                where_clause = {}
                for key, value in config.metadata_filters.items():
                    if isinstance(value, list):
                        where_clause[key] = {"$in": value}
                    else:
                        where_clause[key] = value

            # Perform search
            search_k = config.rerank_top_k if config.rerank else config.top_k

            results = self._collection.query(
                query_embeddings=[query_embedding],
                n_results=search_k,
                where=where_clause,
                include=["documents", "metadatas", "distances"],
            )

            # Process results
            search_results = []

            if results["ids"] and results["ids"][0]:
                for i, (doc_id, document, metadata, distance) in enumerate(
                    zip(
                        results["ids"][0],
                        results["documents"][0],
                        results["metadatas"][0],
                        results["distances"][0],
                    )
                ):
                    # Convert distance to similarity score
                    if self.config.distance_function == "cosine":
                        similarity_score = 1.0 - distance
                    elif self.config.distance_function == "l2":
                        similarity_score = 1.0 / (1.0 + distance)
                    else:  # inner product
                        similarity_score = max(0.0, distance)

                    # Filter by similarity threshold
                    if similarity_score < config.similarity_threshold:
                        continue

                    # Create VectorDocument from metadata
                    vector_doc = VectorDocument(
                        id=doc_id,
                        content=document,
                        metadata={
                            k: v
                            for k, v in metadata.items()
                            if k
                            not in [
                                "source",
                                "course_id",
                                "lesson_id",
                                "topic",
                                "difficulty_level",
                                "content_type",
                                "created_at",
                                "updated_at",
                            ]
                        },
                        source=metadata.get("source"),
                        course_id=metadata.get("course_id"),
                        lesson_id=metadata.get("lesson_id"),
                        topic=metadata.get("topic"),
                        difficulty_level=metadata.get("difficulty_level"),
                        content_type=metadata.get("content_type"),
                    )

                    search_result = SearchResult(
                        document=vector_doc,
                        similarity_score=similarity_score,
                        distance=distance,
                        rank=i + 1,
                    )

                    search_results.append(search_result)

            # Sort by similarity score (descending)
            search_results.sort(key=lambda x: x.similarity_score, reverse=True)

            # Apply final top_k limit
            search_results = search_results[: config.top_k]

            # Update ranks after filtering and sorting
            for i, result in enumerate(search_results):
                result.rank = i + 1

            logger.debug(f"Found {len(search_results)} results for query")
            return search_results

        except Exception as e:
            logger.error(f"Search failed: {e}")
            raise VectorStoreError(f"Search failed: {e}")

    async def get_document(self, document_id: str) -> Optional[VectorDocument]:
        """Get a document by ID."""
        try:
            if not self._initialized:
                await self.initialize()

            results = self._collection.get(
                ids=[document_id], include=["documents", "metadatas"]
            )

            if not results["ids"] or not results["ids"]:
                return None

            doc_id = results["ids"][0]
            document = results["documents"][0]
            metadata = results["metadatas"][0]

            return VectorDocument(
                id=doc_id,
                content=document,
                metadata={
                    k: v
                    for k, v in metadata.items()
                    if k
                    not in [
                        "source",
                        "course_id",
                        "lesson_id",
                        "topic",
                        "difficulty_level",
                        "content_type",
                        "created_at",
                        "updated_at",
                    ]
                },
                source=metadata.get("source"),
                course_id=metadata.get("course_id"),
                lesson_id=metadata.get("lesson_id"),
                topic=metadata.get("topic"),
                difficulty_level=metadata.get("difficulty_level"),
                content_type=metadata.get("content_type"),
            )

        except Exception as e:
            logger.error(f"Failed to get document {document_id}: {e}")
            raise VectorStoreError(f"Failed to get document {document_id}: {e}")

    async def update_document(self, document: VectorDocument) -> None:
        """Update an existing document."""
        try:
            if not self._initialized:
                await self.initialize()

            # Generate embedding if not provided
            if document.embedding is None:
                document.embedding = await self.embedding_manager.generate_embeddings(
                    document.content
                )

            # Prepare metadata
            metadata = document.metadata.copy()
            metadata.update(
                {
                    "source": document.source,
                    "course_id": document.course_id,
                    "lesson_id": document.lesson_id,
                    "topic": document.topic,
                    "difficulty_level": document.difficulty_level,
                    "content_type": document.content_type,
                    "created_at": document.created_at.isoformat(),
                    "updated_at": document.updated_at.isoformat(),
                }
            )
            # Remove None values
            metadata = {k: v for k, v in metadata.items() if v is not None}

            # Update in Chroma
            self._collection.update(
                ids=[document.id],
                embeddings=[document.embedding],
                documents=[document.content],
                metadatas=[metadata],
            )

            logger.debug(f"Updated document {document.id}")

        except Exception as e:
            logger.error(f"Failed to update document {document.id}: {e}")
            raise VectorStoreError(f"Failed to update document {document.id}: {e}")

    async def delete_document(self, document_id: str) -> None:
        """Delete a document by ID."""
        try:
            if not self._initialized:
                await self.initialize()

            self._collection.delete(ids=[document_id])
            logger.debug(f"Deleted document {document_id}")

        except Exception as e:
            logger.error(f"Failed to delete document {document_id}: {e}")
            raise VectorStoreError(f"Failed to delete document {document_id}: {e}")

    async def delete_documents(self, document_ids: List[str]) -> None:
        """Delete multiple documents by IDs."""
        try:
            if not self._initialized:
                await self.initialize()

            # Delete in batches
            batch_size = min(self.config.max_batch_size, len(document_ids))

            for i in range(0, len(document_ids), batch_size):
                batch = document_ids[i : i + batch_size]
                self._collection.delete(ids=batch)

            logger.info(f"Deleted {len(document_ids)} documents")

        except Exception as e:
            logger.error(f"Failed to delete documents: {e}")
            raise VectorStoreError(f"Failed to delete documents: {e}")

    async def get_collection_stats(self) -> Dict[str, Union[int, str]]:
        """Get statistics about the collection."""
        try:
            if not self._initialized:
                await self.initialize()

            count = self._collection.count()

            return {
                "collection_name": self.config.collection_name,
                "document_count": count,
                "distance_function": self.config.distance_function,
                "persist_directory": self.config.persist_directory,
            }

        except Exception as e:
            logger.error(f"Failed to get collection stats: {e}")
            raise VectorStoreError(f"Failed to get collection stats: {e}")

    async def clear_collection(self) -> None:
        """Clear all documents from the collection."""
        try:
            if not self._initialized:
                await self.initialize()

            # Get all document IDs
            results = self._collection.get(include=[])
            if results["ids"]:
                await self.delete_documents(results["ids"])

            logger.info("Cleared all documents from collection")

        except Exception as e:
            logger.error(f"Failed to clear collection: {e}")
            raise VectorStoreError(f"Failed to clear collection: {e}")

    async def cleanup(self) -> None:
        """Clean up resources."""
        logger.info("Cleaning up vector store")
        if self.embedding_manager:
            await self.embedding_manager.cleanup()
        self._initialized = False
