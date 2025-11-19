# AI Service Architecture

## Overview

AI Service được thiết kế theo **Feature-Based Architecture** với **Clean Architecture principles** để:
- Dễ mở rộng cho nhiều AI features
- Tách biệt concerns (domain logic vs infrastructure)
- Tái sử dụng shared services
- Dễ test và maintain

## Architecture Layers

```
┌─────────────────────────────────────────────────┐
│           API Layer (FastAPI + gRPC)            │
│  - HTTP Routes                                  │
│  - gRPC Servicers                               │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│           Features Layer (Domain)               │
│  - insights/                                    │
│  - content_generation/                          │
│  - recommendations/                             │
│  - personalization/                             │
│  - analytics/                                   │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│           Core Layer (Shared Services)          │
│  - llm/                                         │
│  - embedding/                                   │
│  - vector_store/                                │
│  - rag/                                         │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│        Infrastructure Layer                     │
│  - config/                                      │
│  - logging/                                     │
│  - cache/                                       │
└─────────────────────────────────────────────────┘
```

## Project Structure

```
AIService/
├── app/
│   ├── main.py                          # FastAPI app entry point
│   │
│   ├── api/                             # API Layer
│   │   ├── http/                        # HTTP endpoints
│   │   │   ├── routers/
│   │   │   │   ├── insights.py
│   │   │   │   ├── content_generation.py
│   │   │   │   └── recommendations.py
│   │   │   └── dependencies.py         # Shared dependencies
│   │   └── grpc/                        # gRPC services
│   │       ├── servicers/
│   │       │   ├── insights_servicer.py
│   │       │   ├── content_servicer.py
│   │       │   └── recommendations_servicer.py
│   │       └── generated/               # Generated gRPC code
│   │
│   ├── features/                        # Feature Layer (Domain Logic)
│   │   ├── insights/
│   │   │   ├── __init__.py
│   │   │   ├── service.py              # Business logic
│   │   │   ├── models.py                # Domain models
│   │   │   ├── prompts.py               # Prompt templates
│   │   │   └── validators.py            # Input validation
│   │   │
│   │   ├── content_generation/
│   │   │   ├── __init__.py
│   │   │   ├── service.py
│   │   │   ├── models.py
│   │   │   └── prompts.py
│   │   │
│   │   ├── recommendations/
│   │   │   ├── __init__.py
│   │   │   ├── service.py
│   │   │   ├── models.py
│   │   │   └── prompts.py
│   │   │
│   │   ├── personalization/
│   │   │   └── ...
│   │   │
│   │   └── analytics/
│   │       └── ...
│   │
│   ├── core/                            # Core Layer (Shared Services)
│   │   ├── llm/
│   │   │   ├── __init__.py
│   │   │   ├── client.py                # LLM client abstraction
│   │   │   ├── providers/
│   │   │   │   ├── openai_provider.py
│   │   │   │   ├── azure_openai_provider.py
│   │   │   │   └── base_provider.py
│   │   │   └── models.py
│   │   │
│   │   ├── embedding/
│   │   │   ├── __init__.py
│   │   │   ├── service.py
│   │   │   ├── providers/
│   │   │   │   ├── openai_embedding.py
│   │   │   │   └── sentence_transformer.py
│   │   │   └── models.py
│   │   │
│   │   ├── vector_store/
│   │   │   ├── __init__.py
│   │   │   ├── client.py                # Vector store abstraction
│   │   │   ├── providers/
│   │   │   │   ├── qdrant_provider.py
│   │   │   │   └── base_provider.py
│   │   │   └── models.py
│   │   │
│   │   └── rag/
│   │       ├── __init__.py
│   │       ├── pipeline.py              # RAG pipeline
│   │       ├── document_processor.py    # Document processing
│   │       └── retriever.py             # Retrieval logic
│   │
│   ├── common/                          # Common utilities
│   │   ├── models/
│   │   │   └── base.py                  # Base models
│   │   ├── utils/
│   │   │   ├── helpers.py
│   │   │   └── validators.py
│   │   └── exceptions/
│   │       └── ai_exceptions.py
│   │
│   └── infrastructure/                  # Infrastructure Layer
│       ├── config/
│       │   └── settings.py              # Configuration
│       ├── logging/
│       │   └── logger.py
│       └── cache/
│           └── cache_manager.py
│
├── tests/
│   ├── features/
│   │   ├── test_insights.py
│   │   └── test_content_generation.py
│   ├── core/
│   │   ├── test_llm.py
│   │   └── test_rag.py
│   └── fixtures/
│       └── sample_data.py
│
├── proto/                               # Proto definitions
│   └── ai_service.proto
│
├── scripts/                             # Utility scripts
│   ├── generate_grpc.py
│   └── setup_vector_store.py
│
├── requirements.txt
├── requirements-dev.txt
├── Dockerfile
├── .python-version
├── README.md
└── ARCHITECTURE.md
```

