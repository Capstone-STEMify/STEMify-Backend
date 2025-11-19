# Graph Reasoning Engine

A two-phase reasoning engine that produces grounded, auditable insights for teachers in STEMify using graph and vector data.

## Architecture

The engine follows a **TWO-PHASE PIPELINE**:

### PHASE 1: SUBGRAPH EXPANSION
- Parse question into entities (Classroom, Student, Quiz/Assignment, Attempt, Question, Topic) and constraints
- Generate minimal Cypher queries to expand relevant subgraph (2-3 hops max)
- Retrieve node/edge properties needed for causal reasoning

### PHASE 2: CAUSE-EFFECT REASONING
- Detect patterns consistent with causal hypotheses
- Triangulate with vector evidence from Qdrant
- Produce grounded explanation with Evidence Pack and Next Actions

## Minions

The engine uses specialized "minions" (workers) for different tasks:

1. **PlannerMinion**: Decomposes questions, extracts entities/constraints, creates execution plan
2. **SubgraphMinion**: Generates Cypher queries, fetches subgraph from Neo4j
3. **CausalMinion**: Tests causal hypotheses (topic mastery → scores → progress, engagement → outcomes)
4. **EvidenceMinion**: Assembles Evidence Pack (graph paths + text snippets from Qdrant)
5. **VerifierMinion**: Checks logical gaps, hallucination, enforces citations
6. **SynthesizerMinion**: Writes final teacher-friendly answer with Next Steps

## Usage

### Basic Usage

```python
from app.core.reasoning import create_reasoning_orchestrator

# Create orchestrator (uses default services)
orchestrator = create_reasoning_orchestrator()

# Execute reasoning
result = await orchestrator.reason(
    "Which students are struggling with electrical circuits?"
)

# Access results
print(result.answer_teacher_friendly)
print(result.next_actions)
print(result.causal_findings)
print(result.evidence_pack)
```

### With Custom Services

```python
from app.core.graph.client import GraphClient
from app.core.vector_store.providers.qdrant_provider import QdrantProvider
from app.core.embedding.pipeline import EmbeddingPipeline
from app.core.reasoning import create_reasoning_orchestrator

graph_client = GraphClient()
qdrant_provider = QdrantProvider()
embedding_pipeline = EmbeddingPipeline()

# Create orchestrator with custom services
orchestrator = create_reasoning_orchestrator(
    graph_client=graph_client,
    qdrant_provider=qdrant_provider,
    embedding_pipeline=embedding_pipeline
)

# Execute reasoning
result = await orchestrator.reason("Show me students who need help")
```

## Output Contract

The engine returns a `ReasoningResult` object with the following structure:

```python
{
    "plan": "Human-readable plan description",
    "cypher": ["Cypher query 1", "Cypher query 2", ...],
    "graph_sample": {
        "nodes": [...],
        "edges": [...]
    },
    "causal_findings": [
        {
            "hypothesis": "topic_mastery_affects_scores",
            "support": ["evidence_id_1", "evidence_id_2"],
            "counter": [],
            "confidence": 0.75,
            "temporal_precedence": True,
            "correlation_strength": 0.6
        }
    ],
    "evidence_pack": {
        "graph_refs": [
            {
                "node_id": "student_123",
                "type": "Student",
                "props": {...}
            }
        ],
        "paths": [
            {
                "from": "student_123",
                "rel": "STRUGGLES_WITH",
                "to": "topic_456",
                "properties": {...}
            }
        ],
        "texts": [
            {
                "content": "...",
                "source_id": "doc_789",
                "score": 0.85,
                "metadata": {...}
            }
        ]
    },
    "answer_teacher_friendly": "Based on the analysis...",
    "next_actions": [
        "Review struggling students' recent attempts",
        "Provide targeted support for identified topics"
    ],
    "audit": {
        "time": "2024-01-01T12:00:00Z",
        "minions": ["Planner", "Subgraph", "Causal", "Evidence", "Verifier", "Synthesizer"],
        "verification": {
            "passed": True,
            "issues": [],
            "warnings": []
        }
    }
}
```

## Tools

The engine uses abstract tool interfaces that can be implemented with different backends:

- **GraphTool**: Neo4j Cypher queries
- **VectorTool**: Qdrant semantic search
- **RerankTool**: Document reranking
- **MathTool**: Statistical operations
- **ClockTool**: Time operations

## Example Questions

- "Which students are struggling with electrical circuits?"
- "Show me students who need extra help"
- "What topics are performing poorly in classroom 7A?"
- "How has student performance changed in the last month?"
- "Which students have low engagement?"

## Error Handling

The engine gracefully handles errors:
- Missing data: States uncertainty and suggests data collection
- Tool errors: Summarized gracefully, pipeline continues
- No results: Returns empty evidence pack with helpful message















