# Document Processing Pipeline for RAG

This module provides a comprehensive document processing pipeline designed specifically for educational content in STEM subjects. It supports multiple document formats, intelligent chunking, and STEM-specific content parsing for optimal RAG (Retrieval-Augmented Generation) performance.

## Features

### 🔧 Multi-Format Document Processing
- **PDF**: Text extraction with layout preservation using pdfplumber and PyPDF2
- **HTML**: Clean text extraction with script/style removal
- **Markdown**: Full markdown parsing with structure preservation
- **Plain Text**: Direct processing with cleaning
- **DOCX**: Microsoft Word document processing
- **JSON**: Structured content extraction

### 🧠 Intelligent Metadata Extraction
- **Subject Classification**: Automatic detection of STEM subjects (Math, Physics, Chemistry, Biology, CS, Engineering)
- **Difficulty Assessment**: Reading level analysis and complexity scoring
- **Content Type Detection**: Identification of lessons, assignments, quizzes, examples, exercises
- **Educational Characteristics**: Math notation, code snippets, diagrams detection
- **Topic Extraction**: Subject-specific topic identification

### ✂️ Hierarchical Text Chunking
- **Multi-Level Chunking**: Document → Section → Paragraph → Content hierarchy
- **Intelligent Overlap**: Configurable overlap with context preservation
- **Boundary Respect**: Sentence and paragraph boundary awareness
- **STEM Content Preservation**: Special handling for math expressions and code blocks
- **Quality Scoring**: Importance scoring for each chunk

### 🔬 STEM-Specific Content Parsing
- **Mathematical Notation**: LaTeX math conversion and symbol normalization
- **Chemical Formulas**: Chemical notation enhancement and standardization
- **Code Snippets**: Programming code detection and formatting
- **Scientific Notation**: Unit standardization and scientific notation handling
- **Physics Formulas**: Common physics equation recognition and explanation

### ⚡ Incremental Processing
- **Real-time Updates**: Support for incremental document updates
- **Change Detection**: Content hash-based change tracking
- **Efficient Reprocessing**: Only process changed content
- **Update Tracking**: Comprehensive change logging

## Quick Start

```python
import asyncio
from ai_teaching_assistant.document_processing import (
    DocumentIngestionPipeline,
    ChunkingConfig
)
from ai_teaching_assistant.document_processing.models import DocumentFormat

async def process_document():
    # Configure chunking
    config = ChunkingConfig(
        chunk_size=1000,
        chunk_overlap=200,
        enable_hierarchical=True,
        preserve_math_expressions=True
    )

    # Create pipeline
    pipeline = DocumentIngestionPipeline(chunking_config=config)

    # Process content
    content = """
    # Physics Lesson: Newton's Laws

    Newton's second law states that F = ma, where:
    - F is force in Newtons
    - m is mass in kg
    - a is acceleration in m/s²
    """

    result = await pipeline.process_content_string(
        content=content,
        doc_format=DocumentFormat.MARKDOWN,
        document_id="physics_lesson_1"
    )

    if result.success:
        print(f"Processed {len(result.chunks)} chunks")
        print(f"Subject: {result.document.metadata.subject}")
        print(f"Has math: {result.document.metadata.has_math_notation}")

    return result

# Run the example
result = asyncio.run(process_document())
```

## Architecture

### Core Components

1. **DocumentProcessor**: Handles multi-format document ingestion and basic processing
2. **MetadataExtractor**: Extracts educational metadata and classifies content
3. **STEMContentParser**: Specialized parsing for STEM-specific content
4. **HierarchicalTextChunker**: Creates intelligent chunks with overlap and hierarchy
5. **DocumentIngestionPipeline**: Orchestrates the complete processing workflow

### Processing Flow

```
Document Input
    ↓
Format Detection
    ↓
Content Extraction
    ↓
Metadata Extraction
    ↓
STEM Content Parsing
    ↓
Hierarchical Chunking
    ↓
Quality Assessment
    ↓
Output (ProcessedDocument + TextChunks)
```

## Configuration

### ChunkingConfig Options

```python
config = ChunkingConfig(
    # Basic chunking
    chunk_size=1000,           # Target chunk size in characters
    chunk_overlap=200,         # Overlap between chunks
    min_chunk_size=100,        # Minimum chunk size
    max_chunk_size=2000,       # Maximum chunk size

    # Hierarchical chunking
    enable_hierarchical=True,   # Enable hierarchical chunking
    section_chunk_size=3000,    # Size for section-level chunks
    paragraph_chunk_size=800,   # Size for paragraph-level chunks

    # Content-aware chunking
    respect_sentence_boundaries=True,    # Respect sentence boundaries
    respect_paragraph_boundaries=True,   # Respect paragraph boundaries
    respect_section_boundaries=True,     # Respect section boundaries

    # STEM-specific settings
    preserve_math_expressions=True,      # Preserve mathematical expressions
    preserve_code_blocks=True,           # Preserve code blocks
    preserve_formulas=True,              # Preserve formulas
)
```