## Design Principles

### 1. Feature Isolation
- Mỗi feature là một module độc lập
- Có thể thêm/xóa features mà không ảnh hưởng features khác
- Mỗi feature có service, models, prompts riêng

### 2. Shared Core Services
- LLM, Embedding, Vector Store là shared services
- Có thể swap providers (OpenAI → Azure OpenAI) dễ dàng
- Abstract interfaces để dễ test

### 3. Dependency Injection
- Services được inject qua FastAPI dependencies
- Dễ mock cho testing
- Loose coupling giữa layers

### 4. Configuration Management
- Centralized config trong `infrastructure/config/`
- Environment-based settings
- Type-safe với Pydantic

## 5-Level Graph Structure

Knowledge graph được xây dựng với **5-level hierarchical structure** để hỗ trợ efficient retrieval và reasoning:

### Structure Overview

```
Level 1: Curriculum (Root Structure)
    ↓ HAS_COURSE
Level 2: Course
    ↓ HAS_LESSON
Level 3: Lesson
    ↓ CONTAINS
Level 4: Section → Content → Quiz/Assignment → Attempts
    ├─ Section
    │   ↓ HAS_CONTENT
    ├─ Content
    │   ↓ IS_QUIZ / IS_ASSIGNMENT
    ├─ Quiz / Assignment
    │   ↓ ATTEMPTED_FOR / SUBMITTED_FOR
    └─ QuizAttempt / AssignmentAttempt

Level 5: Performance Logic (Relationships)
    ├─ STRUGGLES_WITH: Student → Topic (low performance)
    └─ EXCELS_AT: Student → Topic (high performance)
```

### Level Details

#### Level 1: Curriculum
- **Node Type**: `Curriculum`
- **Purpose**: Root structure node representing educational curriculum
- **Relationships**: 
  - `HAS_COURSE`: Curriculum → Course
- **Created by**: `_create_curriculum_nodes()`

#### Level 2: Course
- **Node Type**: `Course`
- **Purpose**: Course within a curriculum
- **Relationships**:
  - `HAS_LESSON`: Course → Lesson
- **Created by**: `_create_course_nodes()`

#### Level 3: Lesson
- **Node Type**: `Lesson`
- **Purpose**: Lesson within a course
- **Relationships**:
  - `CONTAINS`: Lesson → Section
- **Created by**: `_create_lesson_nodes()`

#### Level 4: Section → Attempts
- **Node Types**: `Section`, `Content`, `Quiz`, `Assignment`, `QuizAttempt`, `AssignmentAttempt`
- **Purpose**: Complete learning path from section to student attempts
- **Relationships Chain**:
  - `CONTAINS`: Lesson → Section
  - `HAS_CONTENT`: Section → Content
  - `IS_QUIZ` / `IS_ASSIGNMENT`: Content → Quiz/Assignment
  - `ATTEMPTED_FOR` / `SUBMITTED_FOR`: Attempt → Quiz/Assignment
  - `ATTEMPTED` / `SUBMITTED`: Student → Attempt
- **Created by**: 
  - `_create_section_nodes()`
  - `_create_content_nodes()`
  - `_create_quiz_nodes()`
  - `_create_assignment_nodes()`
  - `_create_attempt_nodes()`

