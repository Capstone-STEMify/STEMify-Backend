"""
Demo script for vector database and embedding system.
"""

import asyncio
import os
import sys

# Add src to path
sys.path.insert(
    0,
    os.path.join(
        os.path.dirname(__file__), "..", "src", "ai_teaching_assistant", "vector_db"
    ),
)

from models import (
    BatchProcessingConfig,
    SearchConfig,
    VectorDocument,
    VectorStoreConfig,
)


async def demo_vector_db():
    """Demonstrate vector database functionality."""
    print("🚀 Vector Database Demo")
    print("=" * 50)

    # Create sample documents
    documents = [
        VectorDocument(
            content="Python is a high-level programming language known for its simplicity and readability.",
            metadata={"topic": "programming", "language": "python"},
            course_id=1,
            lesson_id=1,
        ),
        VectorDocument(
            content="Machine learning is a subset of artificial intelligence that enables computers to learn without being explicitly programmed.",
            metadata={"topic": "ai", "subtopic": "machine_learning"},
            course_id=1,
            lesson_id=2,
        ),
        VectorDocument(
            content="Vector databases are specialized databases designed to store and query high-dimensional vectors efficiently.",
            metadata={"topic": "databases", "subtopic": "vector_db"},
            course_id=2,
            lesson_id=1,
        ),
        VectorDocument(
            content="Natural language processing (NLP) is a branch of AI that helps computers understand and interpret human language.",
            metadata={"topic": "ai", "subtopic": "nlp"},
            course_id=1,
            lesson_id=3,
        ),
        VectorDocument(
            content="FastAPI is a modern, fast web framework for building APIs with Python based on standard Python type hints.",
            metadata={"topic": "programming", "framework": "fastapi"},
            course_id=2,
            lesson_id=2,
        ),
    ]

    print(f"📄 Created {len(documents)} sample documents")

    # Display document information
    for i, doc in enumerate(documents, 1):
        print(f"\n{i}. {doc.content[:60]}...")
        print(f"   📚 Course: {doc.course_id}, Lesson: {doc.lesson_id}")
        print(f"   🏷️  Metadata: {doc.metadata}")

    print("\n" + "=" * 50)
    print("✅ Vector Database Demo completed successfully!")
    print("\nNote: This demo shows the data models and structure.")
    print("For full functionality (embeddings, search), you would need:")
    print("- Chroma vector database")
    print("- Sentence transformers")
    print("- Proper environment setup")


def demo_search_config():
    """Demonstrate search configuration."""
    print("\n🔍 Search Configuration Demo")
    print("-" * 30)

    # Default configuration
    default_config = SearchConfig()
    print(
        f"Default config: top_k={default_config.top_k}, threshold={default_config.similarity_threshold}"
    )

    # Custom configuration
    custom_config = SearchConfig(
        top_k=5,
        similarity_threshold=0.7,
        metadata_filters={"topic": "ai"},
        rerank=True,
        rerank_top_k=20,
    )
    print(
        f"Custom config: top_k={custom_config.top_k}, threshold={custom_config.similarity_threshold}"
    )
    print(f"Metadata filters: {custom_config.metadata_filters}")
    print(f"Re-ranking: {custom_config.rerank} (top_k: {custom_config.rerank_top_k})")


def demo_batch_processing():
    """Demonstrate batch processing configuration."""
    print("\n⚡ Batch Processing Demo")
    print("-" * 30)

    config = BatchProcessingConfig(
        batch_size=50,
        max_workers=2,
        enable_progress_tracking=True,
        save_intermediate_results=True,
    )

    print(f"Batch size: {config.batch_size}")
    print(f"Max workers: {config.max_workers}")
    print(f"Progress tracking: {config.enable_progress_tracking}")
    print(f"Save intermediate: {config.save_intermediate_results}")


def demo_vector_store_config():
    """Demonstrate vector store configuration."""
    print("\n🗄️  Vector Store Configuration Demo")
    print("-" * 30)

    config = VectorStoreConfig(
        collection_name="ai_teaching_demo",
        persist_directory="./demo_chroma_db",
        distance_function="cosine",
        max_batch_size=500,
    )

    print(f"Collection: {config.collection_name}")
    print(f"Directory: {config.persist_directory}")
    print(f"Distance function: {config.distance_function}")
    print(f"Max batch size: {config.max_batch_size}")


async def main():
    """Run all demos."""
    try:
        await demo_vector_db()
        demo_search_config()
        demo_batch_processing()
        demo_vector_store_config()

        print("\n" + "=" * 50)
        print("🎉 All demos completed successfully!")

    except Exception as e:
        print(f"❌ Demo failed: {e}")
        import traceback

        traceback.print_exc()


if __name__ == "__main__":
    asyncio.run(main())