## Data Models

### ProcessedDocument
```python
class ProcessedDocument(BaseModel):
    id: str
    source_path: str
    format: DocumentFormat
    content: str
    metadata: DocumentMetadata
    processed_at: datetime
    original_size: int
    processed_size: int
    processing_time: float
    extraction_confidence: float
    content_quality_score: float
```

### TextChunk
```python
class TextChunk(BaseModel):
    id: str
    document_id: str
    content: str
    chunk_index: int
    parent_chunk_id: Optional[str]
    child_chunk_ids: List[str]
    start_char: int
    end_char: int
    overlap_before: str
    overlap_after: str
    metadata: DocumentMetadata
    chunk_type: str
    importance_score: float
    math_expressions: List[str]
    code_snippets: List[str]
    key_concepts: List[str]
```

### DocumentMetadata
```python
class DocumentMetadata(BaseModel):
    title: Optional[str]
    author: Optional[str]
    subject: Optional[Subject]
    topics: List[str]
    difficulty_level: Optional[DifficultyLevel]
    content_type: Optional[ContentType]
    grade_level: Optional[str]
    has_math_notation: bool
    has_code_snippets: bool
    has_diagrams: bool
    word_count: Optional[int]
    reading_level: Optional[float]
    key_terms: List[str]
    course_id: Optional[int]
    lesson_id: Optional[int]
```

## Advanced Usage

### Batch Processing
```python
async def process_multiple_documents():
    pipeline = DocumentIngestionPipeline()

    file_paths = ["doc1.pdf", "doc2.html", "doc3.md"]

    async for result in pipeline.process_batch(file_paths):
        if result.success:
            print(f"Processed: {result.document.id}")
        else:
            print(f"Failed: {result.error_message}")
```

### Directory Processing
```python
async def process_directory():
    pipeline = DocumentIngestionPipeline()

    async for result in pipeline.process_directory(
        directory_path="./documents",
        recursive=True,
        file_patterns=["*.pdf", "*.md", "*.html"]
    ):
        print(f"Processed: {result.document.metadata.title}")
```

### Incremental Updates
```python
async def handle_content_update():
    pipeline = DocumentIngestionPipeline(enable_incremental=True)

    # Initial processing
    result1 = await pipeline.process_content_string(
        content="Original content",
        doc_format=DocumentFormat.TEXT,
        document_id="doc1"
    )

    # Update content
    result2 = await pipeline.handle_incremental_update(
        document_id="doc1",
        updated_content="Updated content with more information",
        update_type="modify"
    )
```

## Performance Considerations

### Memory Management
- Documents are processed in memory but can be cleared after processing
- Configurable concurrent processing limits
- Efficient chunking algorithms minimize memory usage

### Processing Speed
- Async processing for I/O operations
- Concurrent document processing
- Optimized text processing algorithms
- Caching for repeated operations

### Quality Metrics
- Extraction confidence scoring
- Content quality assessment
- Chunking quality evaluation
- Processing statistics tracking

## Integration with RAG Systems

The processed documents and chunks are designed to integrate seamlessly with vector databases and RAG systems:

1. **Rich Metadata**: Enables sophisticated filtering and retrieval
2. **Hierarchical Structure**: Supports multi-level context retrieval
3. **STEM Optimization**: Enhanced for technical and scientific content
4. **Quality Scoring**: Enables relevance-based ranking
5. **Overlap Management**: Ensures context continuity across chunks

## Error Handling

The pipeline includes comprehensive error handling:

- **Format Detection Errors**: Graceful fallback to text processing
- **Extraction Failures**: Multiple extraction methods with fallbacks
- **Processing Errors**: Detailed error reporting and recovery
- **Validation Errors**: Input validation with helpful error messages

## Testing

Run the test suite:
```bash
python -m pytest tests/test_document_processing.py -v
```

Run the demo:
```bash
python examples/document_processing_demo.py
```

## Dependencies

Core dependencies:
- `pydantic`: Data validation and serialization
- `aiofiles`: Async file operations
- `beautifulsoup4`: HTML parsing
- `PyPDF2` & `pdfplumber`: PDF processing
- `python-docx`: DOCX processing
- `textstat`: Reading level analysis
- `markdown`: Markdown processing

## Future Enhancements

- [ ] OCR support for scanned documents
- [ ] Multi-language support
- [ ] Advanced mathematical expression parsing
- [ ] Integration with external knowledge bases
- [ ] Real-time collaborative document processing
- [ ] Advanced topic modeling
- [ ] Semantic similarity-based chunking
