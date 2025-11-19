# Phase 2: Hybrid Retrieval Implementation

## Overview

Đã hoàn thành implementation của **Hybrid Retrieval** - kết hợp Vector Search (Qdrant) và Graph Traversal (Neo4j) để retrieve documents cho RAG pipeline.

## Components Implemented

### 1. Vector Retriever (`app/core/rag/vector_retriever.py`)

**Responsibilities:**
- Generate query embeddings từ natural language query
- Search trong Qdrant vector store
- Format results với provenance tracking

**Key Features:**
- ✅ Query embedding generation
- ✅ Metadata filtering support
- ✅ Score threshold filtering
- ✅ Provenance tracking
- ✅ Confidence score integration

**Usage:**
```python
vector_retriever = VectorRetriever(vector_store, embedding_pipeline)
results = await vector_retriever.retrieve(
    query="Which students are struggling?",
    top_k=10,
    filters={"classroom_id": "123"}
)
```

---

### 2. Graph Retriever (`app/core/graph/retriever.py`)

**Responsibilities:**
- Extract entities từ natural language query
- Traverse knowledge graph từ entities
- Convert graph paths thành documents
- Format results với provenance

**Key Features:**
- ✅ Entity extraction (classroom, student, topic, quiz, assignment)
- ✅ Graph traversal với configurable depth
- ✅ Keyword search fallback
- ✅ Path-to-document conversion
- ✅ Relevance scoring based on path depth

**Entity Extraction Patterns:**
- Classroom: "classroom 123", "class 7A"
- Student: "student Tuấn", "student 123"
- Topic: "topic Mạch điện", "chủ đề Force"
- Quiz: "quiz 456"
- Assignment: "assignment 789"

**Usage:**
```python
graph_retriever = GraphRetriever(graph_client)
results = await graph_retriever.retrieve(
    query="Show me students struggling with electrical circuits",
    max_depth=3,
    limit=100
)
```

---

### 3. Result Merger (`app/core/rag/result_merger.py`)

**Responsibilities:**
- Merge results từ vector và graph retrievers
- Deduplicate by document_id
- Normalize scores từ different sources
- Calculate combined scores với weights
- Rank final results

**Key Features:**
- ✅ Score normalization (min-max)
- ✅ Weighted score combination
- ✅ Deduplication logic
- ✅ Multi-source boost (10% boost nếu document xuất hiện ở cả 2 sources)
- ✅ Provenance merging

**Score Calculation:**
```
combined_score = (vector_weight * vector_score) + (graph_weight * graph_score)
if document in both sources:
    combined_score *= 1.1  # 10% boost
```

**Usage:**
```python
merger = ResultMerger(
    vector_weight=0.6,
    graph_weight=0.4
)
merged = merger.merge(vector_results, graph_results, top_k=10)
```

---

### 4. Hybrid Retriever (`app/core/rag/hybrid_retriever.py`)

**Responsibilities:**
- Orchestrate vector và graph retrieval
- Merge results
- Provide unified interface

**Key Features:**
- ✅ Unified retrieval interface
- ✅ Configurable source usage (vector-only, graph-only, or both)
- ✅ Error handling per source
- ✅ Top-K limiting

**Usage:**
```python
hybrid_retriever = HybridRetriever(
    vector_retriever=vector_retriever,
    graph_retriever=graph_retriever,
    result_merger=result_merger
)

# Hybrid retrieval
results = await hybrid_retriever.retrieve(
    query="Which students need help?",
    top_k=10,
    filters={"classroom_id": "123"}
)

# Vector-only
vector_results = await hybrid_retriever.retrieve_vector_only(
    query="...",
    top_k=10
)

# Graph-only
graph_results = await hybrid_retriever.retrieve_graph_only(
    query="...",
    top_k=10
)
```

---

## Architecture

```
Query
  ↓
Hybrid Retriever
  ├─→ Vector Retriever
  │     ├─→ Embedding Pipeline (query → embedding)
  │     └─→ Vector Store (Qdrant search)
  │
  └─→ Graph Retriever
        ├─→ Entity Extraction
        └─→ Graph Client (Neo4j traversal)
  ↓
Result Merger
  ├─→ Normalize scores
  ├─→ Deduplicate
  ├─→ Combine scores
  └─→ Rank results
  ↓
Merged Results
```

---

## Result Format

Mỗi result có format:

```python
{
    "document_id": "student_123",
    "content": "Student performance content...",
    "metadata": {
        "document_type": "student",
        "classroom_id": "classroom_1",
        # ... other metadata
    },
    "retrieval_sources": ["vector", "graph"],  # or ["vector"] or ["graph"]
    "retrieval_score": 0.85,  # Combined score [0, 1]
    "confidence_score": 0.82,  # Average confidence
    "provenance": {
        "merged_at": "2024-01-01T12:00:00",
        "sources": ["vector", "graph"],
        "vector_provenance": {...},
        "graph_provenance": {...},
        "score_breakdown": {
            "vector": 0.9,
            "graph": 0.8
        }
    }
}
```

---

## Configuration

Settings trong `app/infrastructure/config/settings.py`:

```python
# Retrieval settings
VECTOR_SEARCH_TOP_K: int = 20  # Initial retrieval
RERANK_TOP_K: int = 5  # After reranking
GRAPH_TRAVERSAL_DEPTH: int = 3  # Max graph depth
MIN_CONFIDENCE_SCORE: float = 0.5  # Minimum confidence
```

---

## Testing

Test script: `scripts/test_hybrid_retrieval.py`

```bash
python scripts/test_hybrid_retrieval.py
```

Test cases:
- Hybrid retrieval (vector + graph)
- Vector-only retrieval
- Graph-only retrieval
- Multiple queries

---

## Integration với RAG Pipeline

Hybrid Retriever sẽ được sử dụng trong RAG pipeline như sau:

```python
# 1. Retrieve documents
results = await hybrid_retriever.retrieve(query, top_k=20)

# 2. Rerank (Phase 3 - next)
reranked = await reranker.rerank(query, results, top_k=5)

# 3. Generate (Phase 4 - next)
insight = await llm_client.generate(query, reranked)
```

---

## Next Steps

1. ✅ **Hybrid Retrieval** - COMPLETE
2. ⏭️ **Reranker** - Next phase
3. ⏭️ **LLM Generation** - Next phase
4. ⏭️ **Graph Reasoning Engine** - Future
5. ⏭️ **Agent Layer** - Future

---

## Notes

### Entity Extraction Limitations

Hiện tại entity extraction sử dụng regex patterns. Có thể enhance với:
- Named Entity Recognition (NER) model
- LLM-based entity extraction
- Graph-based entity linking

### Score Normalization

Sử dụng min-max normalization. Có thể thử:
- Z-score normalization
- Quantile normalization
- Learned normalization weights

### Deduplication

Hiện tại deduplicate by `document_id`. Có thể enhance với:
- Semantic similarity deduplication
- Content-based deduplication
- Fuzzy matching

---

## Files Created

1. `app/core/rag/vector_retriever.py` - Vector retrieval
2. `app/core/graph/retriever.py` - Graph retrieval
3. `app/core/rag/result_merger.py` - Result merging
4. `app/core/rag/hybrid_retriever.py` - Hybrid orchestrator
5. `scripts/test_hybrid_retrieval.py` - Test script

## Files Updated

1. `app/core/rag/retriever.py` - Export modules
2. `app/core/rag/__init__.py` - Export new modules
3. `app/core/graph/__init__.py` - Export GraphRetriever

---

## Status

✅ **Phase 2: Hybrid Retrieval - COMPLETE**

Ready for Phase 3: Reranker implementation.

