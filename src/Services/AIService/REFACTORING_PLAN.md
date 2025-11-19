# AI Service Refactoring Plan - Pipeline Implementation

## Tổng Quan

Báo cáo này đánh giá toàn bộ AI Service và đưa ra kế hoạch refactoring để đáp ứng đúng yêu cầu pipeline mới.

**Ngày đánh giá:** 2024-01-25  
**Trạng thái hiện tại:** Code đã có nhiều components tốt nhưng thiếu integration và chưa đúng structure theo yêu cầu mới.

---

## Phân Tích Hiện Trạng

### ✅ Những Gì Đã Có (Components Tốt)

1. **Document Ingestion (80%)**
   - ✅ `DocumentProcessor` - Hierarchical chunking
   - ✅ `EmbeddingPipeline` - Embedding generation với confidence scores
   - ✅ `GraphBuilder` - Graph building với monitoring
   - ✅ `IngestionPipeline` - End-to-end pipeline
   - ⚠️ **Vấn đề:** Chưa rõ ràng về 5-level structure theo yêu cầu mới

2. **Hybrid Retrieval (100%)**
   - ✅ `VectorRetriever` - Qdrant search
   - ✅ `GraphRetriever` - Neo4j traversal
   - ✅ `EntityExtractor` - Entity extraction (shared)
   - ✅ `ResultMerger` - Merge results
   - ✅ `HybridRetriever` - Orchestrator

3. **Reranker (100%)**
   - ✅ `BaseReranker` - Interface
   - ✅ Multiple providers (Cohere, Cross-Encoder, LLM)
   - ✅ `RelevanceFilter` - Filter by relevance
   - ✅ Factory pattern

4. **Graph Reasoning Engine (90%)**
   - ✅ `GraphReasoningOrchestrator` - Orchestrator
   - ✅ All minions (Planner, Subgraph, Causal, Evidence, Verifier, Synthesizer)
   - ✅ Tools (GraphTool, VectorTool, RerankTool, MathTool, ClockTool)
   - ⚠️ **Vấn đề:** Chưa integrate vào main pipeline

5. **Graph Structure (70%)**
   - ✅ Graph schema với STRUGGLES_WITH/EXCELS_AT (Level 5)
   - ✅ Graph builder tạo performance relationships
   - ⚠️ **Vấn đề:** Chưa rõ ràng về 5-level structure (Curriculum → Attempts)

### ❌ Những Gì Còn Thiếu (Critical)

1. **Decision Point Logic (0%)**
   - ❌ Không có logic để phân biệt simple vs complex queries
   - ❌ Không có query complexity analyzer
   - ❌ Không có routing logic (simple → direct, complex → reasoning)

2. **5-Level Graph Structure (30%)**
   - ⚠️ Graph builder có tạo relationships nhưng chưa rõ ràng về structure:
     - Level 1: Curriculum
     - Level 2: Course
     - Level 3: Lesson
     - Level 4: Section → Attempts
     - Level 5: Performance logic (STRUGGLES_WITH/EXCELS_AT)
   - ⚠️ Cần verify và refactor để đảm bảo đúng structure

3. **Main Pipeline Integration (0%)**
   - ❌ `main.py` - Empty
   - ❌ `app/features/insights/service.py` - Empty
   - ❌ Không có end-to-end pipeline
   - ❌ Không có API endpoints

4. **Agent Layer (40%)**
   - ✅ Planning (có trong Reasoning Engine)
   - ✅ Verification (có trong Reasoning Engine)
   - ❌ Self-ask/self-retrieve mechanism
   - ❌ Agent orchestration layer

5. **LLM Generation Integration (30%)**
   - ✅ LLM client infrastructure
   - ❌ Prompt templates
   - ❌ Integration với RAG pipeline
   - ❌ Business logic trong features

---

## Yêu Cầu Pipeline Mới

### Pipeline Flow Theo Yêu Cầu

```
1. Document Ingestion (offline)
   ├─ Process raw data
   ├─ Create embeddings (EmbeddingPipeline)
   └─ Build 5-level graph (GraphBuilder)
       ├─ Levels 1-4: Structure (Curriculum → Attempts)
       └─ Level 5: Performance logic (STRUGGLES_WITH / EXCELS_AT)

2. Hybrid Retrieval (fast path, no minions)
   ├─ Vector search (Qdrant)
   ├─ Graph traversal (GraphRetriever)
   ├─ Entity extraction (EntityExtractor – shared)
   ├─ Entity resolution (basic logic)
   └─ Merge results (ResultMerger)

3. Reranker (fast path, no minions)
   ├─ Re-rank top K
   └─ Filter by relevance (RelevanceFilter)

4. Decision Point
   ├─ Simple query (direct answer)
   │   └─ → LLM Generation (direct)
   └─ Complex query (needs reasoning)
       └─ → 3.5 Graph Reasoning (Minions)
           └─ → optional 3.8 Agent Layer (planning, self-retrieve, verification)
               └─ → LLM Generation (with context)
```

