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

