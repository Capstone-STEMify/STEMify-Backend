#   Phase 3: Reranker Implementation

## ✅ Complete

Phase 3 đã hoàn thành với đầy đủ reranker implementations và integration.

---

## Components Implemented

### 1. Base Reranker Interface ✅

**File:** `app/core/reranker/base_reranker.py`

**Features:**
- Abstract base class `BaseReranker`
- Standard interface: `rerank(query, documents, top_k)`
- Metadata enrichment (rerank_score, rerank_rank, rerank_timestamp)
- Score combination (original retrieval score + rerank score)

**Interface:**
```python
class BaseReranker(ABC):
    async def rerank(
        self,
        query: str,
        documents: List[Dict[str, Any]],
        top_k: int = 5
    ) -> List[Dict[str, Any]]:
        pass
```

---

### 2. Cohere Reranker ✅

**File:** `app/core/reranker/cohere_reranker.py`

**Features:**
- ✅ Cohere Rerank API integration
- ✅ Configurable model (default: `rerank-english-v3.0`)
- ✅ Async execution via executor
- ✅ Error handling với fallback
- ✅ Score normalization

**Usage:**
```python
reranker = CohereReranker(
    api_key="your_cohere_key",
    model="rerank-english-v3.0"
)
results = await reranker.rerank(query, documents, top_k=5)
```

**Requirements:**
- `cohere` package
- Cohere API key

---

### 3. Cross-Encoder Reranker ✅

**File:** `app/core/reranker/cross_encoder_reranker.py`

**Features:**
- ✅ Local reranker using sentence-transformers
- ✅ Default model: `cross-encoder/ms-marco-MiniLM-L-6-v2`
- ✅ No API calls (runs locally)
- ✅ Score normalization (sigmoid)
- ✅ Error handling với fallback

**Usage:**
```python
reranker = CrossEncoderReranker(
    model_name="cross-encoder/ms-marco-MiniLM-L-6-v2",
    device="cpu"  # or "cuda"
)
results = await reranker.rerank(query, documents, top_k=5)
```

**Advantages:**
- No API costs
- Fast inference
- Privacy (data stays local)
- Works offline

**Model Options:**
- `cross-encoder/ms-marco-MiniLM-L-6-v2` (English, fast)
- `cross-encoder/ms-marco-MiniLM-L-12-v2` (English, better quality)
- `cross-encoder/mmarco-mMiniLMv2-L12-H384-v1` (Multilingual)

---

### 4. LLM Reranker ✅

**File:** `app/core/reranker/llm_reranker.py`

**Features:**
- ✅ LLM-based reranking using GPT
- ✅ Prompt-based scoring
- ✅ JSON response parsing
- ✅ Fallback parsing strategies

**Usage:**
```python
from app.core.llm.client import LLMClient

llm_client = LLMClient()
reranker = LLMReranker(llm_client=llm_client)
results = await reranker.rerank(query, documents, top_k=5)
```

**Note:** LLM reranker is slower và more expensive, but can handle complex relevance judgments.

---

### 5. Reranker Factory ✅

**File:** `app/core/reranker/reranker_factory.py`

**Features:**
- ✅ Factory pattern for creating rerankers
- ✅ Automatic fallback (Cohere → local if fails)
- ✅ Configuration-based creation
- ✅ Error handling

**Usage:**
```python
from app.core.reranker import create_reranker

# Create from settings
reranker = create_reranker()

# Create specific provider
reranker = create_reranker("local")
reranker = create_reranker("cohere", api_key="...")
reranker = create_reranker("llm", llm_client=llm_client)
```

---

### 6. Hybrid Retriever Integration ✅

**File:** `app/core/rag/hybrid_retriever.py`

**Integration:**
- ✅ Reranker integrated vào Hybrid Retriever
- ✅ Automatic reranking after merge
- ✅ Configurable (can disable)
- ✅ Error handling (falls back to merged results)

**Flow:**
```
Query
  ↓
Hybrid Retriever
  ├─→ Vector Retrieval (top_k * 2)
  ├─→ Graph Retrieval (top_k * 2)
  ↓
Result Merger (merge to top_k * 2)
  ↓
Reranker (rerank to top_k)
  ↓
Final Results
```

