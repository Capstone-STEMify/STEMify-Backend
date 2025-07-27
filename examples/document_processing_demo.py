"""
Document Processing Pipeline Demo

This demo shows how to use the AI Teaching Assistant's document processing pipeline
to ingest, process, and chunk educational content for RAG applications.
"""

import asyncio
import json
from pathlib import Path

from ai_teaching_assistant.document_processing import (
    ChunkingConfig,
    DocumentIngestionPipeline,
)
from ai_teaching_assistant.document_processing.models import DocumentFormat


async def demo_text_processing():
    """Demo processing different types of educational content."""

    print("=" * 60)
    print("AI Teaching Assistant - Document Processing Demo")
    print("=" * 60)

    # Configure chunking
    config = ChunkingConfig(
        chunk_size=500,
        chunk_overlap=100,
        enable_hierarchical=True,
        preserve_math_expressions=True,
        preserve_code_blocks=True,
    )

    # Create pipeline
    pipeline = DocumentIngestionPipeline(chunking_config=config)

    # Sample educational content
    samples = [
        {
            "title": "Physics - Newton's Laws",
            "format": DocumentFormat.MARKDOWN,
            "content": """
# Newton's Laws of Motion

## First Law (Law of Inertia)
An object at rest stays at rest and an object in motion stays in motion
with the same speed and in the same direction unless acted upon by an
unbalanced force.

## Second Law
The acceleration of an object is directly proportional to the net force
acting on it and inversely proportional to its mass.

**Formula:** F = ma

Where:
- F = Force (Newtons)
- m = mass (kg)
- a = acceleration (m/s²)

## Third Law
For every action, there is an equal and opposite reaction.

### Example Problem
A 10 kg object experiences a force of 50 N. What is its acceleration?

**Solution:**
Using F = ma:
a = F/m = 50 N / 10 kg = 5 m/s²
""",
        },
        {
            "title": "Computer Science - Algorithms",
            "format": DocumentFormat.MARKDOWN,
            "content": """
# Introduction to Algorithms

## What is an Algorithm?
An algorithm is a step-by-step procedure for solving a problem or
completing a task.

## Binary Search Algorithm
Binary search is an efficient algorithm for finding an item from a
sorted list of items.

```python
def binary_search(arr, target):
    left, right = 0, len(arr) - 1

    while left <= right:
        mid = (left + right) // 2

        if arr[mid] == target:
            return mid
        elif arr[mid] < target:
            left = mid + 1
        else:
            right = mid - 1

    return -1  # Target not found
```

### Time Complexity
- Best case: O(1)
- Average case: O(log n)
- Worst case: O(log n)

### Space Complexity
O(1) for iterative implementation
""",
        },
        {
            "title": "Chemistry - Chemical Reactions",
            "format": DocumentFormat.TEXT,
            "content": """
Chemical Reactions and Stoichiometry

A chemical reaction is a process that leads to the transformation of one set of chemical substances to another.

Balancing Chemical Equations:
The law of conservation of mass states that matter cannot be created or destroyed in a chemical reaction.

Example: Combustion of Methane
CH4 + 2O2 → CO2 + 2H2O

This equation shows:
- 1 molecule of methane (CH4)
- 2 molecules of oxygen (O2)
- Produces 1 molecule of carbon dioxide (CO2)
- And 2 molecules of water (H2O)

Stoichiometry allows us to calculate quantities in chemical reactions using mole ratios.
""",
        },
    ]

    # Process each sample
    for i, sample in enumerate(samples, 1):
        print(f"\n{i}. Processing: {sample['title']}")
        print("-" * 50)

        result = await pipeline.process_content_string(
            content=sample["content"],
            doc_format=sample["format"],
            document_id=f"demo_doc_{i}",
            metadata_override={"title": sample["title"], "content_type": "lesson"},
        )

        if result.success:
            doc = result.document
            chunks = result.chunks

            print(f"✓ Successfully processed")
            print(f"  Subject: {doc.metadata.subject}")
            print(f"  Difficulty: {doc.metadata.difficulty_level}")
            print(f"  Word count: {doc.metadata.word_count}")
            print(f"  Has math notation: {doc.metadata.has_math_notation}")
            print(f"  Has code snippets: {doc.metadata.has_code_snippets}")
            print(f"  Key topics: {', '.join(doc.metadata.topics[:3])}")
            print(f"  Processing time: {result.processing_time:.3f}s")
            print(f"  Number of chunks: {len(chunks)}")

            # Show chunk details
            for j, chunk in enumerate(chunks):
                print(
                    f"    Chunk {j+1}: {len(chunk.content)} chars, "
                    f"type: {chunk.chunk_type}, "
                    f"importance: {chunk.importance_score:.2f}"
                )

                if chunk.math_expressions:
                    print(f"      Math: {chunk.math_expressions[:2]}")
                if chunk.code_snippets:
                    print(f"      Code: Found {len(chunk.code_snippets)} snippets")
                if chunk.key_concepts:
                    print(f"      Concepts: {', '.join(chunk.key_concepts[:3])}")
        else:
            print(f"✗ Processing failed: {result.error_message}")

    # Show pipeline statistics
    print(f"\n{'='*60}")
    print("Pipeline Statistics")
    print(f"{'='*60}")

    stats = await pipeline.get_processing_statistics()
    print(f"Total documents processed: {stats['total_processed']}")
    print(f"Total chunks created: {stats['total_chunks']}")
    print(f"Average chunks per document: {stats['average_chunks_per_document']:.1f}")
    print(f"Documents in memory: {stats['documents_in_memory']}")
    print(f"Processing errors: {stats['processing_errors']}")


