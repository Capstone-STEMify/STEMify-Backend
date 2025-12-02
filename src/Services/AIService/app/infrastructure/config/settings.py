"""
Application Settings
Configuration management with Pydantic Settings
"""

from pydantic_settings import BaseSettings
from typing import Optional


class Settings(BaseSettings):
    """Application settings"""
    
    # Environment
    ENVIRONMENT: str = "Development"
    LOG_LEVEL: str = "INFO"
    
    # Vector Store (Qdrant)
    QDRANT_URL: str = "http://localhost:6333"
    QDRANT_GRPC_URL: str = "http://localhost:6334"
    QDRANT_COLLECTION: str = "classroom_insights"
    
    # Graph Database (Neo4j)
    NEO4J_URI: str = "bolt://localhost:7687"
    NEO4J_USER: str = "neo4j"
    NEO4J_PASSWORD: str = "password"
    
    # Service endpoints
    RESOURCE_GRPC_ENDPOINT: str = "localhost:7003"
    RESOURCE_GRPC_USE_TLS: bool = True
    RESOURCE_GRPC_CERT_PATH: Optional[str] = None
    RESOURCE_GRPC_OVERRIDE_AUTHORITY: Optional[str] = "localhost"

    # Embeddings
    EMBEDDING_MODEL: str = "paraphrase-multilingual-MiniLM-L12-v2"
    EMBEDDING_DEVICE: str = "cpu"  # "cpu" or "cuda"
    EMBEDDING_BATCH_SIZE: int = 32
    
    # LLM - Remote (OpenAI-compatible)
    LLM_REMOTE_PROVIDER: str = "deepseek"  # "deepseek" or "openai"
    OPENAI_API_KEY: Optional[str] = None
    OPENAI_BASE_URL: str = "https://api.openai.com/v1"
    LLM_MODEL: str = "gpt-4o-mini"
    LLM_TEMPERATURE: float = 0.7
    LLM_MAX_TOKENS: int = 2000
    
    # Content Generation Prompts
    CONTENT_GENERATION_SYSTEM_PROMPT: str = "You are a helpful educational designer."
    CONTENT_GENERATION_SECTION_PROMPT_TEMPLATE: Optional[str] = None
    
    # Recommendations Prompts
    RECOMMENDATIONS_SYSTEM_PROMPT: Optional[str] = None  # Uses default if None
    RECOMMENDATIONS_INTERVENTION_PROMPT_TEMPLATE: Optional[str] = None  # Uses default if None  

    # DeepSeek 
    DEEPSEEK_API_KEY: Optional[str] = None
    DEEPSEEK_BASE_URL: str = "https://api.deepseek.com/v1"
    DEEPSEEK_MODEL: str = "deepseek-chat"
    
    # LLM - Local (Ollama)
    OLLAMA_BASE_URL: str = "http://localhost:11434"
    OLLAMA_MODEL: str = "llama3.1:8b"
    
    # RAG Settings
    VECTOR_SEARCH_TOP_K: int = 20  # Initial retrieval
    RERANK_TOP_K: int = 5  # After reranking
    GRAPH_TRAVERSAL_DEPTH: int = 3  # Max graph depth
    
    # Relevance Filtering
    ENABLE_RELEVANCE_FILTER: bool = True
    MIN_RERANK_SCORE: float = 0.3  # Minimum rerank score to keep
    MIN_COMBINED_SCORE: float = 0.4  # Minimum combined score
    USE_ADAPTIVE_THRESHOLD: bool = True  # Adapt threshold based on distribution
    
    # Intent-based Retrieval Settings
    INTENT_RETRIEVAL_FALLBACK_STRATEGY: str = "all_classrooms"  # "all_classrooms", "first_classroom", "require_classroom"
    INTENT_RETRIEVAL_DEFAULT_CLASSROOM_ID: Optional[str] = None  # Optional default classroom ID
    
    # Document Processing
    CHUNK_SIZE: int = 1000
    CHUNK_OVERLAP: int = 200
    HIERARCHICAL_LEVELS: int = 4  # Classroom, Student, Activity, Question
    
    # Confidence & Provenance
    MIN_CONFIDENCE_SCORE: float = 0.5  # Minimum confidence for retrieval
    ENABLE_PROVENANCE_TRACKING: bool = True
    PROVENANCE_DETAIL_LEVEL: str = "detailed"  # "basic" or "detailed"
    
    # Graph Monitor
    ENABLE_GRAPH_MONITOR: bool = True
    GRAPH_MONITOR_LOG_LEVEL: str = "WARNING"  # INFO, WARNING, ERROR
    GRAPH_CONFLICT_DETECTION: bool = True
    
    # Reranker 
    RERANKER_PROVIDER: str = "local"  # "none", "cohere", "local", "llm"
    COHERE_API_KEY: Optional[str] = None
    RERANKER_MODEL: str = "rerank-english-v3.0"  # For Cohere
    RERANKER_CROSS_ENCODER_MODEL: str = "cross-encoder/ms-marco-MiniLM-L-6-v2"  # For local
    
    # gRPC
    GRPC_PORT: int = 5010
    GRPC_HOST: str = "0.0.0.0"
    
    # Decision Point (Query Complexity & Routing)
    DECISION_POINT_ENABLED: bool = True
    COMPLEXITY_SIMPLE_THRESHOLD: float = 0.4  # Score below this is simple
    COMPLEXITY_COMPLEX_THRESHOLD: float = 0.6  # Score above this is complex
    COMPLEXITY_WORD_COUNT_SIMPLE: int = 20  # Queries with fewer words are more likely simple
    COMPLEXITY_WORD_COUNT_COMPLEX: int = 30  # Queries with more words are more likely complex
    DECISION_DEFAULT_TO_SIMPLE: bool = True  # Default unknown complexity to simple path
    

    # Microbit Explain Error Prompts
    MICROBIT_EXPLAIN_ERROR_SYSTEM_PROMPT: str = """
    You are a helpful assistant that explains microbit errors.
    You are given a microbit error message and you need to explain it in a way that is easy to understand.
    The error message is usually a string that contains the error message and the line number of the error.
    """
    MICROBIT_EXPLAIN_ERROR_PROMPT_TEMPLATE: Optional[str] = None
    class Config:
        env_file = ".env"
        env_file_encoding = "utf-8"
        case_sensitive = False


# Global settings instance
settings = Settings()