---

## Kế Hoạch Refactoring

### Phase 1: Verify & Fix 5-Level Graph Structure ⚠️ **PRIORITY: HIGH**

**Mục tiêu:** Đảm bảo graph structure đúng theo yêu cầu 5 levels.

**Tasks:**

1. **Verify Graph Structure**
   - [ ] Review `GraphBuilder` để verify 5 levels:
     - Level 1: Curriculum nodes
     - Level 2: Course nodes (HAS_COURSE)
     - Level 3: Lesson nodes (HAS_LESSON)
     - Level 4: Section → Attempts (CONTAINS, HAS_CONTENT, IS_QUIZ/IS_ASSIGNMENT)
     - Level 5: Performance relationships (STRUGGLES_WITH, EXCELS_AT)
   - [ ] Verify relationships chain: Curriculum → Course → Lesson → Section → Content → Quiz/Assignment → Attempts
   - [ ] Verify Level 5 được tạo từ performance logic (average scores, thresholds)

2. **Refactor Graph Builder (nếu cần)**
   - [ ] Tách logic tạo 5 levels thành methods riêng biệt
   - [ ] Add validation để ensure structure đúng
   - [ ] Add logging để track từng level

3. **Document Structure**
   - [ ] Update `ARCHITECTURE.md` với 5-level structure diagram
   - [ ] Add comments trong code về 5 levels

**Files cần review:**
- `app/core/graph/builder.py`
- `app/core/graph/schema.py`
- `app/core/rag/document_processor.py` (verify document levels)

**Estimated Time:** 1-2 days

---

### Phase 2: Implement Decision Point Logic ⚠️ **PRIORITY: CRITICAL**

**Mục tiêu:** Tạo logic để phân biệt simple vs complex queries và route accordingly.

**Tasks:**

1. **Create Query Complexity Analyzer**
   - [ ] Create `app/core/query/complexity_analyzer.py`
   - [ ] Implement heuristics:
     - Simple query indicators:
       - Single entity (student, classroom, topic)
       - Direct questions ("What is...", "Show me...")
       - Factual queries
       - Short queries (< 20 words)
     - Complex query indicators:
       - Multiple entities
       - Causal questions ("Why...", "How...", "What causes...")
       - Comparative questions ("Compare...", "Which is better...")
       - Reasoning required ("Why does student X struggle with topic Y?")
       - Long queries (> 30 words)
   - [ ] Return complexity score (0-1) và classification (simple/complex)

2. **Create Decision Point Router**
   - [ ] Create `app/core/pipeline/decision_router.py`
   - [ ] Implement routing logic:
     ```python
     if is_simple_query(query):
         # Fast path: Direct LLM generation
         results = await hybrid_retriever.retrieve(query, top_k=5)
         reranked = await reranker.rerank(query, results, top_k=3)
         answer = await llm_client.generate(query, reranked)
     else:
         # Complex path: Reasoning engine
         reasoning_result = await reasoning_orchestrator.reason(query)
         answer = await llm_client.generate(query, reasoning_result)
     ```

3. **Integration**
   - [ ] Integrate vào main pipeline
   - [ ] Add configuration (thresholds, heuristics)

**Files cần tạo:**
- `app/core/query/__init__.py`
- `app/core/query/complexity_analyzer.py`
- `app/core/pipeline/__init__.py`
- `app/core/pipeline/decision_router.py`

**Estimated Time:** 2-3 days

---

### Phase 3: Complete Main Pipeline Integration ⚠️ **PRIORITY: CRITICAL**

**Mục tiêu:** Tạo end-to-end pipeline với tất cả components.

**Tasks:**

1. **Create Main Pipeline Orchestrator**
   - [ ] Create `app/core/pipeline/rag_pipeline.py`
   - [ ] Implement complete flow:
     ```
     Query → Decision Router → [Simple Path | Complex Path] → LLM Generation → Response
     ```
   - [ ] Handle errors và fallbacks
   - [ ] Add logging và monitoring

2. **Implement Insights Service**
   - [ ] Complete `app/features/insights/service.py`
   - [ ] Integrate với RAG pipeline
   - [ ] Implement:
     - `generate_class_insights(classroom_id, query)`
     - `generate_student_insights(student_id, query)`
     - `generate_topic_insights(topic_id, query)`

