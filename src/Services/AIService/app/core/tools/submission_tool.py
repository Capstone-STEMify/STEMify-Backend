from typing import Dict, Any
import logging
import json

from app.core.tools.base import Tool
from app.core.data.classroom_repository import ClassroomRepository

logger = logging.getLogger(__name__)


class SubmissionTool(Tool):
    """
    Get student submissions and basic attempt metadata.

    This is intentionally generic so AutoGradingAgent can orchestrate:
    - fetch submission content
    - inspect metadata (timestamps, attempt number, etc.)
    """

    def __init__(self, classroom_repository: ClassroomRepository):
        super().__init__(
            name="submission",
            description="Fetch student submission content and metadata for grading",
        )
        self.classroom_repository = classroom_repository

    async def run(self, parameters: Dict[str, Any]) -> str:
        """
        Expected parameters:
        - classroom_id: int
        - student_id: str
        - assignment_id: str (or lesson/quiz identifier)
        """
        classroom_id = parameters.get("classroom_id")
        student_id = parameters.get("student_id")
        assignment_id = parameters.get("assignment_id")

        if classroom_id is None:
            return json.dumps({"error": "classroom_id is required"})
        if not student_id:
            return json.dumps({"error": "student_id is required"})
        if not assignment_id:
            return json.dumps({"error": "assignment_id is required"})

        try:
            data = await self.classroom_repository.get_classroom_data(
                classroom_id=classroom_id
            )
        except Exception as e:
            logger.error("[SubmissionTool] Error fetching classroom data: %s", e, exc_info=True)
            return json.dumps({"error": str(e)})

        quizzes = data.get("quizzes", {})
        attempts = quizzes.get("quiz_attempts", [])

        # Basic filter by student + assignment (assuming attempt has fields)
        filtered = [
            a
            for a in attempts
            if a.get("student_id") == student_id
            and a.get("assignment_id") == assignment_id
        ]

        return json.dumps(
            {
                "classroom_id": classroom_id,
                "student_id": student_id,
                "assignment_id": assignment_id,
                "attempts": filtered,
            }
        )

    def get_parameters_schema(self) -> Dict[str, Any]:
        return {
            "type": "object",
            "properties": {
                "classroom_id": {
                    "type": "integer",
                    "description": "Classroom identifier",
                },
                "student_id": {
                    "type": "string",
                    "description": "Student identifier",
                },
                "assignment_id": {
                    "type": "string",
                    "description": "Assignment/lesson/quiz identifier",
                },
            },
            "required": ["classroom_id", "student_id", "assignment_id"],
        }


