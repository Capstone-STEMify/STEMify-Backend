"""
Document processing pipeline for RAG implementation.

This module provides comprehensive document processing capabilities including:
- Multi-format document ingestion (PDF, HTML, text, DOCX)
- Hierarchical text chunking with overlap
- Metadata extraction for educational content
- STEM-specific content parsing
- Incremental processing for real-time updates
"""

from .content_parser import STEMContentParser
from .document_processor import DocumentProcessor
from .ingestion_pipeline import DocumentIngestionPipeline
from .metadata_extractor import MetadataExtractor
from .text_chunker import ChunkingConfig, HierarchicalTextChunker

__all__ = [
    "DocumentProcessor",
    "HierarchicalTextChunker",
    "ChunkingConfig",
    "MetadataExtractor",
    "STEMContentParser",
    "DocumentIngestionPipeline",
]
