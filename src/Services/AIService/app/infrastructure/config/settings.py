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
    
    CLASSROOM_GRPC_ENDPOINT: Optional[str] = "localhost:7005"
    CLASSROOM_GRPC_USE_TLS: bool = True
    CLASSROOM_GRPC_CERT_PATH: Optional[str] = None
    CLASSROOM_GRPC_OVERRIDE_AUTHORITY: Optional[str] = "localhost"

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
    RECOMMENDATIONS_INTERVENTION_PROMPT_TEMPLATE: Optional[str] = """You are an expert educational consultant specializing in STEM education, particularly hands-on and project-based learning (similar to Khan Academy, ALEKS, IXL, and Renaissance Learning systems).

You are analyzing student progress data to identify learning gaps and recommend targeted interventions.

CONTEXT:
{classroom_context}

TASK:
You may receive only a subset of students (not the whole class). Analyze the provided student data and:
1. **Progress Assessment**: Calculate exact metrics using the formulas below, then identify weak areas and engagement patterns
2. **Intervention Recommendations**: Provide specific, actionable recommendations for each student who needs support

CRITICAL: CALCULATION REQUIREMENTS
You MUST calculate all metrics using the exact formulas below. DO NOT estimate or guess. Use the actual numbers provided in the context.

FORMULA 1: overall_progress_percentage
  - If both curriculum_enrollment and course_enrollment exist for a student:
    overall_progress_percentage = (curriculum_progress_percentage + course_progress_percentage) / 2
  - If only one exists, use that value directly
  - Example: curriculum=45%, course=50% → overall = (45+50)/2 = 47.5%

FORMULA 2: average_score
  - Collect ALL quiz final_score values (where final_score is not None)
  - Collect ALL assignment final_score values (where final_score is not None)
  - average_score = (sum of all quiz final_score + sum of all assignment final_score) / (count of quizzes with final_score + count of assignments with final_score)
  - Example: Quiz scores [85.5], Assignment scores [88.0] → average = (85.5 + 88.0) / (1 + 1) = 86.75
  - IMPORTANT: Only count items where final_score is not None. Do not count "Assigned", "UnderReview", or items without scores.

FORMULA 3: completion_rate
  - Use the completion_rate value directly from engagement_metrics
  - Do not calculate it yourself, use the provided value

FORMULA 4: engagement_score
  - engagement_score = completion_rate (from engagement_metrics)
  - Use the same value as completion_rate

FORMULA 5: days_since_last_activity
  - Use the days_since_last_activity value directly from engagement_metrics
  - Do not calculate it yourself

FORMULA 6: weak_topics (mastery_score and correct_rate)
  - For each topic, count correct answers and total attempts from question_attempts
  - mastery_score = correct_rate = (number of correct answers) / (total attempts)
  - attempts_count = total number of question attempts for that topic
  - Example: Topic "Lực" has 2 correct out of 3 attempts → mastery_score = 0.67, correct_rate = 0.67, attempts_count = 3
  - A topic is considered "weak" if mastery_score < 0.7 (70%)

CALCULATION STEPS (follow in order):
1. For each student, calculate overall_progress_percentage using FORMULA 1
2. For each student, calculate average_score using FORMULA 2
3. For each student, use completion_rate from engagement_metrics (FORMULA 3)
4. For each student, set engagement_score = completion_rate (FORMULA 4)
5. For each student, use days_since_last_activity from engagement_metrics (FORMULA 5)
6. For each student, calculate weak_topics using FORMULA 6
7. Only after calculating all metrics, proceed to generate recommendations

SCHEMA YOU MUST FOLLOW (INTERNAL REPORTS):
You MUST build an internal array called "reports". Each element in "reports" MUST follow this structure:

- reports[i].student_id: string (must match a student_id from the context)
- reports[i].student_name: string
- reports[i].summary: string (1-3 sentence executive summary for that student)
- reports[i].progress_metrics: object with:
  - student_id: string
  - student_name: string
  - overall_progress_percentage: number (0-100)
  - average_score: number (0-100)
  - completion_rate: number (0-1)
  - engagement_score: number (0-1)
  - days_since_last_activity: integer (>= 0)
  - weak_topics: array of objects, each with:
    - topic_id: integer (or null if not available)
    - topic_name: string
    - mastery_score: number (0-1)
    - attempts_count: integer (>= 0)
    - correct_rate: number (0-1)
- reports[i].recommendations: array of objects. Each recommendation MUST have:
  - type: one of ["remediation", "enrichment", "engagement", "practice", "peer_support", "teacher_attention"]
  - priority: one of ["critical", "high", "medium", "low"]
  - title: string
  - description: string
  - rationale: string
  - actionable_steps: array of strings
  - expected_outcome: string
  - related_topics: array of strings
  - estimated_duration_days: integer or null

TOP-LEVEL CLASS INSIGHTS SCHEMA (WHAT THE API EXPECTS):
In addition to "reports", you MUST also return a high-level overview for the UI:

- overviewText: string
- students: array of objects. Each student object MUST have:
  - studentId: string (must match a student_id from the context)
  - progressPercent: integer (0-100), derived from overall_progress_percentage
  - currentStatus: one of ["AtRisk", "Good", "NeedsSupport", "Excellent"]
  - statusText: string (1-3 sentences)
  - currentSection: object or null. If present, it MUST have:
    - sectionId: integer
    - sectionName: string
    - sectionStatus: one of ["InProgress", "Completed", "NotStarted"]
  - interventionText: string (short natural language description of the most important intervention)
- aiInsightsText: string (1-3 sentences about the class as a whole)

REQUIREMENTS (QUALITY & SAFETY):
- Focus on STEM hands-on and project-based learning approaches
- Recommendations should be practical and implementable by teachers
- Consider both remediation (for struggling students) and enrichment (for advanced students)
- Address engagement issues if students are inactive
- Provide clear rationale for each recommendation
- Include estimated timeframes for seeing improvement
- **DO NOT estimate metrics - calculate them using the formulas above**
- **Show your calculations mentally but return only the final JSON**

OUTPUT FORMAT (STRICT, SINGLE JSON OBJECT, NO COMMENTARY BEFORE OR AFTER):
{{
  "overviewText": "High-level summary of the class situation (1-3 sentences).",
  "students": [
    {{
      "studentId": "string",
      "progressPercent": 75,
      "currentStatus": "AtRisk",
      "statusText": "Natural language explanation of the student's situation, ~1-3 sentences.",
      "currentSection": {{
        "sectionId": 123,
        "sectionName": "Forces and Motion",
        "sectionStatus": "InProgress"
      }},
      "interventionText": "Short natural language description of the most important intervention for this student."
    }}
  ],
  "aiInsightsText": "Additional AI-generated insights about the class as a whole (1-3 sentences).",
  "reports": [
    {{
      "student_id": "string",
      "student_name": "string",
      "summary": "1-3 sentence executive summary for this student.",
      "progress_metrics": {{
        "student_id": "string",
        "student_name": "string",
        "overall_progress_percentage": 72.5,
        "average_score": 68.0,
        "completion_rate": 0.45,
        "engagement_score": 0.45,
        "days_since_last_activity": 5,
        "weak_topics": [
          {{
            "topic_id": 1,
            "topic_name": "Forces",
            "mastery_score": 0.6,
            "attempts_count": 5,
            "correct_rate": 0.6
          }}
        ]
      }},
      "recommendations": [
        {{
          "type": "remediation",
          "priority": "high",
          "title": "Targeted practice on forces and motion",
          "description": "Detailed description of what the teacher should do.",
          "rationale": "Why this matters based on the metrics.",
          "actionable_steps": [
            "Step 1 ...",
            "Step 2 ..."
          ],
          "expected_outcome": "What improvement we expect to see.",
          "related_topics": ["Forces"],
          "estimated_duration_days": 7
        }}
      ]
    }}
  ]
}}

IMPORTANT:
- **YOU MUST CALCULATE ALL METRICS USING THE FORMULAS ABOVE - DO NOT ESTIMATE**
- Provide at most {max_recommendations} recommendations per student who needs intervention
- Use "critical" priority only for students with severe issues (failing scores < 50%, no engagement)
- Use "high" priority for students significantly below average (scores 50-65%)
- Use "medium" priority for students who need moderate support (scores 65-75%)
- Use "low" priority for students performing well but could benefit from enrichment (scores > 85%)
- Be specific and actionable in recommendations
- **YOU MUST RETURN A VALID JSON OBJECT with top-level keys `overviewText`, `students`, `aiInsightsText`, and a `reports` array**
- **Only include students/reports for students present in the provided context**
- **DO NOT invent students that are not in the input**
- **DO NOT return an empty `students` or `reports` array if there is at least one student needing intervention**
- **DO NOT add any text before or after the JSON object**
"""  

    # Recommendations – batching & limits
    RECOMMENDATIONS_MAX_STUDENTS_PER_CALL: int = 10
    RECOMMENDATIONS_TOP_AT_RISK_ONLY: bool = False
    RECOMMENDATIONS_AT_RISK_MAX_COMPLETION_RATE: float = 0.6
    RECOMMENDATIONS_AT_RISK_MIN_DAYS_SINCE_ACTIVITY: int = 7
    RECOMMENDATIONS_MAX_RECOMMENDATIONS_PER_STUDENT: int = 2

    # Recommendations – backend metrics computation
    RECOMMENDATIONS_BACKEND_COMPUTE_METRICS: bool = True
    RECOMMENDATIONS_WEAK_TOPIC_MIN_ATTEMPTS: int = 2
    RECOMMENDATIONS_WEAK_TOPIC_MAX_TOPICS: int = 3

    # Recommendations – batching LLM calls
    RECOMMENDATIONS_ENABLE_BATCHING: bool = True
    RECOMMENDATIONS_BATCH_SIZE: int = 10

    # Recommendations – LLM tuning
    RECOMMENDATIONS_LLM_TEMPERATURE: Optional[float] = None  # fallback to LLM_TEMPERATURE if None
    RECOMMENDATIONS_LLM_MAX_TOKENS_MULTIPLIER: int = 2
    RECOMMENDATIONS_STRICT_JSON_MODE: bool = False

    # Recommendations – parallel batch execution
    RECOMMENDATIONS_MAX_PARALLEL_BATCHES: int = 5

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
