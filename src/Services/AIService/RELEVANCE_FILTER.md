# Relevance Filter Implementation

## ✅ Complete

Đã implement **Relevance Filter** để filter documents sau khi rerank, chỉ giữ lại những documents thực sự relevant.

---

## Components

### 1. RelevanceFilter ✅

**File:** `app/core/reranker/relevance_filter.py`

**Features:**
- ✅ Filter by rerank score threshold
- ✅ Filter by confidence score
- ✅ Filter by combined score (weighted combination)
- ✅ **Adaptive threshold** - Tự động adjust threshold dựa trên score distribution
- ✅ Percentile-based filtering
- ✅ Detailed filter metadata

**Filtering Criteria:**
1. **Rerank Score**: Must be >= threshold
2. **Confidence Score**: Must be >= MIN_CONFIDENCE_SCORE
3. **Combined Score**: Must be >= MIN_COMBINED_SCORE
   - Combined = (rerank_score × 0.5) + (confidence_score × 0.3) + (retrieval_score × 0.2)

**Adaptive Threshold Strategies:**
- **Well-distributed scores** (std > 0.1): Use 30th percentile
- **Clustered scores** (std > 0.05): Use mean - std_dev
- **Very low scores**: Use median × 0.8

---

### 2. Integration với Hybrid Retriever ✅

**File:** `app/core/rag/hybrid_retriever.py`

**Pipeline:**
```
Query
  ↓
Hybrid Retriever
  ├─→ Vector Retrieval
  └─→ Graph Retrieval
  ↓
Result Merger
  ↓
Reranker
  ↓
Relevance Filter ✅ (NEW!)
  ├─→ Filter by rerank score
  ├─→ Filter by confidence
  └─→ Filter by combined score
  ↓
Final Filtered Results (top_k)
```

**Usage:**
```python
# Filter is automatically enabled if ENABLE_RELEVANCE_FILTER=True
hybrid_retriever = HybridRetriever(
    vector_retriever=vector_retriever,
    graph_retriever=graph_retriever,
    reranker=reranker,
    relevance_filter=relevance_filter  # Optional, auto-created from settings
)

results = await hybrid_retriever.retrieve(
    query="Which students are struggling?",
    top_k=5  # Final count after filtering
)
```

---

## Configuration

**Settings:** `app/infrastructure/config/settings.py`

```python
# Relevance Filtering
ENABLE_RELEVANCE_FILTER: bool = True
MIN_RERANK_SCORE: float = 0.3  # Minimum rerank score to keep
MIN_COMBINED_SCORE: float = 0.4  # Minimum combined score
USE_ADAPTIVE_THRESHOLD: bool = True  # Adapt threshold based on distribution
```

**Environment Variables:**
```bash
ENABLE_RELEVANCE_FILTER=true
MIN_RERANK_SCORE=0.3
MIN_COMBINED_SCORE=0.4
USE_ADAPTIVE_THRESHOLD=true
```

---

## Filter Methods

### 1. Standard Filter

```python
filter = RelevanceFilter(
    min_rerank_score=0.3,
    min_confidence_score=0.5,
    min_combined_score=0.4,
    use_adaptive_threshold=True
)

filtered = filter.filter(documents, query)
```

### 2. Percentile Filter

```python
filter = RelevanceFilter()
# Keep top 30% (filter out bottom 70%)
filtered = filter.filter_by_top_percentile(documents, percentile=30.0)
```

---

## Filter Metadata

After filtering, documents have additional metadata:

```python
{
    "document_id": "doc1",
    "rerank_score": 0.85,
    "confidence_score": 0.90,
    "filtered": True,
    "filter_metadata": {
        "rerank_score": 0.85,
        "confidence_score": 0.90,
        "combined_score": 0.87,
        "threshold_used": 0.35  # Adaptive threshold
    }
}
```

---

## Testing

**Test Script:** `scripts/test_relevance_filter.py`

**Run:**
```bash
cd src/Services/AIService
python scripts/test_relevance_filter.py
```

**Test Cases:**
1. ✅ Default filter (min_rerank_score=0.3)
2. ✅ Adaptive threshold filter
3. ✅ Strict filter (min_rerank_score=0.5)
4. ✅ Percentile filter (top 30%)

---

## Benefits

1. **Quality Improvement**: Chỉ giữ lại documents thực sự relevant
2. **Noise Reduction**: Loại bỏ documents có score thấp
3. **Adaptive**: Tự động adjust threshold dựa trên distribution
4. **Configurable**: Có thể tune thresholds theo use case
5. **Transparent**: Log và metadata cho debugging

---

## Pipeline Flow

```
Retrieved: 20 documents
  ↓
Reranked: 15 documents (top 15 from reranker)
  ↓
Filtered: 8 documents (meet relevance thresholds)
  ↓
Final: 5 documents (top_k=5)
```

---

## Files Created

1. `app/core/reranker/relevance_filter.py` - Filter implementation
2. `scripts/test_relevance_filter.py` - Test script

## Files Updated

1. `app/core/reranker/__init__.py` - Export RelevanceFilter
2. `app/core/rag/hybrid_retriever.py` - Integrated filter
3. `app/infrastructure/config/settings.py` - Added filter config

---

## Status

✅ **Relevance Filter - COMPLETE**

Pipeline bây giờ:
1. ✅ Document Ingestion
2. ✅ Hybrid Retrieval
3. ✅ Reranker
4. ✅ **Filter by Relevance** ← NEW!

Ready for Phase 4: LLM Generation!


  
  