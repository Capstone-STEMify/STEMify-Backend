"""
Tests for document processing pipeline.
"""

import asyncio
import tempfile
from pathlib import Path
from unittest.mock import Mock, patch

import pytest

from ai_teaching_assistant.document_processing import (
    ChunkingConfig,
    DocumentIngestionPipeline,
    DocumentProcessor,
    HierarchicalTextChunker,
    MetadataExtractor,
    STEMContentParser,
)
from ai_teaching_assistant.document_processing.models import (
    ContentType,
    DifficultyLevel,
    DocumentFormat,
    DocumentMetadata,
    ProcessedDocument,
    Subject,
    TextChunk,
)


class TestDocumentProcessor:
    """Test document processor functionality."""

    @pytest.fixture
    def processor(self):
        return DocumentProcessor()

    @pytest.mark.asyncio
    async def test_process_text_content(self, processor):
        """Test processing plain text content."""
        content = "This is a test document about mathematics. It contains equations like x = 2y + 3."

        result = await processor.process_content_string(
            content=content, doc_format=DocumentFormat.TEXT, document_id="test_doc_1"
        )

        assert result.success
        assert result.document is not None
        assert result.document.content == content
        assert result.document.format == DocumentFormat.TEXT
        assert result.document.metadata.subject == Subject.MATHEMATICS

    @pytest.mark.asyncio
    async def test_process_html_content(self, processor):
        """Test processing HTML content."""
        html_content = """
        <html>
        <head><title>Physics Lesson</title></head>
        <body>
            <h1>Newton's Laws</h1>
            <p>Force equals mass times acceleration: F = ma</p>
            <script>console.log('test');</script>
        </body>
        </html>
        """

        result = await processor.process_content_string(
            content=html_content,
            doc_format=DocumentFormat.HTML,
            document_id="test_doc_2",
        )

        assert result.success
        assert result.document is not None
        assert "Newton's Laws" in result.document.content
        assert "F = ma" in result.document.content
        assert "console.log" not in result.document.content  # Script should be removed
        assert result.document.metadata.subject == Subject.PHYSICS

    @pytest.mark.asyncio
    async def test_process_markdown_content(self, processor):
        """Test processing Markdown content."""
        markdown_content = """
        # Chemistry Basics

        ## Molecular Structure

        Water has the formula H2O. This means:
        - 2 hydrogen atoms
        - 1 oxygen atom

        ```python
        def calculate_molecular_weight():
            return 18.015  # g/mol for water
        ```
        """

        result = await processor.process_content_string(
            content=markdown_content,
            doc_format=DocumentFormat.MARKDOWN,
            document_id="test_doc_3",
        )

        assert result.success
        assert result.document is not None
        assert "Chemistry Basics" in result.document.content
        assert "H2O" in result.document.content
        assert result.document.metadata.subject == Subject.CHEMISTRY
        assert result.document.metadata.has_code_snippets

    @pytest.mark.asyncio
    async def test_process_with_metadata_override(self, processor):
        """Test processing with metadata override."""
        content = "Generic content about learning."
        metadata_override = {"subject": "biology", "course_id": 123, "lesson_id": 456}

        result = await processor.process_content_string(
            content=content,
            doc_format=DocumentFormat.TEXT,
            document_id="test_doc_4",
            metadata_override=metadata_override,
        )

        assert result.success
        assert result.document.metadata.subject == Subject.BIOLOGY
        assert result.document.metadata.course_id == 123
        assert result.document.metadata.lesson_id == 456

    def test_format_detection(self, processor):
        """Test document format detection."""
        assert processor._detect_format(Path("test.pdf")) == DocumentFormat.PDF
        assert processor._detect_format(Path("test.html")) == DocumentFormat.HTML
        assert processor._detect_format(Path("test.txt")) == DocumentFormat.TEXT
        assert processor._detect_format(Path("test.md")) == DocumentFormat.MARKDOWN
        assert processor._detect_format(Path("test.docx")) == DocumentFormat.DOCX
        assert processor._detect_format(Path("test.json")) == DocumentFormat.JSON
        assert processor._detect_format(Path("test.xyz")) is None


