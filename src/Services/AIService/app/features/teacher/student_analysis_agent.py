from typing import Dict, Any, Optional, List
import logging
import json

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
        force_mock: bool = False,
        analysis_period_days: Optional[int] = 7,
        lang: Optional[str] = "vi",
    ) -> Dict[str, Any]:
        """
        High-level entrypoint for teacher to analyze a student or a classroom.

        Plan-and-solve pattern with performance constraints:
        - Phase 1: LLM plans (single call)
        - Phase 2: Code executes tools (snapshot, graph, patterns)
        - Phase 3: LLM summarizes (single call)
        """
        if student_id and classroom_id:
            question = (
                f"Analyze student {student_id} in classroom {classroom_id} "
                f"and provide a structured report for the teacher."
            )
        else:
            question = "Analyze classroom learning progress and provide a structured report for the teacher."

        if focus:
            question += f" Focus on: {focus}."

        # Phase 1 – Planning (single LLM call)
        plan: List[str] = await self._generate_plan(question)

        # Phase 2 – Execute concrete tool pipeline (no extra LLM calls)
        tool_results = await self._execute_analysis_tools(
            classroom_id=classroom_id,
            student_id=student_id,
            force_mock=force_mock,
            analysis_period_days=analysis_period_days,
        )

        # Phase 3 – Summarize for teacher (single LLM call)
        summary = await self._summarize_for_teacher(
            question=question,
            plan=plan,
            tool_results=tool_results,
            lang=lang,
        )

        return {
            "answer": summary,
            "path": "plan-solve",
            "plan": plan,
            "tool_results": tool_results,
            "agent_type": "student_analysis",
            "teacher_id": self.teacher_id,
            "classroom_id": classroom_id,
            "student_id": student_id,
        }

    async def _execute_analysis_tools(
        self,
        classroom_id: Optional[int],
        student_id: Optional[str],
        force_mock: bool,
        analysis_period_days: Optional[int],
    ) -> Dict[str, Any]:
        """
        Execute a fixed, efficient tool pipeline:
        - student_data: overview + class_overview (snapshot-backed)
        - performance_analysis: patterns for the student (if available)
        - pattern_recognition: struggles/excels from graph (student/class)
        """
        results: Dict[str, Any] = {}

        # 1) Student & class snapshot-backed data
        student_data_tool = self.tool_registry.get_tool("student_data")
        if student_data_tool and classroom_id is not None:
            # Student-level overview (if student_id is provided)
            if student_id:
                try:
                    student_overview_raw = await student_data_tool.run(
                        {
                            "action": "overview",
                            "student_id": student_id,
                            "classroom_id": classroom_id,
                            "force_mock": force_mock,
                            "analysis_period_days": analysis_period_days,
                        }
                    )
                    results["student_overview"] = json.loads(student_overview_raw)
                except Exception as exc:
                    logger.warning(
                        "[StudentAnalysisAgent] student_overview failed: %s", exc
                    )

            # Class-level overview
            try:
                class_overview_raw = await student_data_tool.run(
                    {
                        "action": "class_overview",
                        "classroom_id": classroom_id,
                        "force_mock": force_mock,
                        "analysis_period_days": analysis_period_days,
                    }
                )
                results["class_overview"] = json.loads(class_overview_raw)
            except Exception as exc:
                logger.warning(
                    "[StudentAnalysisAgent] class_overview failed: %s", exc
                )

        # 2) Performance analysis (Neo4j patterns per student)
        performance_tool = self.tool_registry.get_tool("performance_analysis")
        if performance_tool and student_id:
            try:
                performance_raw = await performance_tool.run(
                    {
                        "action": "get_patterns",
                        "student_id": student_id,
                    }
                )
                results["performance_patterns"] = json.loads(performance_raw)
            except Exception as exc:
                logger.warning(
                    "[StudentAnalysisAgent] performance_analysis failed: %s", exc
                )

        # 3) Pattern recognition (class-level and/or student-level)
        pattern_tool = self.tool_registry.get_tool("pattern_recognition")
        if pattern_tool:
            # Student struggles/excels
            if student_id:
                try:
                    struggles_raw = await pattern_tool.run(
                        {
                            "action": "struggles",
                            "scope": "student",
                            "student_id": student_id,
                        }
                    )
                    excels_raw = await pattern_tool.run(
                        {
                            "action": "excels",
                            "scope": "student",
                            "student_id": student_id,
                        }
                    )
                    results["pattern_student_struggles"] = json.loads(struggles_raw)
                    results["pattern_student_excels"] = json.loads(excels_raw)
                except Exception as exc:
                    logger.warning(
                        "[StudentAnalysisAgent] pattern_recognition (student) failed: %s",
                        exc,
                    )

            # Class struggles/excels (if classroom_id is known)
            if classroom_id is not None:
                try:
                    class_struggles_raw = await pattern_tool.run(
                        {
                            "action": "struggles",
                            "scope": "class",
                            "classroom_id": classroom_id,
                        }
                    )
                    class_excels_raw = await pattern_tool.run(
                        {
                            "action": "excels",
                            "scope": "class",
                            "classroom_id": classroom_id,
                        }
                    )
                    results["pattern_class_struggles"] = json.loads(
                        class_struggles_raw
                    )
                    results["pattern_class_excels"] = json.loads(class_excels_raw)
                except Exception as exc:
                    logger.warning(
                        "[StudentAnalysisAgent] pattern_recognition (class) failed: %s",
                        exc,
                    )

        return results

    async def _summarize_for_teacher(
        self,
        question: str,
        plan: List[str],
        tool_results: Dict[str, Any],
        lang: Optional[str],
    ) -> str:
        """
        Final LLM summarization step that turns structured data into a
        teacher-friendly narrative.
        """
        try:
            # Build a compact JSON context for the LLM
            context_json = json.dumps(tool_results, ensure_ascii=False)
        except Exception:
            context_json = "{}"

        lang_hint = lang or "vi"

        prompt = (
            f"{self.get_system_prompt()}\n\n"
            f"Teacher question/context:\n{question}\n\n"
            f"Planned steps:\n- " + "\n- ".join(plan or []) + "\n\n"
            "You also have structured data from tools (JSON below). "
            "Use it as the primary source of truth for metrics and patterns:\n\n"
            f"{context_json}\n\n"
            "TASK:\n"
            f"- Write a concise, well-structured analysis for the teacher in language='{lang_hint}'.\n"
            "- Include: current status, key strengths, key weaknesses, and 1–3 practical interventions.\n"
            "- If a specific student is provided, focus on that student but reference class context when helpful.\n"
            "- Do NOT repeat the raw JSON; summarize it into natural language.\n"
        )

        messages = [{"role": "user", "content": prompt}]
        response = await self.llm.generate(messages, use_remote=self.use_remote)
        return response.content if hasattr(response, "content") else str(response)


