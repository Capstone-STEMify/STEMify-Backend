"""
Recommendations Service
Business logic for analyzing student progress and generating intervention recommendations
"""

import json
import logging
from typing import Dict, Any, Optional

from app.core.llm.client import LLMClient
from app.core.llm.providers.base_provider import LLMMessage
from app.core.rag.ingestion_pipeline import IngestionPipeline
from app.core.rag.document_processor import DocumentProcessor
from app.core.embedding.pipeline import EmbeddingPipeline
from app.core.graph.builder import GraphBuilder
from app.core.graph.client import GraphClient
from app.core.graph.monitor import GraphMonitor
from app.core.vector_store.client import VectorStoreClient
from app.features.recommendations.models import (
    StudentProgressRequest,
    InterventionResponse,
    StudentInterventionReport,
    StudentProgressMetrics,
    InterventionRecommendation,
    InterventionType,
    InterventionPriority,
    WeakTopic,
)
from app.features.recommendations.prompts import (
    build_classroom_context,
    build_intervention_prompt,
)
from app.infrastructure.config.settings import settings

logger = logging.getLogger(__name__)


class RecommendationsService:
    """
    Service for analyzing student progress and generating intervention recommendations.
    """

    def __init__(
        self,
        llm_client: LLMClient,
        ingestion_pipeline: Optional[IngestionPipeline] = None,
    ):
        """
        Initialize recommendations service.
        
        Args:
            llm_client: LLM client for generating recommendations
            ingestion_pipeline: Optional ingestion pipeline for RAG-based analysis
        """
        self.llm_client = llm_client
        self.ingestion_pipeline = ingestion_pipeline

    async def analyze_student_progress(
        self, request: StudentProgressRequest
    ) -> InterventionResponse:
        """
        Analyze student progress and generate intervention recommendations.
        
        Steps:
        1. Load classroom data (from repository or mock)
        2. Optionally ingest data into RAG system for enhanced analysis
        3. Build context from classroom data
        4. Generate recommendations via LLM
        5. Parse and return structured response
        """
        # Step 1: Load classroom data
        classroom_data = await self._load_classroom_data(request)
        
        # Check if fallback was used
        is_fallback = request.force_mock or request.classroom_id is None
        
        # Step 2: Optionally ingest data for RAG-based analysis
        if self.ingestion_pipeline:
            try:
                logger.info(
                    "Ingesting classroom data for enhanced analysis",
                    extra={"classroom_id": request.classroom_id},
                )
                await self.ingestion_pipeline.ingest(classroom_data)
            except Exception as e:
                logger.warning(
                    f"Failed to ingest data for RAG analysis: {e}",
                    exc_info=True,
                )
                # Continue without RAG enhancement
        
        # Step 3: Build context
        context_text = build_classroom_context(classroom_data)
        prompt = build_intervention_prompt(context_text)
        
        logger.info(
            "Generating intervention recommendations via LLM",
            extra={
                "classroom_id": request.classroom_id,
                "student_id": request.student_id,
                "analysis_period_days": request.analysis_period_days,
            },
        )
        
        # Step 4: Generate recommendations via LLM
        response = await self.llm_client.generate_remote(
            [
                LLMMessage(
                    role="system",
                    content=settings.RECOMMENDATIONS_SYSTEM_PROMPT
                    or "You are an expert educational consultant specializing in STEM education and student progress analysis.",
                ),
                LLMMessage(role="user", content=prompt),
            ],
            temperature=settings.LLM_TEMPERATURE,
            max_tokens=settings.LLM_MAX_TOKENS * 2,  # More tokens for detailed recommendations
        )
        
        # Log full response content for debugging
        logger.info(
            "LLM response received" + response.content
        )
    
        # Step 5: Parse response
        reports = self._parse_recommendations_from_answer(
            response.content, classroom_data
        )
        
        # Filter by student_id if specified
        if request.student_id:
            reports = [
                r for r in reports if r.student_id == request.student_id
            ]
        
        return InterventionResponse(
            reports=reports,
            classroom_id=request.classroom_id,
            analysis_period_days=request.analysis_period_days,
            total_students_analyzed=len(reports),
            provider="remote",
            model=response.model,
            is_fallback_data=is_fallback,
        )

    async def _load_classroom_data(
        self, request: StudentProgressRequest
    ) -> Dict[str, Any]:
        """
        Load classroom data from repository or mock.
        
        Currently uses mock data. Can be extended to use a ClassroomRepository
        similar to LessonRepository pattern.
        """
        if request.force_mock or request.classroom_id is None:
            logger.info("Using mock classroom data")
            # Import here to avoid circular dependencies
            from app.infrastructure.data.fixtures.mock_classroom_data import get_mock_classroom_data
            
            data = get_mock_classroom_data()
            
            # Adjust analysis period if specified
            if request.analysis_period_days:
                from datetime import datetime, timedelta
                
                to_date = datetime.utcnow()
                from_date = to_date - timedelta(days=request.analysis_period_days)
                
                data["analysis_period"] = {
                    "from_date": from_date.isoformat() + "Z",
                    "to_date": to_date.isoformat() + "Z",
                    "days_back": request.analysis_period_days,
                }
            
            return data
        
        # TODO: Implement real classroom repository
        # For now, fall back to mock
        logger.warning(
            f"Classroom repository not implemented, using mock data for classroom_id={request.classroom_id}"
        )
        from app.infrastructure.data.fixtures.mock_classroom_data import get_mock_classroom_data
        
        return get_mock_classroom_data()

    def _parse_recommendations_from_answer(
        self, answer: str, classroom_data: Dict[str, Any]
    ) -> list[StudentInterventionReport]:
        """
        Parse LLM answer into structured StudentInterventionReport objects.
        Tries to be robust to code fences or extra text.
        """
        raw = answer.strip()
        
        # Strip Markdown code fences if present
        if raw.startswith("```"):
            raw = raw.strip("`")
            if "\n" in raw:
                first_line, rest = raw.split("\n", 1)
                if first_line.strip().startswith("{"):
                    raw = first_line + "\n" + rest
                else:
                    raw = rest
        
        # Find first JSON object in the text
        json_str = raw
        start = raw.find("{")
        end = raw.rfind("}")
        if start != -1 and end != -1 and end > start:
            json_str = raw[start : end + 1]
        
        try:
            data = json.loads(json_str)
        except json.JSONDecodeError as e:
            logger.warning(
                f"LLM output is not valid JSON: {e}. Raw response preview: {raw[:500]}",
                exc_info=True,
            )
            return self._create_default_reports(classroom_data)
        
        # Parse reports
        reports = []
        reports_data = data.get("reports", [])
        
        logger.info(
            "Found reports in LLM response"
        )
        
        if not isinstance(reports_data, list):
            logger.warning(
                f"Reports is not a list, got {type(reports_data).__name__}. Using default reports."
            )
            return self._create_default_reports(classroom_data)
        
        for report_data in reports_data:
            try:
                # Parse progress metrics
                metrics_data = report_data.get("progress_metrics", {})
                weak_topics = [
                    WeakTopic(**topic_data)
                    for topic_data in metrics_data.get("weak_topics", [])
                ]
                
                progress_metrics = StudentProgressMetrics(
                    student_id=metrics_data.get("student_id", ""),
                    student_name=metrics_data.get("student_name", ""),
                    overall_progress_percentage=metrics_data.get(
                        "overall_progress_percentage", 0.0
                    ),
                    average_score=metrics_data.get("average_score", 0.0),
                    completion_rate=metrics_data.get("completion_rate", 0.0),
                    engagement_score=metrics_data.get("engagement_score", 0.0),
                    weak_topics=weak_topics,
                    days_since_last_activity=metrics_data.get(
                        "days_since_last_activity", 0
                    ),
                )
                
                # Parse recommendations
                recommendations = []
                for rec_data in report_data.get("recommendations", []):
                    try:
                        recommendation = InterventionRecommendation(
                            type=InterventionType(rec_data.get("type", "practice")),
                            priority=InterventionPriority(
                                rec_data.get("priority", "medium")
                            ),
                            title=rec_data.get("title", ""),
                            description=rec_data.get("description", ""),
                            rationale=rec_data.get("rationale", ""),
                            actionable_steps=rec_data.get("actionable_steps", []),
                            expected_outcome=rec_data.get("expected_outcome", ""),
                            related_topics=rec_data.get("related_topics", []),
                            estimated_duration_days=rec_data.get(
                                "estimated_duration_days"
                            ),
                        )
                        recommendations.append(recommendation)
                    except (ValueError, KeyError) as e:
                        logger.warning(
                            f"Failed to parse recommendation: {e}",
                            exc_info=True,
                        )
                        continue
                
                report = StudentInterventionReport(
                    student_id=report_data.get("student_id", ""),
                    student_name=report_data.get("student_name", ""),
                    progress_metrics=progress_metrics,
                    recommendations=recommendations,
                    summary=report_data.get("summary", ""),
                )
                reports.append(report)
            except (ValueError, KeyError) as e:
                logger.warning(
                    f"Failed to parse student report: {e}",
                    exc_info=True,
                )
                continue
        
        if not reports:
            logger.warning("No valid reports parsed, using default reports")
            return self._create_default_reports(classroom_data)
        
        return reports

    def _create_default_reports(
        self, classroom_data: Dict[str, Any]
    ) -> list[StudentInterventionReport]:
        """
        Create default reports when LLM parsing fails.
        Provides basic structure for each student.
        """
        students = classroom_data.get("students", [])
        reports = []
        
        for student in students:
            report = StudentInterventionReport(
                student_id=student.get("student_id", ""),
                student_name=student.get("student_name", "Unknown"),
                progress_metrics=StudentProgressMetrics(
                    student_id=student.get("student_id", ""),
                    student_name=student.get("student_name", "Unknown"),
                    overall_progress_percentage=0.0,
                    average_score=0.0,
                    completion_rate=0.0,
                    engagement_score=0.0,
                    weak_topics=[],
                    days_since_last_activity=0,
                ),
                recommendations=[],
                summary="Analysis incomplete. Please try again or contact support.",
            )
            reports.append(report)
        
        return reports
