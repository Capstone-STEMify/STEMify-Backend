"""
Core document processor for handling multiple file formats.
"""

import asyncio
import hashlib
import logging
import mimetypes
import time
from pathlib import Path
from typing import BinaryIO, Dict, Optional, TextIO, Union

import aiofiles
import markdown
import pdfplumber
import PyPDF2
from bs4 import BeautifulSoup
from docx import Document as DocxDocument

from .content_parser import STEMContentParser
from .metadata_extractor import MetadataExtractor
from .models import (
    DocumentFormat,
    DocumentMetadata,
    ProcessedDocument,
    ProcessingResult,
)

logger = logging.getLogger(__name__)


class DocumentProcessor:
    """
    Processes documents of various formats into standardized text content.

    Supports:
    - PDF files (text extraction with layout preservation)
    - HTML files (clean text extraction)
    - Plain text files
    - Markdown files
    - DOCX files
    - JSON structured content
    """

    def __init__(self):
        self.metadata_extractor = MetadataExtractor()
        self.content_parser = STEMContentParser()

        # Format handlers mapping
        self._format_handlers = {
            DocumentFormat.PDF: self._process_pdf,
            DocumentFormat.HTML: self._process_html,
            DocumentFormat.TEXT: self._process_text,
            DocumentFormat.MARKDOWN: self._process_markdown,
            DocumentFormat.DOCX: self._process_docx,
            DocumentFormat.JSON: self._process_json,
        }

    async def process_document(
        self,
        file_path: Union[str, Path],
        document_id: Optional[str] = None,
        metadata_override: Optional[Dict] = None,
    ) -> ProcessingResult:
        """
        Process a document from file path.

        Args:
            file_path: Path to the document file
            document_id: Optional custom document ID
            metadata_override: Optional metadata to override extracted values

        Returns:
            ProcessingResult with processed document and chunks
        """
        start_time = time.time()
        file_path = Path(file_path)

        try:
            # Generate document ID if not provided
            if document_id is None:
                document_id = self._generate_document_id(file_path)

            # Detect document format
            doc_format = self._detect_format(file_path)
            if doc_format is None:
                return ProcessingResult(
                    success=False,
                    error_message=f"Unsupported file format: {file_path.suffix}",
                    error_type="UnsupportedFormat",
                )

            # Read file content
            content = await self._read_file_content(file_path, doc_format)
            if not content:
                return ProcessingResult(
                    success=False,
                    error_message="Failed to extract content from document",
                    error_type="ContentExtractionError",
                )

            # Process content based on format
            handler = self._format_handlers[doc_format]
            processed_content = await handler(content, file_path)

            # Extract metadata
            metadata = await self.metadata_extractor.extract_metadata(
                content=processed_content, file_path=file_path, doc_format=doc_format
            )

            # Apply metadata overrides
            if metadata_override:
                for key, value in metadata_override.items():
                    if hasattr(metadata, key):
                        setattr(metadata, key, value)

            # Parse STEM-specific content
            parsed_content = await self.content_parser.parse_content(
                processed_content, metadata
            )

            # Create processed document
            original_size = (
                len(content) if isinstance(content, str) else len(str(content))
            )
            processed_size = len(parsed_content)
            processing_time = time.time() - start_time

            document = ProcessedDocument(
                id=document_id,
                source_path=str(file_path),
                format=doc_format,
                content=parsed_content,
                metadata=metadata,
                original_size=original_size,
                processed_size=processed_size,
                processing_time=processing_time,
                extraction_confidence=self._calculate_extraction_confidence(
                    original_size, processed_size, doc_format
                ),
                content_quality_score=self._calculate_content_quality(
                    parsed_content, metadata
                ),
            )

            logger.info(
                f"Successfully processed document {document_id} "
                f"({doc_format.value}) in {processing_time:.2f}s"
            )

            return ProcessingResult(
                success=True,
                document=document,
                processing_time=processing_time,
                extraction_quality=document.extraction_confidence,
            )

        except Exception as e:
            logger.error(f"Error processing document {file_path}: {str(e)}")
            return ProcessingResult(
                success=False,
                error_message=str(e),
                error_type=type(e).__name__,
                processing_time=time.time() - start_time,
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
            ProcessingResult with processed document
        """
        start_time = time.time()

        try:
            # Process content based on format
            handler = self._format_handlers[doc_format]
            processed_content = await handler(content, None)

            # Extract metadata
            metadata = await self.metadata_extractor.extract_metadata(
                content=processed_content, file_path=None, doc_format=doc_format
            )

            # Apply metadata overrides
            if metadata_override:
                for key, value in metadata_override.items():
                    if hasattr(metadata, key):
                        setattr(metadata, key, value)

            # Parse STEM-specific content
            parsed_content = await self.content_parser.parse_content(
                processed_content, metadata
            )

            # Create processed document
            original_size = len(content)
            processed_size = len(parsed_content)
            processing_time = time.time() - start_time

            document = ProcessedDocument(
                id=document_id,
                source_path="string_input",
                format=doc_format,
                content=parsed_content,
                metadata=metadata,
                original_size=original_size,
                processed_size=processed_size,
                processing_time=processing_time,
                extraction_confidence=self._calculate_extraction_confidence(
                    original_size, processed_size, doc_format
                ),
                content_quality_score=self._calculate_content_quality(
                    parsed_content, metadata
                ),
            )

            return ProcessingResult(
                success=True,
                document=document,
                processing_time=processing_time,
                extraction_quality=document.extraction_confidence,
            )

        except Exception as e:
            logger.error(f"Error processing content string: {str(e)}")
            return ProcessingResult(
                success=False,
                error_message=str(e),
                error_type=type(e).__name__,
                processing_time=time.time() - start_time,
            )

    def _detect_format(self, file_path: Path) -> Optional[DocumentFormat]:
        """Detect document format from file extension and MIME type."""
        suffix = file_path.suffix.lower()

        format_mapping = {
            ".pdf": DocumentFormat.PDF,
            ".html": DocumentFormat.HTML,
            ".htm": DocumentFormat.HTML,
            ".txt": DocumentFormat.TEXT,
            ".md": DocumentFormat.MARKDOWN,
            ".markdown": DocumentFormat.MARKDOWN,
            ".docx": DocumentFormat.DOCX,
            ".json": DocumentFormat.JSON,
        }

        return format_mapping.get(suffix)

    async def _read_file_content(
        self, file_path: Path, doc_format: DocumentFormat
    ) -> Union[str, bytes]:
        """Read file content based on format requirements."""
        if doc_format == DocumentFormat.PDF:
            # PDF requires binary mode
            async with aiofiles.open(file_path, "rb") as f:
                return await f.read()
        else:
            # Text-based formats
            async with aiofiles.open(file_path, "r", encoding="utf-8") as f:
                return await f.read()

    async def _process_pdf(self, content: bytes, file_path: Optional[Path]) -> str:
        """Process PDF content using multiple extraction methods."""
        text_content = []

        try:
            # Method 1: Try pdfplumber for better layout preservation
            if file_path:
                with pdfplumber.open(file_path) as pdf:
                    for page in pdf.pages:
                        page_text = page.extract_text()
                        if page_text:
                            text_content.append(page_text)

            # Method 2: Fallback to PyPDF2 if pdfplumber fails
            if not text_content:
                import io

                pdf_reader = PyPDF2.PdfReader(io.BytesIO(content))
                for page in pdf_reader.pages:
                    page_text = page.extract_text()
                    if page_text:
                        text_content.append(page_text)

            return "\n\n".join(text_content)

        except Exception as e:
            logger.warning(f"PDF processing error: {e}")
            return ""

    async def _process_html(self, content: str, file_path: Optional[Path]) -> str:
        """Process HTML content with clean text extraction."""
        try:
            soup = BeautifulSoup(content, "html.parser")

            # Remove script and style elements
            for script in soup(["script", "style"]):
                script.decompose()

            # Extract text with some structure preservation
            text = soup.get_text()

            # Clean up whitespace
            lines = (line.strip() for line in text.splitlines())
            chunks = (phrase.strip() for line in lines for phrase in line.split("  "))
            text = " ".join(chunk for chunk in chunks if chunk)

            return text

        except Exception as e:
            logger.warning(f"HTML processing error: {e}")
            return content

    async def _process_text(self, content: str, file_path: Optional[Path]) -> str:
        """Process plain text content."""
        # Basic text cleaning
        return content.strip()

    async def _process_markdown(self, content: str, file_path: Optional[Path]) -> str:
        """Process Markdown content."""
        try:
            # Convert markdown to HTML first, then extract text
            html = markdown.markdown(content)
            return await self._process_html(html, None)

        except Exception as e:
            logger.warning(f"Markdown processing error: {e}")
            return content

    async def _process_docx(self, content: str, file_path: Optional[Path]) -> str:
        """Process DOCX content."""
        try:
            if file_path:
                doc = DocxDocument(file_path)
                paragraphs = []
                for paragraph in doc.paragraphs:
                    if paragraph.text.strip():
                        paragraphs.append(paragraph.text)
                return "\n\n".join(paragraphs)
            else:
                return content

        except Exception as e:
            logger.warning(f"DOCX processing error: {e}")
            return content

    async def _process_json(self, content: str, file_path: Optional[Path]) -> str:
        """Process JSON structured content."""
        try:
            import json

            data = json.loads(content)

            # Extract text content from JSON structure
            # This is a basic implementation - can be enhanced based on specific JSON schemas
            def extract_text(obj):
                if isinstance(obj, str):
                    return obj
                elif isinstance(obj, dict):
                    texts = []
                    for key, value in obj.items():
                        if key in ["content", "text", "description", "body"]:
                            texts.append(extract_text(value))
                        elif isinstance(value, (dict, list)):
                            texts.append(extract_text(value))
                    return " ".join(texts)
                elif isinstance(obj, list):
                    return " ".join(extract_text(item) for item in obj)
                else:
                    return str(obj)

            return extract_text(data)

        except Exception as e:
            logger.warning(f"JSON processing error: {e}")
            return content

    def _generate_document_id(self, file_path: Path) -> str:
        """Generate a unique document ID based on file path and content hash."""
        path_str = str(file_path.absolute())
        return hashlib.md5(path_str.encode()).hexdigest()

    def _calculate_extraction_confidence(
        self, original_size: int, processed_size: int, doc_format: DocumentFormat
    ) -> float:
        """Calculate confidence score for content extraction."""
        if original_size == 0:
            return 0.0

        # Base confidence by format
        format_confidence = {
            DocumentFormat.TEXT: 1.0,
            DocumentFormat.MARKDOWN: 0.95,
            DocumentFormat.HTML: 0.9,
            DocumentFormat.JSON: 0.85,
            DocumentFormat.DOCX: 0.8,
            DocumentFormat.PDF: 0.7,
        }

        base_confidence = format_confidence.get(doc_format, 0.5)

        # Adjust based on size ratio
        size_ratio = processed_size / original_size
        if size_ratio > 0.8:
            size_factor = 1.0
        elif size_ratio > 0.5:
            size_factor = 0.9
        elif size_ratio > 0.2:
            size_factor = 0.7
        else:
            size_factor = 0.5

        return base_confidence * size_factor

    def _calculate_content_quality(
        self, content: str, metadata: DocumentMetadata
    ) -> float:
        """Calculate content quality score."""
        if not content:
            return 0.0

        quality_score = 1.0

        # Check for minimum content length
        if len(content) < 100:
            quality_score *= 0.5

        # Check for educational indicators
        educational_keywords = [
            "learn",
            "study",
            "understand",
            "concept",
            "theory",
            "example",
            "practice",
            "exercise",
            "problem",
            "solution",
        ]

        content_lower = content.lower()
        keyword_count = sum(
            1 for keyword in educational_keywords if keyword in content_lower
        )

        if keyword_count > 5:
            quality_score *= 1.1
        elif keyword_count < 2:
            quality_score *= 0.9

        # Bonus for STEM content indicators
        if metadata.has_math_notation:
            quality_score *= 1.05
        if metadata.has_code_snippets:
            quality_score *= 1.05

        return min(quality_score, 1.0)
