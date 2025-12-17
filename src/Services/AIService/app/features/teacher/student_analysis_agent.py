from typing import Dict, Any, Optional
import logging

from app.core.agent.plan_solve_agent import PlanAndSolveInsightsAgent
from app.core.tools.registry import ToolRegistry
from app.core.tools.student_data_tool import StudentDataTool
from app.core.tools.performance_analysis_tool import PerformanceAnalysisTool
from app.core.tools.pattern_recognition_tool import PatternRecognitionTool
from app.core.tools.recommendation_tool import RecommendationTool
from app.core.tools.graph_reasoning_tool import GraphReasoningTool
from app.core.data.classroom_repository import ClassroomRepository
from app.core.graph.client import GraphClient
from app.core.memory.memory_manager import MemoryManager
from app.core.reasoning.orchestrator import GraphReasoningOrchestrator
from app.core.snapshot.classroom_snapshot_store import (
    ClassroomSnapshotStore,
    ClassroomSnapshotUpdater,
)
from app.core.llm.client import LLMClient

logger = logging.getLogger(__name__)


class StudentAnalysisAgent(PlanAndSolveInsightsAgent):
    """
    Student Analysis Agent for Teachers

    Plan-and-Solve paradigm for structured student analysis:
    1. Gather comprehensive student data
    2. Analyze performance patterns and trends
    3. Identify strengths and weaknesses
    4. Compare with class average and benchmarks
    5. Generate personalized recommendations
    """

    def __init__(
        self,
        teacher_id: str,
        llm: LLMClient,
        classroom_repository: ClassroomRepository,
        graph_client: GraphClient,
        memory_manager: MemoryManager,
        graph_reasoning_orchestrator: Optional[GraphReasoningOrchestrator] = None,
        use_remote: bool = False,
        classroom_snapshot_store: Optional[ClassroomSnapshotStore] = None,
        classroom_snapshot_updater: Optional[ClassroomSnapshotUpdater] = None,
    ):
        system_prompt = f"""You are an expert educational analyst assisting teacher {teacher_id}.

Your task is to analyze student performance and provide actionable insights.

Analysis steps:
1. Gather comprehensive student and classroom data
2. Analyze performance patterns and trends (graph + metrics)
3. Identify strengths and weaknesses
4. Compare with class average and benchmarks
5. Generate personalized, evidence-based recommendations

Always explain which data and tools you used for your conclusions."""

        super().__init__(
            name=f"StudentAnalysisAgent_{teacher_id}",
            llm=llm,
            system_prompt=system_prompt,
            use_remote=use_remote,
        )

        tool_registry = ToolRegistry()

        # Student-level and classroom aggregates (backed by snapshot store/updater if available)
        if classroom_snapshot_updater and classroom_snapshot_store:
            student_data_tool = StudentDataTool(
                snapshot_updater=classroom_snapshot_updater,
                snapshot_store=classroom_snapshot_store,
            )
        else:
            # Fallback to direct repository access (no snapshot optimization)
            student_data_tool = StudentDataTool(classroom_repository=classroom_repository)

        tool_registry.register_tool(student_data_tool)

        # Graph-based performance metrics (existing tool)
        tool_registry.register_tool(
            PerformanceAnalysisTool(student_id=None, graph_client=graph_client)
        )

        # Neo4j pattern mining for struggles/excels
        tool_registry.register_tool(
            PatternRecognitionTool(graph_client=graph_client)
        )

        # Recommendations backed by memory + retriever (existing tool)
        tool_registry.register_tool(
            RecommendationTool(
                student_id=None,
                hybrid_retriever=None,
                memory_manager=memory_manager,
            )
        )

        if graph_reasoning_orchestrator is not None:
            tool_registry.register_tool(
                GraphReasoningTool(reasoning_orchestrator=graph_reasoning_orchestrator)
            )

        self.tool_registry = tool_registry
        self.teacher_id = teacher_id

        logger.info("StudentAnalysisAgent initialized for teacher %s", teacher_id)

    async def analyze_student(
        self,
        classroom_id: Optional[int],
        student_id: Optional[str],
        focus: Optional[str] = None,
    ) -> Dict[str, Any]:
        """
        High-level entrypoint for teacher to analyze a student.

        focus: optional extra hint, e.g. "conceptual understanding", "exam readiness".
        """
        if student_id and classroom_id:
            query = (
                f"Analyze student {student_id} in classroom {classroom_id} "
                f"and provide a structured report for the teacher."
            )
        else:
            query = "Analyze classroom learning progress and provide a structured report for the teacher."

        if focus:
            query += f" Focus on: {focus}."

        result = await self.run(
            query,
            classroom_id=classroom_id,
            student_id=student_id,
        )
        result["agent_type"] = "student_analysis"
        result["teacher_id"] = self.teacher_id
        result["classroom_id"] = classroom_id
        result["student_id"] = student_id

        return result


