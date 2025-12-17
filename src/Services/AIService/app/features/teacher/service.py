from typing import Dict, Any, Optional, List
import logging

from app.features.teacher.student_analysis_agent import StudentAnalysisAgent
from app.features.teacher.lesson_analytics_agent import LessonAnalyticsAgent
from app.features.teacher.auto_grading_agent import AutoGradingAgent
from app.core.agent.pool.manager import AgentPoolManager
from app.core.context.builder import JITContextBuilder
from app.core.memory.memory_manager import MemoryManager
from app.core.llm.client import LLMClient
from app.core.data.classroom_repository import ClassroomRepository
from app.core.data.lesson_repository import LessonRepository
from app.core.graph.client import GraphClient
from app.core.reasoning.orchestrator import GraphReasoningOrchestrator
from app.core.tools.sentiment_analysis_tool import SentimentAnalysisTool
from app.core.snapshot.classroom_snapshot_store import (
    ClassroomSnapshotStore,
    ClassroomSnapshotUpdater,
)
from app.features.recommendations.models import (
    InterventionResponse,
    StudentOverview,
)
from app.infrastructure.config.settings import settings

logger = logging.getLogger(__name__)


class TeacherService:
    """
    Service layer orchestrating teacher-facing agents:
    - StudentAnalysisAgent
    - LessonAnalyticsAgent
    - AutoGradingAgent

    Integrates:
    - JITContextBuilder (context engineering + reuse)
    - MemoryManager (episodic/semantic)
    - AgentPoolManager (pooling if extended in future)
    """

    def __init__(
        self,
        llm: LLMClient,
        context_builder: JITContextBuilder,
        memory_manager: MemoryManager,
        agent_pool_manager: AgentPoolManager,
        classroom_repository: ClassroomRepository,
        lesson_repository: LessonRepository,
        graph_client: GraphClient,
        graph_reasoning_orchestrator: GraphReasoningOrchestrator,
        sentiment_tool: Optional[SentimentAnalysisTool] = None,
        classroom_snapshot_store: Optional[ClassroomSnapshotStore] = None,
        classroom_snapshot_updater: Optional[ClassroomSnapshotUpdater] = None,
    ):
        self.llm = llm
        self.context_builder = context_builder
        self.memory_manager = memory_manager
        self.agent_pool_manager = agent_pool_manager
        self.classroom_repository = classroom_repository
        self.lesson_repository = lesson_repository
        self.graph_client = graph_client
        self.graph_reasoning_orchestrator = graph_reasoning_orchestrator
        self.sentiment_tool = sentiment_tool
        self.classroom_snapshot_store = classroom_snapshot_store
        self.classroom_snapshot_updater = classroom_snapshot_updater

        logger.info("TeacherService initialized")

    async def analyze_student(
        self,
        teacher_id: str,
        classroom_id: Optional[int],
        student_id: Optional[str],
        query: Optional[str] = None,
        session_id: Optional[str] = None,
        force_mock: bool = False,
        analysis_period_days: Optional[int] = 7,
        lang: Optional[str] = "vi",
    ) -> InterventionResponse:
        """
        Run StudentAnalysisAgent for a given student.
        """
        question = query or (
            f"Analyze student {student_id} in classroom {classroom_id} and suggest interventions."
            if student_id and classroom_id
            else "Analyze classroom learning progress and provide insights for the teacher."
        )

        agent = StudentAnalysisAgent(
            teacher_id=teacher_id,
            llm=self.llm,
            classroom_repository=self.classroom_repository,
            graph_client=self.graph_client,
            memory_manager=self.memory_manager,
            graph_reasoning_orchestrator=self.graph_reasoning_orchestrator,
            use_remote=settings.TEACHER_AGENTS_USE_REMOTE,
            classroom_snapshot_store=self.classroom_snapshot_store,
            classroom_snapshot_updater=self.classroom_snapshot_updater,
        )

        # Build context bundle (for budgeting + future reuse)
        context_bundle = await self.context_builder.build(
            query=question,
            user_id=teacher_id,
            top_k=10,
            session_id=session_id,
        )

        result = await agent.analyze_student(
            classroom_id=classroom_id,
            student_id=student_id,
            focus=query,
            force_mock=force_mock,
            analysis_period_days=analysis_period_days,
            lang=lang,
        )

        # Store episodic trace
        try:
            await self.memory_manager.add_memory(
                content=f"Teacher analysis run for student {student_id}",
                memory_type="episodic",
                metadata={
                    "type": "teacher_student_analysis",
                    "teacher_id": teacher_id,
                    "student_id": student_id,
                    "classroom_id": classroom_id,
                    "session_id": session_id,
                    "context_tokens": context_bundle.total_tokens,
                },
            )
        except Exception as e:
            logger.warning("[TeacherService] Failed to store student analysis: %s", e)

        # Map agent result to InterventionResponse schema used by FE
        intervention = self._map_student_analysis_to_intervention_response(result)

        return intervention


    async def auto_grade(
        self,
        teacher_id: str,
        classroom_id: int,
        student_id: str,
        assignment_id: str,
        rubric_id: str,
        query: Optional[str] = None,
        session_id: Optional[str] = None,
    ) -> Dict[str, Any]:
        """
        Run AutoGradingAgent for a given submission.
        """
        question = (
            query
            or f"Automatically grade assignment {assignment_id} for student {student_id} using rubric {rubric_id}."
        )

        agent = AutoGradingAgent(
            teacher_id=teacher_id,
            llm=self.llm,
            classroom_repository=self.classroom_repository,
            memory_manager=self.memory_manager,
            sentiment_tool=self.sentiment_tool,
            use_remote=settings.TEACHER_AGENTS_USE_REMOTE,
        )

        context_bundle = await self.context_builder.build(
            query=question,
            user_id=teacher_id,
            top_k=10,
            session_id=session_id,
        )

        result = await agent.grade_submission(
            classroom_id=classroom_id,
            student_id=student_id,
            assignment_id=assignment_id,
            rubric_id=rubric_id,
            focus=query,
        )

        try:
            await self.memory_manager.add_memory(
                content=f"Auto grading run for assignment {assignment_id}",
                memory_type="episodic",
                metadata={
                    "type": "teacher_auto_grading",
                    "teacher_id": teacher_id,
                    "student_id": student_id,
                    "assignment_id": assignment_id,
                    "rubric_id": rubric_id,
                    "classroom_id": classroom_id,
                    "session_id": session_id,
                    "context_tokens": context_bundle.total_tokens,
                },
            )
        except Exception as e:
            logger.warning("[TeacherService] Failed to store auto grading: %s", e)

        result.setdefault("metadata", {})
        result["metadata"]["context_bundle"] = {
            "total_tokens": context_bundle.total_tokens,
            "token_budget": context_bundle.token_budget,
            "items_count": len(context_bundle.items),
        }

        return result

    def _map_student_analysis_to_intervention_response(
        self, result: Dict[str, Any]
    ) -> InterventionResponse:
        """
        Map StudentAnalysisAgent output into InterventionResponse so that
        /teacher/student-analysis is compatible with the existing FE contract
        of /recommendations/analyze-progress.

        Note: Currently optimized for the single-student case. When no
        student_id is provided, the students list may be empty but the
        classroom-level overview and insights are still returned.
        """
        # Extract basic fields
        answer: str = str(result.get("answer", "") or "").strip()
        tool_results: Dict[str, Any] = result.get("tool_results") or {}
        student_id: Optional[str] = result.get("student_id")

        student_overview: Dict[str, Any] = tool_results.get("student_overview") or {}
        class_overview: Dict[str, Any] = tool_results.get("class_overview") or {}

        # Simple sentence split for overview / insights
        overview_sentence = answer
        remaining_insights = ""
        if "." in answer:
            first, *rest = answer.split(".", 1)
            overview_sentence = (first or "").strip()
            remaining_insights = (rest[0] or "").strip() if rest else ""

        if overview_sentence:
            overview_text = overview_sentence + "." if not overview_sentence.endswith(".") else overview_sentence
        else:
            overview_text = "Không có phân tích chi tiết."

        ai_insights_text = remaining_insights or overview_text

        # Build per-student overview if student_id is present
        students: List[StudentOverview] = []

        if student_id:
            sid = str(student_id)

            def _safe_float(val: Any, default: float = 0.0) -> float:
                try:
                    return float(val)
                except Exception:
                    return default

            completion_rate = _safe_float(student_overview.get("completion_rate", 0.0))
            average_score = _safe_float(student_overview.get("average_score", 0.0))
            engagement_score = _safe_float(
                student_overview.get("engagement_score", completion_rate)
            )

            # Prefer completion rate as primary progress metric; fallback to average score
            progress_percent = (
                completion_rate * 100.0 if completion_rate > 0.0 else average_score
            )

            # Simple status classification aligned with recommendations behavior
            if progress_percent < 50.0 or engagement_score < 0.3:
                current_status = "AtRisk"
            elif progress_percent < 70.0:
                current_status = "NeedsSupport"
            elif progress_percent < 90.0:
                current_status = "Good"
            else:
                current_status = "Excellent"

            status_text = (
                f"Học sinh hiện đạt khoảng {progress_percent:.1f}% tiến độ, "
                f"mức độ tham gia (engagement) khoảng {engagement_score:.2f}. "
                f"Trạng thái tổng thể: {current_status}."
            )

            # Reuse the high-level overview sentence as a short intervention summary
            intervention_text = overview_text

            students.append(
                StudentOverview(
                    studentId=sid,
                    progressPercent=progress_percent,
                    currentStatus=current_status,
                    statusText=status_text,
                    currentSection=None,
                    interventionText=intervention_text,
                )
            )

        return InterventionResponse(
            overviewText=overview_text,
            students=students,
            aiInsightsText=ai_insights_text,
        )


