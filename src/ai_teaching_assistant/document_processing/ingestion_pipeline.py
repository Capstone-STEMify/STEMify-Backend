"""
Document ingestion pipeline with incremental processing support.
"""

import asyncio
import hashlib
import json
import logging
from datetime import datetime
from pathlib import Path
from typing import AsyncGenerator, Dict, List, Optional, Set, Union

from .document_processor import DocumentProcessor
from .models import (
    DocumentFormat,
    IncrementalUpdate,
    ProcessedDocument,
    ProcessingResult,
    TextChunk,
)
from .text_chunker import ChunkingConfig, HierarchicalTextChunker

logger = logging.getLogger(__name__)


class DocumentIngestionPipeline:
    """
    Comprehensive document ingestion pipeline with incremental processing.

    Features:
    - Batch and single document processing
    - Incremental updates for real-time content changes
    - Processing queue management
    - Error handling and retry logic
    - Progress tracking and monitoring
    - Content deduplication
    - Processing statistics and metrics
    """

    def __init__(
        self,
        chunking_config: Optional[ChunkingConfig] = None,
        max_concurrent_processing: int = 5,
        enable_incremental: bool = True,
    ):
        self.document_processor = DocumentProcessor()
        self.text_chunker = HierarchicalTextChunker(chunking_config)
        self.max_concurrent_processing = max_concurrent_processing
        self.enable_incremental = enable_incremental

        # Processing state
        self._processing_queue: asyncio.Queue = asyncio.Queue()
        self._processed_documents: Dict[str, ProcessedDocument] = {}
        self._document_hashes: Dict[str, str] = {}
        self._processing_stats = {
            "total_processed": 0,
            "total_chunks": 0,
            "processing_errors": 0,
            "last_processing_time": None,
        }

        # Incremental processing
        self._incremental_updates: List[IncrementalUpdate] = []
        self._change_tracking: Dict[str, datetime] = {}

    async def process_single_document(
        self,
        file_path: Union[str, Path],
        document_id: Optional[str] = None,
        metadata_override: Optional[Dict] = None,
        force_reprocess: bool = False,
    ) -> ProcessingResult:
        """
        Process a single document through the complete pipeline.

        Args:
            file_path: Path to the document file
            document_id: Optional custom document ID
            metadata_override: Optional metadata overrides
            force_reprocess: Force reprocessing even if document hasn't changed

        Returns:
            ProcessingResult with document and chunks
        """
        start_time = datetime.utcnow()
        file_path = Path(file_path)

        try:
            # Generate document ID if not provided
            if document_id is None:
                document_id = self._generate_document_id(file_path)

            # Check if document needs processing
            if not force_reprocess and await self._should_skip_processing(
                file_path, document_id
            ):
                logger.info(
                    f"Skipping processing for unchanged document: {document_id}"
                )
                existing_doc = self._processed_documents.get(document_id)
                if existing_doc:
                    return ProcessingResult(
                        success=True,
                        document=existing_doc,
                        chunks=await self._get_existing_chunks(document_id),
                        processing_time=0.0,
                    )

            # Process document
            processing_result = await self.document_processor.process_document(
                file_path=file_path,
                document_id=document_id,
                metadata_override=metadata_override,
            )

            if not processing_result.success:
                self._processing_stats["processing_errors"] += 1
                return processing_result

            # Chunk document
            chunks = await self.text_chunker.chunk_document(processing_result.document)

            # Update processing result with chunks
            processing_result.chunks = chunks
            processing_result.total_chunks = len(chunks)
            processing_result.chunking_quality = self._calculate_chunking_quality(
                chunks
            )

            # Store processed document and update tracking
            self._processed_documents[document_id] = processing_result.document
            self._document_hashes[document_id] = await self._calculate_file_hash(
                file_path
            )
            self._change_tracking[document_id] = datetime.utcnow()

            # Update statistics
            self._processing_stats["total_processed"] += 1
            self._processing_stats["total_chunks"] += len(chunks)
            self._processing_stats["last_processing_time"] = datetime.utcnow()

            processing_time = (datetime.utcnow() - start_time).total_seconds()
            processing_result.processing_time = processing_time

            logger.info(
                f"Successfully processed document {document_id}: "
                f"{len(chunks)} chunks in {processing_time:.2f}s"
            )

            return processing_result

        except Exception as e:
            logger.error(f"Error in document processing pipeline: {e}")
            self._processing_stats["processing_errors"] += 1

            return ProcessingResult(
                success=False,
                error_message=str(e),
                error_type=type(e).__name__,
                processing_time=(datetime.utcnow() - start_time).total_seconds(),
            )

    async def process_content_string(
        self,
        content: str,
        doc_format: DocumentFormat,
        document_id: str,
        metadata_override: Optional[Dict] = None,
    ) -> ProcessingResult:
        """
        Process content directly from string.

        Args:
            content: Raw content string
            doc_format: Format of the content
            document_id: Document identifier
            metadata_override: Optional metadata overrides

        Returns:
            ProcessingResult with document and chunks
        """
        start_time = datetime.utcnow()

        try:
            # Process content
            processing_result = await self.document_processor.process_content_string(
                content=content,
                doc_format=doc_format,
                document_id=document_id,
                metadata_override=metadata_override,
            )

            if not processing_result.success:
                return processing_result

            # Chunk document
            chunks = await self.text_chunker.chunk_document(processing_result.document)

            # Update processing result
            processing_result.chunks = chunks
            processing_result.total_chunks = len(chunks)
            processing_result.chunking_quality = self._calculate_chunking_quality(
                chunks
            )

            # Store processed document
            self._processed_documents[document_id] = processing_result.document
            self._change_tracking[document_id] = datetime.utcnow()

            # Update statistics
            self._processing_stats["total_processed"] += 1
            self._processing_stats["total_chunks"] += len(chunks)

            processing_time = (datetime.utcnow() - start_time).total_seconds()
            processing_result.processing_time = processing_time

            return processing_result

        except Exception as e:
            logger.error(f"Error processing content string: {e}")
            return ProcessingResult(
                success=False,
                error_message=str(e),
                error_type=type(e).__name__,
                processing_time=(datetime.utcnow() - start_time).total_seconds(),
            )

    async def process_batch(
        self,
        file_paths: List[Union[str, Path]],
        metadata_overrides: Optional[Dict[str, Dict]] = None,
        max_concurrent: Optional[int] = None,
    ) -> AsyncGenerator[ProcessingResult, None]:
        """
        Process multiple documents concurrently.

        Args:
            file_paths: List of file paths to process
            metadata_overrides: Optional metadata overrides per file
            max_concurrent: Override default concurrent processing limit

        Yields:
            ProcessingResult for each processed document
        """
        max_concurrent = max_concurrent or self.max_concurrent_processing
        semaphore = asyncio.Semaphore(max_concurrent)

        async def process_with_semaphore(
            file_path: Union[str, Path]
        ) -> ProcessingResult:
            async with semaphore:
                document_id = self._generate_document_id(Path(file_path))
                metadata_override = None
                if metadata_overrides and str(file_path) in metadata_overrides:
                    metadata_override = metadata_overrides[str(file_path)]

                return await self.process_single_document(
                    file_path=file_path,
                    document_id=document_id,
                    metadata_override=metadata_override,
                )

        # Create tasks for all files
        tasks = [process_with_semaphore(file_path) for file_path in file_paths]

        # Process and yield results as they complete
        for coro in asyncio.as_completed(tasks):
            result = await coro
            yield result

    async def process_directory(
        self,
        directory_path: Union[str, Path],
        recursive: bool = True,
        file_patterns: Optional[List[str]] = None,
        exclude_patterns: Optional[List[str]] = None,
    ) -> AsyncGenerator[ProcessingResult, None]:
        """
        Process all documents in a directory.

        Args:
            directory_path: Path to directory
            recursive: Process subdirectories recursively
            file_patterns: File patterns to include (e.g., ['*.pdf', '*.txt'])
            exclude_patterns: File patterns to exclude

        Yields:
            ProcessingResult for each processed document
        """
        directory_path = Path(directory_path)

        if not directory_path.exists() or not directory_path.is_dir():
            logger.error(f"Directory does not exist: {directory_path}")
            return

        # Find all files to process
        files_to_process = []

        if recursive:
            pattern = "**/*"
        else:
            pattern = "*"

        for file_path in directory_path.glob(pattern):
            if file_path.is_file():
                # Check file patterns
                if file_patterns:
                    if not any(file_path.match(pattern) for pattern in file_patterns):
                        continue

                # Check exclude patterns
                if exclude_patterns:
                    if any(file_path.match(pattern) for pattern in exclude_patterns):
                        continue

                # Check if format is supported
                if self.document_processor._detect_format(file_path):
                    files_to_process.append(file_path)

        logger.info(
            f"Found {len(files_to_process)} files to process in {directory_path}"
        )

        # Process files in batches
        async for result in self.process_batch(files_to_process):
            yield result

    async def handle_incremental_update(
        self, document_id: str, updated_content: str, update_type: str = "modify"
    ) -> Optional[ProcessingResult]:
        """
        Handle incremental document updates.

        Args:
            document_id: ID of document to update
            updated_content: New content
            update_type: Type of update ("add", "modify", "delete")

        Returns:
            ProcessingResult if processing was needed, None if skipped
        """
        if not self.enable_incremental:
            logger.warning("Incremental processing is disabled")
            return None

        try:
            # Check if document exists
            existing_doc = self._processed_documents.get(document_id)
            if not existing_doc and update_type != "add":
                logger.warning(
                    f"Document {document_id} not found for incremental update"
                )
                return None

            # Calculate content hash to check for changes
            content_hash = hashlib.md5(updated_content.encode()).hexdigest()
            existing_hash = self._document_hashes.get(document_id)

            if existing_hash == content_hash:
                logger.info(f"No changes detected for document {document_id}")
                return None

            # Process updated content
            result = await self.process_content_string(
                content=updated_content,
                doc_format=existing_doc.format if existing_doc else DocumentFormat.TEXT,
                document_id=document_id,
                metadata_override=existing_doc.metadata.dict()
                if existing_doc
                else None,
            )

            if result.success:
                # Track incremental update
                update = IncrementalUpdate(
                    document_id=document_id,
                    update_type=update_type,
                    affected_chunks=[chunk.id for chunk in result.chunks],
                    new_content=updated_content[:500] + "..."
                    if len(updated_content) > 500
                    else updated_content,
                    change_summary=f"Updated {len(result.chunks)} chunks",
                )
                self._incremental_updates.append(update)

                # Update hash
                self._document_hashes[document_id] = content_hash

                logger.info(f"Processed incremental update for document {document_id}")

            return result

        except Exception as e:
            logger.error(f"Error handling incremental update for {document_id}: {e}")
            return ProcessingResult(
                success=False, error_message=str(e), error_type=type(e).__name__
            )

    async def get_processing_statistics(self) -> Dict:
        """Get processing statistics and metrics."""
        return {
            **self._processing_stats,
            "documents_in_memory": len(self._processed_documents),
            "incremental_updates": len(self._incremental_updates),
            "average_chunks_per_document": (
                self._processing_stats["total_chunks"]
                / max(self._processing_stats["total_processed"], 1)
            ),
        }

    async def get_document_info(self, document_id: str) -> Optional[Dict]:
        """Get information about a processed document."""
        doc = self._processed_documents.get(document_id)
        if not doc:
            return None

        return {
            "document": doc.dict(),
            "last_updated": self._change_tracking.get(document_id),
            "content_hash": self._document_hashes.get(document_id),
            "chunk_count": len(await self._get_existing_chunks(document_id)),
        }

    async def clear_processed_documents(self, document_ids: Optional[List[str]] = None):
        """Clear processed documents from memory."""
        if document_ids:
            for doc_id in document_ids:
                self._processed_documents.pop(doc_id, None)
                self._document_hashes.pop(doc_id, None)
                self._change_tracking.pop(doc_id, None)
        else:
            self._processed_documents.clear()
            self._document_hashes.clear()
            self._change_tracking.clear()

        logger.info(
            f"Cleared {len(document_ids) if document_ids else 'all'} processed documents"
        )

    def _generate_document_id(self, file_path: Path) -> str:
        """Generate a unique document ID."""
        path_str = str(file_path.absolute())
        return hashlib.md5(path_str.encode()).hexdigest()

    async def _should_skip_processing(self, file_path: Path, document_id: str) -> bool:
        """Check if document processing should be skipped."""
        if document_id not in self._processed_documents:
            return False

        # Check if file has been modified
        try:
            current_hash = await self._calculate_file_hash(file_path)
            stored_hash = self._document_hashes.get(document_id)
            return current_hash == stored_hash
        except Exception:
            return False

    async def _calculate_file_hash(self, file_path: Path) -> str:
        """Calculate hash of file content."""
        try:
            with open(file_path, "rb") as f:
                content = f.read()
            return hashlib.md5(content).hexdigest()
        except Exception as e:
            logger.warning(f"Could not calculate hash for {file_path}: {e}")
            return ""

    async def _get_existing_chunks(self, document_id: str) -> List[TextChunk]:
        """Get existing chunks for a document (placeholder - would integrate with storage)."""
        # This would typically retrieve chunks from a database or vector store
        # For now, return empty list as this is just the processing pipeline
        return []

    def _calculate_chunking_quality(self, chunks: List[TextChunk]) -> float:
        """Calculate quality score for chunking results."""
        if not chunks:
            return 0.0

        # Calculate average importance score
        avg_importance = sum(chunk.importance_score for chunk in chunks) / len(chunks)

        # Check chunk size distribution
        chunk_sizes = [len(chunk.content) for chunk in chunks]
        avg_size = sum(chunk_sizes) / len(chunk_sizes)
        size_variance = sum((size - avg_size) ** 2 for size in chunk_sizes) / len(
            chunk_sizes
        )
        size_consistency = 1.0 / (1.0 + size_variance / (avg_size**2))

        # Check for STEM content preservation
        stem_preservation = sum(
            1
            for chunk in chunks
            if chunk.math_expressions or chunk.code_snippets or chunk.key_concepts
        ) / len(chunks)

        # Combine metrics
        quality_score = (
            avg_importance * 0.4 + size_consistency * 0.3 + stem_preservation * 0.3
        )

        return min(quality_score, 1.0)