class TestMetadataExtractor:
    """Test metadata extraction functionality."""

    @pytest.fixture
    def extractor(self):
        return MetadataExtractor()

    @pytest.mark.asyncio
    async def test_extract_basic_metadata(self, extractor):
        """Test basic metadata extraction."""
        content = """
        # Introduction to Calculus

        Calculus is a branch of mathematics that deals with derivatives and integrals.
        The fundamental theorem of calculus connects these two concepts.

        Example: The derivative of x² is 2x.
        """

        metadata = await extractor.extract_metadata(
            content=content, doc_format=DocumentFormat.MARKDOWN
        )

        assert metadata.title == "Introduction to Calculus"
        assert metadata.subject == Subject.MATHEMATICS
        assert metadata.has_math_notation
        assert "calculus" in metadata.topics
        assert metadata.word_count > 0
        assert metadata.reading_level > 0

    @pytest.mark.asyncio
    async def test_subject_classification(self, extractor):
        """Test subject classification."""
        physics_content = "Force equals mass times acceleration. Energy is conserved in isolated systems."
        metadata = await extractor.extract_metadata(physics_content)
        assert metadata.subject == Subject.PHYSICS

        chemistry_content = (
            "Molecules are made of atoms. Chemical reactions involve bond formation."
        )
        metadata = await extractor.extract_metadata(chemistry_content)
        assert metadata.subject == Subject.CHEMISTRY

        biology_content = (
            "Cells are the basic unit of life. DNA contains genetic information."
        )
        metadata = await extractor.extract_metadata(biology_content)
        assert metadata.subject == Subject.BIOLOGY

        cs_content = (
            "Algorithms process data structures. Programming involves writing code."
        )
        metadata = await extractor.extract_metadata(cs_content)
        assert metadata.subject == Subject.COMPUTER_SCIENCE

    @pytest.mark.asyncio
    async def test_difficulty_assessment(self, extractor):
        """Test difficulty level assessment."""
        simple_content = "The cat sat on the mat. It was a nice day."
        metadata = await extractor.extract_metadata(simple_content)
        assert metadata.difficulty_level in [
            DifficultyLevel.ELEMENTARY,
            DifficultyLevel.MIDDLE,
        ]

        complex_content = """
        The sophisticated mathematical theorem demonstrates intricate relationships
        between advanced topological structures and their corresponding algebraic
        invariants through comprehensive analytical methodologies.
        """
        metadata = await extractor.extract_metadata(complex_content)
        assert metadata.difficulty_level in [
            DifficultyLevel.COLLEGE,
            DifficultyLevel.ADVANCED,
        ]

    @pytest.mark.asyncio
    async def test_content_type_identification(self, extractor):
        """Test content type identification."""
        assignment_content = (
            "Assignment 1: Complete the following problems. Due date: Friday."
        )
        metadata = await extractor.extract_metadata(assignment_content)
        assert metadata.content_type == ContentType.ASSIGNMENT

        quiz_content = "Quiz 3: Question 1: What is 2 + 2? A) 3 B) 4 C) 5"
        metadata = await extractor.extract_metadata(quiz_content)
        assert metadata.content_type == ContentType.QUIZ

        example_content = "Example 1: For instance, consider the following problem..."
        metadata = await extractor.extract_metadata(example_content)
        assert metadata.content_type == ContentType.EXAMPLE

    @pytest.mark.asyncio
    async def test_math_notation_detection(self, extractor):
        """Test mathematical notation detection."""
        math_content = (
            "The equation is $x^2 + y^2 = r^2$ and ∫f(x)dx represents integration."
        )
        metadata = await extractor.extract_metadata(math_content)
        assert metadata.has_math_notation

        no_math_content = "This is just regular text without any mathematical symbols."
        metadata = await extractor.extract_metadata(no_math_content)
        assert not metadata.has_math_notation

    @pytest.mark.asyncio
    async def test_code_detection(self, extractor):
        """Test code snippet detection."""
        code_content = """
        Here's a Python function:
        ```python
        def hello_world():
            print("Hello, World!")
        ```
        """
        metadata = await extractor.extract_metadata(code_content)
        assert metadata.has_code_snippets

        no_code_content = "This text has no code snippets at all."
        metadata = await extractor.extract_metadata(no_code_content)
        assert not metadata.has_code_snippets