**Usage:**
```python
# Reranker automatically used if available
hybrid_retriever = HybridRetriever(
    vector_retriever=vector_retriever,
    graph_retriever=graph_retriever,
    reranker=reranker  # Optional, auto-created from settings if None
)

results = await hybrid_retriever.retrieve(
    query="Which students are struggling?",
    top_k=5  # Final count after reranking
)
```

---

## Configuration

**Settings:** `app/infrastructure/config/settings.py`

```python
# Reranker Settings
RERANKER_PROVIDER: str = "local"  # "none", "cohere", "local", "llm"
COHERE_API_KEY: Optional[str] = None
RERANKER_MODEL: str = "rerank-english-v3.0"  # For Cohere
RERANKER_CROSS_ENCODER_MODEL: str = "cross-encoder/ms-marco-MiniLM-L-6-v2"  # For local
RERANK_TOP_K: int = 5  # After reranking
```

**Environment Variables:**
```bash
RERANKER_PROVIDER=local  # or "cohere", "llm", "none"
COHERE_API_KEY=your_key_here  # For Cohere
```

---

## Result Format

After reranking, documents have additional metadata:

```python
{
    "document_id": "doc1",
    "content": "...",
    "retrieval_score": 0.85,  # Combined (original * 0.3 + rerank * 0.7)
    "rerank_score": 0.92,  # Reranker relevance score
    "provenance": {
        "reranked": True,
        "rerank_score": 0.92,
        "rerank_rank": 1,
        "rerank_timestamp": "2024-01-25T10:00:00Z"
    }
}
```

**Score Combination:**
```
final_score = (original_retrieval_score * 0.3) + (rerank_score * 0.7)
```

---

## Testing

**Test Script:** `scripts/test_reranker.py`

**Run:**
```bash
cd src/Services/AIService
python scripts/test_reranker.py
```

**Test Cases:**
1. ✅ Cross-encoder reranker standalone
2. ✅ Reranker factory
3. ✅ Integration với mock retrieval
4. ✅ Error handling và fallback

---

## Performance Comparison

| Provider | Speed | Cost | Quality | Privacy |
|----------|-------|------|---------|---------|
| **Local (Cross-Encoder)** | Fast | Free | Good | ✅ Local |
| **Cohere** | Fast | Paid | Excellent | ❌ API |
| **LLM** | Slow | Expensive | Excellent | ❌ API |

**Recommendation:**
- **Development/Testing:** Use `local` (cross-encoder)
- **Production:** Use `cohere` for best quality, or `local` for cost savings
- **Complex Queries:** Use `llm` for nuanced relevance

---

## Architecture

```
Hybrid Retriever
  ├─→ Vector Retrieval
  ├─→ Graph Retrieval
  ↓
Result Merger
  ↓
Reranker (if enabled)
  ├─→ Cohere Reranker (API)
  ├─→ Cross-Encoder Reranker (Local)
  └─→ LLM Reranker (GPT)
  ↓
Final Ranked Results
```

---

## Files Created

1. `app/core/reranker/__init__.py` - Module exports
2. `app/core/reranker/base_reranker.py` - Base interface
3. `app/core/reranker/cohere_reranker.py` - Cohere implementation
4. `app/core/reranker/cross_encoder_reranker.py` - Local implementation
5. `app/core/reranker/llm_reranker.py` - LLM implementation
6. `app/core/reranker/reranker_factory.py` - Factory
7. `scripts/test_reranker.py` - Test script

## Files Updated

1. `app/core/rag/hybrid_retriever.py` - Integrated reranker
2. `app/infrastructure/config/settings.py` - Added reranker config
3. `requirements.txt` - Added cohere package

---

## Next Steps

Phase 3 (Reranker) is complete! 

**Next Phase:**
- **Phase 4: Complete LLM Generation** - Integrate với RAG pipeline để generate insights

---

## Status

✅ **Phase 3: Reranker - COMPLETE**

Ready for Phase 4: LLM Generation integration!