3. **Create Prompt Templates**
   - [ ] Complete `app/features/insights/prompts.py`
   - [ ] Templates cho:
     - Class-level insights
     - Student-level insights
     - Topic-level insights
     - Actionable recommendations
   - [ ] Context-aware prompts (dựa trên retrieved documents)

4. **Update Main Application**
   - [ ] Complete `app/main.py`
   - [ ] Setup FastAPI app
   - [ ] Register routers
   - [ ] Setup dependencies (DI)
   - [ ] Add health checks

5. **Create API Endpoints**
   - [ ] Complete `app/api/http/routers/insights.py`
   - [ ] Endpoints:
     - `POST /api/v1/insights/class` - Class insights
     - `POST /api/v1/insights/student` - Student insights
     - `POST /api/v1/insights/topic` - Topic insights
     - `POST /api/v1/query` - General query (with decision point)

**Files cần tạo/update:**
- `app/core/pipeline/rag_pipeline.py`
- `app/features/insights/service.py` (complete)
- `app/features/insights/prompts.py` (complete)
- `app/main.py` (complete)
- `app/api/http/routers/insights.py` (complete)

**Estimated Time:** 3-4 days

---

### Phase 4: Integrate Graph Reasoning Engine ⚠️ **PRIORITY: MEDIUM**

**Mục tiêu:** Integrate reasoning engine vào main pipeline cho complex queries.

**Tasks:**

1. **Integrate Reasoning Orchestrator**
   - [ ] Update `DecisionRouter` để gọi reasoning orchestrator
   - [ ] Ensure reasoning result format compatible với LLM generation
   - [ ] Add error handling và fallbacks

2. **Optimize Reasoning Flow**
   - [ ] Review minions để ensure efficiency
   - [ ] Add caching cho intermediate results
   - [ ] Add timeout handling

3. **Testing**
   - [ ] Test với complex queries
   - [ ] Compare results: simple path vs complex path
   - [ ] Performance benchmarking

**Files cần update:**
- `app/core/pipeline/decision_router.py`
- `app/core/pipeline/rag_pipeline.py`

**Estimated Time:** 2 days

---

### Phase 5: Enhance Agent Layer ⚠️ **PRIORITY: LOW**

**Mục tiêu:** Thêm self-ask/self-retrieve mechanism cho agent layer.

**Tasks:**

1. **Implement Self-Ask Mechanism**
   - [ ] Create `app/core/agent/self_ask.py`
   - [ ] Implement logic để agent tự hỏi và tự retrieve thêm context
   - [ ] Add iterative refinement

2. **Implement Self-Retrieve Mechanism**
   - [ ] Create `app/core/agent/self_retrieve.py`
   - [ ] Implement logic để agent tự quyết định khi nào cần retrieve thêm
   - [ ] Add relevance checking

3. **Create Agent Orchestrator**
   - [ ] Create `app/core/agent/orchestrator.py`
   - [ ] Coordinate multiple agents
   - [ ] Handle tool calling

**Files cần tạo:**
- `app/core/agent/__init__.py`
- `app/core/agent/self_ask.py`
- `app/core/agent/self_retrieve.py`
- `app/core/agent/orchestrator.py`

**Estimated Time:** 3-4 days (có thể làm sau)

---

### Phase 6: Testing & Documentation ⚠️ **PRIORITY: HIGH**

**Mục tiêu:** Đảm bảo quality và documentation.

**Tasks:**

1. **Unit Tests**
   - [ ] Test query complexity analyzer
   - [ ] Test decision router
   - [ ] Test RAG pipeline
   - [ ] Test insights service

2. **Integration Tests**
   - [ ] End-to-end pipeline tests
   - [ ] Test với real data
   - [ ] Performance tests

3. **Documentation**
   - [ ] Update `ARCHITECTURE.md` với pipeline mới
   - [ ] Update `README.md`
   - [ ] Add API documentation
   - [ ] Add code comments

**Estimated Time:** 2-3 days

---

## Architecture Recommendations

### Recommended Structure

```
app/
├── core/
│   ├── query/                    # NEW
│   │   ├── complexity_analyzer.py
│   │   └── __init__.py
│   ├── pipeline/                 # NEW
│   │   ├── decision_router.py
│   │   ├── rag_pipeline.py
│   │   └── __init__.py
│   ├── agent/                    # NEW (Phase 5)
│   │   ├── self_ask.py
│   │   ├── self_retrieve.py
│   │   ├── orchestrator.py
│   │   └── __init__.py
│   ├── embedding/
│   ├── graph/
│   ├── llm/
│   ├── rag/
│   ├── reasoning/
│   ├── reranker/
│   └── vector_store/
├── features/
│   └── insights/
│       ├── service.py            # COMPLETE
│       ├── prompts.py             # COMPLETE
│       └── models.py
├── api/
│   └── http/
│       └── routers/
│           └── insights.py        # COMPLETE
└── main.py                        # COMPLETE
```

