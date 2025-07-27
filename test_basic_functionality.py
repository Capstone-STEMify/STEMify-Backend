"""
Basic functionality test for document processing pipeline.
"""

import asyncio

from ai_teaching_assistant.document_processing import (
    ChunkingConfig,
    DocumentIngestionPipeline,
    DocumentProcessor,
)
from ai_teaching_assistant.document_processing.models import DocumentFormat


async def test_basic_functionality():
    """Test basic document processing functionality."""

    # Test document processor
    processor = DocumentProcessor()

    content = """
    # Mathematics Lesson: Quadratic Equations

    A quadratic equation is an equation of the form ax² + bx + c = 0.

    The quadratic formula is: x = (-b ± √(b²-4ac)) / 2a

    Example: Solve x² - 5x + 6 = 0
    Using the quadratic formula:
    x = (5 ± √(25-24)) / 2 = (5 ± 1) / 2

    So x = 3 or x = 2
    """

    print("Testing document processor...")
    result = await processor.process_content_string(
        content=content,
        doc_format=DocumentFormat.MARKDOWN,
        document_id="test_math_lesson",
    )

    if result.success:
        print(f"✓ Document processed successfully")
        print(f"  - Subject: {result.document.metadata.subject}")
        print(f"  - Has math notation: {result.document.metadata.has_math_notation}")
        print(f"  - Word count: {result.document.metadata.word_count}")
        print(f"  - Content length: {len(result.document.content)} chars")
    else:
        print(f"✗ Document processing failed: {result.error_message}")
        return

    # Test ingestion pipeline
    print("\nTesting ingestion pipeline...")
    config = ChunkingConfig(chunk_size=300, chunk_overlap=50, enable_hierarchical=True)
    pipeline = DocumentIngestionPipeline(chunking_config=config)

    pipeline_result = await pipeline.process_content_string(
        content=content, doc_format=DocumentFormat.MARKDOWN, document_id="test_pipeline"
    )

    if pipeline_result.success:
        print(f"✓ Pipeline processed successfully")
        print(f"  - Number of chunks: {len(pipeline_result.chunks)}")
        print(f"  - Processing time: {pipeline_result.processing_time:.3f}s")

        # Show chunk details
        for i, chunk in enumerate(pipeline_result.chunks[:3]):  # Show first 3 chunks
            print(
                f"  - Chunk {i+1}: {len(chunk.content)} chars, type: {chunk.chunk_type}"
            )
            if chunk.math_expressions:
                print(f"    Math expressions: {chunk.math_expressions[:2]}")
    else:
        print(f"✗ Pipeline processing failed: {pipeline_result.error_message}")
        return

    print("\n✓ All tests passed!")


if __name__ == "__main__":
    asyncio.run(test_basic_functionality())
