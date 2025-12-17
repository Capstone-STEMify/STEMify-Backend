from typing import Dict, Any, Optional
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
    ) -> Dict[str, Any]:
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

        result.setdefault("metadata", {})
        result["metadata"]["context_bundle"] = {
            "total_tokens": context_bundle.total_tokens,
            "token_budget": context_bundle.token_budget,
            "items_count": len(context_bundle.items),
        }

        return result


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