class TestSTEMContentParser:
    """Test STEM content parser functionality."""

    @pytest.fixture
    def parser(self):
        return STEMContentParser()

    @pytest.fixture
    def math_metadata(self):
        metadata = DocumentMetadata()
        metadata.subject = Subject.MATHEMATICS
        metadata.has_math_notation = True
        return metadata

    @pytest.mark.asyncio
    async def test_parse_mathematical_content(self, parser, math_metadata):
        """Test mathematical content parsing."""
        content = "The integral ∫x²dx equals x³/3 + C. Also, π ≈ 3.14159."

        parsed = await parser.parse_content(content, math_metadata)

        assert "integral of" in parsed
        assert "pi" in parsed
        assert "approximately equal to" in parsed

    @pytest.mark.asyncio
    async def test_parse_physics_content(self, parser):
        """Test physics content parsing."""
        metadata = DocumentMetadata()
        metadata.subject = Subject.PHYSICS

        content = (
            "F = ma represents Newton's second law. The speed of light c = 3×10⁸ m/s."
        )

        parsed = await parser.parse_content(content, metadata)

        assert "Newton's second law" in parsed
        assert "times 10 to the power of" in parsed

    @pytest.mark.asyncio
    async def test_parse_chemistry_content(self, parser):
        """Test chemistry content parsing."""
        metadata = DocumentMetadata()
        metadata.subject = Subject.CHEMISTRY

        content = (
            "Water is H2O and carbon dioxide is CO2. The reaction is H2 + Cl2 → 2HCl."
        )

        parsed = await parser.parse_content(content, metadata)

        assert "H2O (water)" in parsed
        assert "CO2 (carbon dioxide)" in parsed

    @pytest.mark.asyncio
    async def test_parse_computer_science_content(self, parser):
        """Test computer science content parsing."""
        metadata = DocumentMetadata()
        metadata.subject = Subject.COMPUTER_SCIENCE
        metadata.has_code_snippets = True

        content = """
        Here's an algorithm:
        ```python
        def binary_search(arr, target):
            left, right = 0, len(arr) - 1
            return -1
        ```
        """

        parsed = await parser.parse_content(content, metadata)

        assert "[ALGORITHM CONCEPT:" in parsed
        assert "[CODE BLOCK" in parsed


