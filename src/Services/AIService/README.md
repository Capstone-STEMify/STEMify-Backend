# AI Service

AI Service cung cấp các tính năng AI cho STEMify platform, bao gồm:

- **RAG (Retrieval-Augmented Generation)**: Phân tích dữ liệu lớp học và tạo insights
- **Class Insights**: Phân tích hiệu suất lớp, chủ đề yếu, học sinh cần hỗ trợ
- **Student Insights**: Phân tích từng học sinh, tiến bộ, điểm mạnh/yếu
- **Actionable Recommendations**: Đề xuất hành động cụ thể cho giáo viên

## Architecture

- **Framework**: FastAPI (HTTP) + gRPC
- **Vector Database**: Qdrant
- **LLM**: OpenAI (có thể thay bằng Azure OpenAI hoặc local models)
- **RAG Pipeline**: LangChain

## Project Structure

See [ARCHITECTURE.md](./ARCHITECTURE.md) for detailed architecture documentation.

```
AIService/
├── app/
│   ├── main.py                    # FastAPI application entry point
│   │
│   ├── api/                       # API Layer
│   │   ├── http/                  # HTTP endpoints
│   │   │   ├── routers/          # Feature routers
│   │   │   └── dependencies.py   # Shared dependencies
│   │   └── grpc/                  # gRPC services
│   │       ├── servicers/        # Feature servicers
│   │       └── generated/         # Generated gRPC code
│   │
│   ├── features/                  # Feature Layer (Domain Logic)
│   │   ├── insights/             # Insights feature
│   │   ├── content_generation/   # Content generation feature
│   │   ├── recommendations/       # Recommendations feature
│   │   └── ...                    # Other features
│   │
│   ├── core/                      # Core Layer (Shared Services)
│   │   ├── llm/                  # LLM abstraction
│   │   ├── embedding/            # Embedding service
│   │   ├── vector_store/         # Vector store abstraction
│   │   └── rag/                  # RAG pipeline
│   │
│   ├── common/                    # Common utilities
│   │   ├── models/               # Base models
│   │   ├── utils/                # Helpers
│   │   └── exceptions/           # Custom exceptions
│   │
│   └── infrastructure/           # Infrastructure Layer
│       ├── config/               # Configuration
│       ├── logging/              # Logging
│       └── cache/                # Caching
│
├── tests/                         # Tests
│   ├── features/                 # Feature tests
│   ├── core/                     # Core service tests
│   └── fixtures/                 # Test fixtures
│
├── scripts/                       # Utility scripts
├── proto/                         # Proto definitions
├── requirements.txt
├── requirements-dev.txt
├── Dockerfile
├── .python-version
├── README.md
└── ARCHITECTURE.md
```

## Setup

### Prerequisites

- Python 3.11+
- Docker & Docker Compose
- Qdrant (via docker-compose)

### Local Development

1. Create virtual environment:
```bash
python -m venv venv
source venv/bin/activate  # On Windows: venv\Scripts\activate
```

2. Install dependencies:
```bash
pip install -r requirements.txt
pip install -r requirements-dev.txt  # For development
```

3. Set environment variables:
```bash
export OPENAI_API_KEY=your_key_here
export QDRANT_URL=http://localhost:6333
```

4. Run service:
```bash
uvicorn app.main:app --reload --port 8000
```

### Docker

```bash
docker-compose up ai-service
```

## gRPC Integration

Proto files are shared in `src/BuildingBlocks/Shared/proto/`. Generate Python code:

```bash
python -m grpc_tools.protoc -I../../BuildingBlocks/Shared/proto \
  --python_out=app/grpc/generated \
  --grpc_python_out=app/grpc/generated \
  ai_service.proto
```

## API Endpoints

### HTTP (FastAPI)

- `GET /health` - Health check
- `POST /api/v1/insights/class` - Generate class insights
- `POST /api/v1/insights/student` - Generate student insights

### gRPC

- `GenerateClassInsights` - Generate insights for a classroom
- `GenerateStudentInsights` - Generate insights for a student
- `IngestClassroomData` - Ingest data into vector store

## Environment Variables

- `OPENAI_API_KEY` - OpenAI API key
- `OPENAI_BASE_URL` - OpenAI base URL (default: https://api.openai.com/v1)
- `QDRANT_URL` - Qdrant HTTP URL
- `QDRANT_GRPC_URL` - Qdrant gRPC URL
- `GRPC_PORT` - gRPC server port (default: 5010)
- `LOG_LEVEL` - Logging level (default: INFO)

## Testing

```bash
pytest tests/
```

## Notes

- Service communicates with Classroom Service via gRPC
- Vector embeddings are stored in Qdrant
- Insights are cached to reduce LLM API calls
- All AI operations are async for better performance

