"""
Batch processor for handling large document collections efficiently.
"""

import asyncio
import logging
import time
from concurrent.futures import ThreadPoolExecutor
from typing import Callable, List, Optional

from ..core.config import get_settings
from ..core.exceptions import AIAssistantError
from .models import BatchProcessingConfig, BatchProcessingResult, VectorDocument
from .vector_store import VectorStore

logger = logging.getLogger(__name__)


class BatchProcessingError(AIAssistantError):
    """Raised when batch processing operations fail."""

    pass


class BatchProcessor:
    """
    Batch processor for efficient handling of large document collections.

    Features:
    - Concurrent processing with configurable workers
    - Progress tracking and monitoring
    - Error handling and recovery
    - Intermediate result saving
    - Memory-efficient processing
    """

    def __init__(self, vector_store: VectorStore):
        self.settings = get_settings()
        self.vector_store = vector_store
        self._executor = None

    async def process_documents(
        self,
        documents: List[VectorDocument],
        config: Optional[BatchProcessingConfig] = None,
        progress_callback: Optional[Callable[[int, int], None]] = None,
    ) -> BatchProcessingResult:
        """
        Process a large collection of documents in batches.

        Args:
            documents: List of documents to process
            config: Batch processing configuration
            progress_callback: Optional callback for progress updates
        """
        try:
            config = config or BatchProcessingConfig()
            start_time = time.time()

            logger.info(f"Starting batch processing of {len(documents)} documents")

            # Initialize thread pool executor
            self._executor = ThreadPoolExecutor(max_workers=config.max_workers)

            successful = 0
            failed = 0
            errors = []

            # Process documents in batches
            for i in range(0, len(documents), config.batch_size):
                batch = documents[i : i + config.batch_size]
                batch_start_time = time.time()

                try:
                    # Process batch
                    batch_result = await self.vector_store.add_documents(batch)

                    successful += batch_result.successful
                    failed += batch_result.failed
                    errors.extend(batch_result.errors)

                    # Progress callback
                    if progress_callback:
                        progress_callback(i + len(batch), len(documents))

                    # Log progress
                    if config.enable_progress_tracking:
                        batch_time = time.time() - batch_start_time
                        progress = ((i + len(batch)) / len(documents)) * 100
                        logger.info(
                            f"Processed batch {i//config.batch_size + 1}: "
                            f"{len(batch)} documents in {batch_time:.2f}s "
                            f"({progress:.1f}% complete)"
                        )

                    # Save intermediate results if configured
                    if (
                        config.save_intermediate_results
                        and (i + len(batch)) % config.intermediate_save_interval == 0
                    ):
                        await self._save_intermediate_results(
                            i + len(batch), successful, failed, errors
                        )

                except Exception as e:
                    failed += len(batch)
                    error_msg = f"Batch {i//config.batch_size + 1} failed: {e}"
                    errors.append(error_msg)
                    logger.error(error_msg)

                # Small delay to prevent overwhelming the system
                await asyncio.sleep(0.01)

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
                f"Batch processing completed: {successful}/{len(documents)} successful "
                f"in {processing_time:.2f}s ({result.success_rate:.1f}% success rate)"
            )

            return result

        except Exception as e:
            logger.error(f"Batch processing failed: {e}")
            raise BatchProcessingError(f"Batch processing failed: {e}")

        finally:
            if self._executor:
                self._executor.shutdown(wait=True)
                self._executor = None

    async def process_documents_parallel(
        self,
        documents: List[VectorDocument],
        config: Optional[BatchProcessingConfig] = None,
        progress_callback: Optional[Callable[[int, int], None]] = None,
    ) -> BatchProcessingResult:
        """
        Process documents with parallel batch processing.

        This method processes multiple batches concurrently for better performance
        with I/O-bound operations.
        """
        try:
            config = config or BatchProcessingConfig()
            start_time = time.time()

            logger.info(
                f"Starting parallel batch processing of {len(documents)} documents"
            )

            # Create batches
            batches = []
            for i in range(0, len(documents), config.batch_size):
                batch = documents[i : i + config.batch_size]
                batches.append((i, batch))

            # Process batches with limited concurrency
            semaphore = asyncio.Semaphore(config.max_workers)

            async def process_batch_with_semaphore(batch_info):
                batch_index, batch = batch_info
                async with semaphore:
                    try:
                        result = await self.vector_store.add_documents(batch)

                        # Progress callback
                        if progress_callback:
                            progress_callback(batch_index + len(batch), len(documents))

                        return result

                    except Exception as e:
                        logger.error(
                            f"Batch {batch_index//config.batch_size + 1} failed: {e}"
                        )
                        return BatchProcessingResult(
                            total_processed=len(batch),
                            successful=0,
                            failed=len(batch),
                            processing_time=0.0,
                            errors=[str(e)],
                            started_at=time.time(),
                        )

            # Process all batches concurrently
            batch_results = await asyncio.gather(
                *[process_batch_with_semaphore(batch_info) for batch_info in batches],
                return_exceptions=True,
            )

            # Aggregate results
            total_successful = 0
            total_failed = 0
            all_errors = []

            for result in batch_results:
                if isinstance(result, Exception):
                    total_failed += config.batch_size  # Assume full batch failed
                    all_errors.append(str(result))
                elif isinstance(result, BatchProcessingResult):
                    total_successful += result.successful
                    total_failed += result.failed
                    all_errors.extend(result.errors)

            processing_time = time.time() - start_time

            final_result = BatchProcessingResult(
                total_processed=len(documents),
                successful=total_successful,
                failed=total_failed,
                processing_time=processing_time,
                errors=all_errors,
                started_at=start_time,
            )

            logger.info(
                f"Parallel batch processing completed: {total_successful}/{len(documents)} "
                f"successful in {processing_time:.2f}s ({final_result.success_rate:.1f}% success rate)"
            )

            return final_result

        except Exception as e:
            logger.error(f"Parallel batch processing failed: {e}")
            raise BatchProcessingError(f"Parallel batch processing failed: {e}")

    async def update_documents_batch(
        self,
        documents: List[VectorDocument],
        config: Optional[BatchProcessingConfig] = None,
        progress_callback: Optional[Callable[[int, int], None]] = None,
    ) -> BatchProcessingResult:
        """Update multiple documents in batches."""
        try:
            config = config or BatchProcessingConfig()
            start_time = time.time()

            logger.info(f"Starting batch update of {len(documents)} documents")

            successful = 0
            failed = 0
            errors = []

            # Process updates in batches
            for i in range(0, len(documents), config.batch_size):
                batch = documents[i : i + config.batch_size]

                try:
                    # Update documents in batch
                    update_tasks = [
                        self.vector_store.update_document(doc) for doc in batch
                    ]

                    await asyncio.gather(*update_tasks)
                    successful += len(batch)

                    # Progress callback
                    if progress_callback:
                        progress_callback(i + len(batch), len(documents))

                except Exception as e:
                    failed += len(batch)
                    error_msg = f"Update batch {i//config.batch_size + 1} failed: {e}"
                    errors.append(error_msg)
                    logger.error(error_msg)

                # Small delay
                await asyncio.sleep(0.01)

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
                f"Batch update completed: {successful}/{len(documents)} successful"
            )
            return result

        except Exception as e:
            logger.error(f"Batch update failed: {e}")
            raise BatchProcessingError(f"Batch update failed: {e}")

    async def delete_documents_batch(
        self,
        document_ids: List[str],
        config: Optional[BatchProcessingConfig] = None,
        progress_callback: Optional[Callable[[int, int], None]] = None,
    ) -> BatchProcessingResult:
        """Delete multiple documents in batches."""
        try:
            config = config or BatchProcessingConfig()
            start_time = time.time()

            logger.info(f"Starting batch deletion of {len(document_ids)} documents")

            successful = 0
            failed = 0
            errors = []

            # Process deletions in batches
            for i in range(0, len(document_ids), config.batch_size):
                batch = document_ids[i : i + config.batch_size]

                try:
                    await self.vector_store.delete_documents(batch)
                    successful += len(batch)

                    # Progress callback
                    if progress_callback:
                        progress_callback(i + len(batch), len(document_ids))

                except Exception as e:
                    failed += len(batch)
                    error_msg = f"Delete batch {i//config.batch_size + 1} failed: {e}"
                    errors.append(error_msg)
                    logger.error(error_msg)

                # Small delay
                await asyncio.sleep(0.01)

            processing_time = time.time() - start_time

            result = BatchProcessingResult(
                total_processed=len(document_ids),
                successful=successful,
                failed=failed,
                processing_time=processing_time,
                errors=errors,
                started_at=start_time,
            )

            logger.info(
                f"Batch deletion completed: {successful}/{len(document_ids)} successful"
            )
            return result

        except Exception as e:
            logger.error(f"Batch deletion failed: {e}")
            raise BatchProcessingError(f"Batch deletion failed: {e}")

    async def _save_intermediate_results(
        self, processed_count: int, successful: int, failed: int, errors: List[str]
    ) -> None:
        """Save intermediate processing results."""
        try:
            import json
            import os

            # Create intermediate results directory
            results_dir = os.path.join(self.settings.data_dir, "batch_results")
            os.makedirs(results_dir, exist_ok=True)

            # Save results
            timestamp = int(time.time())
            filename = f"intermediate_results_{timestamp}.json"
            filepath = os.path.join(results_dir, filename)

            data = {
                "timestamp": timestamp,
                "processed_count": processed_count,
                "successful": successful,
                "failed": failed,
                "errors": errors[-10:],  # Keep only last 10 errors
            }

            with open(filepath, "w") as f:
                json.dump(data, f, indent=2)

            logger.debug(f"Saved intermediate results to {filepath}")

        except Exception as e:
            logger.warning(f"Failed to save intermediate results: {e}")

    async def get_processing_stats(self) -> dict:
        """Get statistics about recent batch processing operations."""
        try:
            import glob
            import json
            import os

            results_dir = os.path.join(self.settings.data_dir, "batch_results")

            if not os.path.exists(results_dir):
                return {"total_operations": 0, "recent_operations": []}

            # Get all result files
            pattern = os.path.join(results_dir, "intermediate_results_*.json")
            result_files = glob.glob(pattern)

            recent_operations = []
            for filepath in sorted(result_files)[-10:]:  # Last 10 operations
                try:
                    with open(filepath, "r") as f:
                        data = json.load(f)
                        recent_operations.append(data)
                except Exception as e:
                    logger.warning(f"Failed to read result file {filepath}: {e}")

            return {
                "total_operations": len(result_files),
                "recent_operations": recent_operations,
            }

        except Exception as e:
            logger.error(f"Failed to get processing stats: {e}")
            return {"total_operations": 0, "recent_operations": []}

    async def cleanup_intermediate_results(self, keep_last: int = 10) -> None:
        """Clean up old intermediate result files."""
        try:
            import glob
            import os

            results_dir = os.path.join(self.settings.data_dir, "batch_results")

            if not os.path.exists(results_dir):
                return

            # Get all result files
            pattern = os.path.join(results_dir, "intermediate_results_*.json")
            result_files = sorted(glob.glob(pattern))

            # Remove old files, keeping only the most recent ones
            files_to_remove = (
                result_files[:-keep_last] if len(result_files) > keep_last else []
            )

            for filepath in files_to_remove:
                try:
                    os.remove(filepath)
                    logger.debug(f"Removed old result file: {filepath}")
                except Exception as e:
                    logger.warning(f"Failed to remove file {filepath}: {e}")

            logger.info(f"Cleaned up {len(files_to_remove)} old result files")

        except Exception as e:
            logger.error(f"Failed to cleanup intermediate results: {e}")
