from typing import Dict, Any
import logging
import json

from app.core.tools.base import Tool
from app.core.llm.client import LLMClient

logger = logging.getLogger(__name__)


class AnswerComparisonTool(Tool):
    """
    Compare student answer with standard answer using LLM.

    Returns structured comparison per rubric dimension if provided.
    """

    def __init__(self, llm_client: LLMClient):
        super().__init__(
            name="answer_comparison",
            description="Compare student answer with model answer using LLM",
        )
        self.llm_client = llm_client

    async def run(self, parameters: Dict[str, Any]) -> str:
        """
        Parameters:
        - student_answer: str
        - model_answer: str
        - rubric_criteria: Optional[list of str] - dimensions to compare on
        """
        student_answer = parameters.get("student_answer")
        model_answer = parameters.get("model_answer")
        rubric_criteria = parameters.get("rubric_criteria") or []

        if not student_answer:
            return json.dumps({"error": "student_answer is required"})
        if not model_answer:
            return json.dumps({"error": "model_answer is required"})

        system_prompt = (
            "You are an expert grader. Compare the student's answer with the model answer. "
            "Highlight correctness, missing points, misconceptions, and alignment with rubric criteria. "
            "Respond in JSON with fields: overall_similarity (0-1), summary, and per_criterion if criteria are given."
        )

        user_parts = [
            "STUDENT_ANSWER:\n",
            student_answer,
            "\n\nMODEL_ANSWER:\n",
            model_answer,
        ]
        if rubric_criteria:
            user_parts.append(
                "\n\nRUBRIC_CRITERIA:\n- " + "\n- ".join(rubric_criteria)
            )
        user_prompt = "".join(user_parts)

        try:
            response = await self.llm_client.complete_json(
                system_prompt=system_prompt,
                user_prompt=user_prompt,
                response_schema={
                    "type": "object",
                    "properties": {
                        "overall_similarity": {"type": "number"},
                        "summary": {"type": "string"},
                        "per_criterion": {"type": "object"},
                    },
                    "required": ["overall_similarity", "summary"],
                },
            )
        except Exception as e:
            logger.error("[AnswerComparisonTool] LLM error: %s", e, exc_info=True)
            return json.dumps({"error": str(e)})

        return json.dumps(response)

    def get_parameters_schema(self) -> Dict[str, Any]:
        return {
            "type": "object",
            "properties": {
                "student_answer": {
                    "type": "string",
                    "description": "Student's answer text",
                },
                "model_answer": {
                    "type": "string",
                    "description": "Reference/standard answer text",
                },
                "rubric_criteria": {
                    "type": "array",
                    "items": {"type": "string"},
                    "description": "Optional rubric dimensions for detailed comparison",
                },
            },
            "required": ["student_answer", "model_answer"],
        }


