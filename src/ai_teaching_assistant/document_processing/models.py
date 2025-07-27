"""
Data models for document processing pipeline.
"""

from datetime import datetime
from enum import Enum
from typing import Any, Dict, List, Optional

from pydantic import BaseModel, Field


class DocumentFormat(str, Enum):
    """Supported document formats."""

    PDF = "pdf"
    HTML = "html"
    TEXT = "text"
    MARKDOWN = "markdown"
    DOCX = "docx"
    JSON = "json"


class ContentType(str, Enum):
    """Types of educational content."""

    LESSON = "lesson"
    ASSIGNMENT = "assignment"
    QUIZ = "quiz"
    REFERENCE = "reference"
    EXAMPLE = "example"
    EXERCISE = "exercise"


class DifficultyLevel(str, Enum):
    """Educational difficulty levels."""

    ELEMENTARY = "elementary"
    MIDDLE = "middle"
    HIGH = "high"
    COLLEGE = "college"
    ADVANCED = "advanced"


class Subject(str, Enum):
    """STEM subjects."""

    MATHEMATICS = "mathematics"
    PHYSICS = "physics"
    CHEMISTRY = "chemistry"
    BIOLOGY = "biology"
    COMPUTER_SCIENCE = "computer_science"
    ENGINEERING = "engineering"
    GENERAL = "general"


class DocumentMetadata(BaseModel):
    """Metadata extracted from educational documents."""

    # Basic document info
    title: Optional[str] = None
    author: Optional[str] = None
    created_date: Optional[datetime] = None
    modified_date: Optional[datetime] = None

    # Educational metadata
    subject: Optional[Subject] = None
    topics: List[str] = Field(default_factory=list)
    difficulty_level: Optional[DifficultyLevel] = None
    content_type: Optional[ContentType] = None
    grade_level: Optional[str] = None

    # Course structure
    course_id: Optional[int] = None
    lesson_id: Optional[int] = None
    chapter: Optional[str] = None
    section: Optional[str] = None

    # Content characteristics
    has_math_notation: bool = False
    has_code_snippets: bool = False
    has_diagrams: bool = False
    language: str = "en"

    # Processing metadata
    word_count: Optional[int] = None
    reading_level: Optional[float] = None
    key_terms: List[str] = Field(default_factory=list)

    # Custom fields for extensibility
    custom_fields: Dict[str, Any] = Field(default_factory=dict)


class ProcessedDocument(BaseModel):
    """A processed document ready for chunking and embedding."""

    id: str
    source_path: str
    format: DocumentFormat
    content: str
    metadata: DocumentMetadata
    processed_at: datetime = Field(default_factory=datetime.utcnow)

    # Processing statistics
    original_size: int
    processed_size: int
    processing_time: float

    # Quality metrics
    extraction_confidence: float = 1.0
    content_quality_score: float = 1.0


class TextChunk(BaseModel):
    """A chunk of text with hierarchical context."""

    id: str
    document_id: str
    content: str

    # Hierarchical information
    chunk_index: int
    parent_chunk_id: Optional[str] = None
    child_chunk_ids: List[str] = Field(default_factory=list)

    # Position information
    start_char: int
    end_char: int

    # Context preservation
    overlap_before: str = ""
    overlap_after: str = ""

    # Metadata inheritance
    metadata: DocumentMetadata

    # Chunk-specific metadata
    chunk_type: str = "content"  # content, header, footer, etc.
    importance_score: float = 1.0

    # STEM-specific annotations
    math_expressions: List[str] = Field(default_factory=list)
    code_snippets: List[str] = Field(default_factory=list)
    key_concepts: List[str] = Field(default_factory=list)


class ProcessingResult(BaseModel):
    """Result of document processing operation."""

    success: bool
    document: Optional[ProcessedDocument] = None
    chunks: List[TextChunk] = Field(default_factory=list)

    # Error information
    error_message: Optional[str] = None
    error_type: Optional[str] = None

    # Processing statistics
    total_chunks: int = 0
    processing_time: float = 0.0

    # Quality metrics
    extraction_quality: float = 1.0
    chunking_quality: float = 1.0


class IncrementalUpdate(BaseModel):
    """Represents an incremental update to a document."""

    document_id: str
    update_type: str  # "add", "modify", "delete"
    affected_chunks: List[str] = Field(default_factory=list)
    new_content: Optional[str] = None
    timestamp: datetime = Field(default_factory=datetime.utcnow)

    # Change tracking
    change_summary: str = ""
    confidence_score: float = 1.0