class TestHierarchicalTextChunker:
    """Test hierarchical text chunker functionality."""

    @pytest.fixture
    def chunker(self):
        config = ChunkingConfig(
            chunk_size=500, chunk_overlap=100, enable_hierarchical=True
        )
        return HierarchicalTextChunker(config)

    @pytest.fixture
    def sample_document(self):
        content = """
        # Chapter 1: Introduction to Physics

        Physics is the study of matter and energy.

        ## Section 1.1: Classical Mechanics

        Classical mechanics deals with the motion of objects.
        Newton's laws form the foundation of classical mechanics.

        ### Force and Motion

        Force is defined as F = ma, where m is mass and a is acceleration.
        This fundamental equation describes how forces affect motion.

        ## Section 1.2: Thermodynamics

        Thermodynamics studies heat and temperature.
        The first law states that energy is conserved.
        """

        metadata = DocumentMetadata()
        metadata.subject = Subject.PHYSICS
        metadata.has_math_notation = True

        return ProcessedDocument(
            id="test_doc",
            source_path="test.md",
            format=DocumentFormat.MARKDOWN,
            content=content,
            metadata=metadata,
            original_size=len(content),
            processed_size=len(content),
            processing_time=0.1,
        )

    @pytest.mark.asyncio
    async def test_hierarchical_chunking(self, chunker, sample_document):
        """Test hierarchical chunking with sections."""
        chunks = await chunker.chunk_document(sample_document)

        assert len(chunks) > 0

        # Check for different chunk types
        chunk_types = {chunk.chunk_type for chunk in chunks}
        assert (
            "section" in chunk_types
            or "paragraph" in chunk_types
            or "content" in chunk_types
        )

        # Check that chunks have proper metadata
        for chunk in chunks:
            assert chunk.document_id == sample_document.id
            assert chunk.content.strip()
            assert chunk.start_char >= 0
            assert chunk.end_char > chunk.start_char
            assert chunk.metadata.subject == Subject.PHYSICS

    @pytest.mark.asyncio
    async def test_chunk_overlap(self, chunker, sample_document):
        """Test that chunks have proper overlap."""
        chunks = await chunker.chunk_document(sample_document)

        # Check overlap between consecutive chunks
        for i in range(len(chunks) - 1):
            current_chunk = chunks[i]
            next_chunk = chunks[i + 1]

            # Should have some overlap or be adjacent
            assert (
                current_chunk.end_char
                >= next_chunk.start_char - chunker.config.chunk_overlap
                or current_chunk.overlap_after
                or next_chunk.overlap_before
            )

    @pytest.mark.asyncio
    async def test_stem_content_preservation(self, chunker, sample_document):
        """Test that STEM content is properly preserved in chunks."""
        chunks = await chunker.chunk_document(sample_document)

        # Find chunk with mathematical content
        math_chunks = [chunk for chunk in chunks if chunk.math_expressions]
        assert len(math_chunks) > 0

        # Check that F = ma is preserved
        formula_found = any("F = ma" in chunk.content for chunk in chunks)
        assert formula_found

    @pytest.mark.asyncio
    async def test_importance_scoring(self, chunker, sample_document):
        """Test chunk importance scoring."""
        chunks = await chunker.chunk_document(sample_document)

        # All chunks should have importance scores
        for chunk in chunks:
            assert 0.0 <= chunk.importance_score <= 2.0

        # Chunks with definitions or key concepts should have higher scores
        definition_chunks = [
            chunk for chunk in chunks if "defined as" in chunk.content.lower()
        ]
        if definition_chunks:
            avg_definition_score = sum(
                chunk.importance_score for chunk in definition_chunks
            ) / len(definition_chunks)
            avg_all_score = sum(chunk.importance_score for chunk in chunks) / len(
                chunks
            )
            assert avg_definition_score >= avg_all_score


class TestDocumentIngestionPipeline:
    """Test document ingestion pipeline functionality."""

    @pytest.fixture
    def pipeline(self):
        config = ChunkingConfig(chunk_size=300, chunk_overlap=50)
        return DocumentIngestionPipeline(
            chunking_config=config, max_concurrent_processing=2
        )

    @pytest.mark.asyncio
    async def test_process_content_string(self, pipeline):
        """Test processing content from string."""
        content = """
        # Mathematics Lesson

        This lesson covers basic algebra.

        The equation x + 2 = 5 has the solution x = 3.
        """

        result = await pipeline.process_content_string(
            content=content,
            doc_format=DocumentFormat.MARKDOWN,
            document_id="test_lesson_1",
        )

        assert result.success
        assert result.document is not None
        assert len(result.chunks) > 0
        assert result.total_chunks == len(result.chunks)
        assert result.document.metadata.subject == Subject.MATHEMATICS

    @pytest.mark.asyncio
    async def test_incremental_update(self, pipeline):
        """Test incremental document updates."""
        # First, process initial content
        initial_content = "Initial lesson content about physics."

        result1 = await pipeline.process_content_string(
            content=initial_content,
            doc_format=DocumentFormat.TEXT,
            document_id="incremental_test",
        )

        assert result1.success

        # Then, update with new content
        updated_content = (
            "Updated lesson content about physics with more details and examples."
        )

        result2 = await pipeline.handle_incremental_update(
            document_id="incremental_test",
            updated_content=updated_content,
            update_type="modify",
        )

        assert result2 is not None
        assert result2.success
        assert len(result2.chunks) > 0

    @pytest.mark.asyncio
    async def test_processing_statistics(self, pipeline):
        """Test processing statistics tracking."""
        # Process some content
        await pipeline.process_content_string(
            content="Test content 1",
            doc_format=DocumentFormat.TEXT,
            document_id="stats_test_1",
        )

        await pipeline.process_content_string(
            content="Test content 2",
            doc_format=DocumentFormat.TEXT,
            document_id="stats_test_2",
        )

        stats = await pipeline.get_processing_statistics()

        assert stats["total_processed"] == 2
        assert stats["total_chunks"] > 0
        assert stats["documents_in_memory"] == 2
        assert stats["processing_errors"] == 0

    @pytest.mark.asyncio
    async def test_document_info_retrieval(self, pipeline):
        """Test document information retrieval."""
        content = "Test document for info retrieval."
        doc_id = "info_test"

        result = await pipeline.process_content_string(
            content=content, doc_format=DocumentFormat.TEXT, document_id=doc_id
        )

        assert result.success

        doc_info = await pipeline.get_document_info(doc_id)

        assert doc_info is not None
        assert doc_info["document"]["id"] == doc_id
        assert doc_info["last_updated"] is not None
        assert doc_info["content_hash"] is not None

    @pytest.mark.asyncio
    async def test_clear_processed_documents(self, pipeline):
        """Test clearing processed documents."""
        # Process some documents
        await pipeline.process_content_string(
            "Content 1", DocumentFormat.TEXT, "clear_test_1"
        )
        await pipeline.process_content_string(
            "Content 2", DocumentFormat.TEXT, "clear_test_2"
        )

        stats_before = await pipeline.get_processing_statistics()
        assert stats_before["documents_in_memory"] == 2

        # Clear specific document
        await pipeline.clear_processed_documents(["clear_test_1"])

        stats_after = await pipeline.get_processing_statistics()
        assert stats_after["documents_in_memory"] == 1

        # Clear all documents
        await pipeline.clear_processed_documents()

        stats_final = await pipeline.get_processing_statistics()
        assert stats_final["documents_in_memory"] == 0