### Pipeline Flow Diagram

```
┌─────────────────────────────────────────────────────────────┐
│ 1. Document Ingestion (offline) ✅                          │
│    Raw Data → Process → Embed → Store (Qdrant + Neo4j)     │
│    Build 5-level graph:                                      │
│    Level 1: Curriculum                                       │
│    Level 2: Course                                           │
│    Level 3: Lesson                                           │
│    Level 4: Section → Attempts                               │
│    Level 5: Performance (STRUGGLES_WITH/EXCELS_AT)          │
└─────────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────────┐
│ 2. Query Input                                              │
│    User Query                                                │
└─────────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────────┐
│ 3. Decision Point (NEW) ⚠️                                  │
│    Complexity Analyzer → Simple? Complex?                    │
└─────────────────────────────────────────────────────────────┘
         ↓                              ↓
┌──────────────────────┐    ┌──────────────────────────────┐
│ SIMPLE PATH          │    │ COMPLEX PATH                 │
│                      │    │                              │
│ 4a. Hybrid Retrieval│    │ 4b. Hybrid Retrieval        │
│    Vector + Graph    │    │    Vector + Graph            │
│                      │    │                              │
│ 5a. Reranker         │    │ 5b. Graph Reasoning          │
│    Re-rank top K     │    │    Minions (Planner → ...)   │
│                      │    │                              │
│ 6a. Relevance Filter │    │ 6b. Agent Layer (optional)   │
│    Filter results    │    │    Self-ask/self-retrieve    │
│                      │    │                              │
│ 7a. LLM Generation  │    │ 7b. LLM Generation          │
│    Direct answer     │    │    With reasoning context   │
└──────────────────────┘    └──────────────────────────────┘
         ↓                              ↓
┌─────────────────────────────────────────────────────────────┐
│ 8. Response                                                 │
│    Formatted insights/recommendations                       │
└─────────────────────────────────────────────────────────────┘
```

---

## Implementation Priority

### Critical Path (Must Do First)

1. **Phase 1:** Verify & Fix 5-Level Graph Structure
2. **Phase 2:** Implement Decision Point Logic
3. **Phase 3:** Complete Main Pipeline Integration

### Important (Do After Critical)

4. **Phase 4:** Integrate Graph Reasoning Engine
5. **Phase 6:** Testing & Documentation

### Optional (Can Do Later)

6. **Phase 5:** Enhance Agent Layer

---

## Estimated Timeline

- **Phase 1:** 1-2 days
- **Phase 2:** 2-3 days
- **Phase 3:** 3-4 days
- **Phase 4:** 2 days
- **Phase 5:** 3-4 days (optional)
- **Phase 6:** 2-3 days

**Total (Critical + Important):** ~10-14 days  
**Total (Including Optional):** ~13-18 days

---

## Risks & Mitigations

### Risk 1: Graph Structure Không Đúng
- **Mitigation:** Review kỹ `GraphBuilder` và verify với test data
- **Impact:** High - ảnh hưởng toàn bộ retrieval

### Risk 2: Decision Point Logic Không Chính Xác
- **Mitigation:** Test với nhiều queries, tune heuristics
- **Impact:** Medium - có thể route sai path

### Risk 3: Performance Issues
- **Mitigation:** Add caching, optimize queries, benchmark
- **Impact:** Medium - ảnh hưởng user experience

### Risk 4: Integration Complexity
- **Mitigation:** Implement từng phase, test incrementally
- **Impact:** Medium - có thể mất thời gian debug

---

## Success Criteria

1. ✅ Graph structure đúng 5 levels
2. ✅ Decision point routing chính xác (> 90%)
3. ✅ End-to-end pipeline hoạt động
4. ✅ API endpoints trả về kết quả đúng
5. ✅ Simple queries < 2s response time
6. ✅ Complex queries < 10s response time
7. ✅ Code coverage > 70%
8. ✅ Documentation đầy đủ

---

## Next Steps (Immediate)

1. **Review Graph Structure** - Verify 5 levels trong `GraphBuilder`
2. **Create Query Complexity Analyzer** - Start với simple heuristics
3. **Create Decision Router** - Implement routing logic
4. **Complete Insights Service** - Implement business logic
5. **Update Main Application** - Setup FastAPI và dependencies

---

**Updated:** 2024-01-25  
**Status:** Ready for implementation  
**Owner:** AI Service Team

