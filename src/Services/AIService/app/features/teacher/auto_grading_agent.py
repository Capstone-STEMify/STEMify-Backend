from typing import Dict, Any, Optional
import logging

from app.core.agent.react_agent import ReActTeachingAgent
from app.core.tools.registry import ToolRegistry
from app.core.tools.submission_tool import SubmissionTool
from app.core.tools.rubric_tool import RubricTool
from app.core.tools.answer_comparison_tool import AnswerComparisonTool
from app.core.tools.feedback_generator_tool import FeedbackGeneratorTool
from app.core.tools.score_calculator_tool import ScoreCalculatorTool
from app.core.tools.sentiment_analysis_tool import SentimentAnalysisTool
from app.core.data.classroom_repository import ClassroomRepository
from app.core.memory.memory_manager import MemoryManager
from app.core.llm.client import LLMClient

logger = logging.getLogger(__name__)


class AutoGradingAgent(ReActTeachingAgent):
    """
    Automated Grading Agent

    ReAct paradigm for step-by-step evaluation:
    1. Retrieve student submission
    2. Get grading rubric and model answers
    3. Compare with standard answers
    4. Evaluate each criterion
    5. Calculate score
    6. Generate constructive feedback
    """

    def __init__(
        self,
        teacher_id: str,
        llm: LLMClient,
        classroom_repository: ClassroomRepository,
        memory_manager: MemoryManager,
        sentiment_tool: Optional[SentimentAnalysisTool] = None,
        use_remote: bool = False,
    ):
        system_prompt = f"""You are an automated grading assistant for teacher {teacher_id}.

Your task:
1. Retrieve student submission
2. Get grading rubric and model answers
3. Compare student answer with standard answers
4. Evaluate each criterion fairly and consistently
5. Calculate a clear score
6. Generate constructive, educational feedback

Always explain briefly how you used the rubric and data to reach your decisions."""

        super().__init__(
            name=f"AutoGradingAgent_{teacher_id}",
            llm=llm,
            tool_registry=ToolRegistry(),
            system_prompt=system_prompt,
            max_steps=8,
            use_remote=use_remote,
        )

        self.teacher_id = teacher_id
        self.memory_manager = memory_manager
        self.sentiment_tool = sentiment_tool

        # Core grading tools
        self.tool_registry.register_tool(
            SubmissionTool(classroom_repository=classroom_repository)
        )
        self.tool_registry.register_tool(RubricTool(memory_manager=memory_manager))
        self.tool_registry.register_tool(AnswerComparisonTool(llm_client=llm))
        self.tool_registry.register_tool(FeedbackGeneratorTool(llm_client=llm))
        self.tool_registry.register_tool(ScoreCalculatorTool())

        # Optional sentiment tool for tone adjustment (LIHUAN et al., 2022)
        if sentiment_tool:
            self.tool_registry.register_tool(sentiment_tool)

        logger.info("AutoGradingAgent initialized for teacher %s", teacher_id)

    async def grade_submission(
        self,
        classroom_id: int,
        student_id: str,
        assignment_id: str,
        rubric_id: str,
        focus: Optional[str] = None,
    ) -> Dict[str, Any]:
        """
        High-level entrypoint for automated grading.

        focus: optional hint, e.g. "concept understanding", "show work", etc.
        """
        query = (
            f"Grade submission for student {student_id} in classroom {classroom_id}, "
            f"assignment {assignment_id} using rubric {rubric_id}."
        )
        if focus:
            query += f" Focus on: {focus}."

        result = await self.run(query)
        result["agent_type"] = "auto_grading"
        result["teacher_id"] = self.teacher_id
        result["classroom_id"] = classroom_id
        result["student_id"] = student_id
        result["assignment_id"] = assignment_id
        result["rubric_id"] = rubric_id

        return result


