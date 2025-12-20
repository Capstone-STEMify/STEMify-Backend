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
from app.infrastructure.data.grpc_assignment_attempt_client import GrpcAssignmentAttemptClient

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
        assignment_attempt_client: Optional[GrpcAssignmentAttemptClient] = None,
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
        self.assignment_attempt_client = assignment_attempt_client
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

        classroom_data = None
        if classroom_id:
            try:
                if self.classroom_snapshot_updater and self.classroom_snapshot_store:
                    snapshot = await self.classroom_snapshot_updater.get_or_refresh_snapshot(
                        classroom_id=classroom_id,
                        student_id=None,  # Get all students for mapping
                        analysis_period_days=analysis_period_days,
                        force_full_refresh=False,  # Use cache if available
                    )
                    classroom_data = snapshot.data if snapshot else None
                    logger.debug(
                        "[TeacherService] Pre-loaded classroom data from snapshot for classroom %s",
                        classroom_id,
                    )
            except Exception as e:
                logger.warning(
                    "[TeacherService] Failed to pre-load classroom data: %s", e
                )

        result = await agent.analyze_student(
            classroom_id=classroom_id,
            student_id=student_id,
            focus=query,
            force_mock=force_mock,
            analysis_period_days=analysis_period_days,
            lang=lang,
        )

        if not classroom_data and classroom_id:
            try:
                if self.classroom_snapshot_store:
                    snapshot = self.classroom_snapshot_store.get_snapshot(classroom_id)
                    if snapshot:
                        classroom_data = snapshot.data
                        logger.debug(
                            "[TeacherService] Retrieved classroom data from cache after agent run for classroom %s",
                            classroom_id,
                        )
            except Exception as e:
                logger.warning(
                    "[TeacherService] Failed to get classroom data from cache: %s", e
                )
        try:
            await self.memory_manager.add_memory(
                content=f"Teacher analysis run for student {student_id or 'all students'}",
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

      
        intervention = self._map_student_analysis_to_intervention_response(
            result, classroom_data=classroom_data
        )

        return intervention


    async def auto_grade(
        self,
        teacher_id: str,
        assignment_attempt_id: int,
        student_id: Optional[str] = None,
        query: Optional[str] = None,
        session_id: Optional[str] = None,
    ) -> Dict[str, Any]:
        if not self.assignment_attempt_client:
            raise ValueError("AssignmentAttemptClient is required for auto-grading")
        
        # Fetch assignment attempt data from Classroom Service
        try:
            assignment_attempt_data = await self.assignment_attempt_client.get_assignment_attempt_by_id(
                assignment_attempt_id
            )
            question_count = len(assignment_attempt_data.get("questionAttempts", []))
            question_ids = [qa.get("assignmentQuestionId") for qa in assignment_attempt_data.get("questionAttempts", [])]
            used_fallback = self.assignment_attempt_client.was_fallback_used() if hasattr(self.assignment_attempt_client, 'was_fallback_used') else False
            
            logger.info(
                "[TeacherService] Fetched assignment attempt data",
                extra={
                    "attempt_id": assignment_attempt_id,
                    "question_count": question_count,
                    "question_ids": question_ids,
                    "used_fallback_mock": used_fallback,
                }
            )
        except Exception as e:
            logger.error(
                "Failed to fetch assignment attempt",
                extra={"attempt_id": assignment_attempt_id, "error": str(e)},
                exc_info=True
            )
            raise
        
        question = (
            query
            or f"Automatically grade assignment attempt {assignment_attempt_id}."
        )
        if student_id:
            question += f" Student: {student_id}."

        # Build context with student-specific data if student_id provided
        context_bundle = await self.context_builder.build(
            query=question,
            user_id=teacher_id,
            top_k=10,
            session_id=session_id,
        )
        
        # If student_id provided, try to get personalized context from snapshot
        if student_id and self.classroom_snapshot_updater:
            try:
                # Try to get classroom_id from StudentAssignment if available
                # For now, we'll use the snapshot with student_id filter
                # Note: This requires knowing classroom_id - may need to fetch StudentAssignment
                pass  # TODO: Fetch StudentAssignment to get classroom_id if needed
            except Exception as e:
                logger.warning(
                    "[TeacherService] Failed to get personalized student context: %s", e
                )

        # Create agent with assignment attempt data
        agent = AutoGradingAgent(
            teacher_id=teacher_id,
            llm=self.llm,
            assignment_attempt_data=assignment_attempt_data,
            memory_manager=self.memory_manager,
            sentiment_tool=self.sentiment_tool,
            use_remote=settings.TEACHER_AGENTS_USE_REMOTE,
        )

        result = await agent.grade_submission(
            assignment_attempt_id=assignment_attempt_id,
            student_id=student_id,
            focus=query,
        )

        try:
            await self.memory_manager.add_memory(
                content=f"Auto grading run for assignment attempt {assignment_attempt_id}",
                memory_type="episodic",
                metadata={
                    "type": "teacher_auto_grading",
                    "teacher_id": teacher_id,
                    "student_id": student_id,
                    "assignment_attempt_id": assignment_attempt_id,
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
        self, result: Dict[str, Any], classroom_data: Optional[Dict[str, Any]] = None
    ) -> InterventionResponse:
        """
        Map StudentAnalysisAgent output into InterventionResponse so that
        /teacher/student-analysis is compatible with the existing FE contract
        of /recommendations/analyze-progress.

        When no student_id is provided, analyzes all students in the classroom
        and returns a list of StudentOverview for each student.
        """
        # Extract basic fields
        answer: str = str(result.get("answer", "") or "").strip()
        tool_results: Dict[str, Any] = result.get("tool_results") or {}
        student_id: Optional[str] = result.get("student_id")
        classroom_id: Optional[int] = result.get("classroom_id")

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

        # Helper function for safe float conversion
        def _safe_float(val: Any, default: float = 0.0) -> float:
            try:
                return float(val)
            except Exception:
                return default

        # Helper function to create StudentOverview from student data
        def _create_student_overview(
            sid: str,
            student_data: Dict[str, Any],
            use_overview_text: bool = False
        ) -> StudentOverview:
            completion_rate = _safe_float(student_data.get("completion_rate", 0.0))
            average_score = _safe_float(student_data.get("average_score", 0.0))
            engagement_score = _safe_float(
                student_data.get("engagement_score", completion_rate)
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

            # Use overview_text for single student, or generate generic for multiple students
            if use_overview_text:
                intervention_text = overview_text
            else:
                student_name = student_data.get("student_name", sid)
                intervention_text = (
                    f"Học sinh {student_name} đang ở mức {current_status}. "
                    f"Tiến độ: {progress_percent:.1f}%."
                )

            return StudentOverview(
                studentId=sid,
                progressPercent=progress_percent,
                currentStatus=current_status,
                statusText=status_text,
                currentSection=None,
                interventionText=intervention_text,
            )

        # Build per-student overview
        students: List[StudentOverview] = []

        if student_id:
            # Single student analysis
            sid = str(student_id)
            
            # Try to get student name from classroom_data if available
            student_name = None
            if classroom_data:
                all_students = classroom_data.get("students", [])
                student_info = next(
                    (s for s in all_students if str(s.get("student_id", "")) == sid),
                    None
                )
                if student_info:
                    student_name = student_info.get("student_name")
            
            student_data = {
                "completion_rate": student_overview.get("completion_rate", 0.0),
                "average_score": student_overview.get("average_score", 0.0),
                "engagement_score": student_overview.get("engagement_score"),
                "student_name": student_name,
            }
            students.append(_create_student_overview(sid, student_data, use_overview_text=True))
        elif classroom_data:
            # Multiple students analysis - analyze all students from classroom data
            all_students = classroom_data.get("students", [])
            
            if not all_students:
                logger.warning(
                    "[TeacherService] No students found in classroom data for classroom_id=%s",
                    classroom_id
                )
            else:
                # Get engagement metrics if available
                engagement_metrics = {}
                time_metrics = classroom_data.get("time_metrics", {})
                engagement_list = time_metrics.get("engagement_metrics", [])
                for em in engagement_list:
                    em_student_id = em.get("student_id")
                    if em_student_id:
                        engagement_metrics[str(em_student_id)] = em
                
                # Create StudentOverview for each student
                for student in all_students:
                    sid = str(student.get("student_id", ""))
                    if not sid:
                        continue
                    
                    # Get engagement metrics for this student
                    em = engagement_metrics.get(sid, {})
                    
                    # Calculate completion rate from student data
                    # Try multiple sources for student metrics
                    completion_rate = (
                        _safe_float(em.get("completion_rate"))
                        or _safe_float(student.get("completion_rate"))
                        or 0.0
                    )
                    
                    average_score = (
                        _safe_float(student.get("average_score"))
                        or _safe_float(em.get("average_score"))
                        or 0.0
                    )
                    
                    engagement_score = (
                        _safe_float(em.get("engagement_score"))
                        or _safe_float(student.get("engagement_score"))
                        or completion_rate
                    )
                    
                    student_data = {
                        "student_id": sid,
                        "student_name": student.get("student_name", sid),
                        "completion_rate": completion_rate,
                        "average_score": average_score,
                        "engagement_score": engagement_score,
                    }
                    
                    students.append(_create_student_overview(sid, student_data, use_overview_text=False))

        return InterventionResponse(
            overviewText=overview_text,
            students=students,
            aiInsightsText=ai_insights_text,
        )


