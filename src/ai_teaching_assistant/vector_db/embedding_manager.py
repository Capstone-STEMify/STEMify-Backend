"""
Embedding manager for handling different embedding models with version control.
"""

import asyncio
import logging
import os
import time
from typing import Dict, List, Optional, Union

import numpy as np
from sentence_transformers import SentenceTransformer

from ..core.config import get_settings
from ..core.exceptions import AIAssistantError
from .models import EmbeddingModel, EmbeddingModelType, EmbeddingStats

logger = logging.getLogger(__name__)


class EmbeddingModelError(AIAssistantError):
    """Raised when embedding model operations fail."""

    pass


class EmbeddingManager:
    """
    Manages embedding models with version control and caching.

    Features:
    - Multiple model support with automatic fallback
    - Model versioning and management
    - Caching for improved performance
    - Batch processing capabilities
    - Performance monitoring
    """

    def __init__(self):
        self.settings = get_settings()
        self._models: Dict[str, SentenceTransformer] = {}
        self._model_configs: Dict[str, EmbeddingModel] = {}
        self._stats: Dict[str, EmbeddingStats] = {}
        self._default_model_name = "all-MiniLM-L6-v2"
        self._cache_dir = os.path.join(self.settings.data_dir, "embedding_models")
        os.makedirs(self._cache_dir, exist_ok=True)

    async def initialize_default_model(self) -> EmbeddingModel:
        """Initialize the default embedding model."""
        try:
            model_config = EmbeddingModel(
                name=self._default_model_name,
                model_type=EmbeddingModelType.SENTENCE_TRANSFORMERS,
                model_path=f"sentence-transformers/{self._default_model_name}",
                dimension=384,
                max_sequence_length=512,
                version="1.0.0",
            )

            await self.load_model(model_config)
            logger.info(
                f"Initialized default embedding model: {self._default_model_name}"
            )
            return model_config

        except Exception as e:
            logger.error(f"Failed to initialize default model: {e}")
            raise EmbeddingModelError(f"Failed to initialize default model: {e}")

    async def load_model(self, model_config: EmbeddingModel) -> None:
        """Load an embedding model."""
        try:
            if model_config.name in self._models:
                logger.info(f"Model {model_config.name} already loaded")
                return

            logger.info(f"Loading embedding model: {model_config.name}")

            if model_config.model_type == EmbeddingModelType.SENTENCE_TRANSFORMERS:
                # Load in a separate thread to avoid blocking
                loop = asyncio.get_event_loop()
                model = await loop.run_in_executor(
                    None,
                    lambda: SentenceTransformer(
                        model_config.model_path, cache_folder=self._cache_dir
                    ),
                )

                self._models[model_config.name] = model
                self._model_configs[model_config.name] = model_config
                self._stats[model_config.name] = EmbeddingStats(
                    model_version=model_config.version, dimension=model_config.dimension
                )

                logger.info(f"Successfully loaded model: {model_config.name}")

            else:
                raise EmbeddingModelError(
                    f"Unsupported model type: {model_config.model_type}"
                )

        except Exception as e:
            logger.error(f"Failed to load model {model_config.name}: {e}")
            raise EmbeddingModelError(f"Failed to load model {model_config.name}: {e}")

    async def generate_embeddings(
        self,
        texts: Union[str, List[str]],
        model_name: Optional[str] = None,
        batch_size: int = 32,
        show_progress: bool = False,
    ) -> Union[List[float], List[List[float]]]:
        """
        Generate embeddings for text(s).

        Args:
            texts: Single text or list of texts to embed
            model_name: Name of the model to use (default: default model)
            batch_size: Batch size for processing multiple texts
            show_progress: Whether to show progress bar

        Returns:
            Single embedding or list of embeddings
        """
        try:
            # Use default model if none specified
            if model_name is None:
                model_name = self._default_model_name

            # Ensure model is loaded
            if model_name not in self._models:
                if model_name == self._default_model_name:
                    await self.initialize_default_model()
                else:
                    raise EmbeddingModelError(f"Model {model_name} not loaded")

            model = self._models[model_name]
            stats = self._stats[model_name]

            # Handle single text
            is_single = isinstance(texts, str)
            if is_single:
                texts = [texts]

            start_time = time.time()

            # Generate embeddings in batches
            all_embeddings = []
            for i in range(0, len(texts), batch_size):
                batch = texts[i : i + batch_size]

                # Run embedding generation in executor to avoid blocking
                loop = asyncio.get_event_loop()
                batch_embeddings = await loop.run_in_executor(
                    None,
                    lambda: model.encode(
                        batch,
                        convert_to_numpy=True,
                        show_progress_bar=show_progress and len(texts) > batch_size,
                    ),
                )

                all_embeddings.extend(batch_embeddings.tolist())

            # Update statistics
            processing_time = time.time() - start_time
            stats.total_embeddings += len(texts)
            stats.average_embedding_time = (
                stats.average_embedding_time * (stats.total_embeddings - len(texts))
                + processing_time
            ) / stats.total_embeddings

            logger.debug(f"Generated {len(texts)} embeddings in {processing_time:.2f}s")

            return all_embeddings[0] if is_single else all_embeddings

        except Exception as e:
            logger.error(f"Failed to generate embeddings: {e}")
            raise EmbeddingModelError(f"Failed to generate embeddings: {e}")

    async def get_model_info(self, model_name: Optional[str] = None) -> EmbeddingModel:
        """Get information about a loaded model."""
        if model_name is None:
            model_name = self._default_model_name

        if model_name not in self._model_configs:
            raise EmbeddingModelError(f"Model {model_name} not loaded")

        return self._model_configs[model_name]

    async def get_model_stats(self, model_name: Optional[str] = None) -> EmbeddingStats:
        """Get statistics for a model."""
        if model_name is None:
            model_name = self._default_model_name

        if model_name not in self._stats:
            raise EmbeddingModelError(f"Model {model_name} not loaded")

        return self._stats[model_name]

    async def list_loaded_models(self) -> List[str]:
        """List all loaded models."""
        return list(self._models.keys())

    async def unload_model(self, model_name: str) -> None:
        """Unload a model from memory."""
        if model_name in self._models:
            del self._models[model_name]
            del self._model_configs[model_name]
            del self._stats[model_name]
            logger.info(f"Unloaded model: {model_name}")
        else:
            logger.warning(f"Model {model_name} not loaded")

    async def compute_similarity(
        self, text1: str, text2: str, model_name: Optional[str] = None
    ) -> float:
        """Compute similarity between two texts."""
        try:
            embeddings = await self.generate_embeddings([text1, text2], model_name)

            # Compute cosine similarity
            emb1 = np.array(embeddings[0])
            emb2 = np.array(embeddings[1])

            similarity = np.dot(emb1, emb2) / (
                np.linalg.norm(emb1) * np.linalg.norm(emb2)
            )
            return float(similarity)

        except Exception as e:
            logger.error(f"Failed to compute similarity: {e}")
            raise EmbeddingModelError(f"Failed to compute similarity: {e}")

    async def validate_model_compatibility(self, model_config: EmbeddingModel) -> bool:
        """Validate if a model configuration is compatible."""
        try:
            # Check if model type is supported
            if model_config.model_type not in [
                EmbeddingModelType.SENTENCE_TRANSFORMERS
            ]:
                return False

            # Try to load model temporarily for validation
            if model_config.model_type == EmbeddingModelType.SENTENCE_TRANSFORMERS:
                loop = asyncio.get_event_loop()
                test_model = await loop.run_in_executor(
                    None, lambda: SentenceTransformer(model_config.model_path)
                )

                # Verify dimensions match
                test_embedding = test_model.encode(["test"], convert_to_numpy=True)
                actual_dimension = test_embedding.shape[1]

                if actual_dimension != model_config.dimension:
                    logger.warning(
                        f"Model dimension mismatch: expected {model_config.dimension}, "
                        f"got {actual_dimension}"
                    )
                    return False

                return True

        except Exception as e:
            logger.error(f"Model validation failed: {e}")
            return False

    async def cleanup(self) -> None:
        """Clean up resources."""
        logger.info("Cleaning up embedding manager")
        self._models.clear()
        self._model_configs.clear()
        self._stats.clear()
