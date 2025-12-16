from typing import Dict, Any, List
import logging
import json

from app.core.tools.base import Tool
from app.core.llm.client import LLMClient

logger = logging.getLogger(__name__)


class FeedbackGeneratorTool(Tool):
    """
    Generate constructive feedback for a graded submission using LLM.

    Input typically includes:
    - student_answer
    - model_answer
    - rubric_summary / comparison_result
    - optional sentiment preference (tone)
    """

    def __init__(self, llm_client: LLMClient):
        super().__init__(
            name="feedback_generator",
            description="Generate constructive grading feedback for a student",
        )
        self.llm_client = llm_client

    async def run(self, parameters: Dict[str, Any]) -> str:
        student_answer = parameters.get("student_answer")
        model_answer = parameters.get("model_answer")
        comparison_result = parameters.get("comparison_result")
        desired_tone = parameters.get("tone", "supportive")

        if not student_answer:
            return json.dumps({"error": "student_answer is required"})
        if not model_answer:
            return json.dumps({"error": "model_answer is required"})

        system_prompt = (
            "You are an educational assistant giving feedback to a student. "
            "Be clear, kind, and growth-oriented. Avoid giving direct final exam answers if not appropriate."
        )

        user_payload = {
            "student_answer": student_answer,
            "model_answer": model_answer,
            "comparison_result": comparison_result,
            "tone": desired_tone,
        }

        user_prompt = (
            "Based on the following data, write feedback with:\n"
            "- brief_overview\n"
            "- strengths\n"
            "- areas_for_improvement\n"
            "- next_steps\n\n"
            f"DATA:\n{json.dumps(user_payload, ensure_ascii=False)}"
        )

        try:
            response = await self.llm_client.complete_json(
                system_prompt=system_prompt,
                user_prompt=user_prompt,
                response_schema={
                    "type": "object",
                    "properties": {
                        "brief_overview": {"type": "string"},
                        "strengths": {"type": "array", "items": {"type": "string"}},
                        "areas_for_improvement": {
                            "type": "array",
                            "items": {"type": "string"},
                        },
                        "next_steps": {"type": "array", "items": {"type": "string"}},
                    },
                    "required": ["brief_overview"],
                },
            )
        except Exception as e:
            logger.error("[FeedbackGeneratorTool] LLM error: %s", e, exc_info=True)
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
                "comparison_result": {
                    "type": "object",
                    "description": "Optional structured comparison from AnswerComparisonTool",
                },
                "tone": {
                    "type": "string",
                    "description": "Desired feedback tone (e.g., supportive, neutral, direct)",
                    "default": "supportive",
                },
            },
            "required": ["student_answer", "model_answer"],
        }