async def demo_incremental_updates():
    """Demo incremental document updates."""

    print(f"\n{'='*60}")
    print("Incremental Updates Demo")
    print(f"{'='*60}")

    config = ChunkingConfig(chunk_size=300, chunk_overlap=50)
    pipeline = DocumentIngestionPipeline(
        chunking_config=config, enable_incremental=True
    )

    # Initial content
    initial_content = """
# Biology Lesson: Cell Structure

## Introduction
Cells are the basic units of life. All living organisms are composed of cells.

## Cell Types
There are two main types of cells:
1. Prokaryotic cells (bacteria)
2. Eukaryotic cells (plants, animals, fungi)
"""

    print("1. Processing initial content...")
    result1 = await pipeline.process_content_string(
        content=initial_content,
        doc_format=DocumentFormat.MARKDOWN,
        document_id="biology_lesson",
    )

    if result1.success:
        print(f"   ✓ Initial processing: {len(result1.chunks)} chunks")

    # Updated content
    updated_content = """
# Biology Lesson: Cell Structure

## Introduction
Cells are the basic units of life. All living organisms are composed of cells.

## Cell Types
There are two main types of cells:
1. Prokaryotic cells (bacteria)
2. Eukaryotic cells (plants, animals, fungi)

## Cell Organelles
Eukaryotic cells contain various organelles:
- Nucleus: Contains DNA
- Mitochondria: Powerhouse of the cell
- Ribosomes: Protein synthesis
- Endoplasmic Reticulum: Transport system

## Cell Membrane
The cell membrane controls what enters and exits the cell.
It is selectively permeable.
"""

    print("2. Processing incremental update...")
    result2 = await pipeline.handle_incremental_update(
        document_id="biology_lesson",
        updated_content=updated_content,
        update_type="modify",
    )

    if result2 and result2.success:
        print(f"   ✓ Incremental update: {len(result2.chunks)} chunks")
        print(
            f"   Content expanded from {len(initial_content)} to {len(updated_content)} chars"
        )

    # Show document info
    doc_info = await pipeline.get_document_info("biology_lesson")
    if doc_info:
        print(f"   Document info:")
        print(f"     Last updated: {doc_info['last_updated']}")
        print(f"     Chunk count: {doc_info['chunk_count']}")


if __name__ == "__main__":
    asyncio.run(demo_text_processing())
    asyncio.run(demo_incremental_updates())
