from typing import Dict, Any, Optional
import logging
import json

from app.core.tools.base import Tool
from app.core.data.classroom_repository import ClassroomRepository

logger = logging.getLogger(__name__)


class StudentDataTool(Tool):

    def __init__(
        self,
        classroom_repository: ClassroomRepository,
    ):
        super().__init__(
            name="student_data",
            description="Query comprehensive student performance and engagement data for teacher analysis",
        )
        self.classroom_repository = classroom_repository

    async def run(self, parameters: Dict[str, Any]) -> str:
        """
        Actions:
        - overview: Overall stats for a student in a classroom.
        - class_overview: Aggregated class stats.

        Required parameters:
        - student_id (for overview)
        - classroom_id (for both)
        """
        action = parameters.get("action", "overview")
        try:
            if action == "overview":
                return await self._student_overview(parameters)
            if action == "class_overview":
                return await self._class_overview(parameters)
            return json.dumps({"error": f"Unknown action: {action}"})
        except Exception as e:
            logger.error(f"[StudentDataTool] Error: {e}", exc_info=True)
            return json.dumps({"error": str(e)})

    async def _student_overview(self, parameters: Dict[str, Any]) -> str:
        student_id = parameters.get("student_id")
        classroom_id = parameters.get("classroom_id")
        if not student_id:
            return json.dumps({"error": "student_id is required"})

        data = await self.classroom_repository.get_classroom_data(
            classroom_id=classroom_id,
            student_id=student_id,
        )

        students = data.get("students", [])
        student = next((s for s in students if s.get("id") == student_id), None)
        if not student:
            return json.dumps({"error": "Student not found"})

        # Normalize key metrics for analysis
        overview = {
            "student_id": student_id,
            "classroom_id": classroom_id,
            "total_lessons": student.get("total_lessons"),
            "completed_lessons": student.get("completed_lessons"),
            "completion_rate": student.get("completion_rate"),
            "average_score": student.get("average_score"),
            "engagement_score": student.get("engagement_score"),
            "last_active_at": student.get("last_active_at"),
        }
        return json.dumps(overview)

    async def _class_overview(self, parameters: Dict[str, Any]) -> str:
        classroom_id = parameters.get("classroom_id")
        if not classroom_id:
            return json.dumps({"error": "classroom_id is required"})

        data = await self.classroom_repository.get_classroom_data(
            classroom_id=classroom_id,
            student_id=None,
        )

        students = data.get("students", [])
        count = len(students)
        if count == 0:
            return json.dumps({"classroom_id": classroom_id, "student_count": 0})

        # Aggregate simple stats
        avg_completion = sum(s.get("completion_rate", 0.0) for s in students) / count
        avg_score = sum(s.get("average_score", 0.0) for s in students) / count

        overview = {
            "classroom_id": classroom_id,
            "student_count": count,
            "average_completion_rate": round(avg_completion, 2),
            "average_score": round(avg_score, 2),
        }
        return json.dumps(overview)

    def get_parameters_schema(self) -> Dict[str, Any]:
        return {
            "type": "object",
            "properties": {
                "action": {
                    "type": "string",
                    "enum": ["overview", "class_overview"],
                    "description": "Action to perform",
                    "default": "overview",
                },
                "student_id": {
                    "type": "string",
                    "description": "Student identifier (for overview)",
                },
                "classroom_id": {
                    "type": "integer",
                    "description": "Classroom identifier",
                },
            },
            "required": [],
        }