#### Level 5: Performance Logic
- **Relationship Types**: `STRUGGLES_WITH`, `EXCELS_AT`
- **Purpose**: Performance-based relationships derived from student scores
- **Logic**:
  - **STRUGGLES_WITH**: Created when:
    - Average score < 0.5 OR
    - 2+ low scores (< 0.6)
  - **EXCELS_AT**: Created when:
    - Average score >= 0.8 AND
    - 2+ high scores (>= 0.8)
- **Created by**: `_create_performance_relationships()`

### Graph Building Process

The `GraphBuilder` class builds the graph in 5 phases:

1. **PHASE 1: Create Nodes** (All Levels)
   - Level 1: Curriculum nodes
   - Level 2: Course nodes
   - Level 3: Lesson nodes
   - Level 4: Section, Content, Quiz, Assignment, Attempt nodes
   - Supporting: Classroom, Student, Topic, Enrollment, Progress nodes

2. **PHASE 2: Create Structure Relationships** (Levels 1-4)
   - Curriculum → Course → Lesson → Section → Content → Quiz/Assignment → Attempts
   - Enrollment and progress relationships

3. **PHASE 3: Create Performance Relationships** (Level 5)
   - STRUGGLES_WITH and EXCELS_AT relationships based on performance logic

4. **PHASE 4: Connect Orphan Nodes**
   - Connect any orphaned nodes to the graph

5. **PHASE 5: Validation**
   - Validate 5-level structure integrity
   - Check for missing relationships
   - Report warnings and errors

### Validation

The graph builder includes automatic validation:

- **Level Checks**: Verifies each level has required nodes
- **Structure Validation**: Ensures relationship chains are complete
- **Orphan Detection**: Identifies disconnected nodes
- **Conflict Detection**: Uses `GraphMonitor` to detect conflicts

### Usage Example

```python
from app.core.graph.builder import GraphBuilder
from app.core.graph.client import GraphClient
from app.core.graph.monitor import GraphMonitor

# Initialize
graph_client = GraphClient(neo4j_uri, username, password)
monitor = GraphMonitor()
builder = GraphBuilder(graph_client, monitor)

# Build graph
summary = await builder.build_graph(classroom_data)

# Summary includes:
# - nodes_created: Total node count
# - level_breakdown: Counts per level
# - validation: Validation results
# - conflicts: Conflict summary
```

### Benefits

✅ **Hierarchical Structure**: Clear organization from curriculum to attempts  
✅ **Performance Tracking**: Level 5 relationships enable efficient performance queries  
✅ **Validation**: Automatic structure validation ensures data integrity  
✅ **Scalability**: Structure supports complex educational hierarchies  
✅ **Query Efficiency**: Optimized for graph traversal queries

## Decision Point Logic

The AI Service uses a **Decision Point** to route queries to appropriate processing paths based on complexity analysis.

### Overview

Queries are automatically classified as **simple** or **complex** and routed accordingly:

- **Simple Queries** → Fast Path: Direct LLM generation with retrieved context
- **Complex Queries** → Complex Path: Graph reasoning engine → LLM generation

### Query Complexity Analysis

**File**: `app/core/query/complexity_analyzer.py`

The `QueryComplexityAnalyzer` uses heuristics to determine query complexity:

#### Simple Query Indicators

- **Single Entity**: Queries about one student, classroom, or topic
- **Direct Questions**: "What is...", "Show me...", "List..."
- **Factual Queries**: Simple information retrieval
- **Short Queries**: < 20 words

**Examples**:
- "What is the score for student 123?"
- "Show me students in classroom 7A"
- "List all topics"

#### Complex Query Indicators

- **Multiple Entities**: Queries involving multiple students, classrooms, or topics
- **Causal Questions**: "Why...", "How...", "What causes..."
- **Comparative Questions**: "Compare...", "Which is better..."
- **Reasoning Required**: "Why does student X struggle with topic Y?"
- **Long Queries**: > 30 words

**Examples**:
- "Why does student Tuấn struggle with electrical circuits?"
- "Compare performance of students in classroom 7A and 7B"
- "How can I help students who are struggling with physics?"

### Complexity Scoring

The analyzer calculates a complexity score (0.0 to 1.0) based on:

1. **Word Count** (20% weight): Longer queries are more complex
2. **Simple Patterns** (20% weight): Direct questions reduce complexity
3. **Complex Patterns** (30% weight): Causal/comparative questions increase complexity
4. **Entity Count** (15% weight): More entities = more complex
5. **Question Type** (15% weight): Question structure analysis

**Classification**:
- Score < 0.4 → **SIMPLE**
- Score > 0.6 → **COMPLEX**
- 0.4 ≤ Score ≤ 0.6 → **UNKNOWN** (defaults to simple)

### Decision Router

**File**: `app/core/pipeline/decision_router.py`

The `DecisionRouter` routes queries to appropriate processing paths:

#### Simple Path (Fast Path)

```
Query → Hybrid Retrieval → Reranker → LLM Generation → Answer
```

**Flow**:
1. **Hybrid Retrieval**: Vector search (Qdrant) + Graph traversal (Neo4j)
2. **Reranker**: Re-rank top K documents
3. **LLM Generation**: Direct generation with retrieved context

**Use Cases**:
- Factual queries
- Single entity queries
- Direct information requests

#### Complex Path (Reasoning Path)

```
Query → Graph Reasoning Engine → (Optional: Agent Layer) → LLM Generation → Answer
```

**Flow**:
1. **Graph Reasoning**: Use reasoning orchestrator with minions
   - Planner → Subgraph → Causal → Evidence → Verifier → Synthesizer
2. **Optional Agent Layer**: Self-ask, self-retrieve, verification (future)
3. **LLM Generation**: Generate with reasoning context

**Use Cases**:
- Causal questions
- Comparative analysis
- Multi-step reasoning
- Performance analysis

### Configuration

**Settings**: `app/infrastructure/config/settings.py`

```python
# Decision Point Configuration
DECISION_POINT_ENABLED: bool = True
COMPLEXITY_SIMPLE_THRESHOLD: float = 0.4
COMPLEXITY_COMPLEX_THRESHOLD: float = 0.6
COMPLEXITY_WORD_COUNT_SIMPLE: int = 20
COMPLEXITY_WORD_COUNT_COMPLEX: int = 30
DECISION_DEFAULT_TO_SIMPLE: bool = True
```

### Usage Example

```python
from app.core.pipeline.decision_router import DecisionRouter
from app.core.rag.hybrid_retriever import HybridRetriever
from app.core.reasoning.orchestrator import GraphReasoningOrchestrator
from app.core.llm.client import LLMClient

# Initialize components
hybrid_retriever = HybridRetriever(...)
reasoning_orchestrator = GraphReasoningOrchestrator(...)
llm_client = LLMClient(...)

# Create router
router = DecisionRouter(
    hybrid_retriever=hybrid_retriever,
    reasoning_orchestrator=reasoning_orchestrator,
    llm_client=llm_client
)

# Process query (automatically routed)
result = await router.process_query("Why does student 123 struggle with physics?")

# Result includes:
# - answer: Generated answer
# - path: "simple" or "complex"
# - routing_decision: Complexity analysis details
# - metadata: Processing metadata
```

### Benefits

✅ **Performance**: Simple queries processed faster (no reasoning overhead)  
✅ **Quality**: Complex queries get deeper analysis via reasoning engine  
✅ **Flexibility**: Automatic routing based on query characteristics  
✅ **Configurable**: Thresholds and heuristics can be tuned  
✅ **Transparent**: Routing decisions include reasoning and metadata

## Example: Adding New Feature

Để thêm feature mới (ví dụ: `auto_grading`):

1. Tạo feature module:
```python
app/features/auto_grading/
├── __init__.py
├── service.py
├── models.py
└── prompts.py
```

2. Tạo API router:
```python
app/api/http/routers/auto_grading.py
```

3. Register trong main.py:
```python
app.include_router(auto_grading_router, prefix="/api/v1/auto-grading")
```

4. Tái sử dụng core services (LLM, RAG) đã có

## Benefits

✅ **Scalability**: Dễ thêm features mới
✅ **Maintainability**: Code organized, dễ tìm
✅ **Testability**: Features isolated, dễ test
✅ **Reusability**: Core services shared
✅ **Flexibility**: Swap providers dễ dàng