@pytest.mark.asyncio
async def test_integration_full_pipeline():
    """Test full integration of document processing pipeline."""
    # Create pipeline
    config = ChunkingConfig(
        chunk_size=400,
        chunk_overlap=80,
        enable_hierarchical=True,
        preserve_math_expressions=True,
    )
    pipeline = DocumentIngestionPipeline(chunking_config=config)

    # Test content with multiple STEM subjects
    content = """
    # STEM Education Guide

    ## Mathematics Section

    The quadratic formula is x = (-b ± √(b²-4ac)) / 2a.
    This formula solves equations of the form ax² + bx + c = 0.

    ## Physics Section

    Newton's second law states that F = ma.
    Energy is conserved: E = mc².

    ## Chemistry Section

    Water (H2O) is essential for life.
    The reaction 2H2 + O2 → 2H2O produces water.

    ## Computer Science Section

    ```python
    def factorial(n):
        if n <= 1:
            return 1
        return n * factorial(n-1)
    ```
    """

    # Process the content
    result = await pipeline.process_content_string(
        content=content,
        doc_format=DocumentFormat.MARKDOWN,
        document_id="integration_test",
        metadata_override={"course_id": 101, "lesson_id": 5},
    )

    # Verify results
    assert result.success
    assert result.document is not None
    assert len(result.chunks) > 0

    # Check document metadata
    doc = result.document
    assert doc.metadata.course_id == 101
    assert doc.metadata.lesson_id == 5
    assert doc.metadata.has_math_notation
    assert doc.metadata.has_code_snippets

    # Check chunks
    chunks = result.chunks

    # Should have chunks with different types of content
    math_chunks = [c for c in chunks if c.math_expressions]
    code_chunks = [c for c in chunks if c.code_snippets]

    assert len(math_chunks) > 0
    assert len(code_chunks) > 0

    # Check that important formulas are preserved
    formula_preserved = any(
        "quadratic formula" in chunk.content.lower() for chunk in chunks
    )
    assert formula_preserved

    # Check hierarchical structure
    section_chunks = [c for c in chunks if c.chunk_type == "section"]
    content_chunks = [c for c in chunks if c.chunk_type == "content"]

    # Should have some hierarchical organization
    assert len(section_chunks) > 0 or len(content_chunks) > 0

    # Verify processing statistics
    stats = await pipeline.get_processing_statistics()
    assert stats["total_processed"] == 1
    assert stats["total_chunks"] == len(chunks)
    assert stats["processing_errors"] == 0
