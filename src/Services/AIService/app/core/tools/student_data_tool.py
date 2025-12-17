from typing import Dict, Any, Optional
import logging
import json

from app.core.tools.base import Tool
from app.core.data.classroom_repository import ClassroomRepository
from app.core.snapshot.classroom_snapshot_store import (
    ClassroomSnapshotStore,
    ClassroomSnapshotUpdater,
)

logger = logging.getLogger(__name__)


class StudentDataTool(Tool):

    def __init__(
        self,
        classroom_repository: Optional[ClassroomRepository] = None,
        snapshot_updater: Optional[ClassroomSnapshotUpdater] = None,
        snapshot_store: Optional[ClassroomSnapshotStore] = None,
    ):
        super().__init__(
            name="student_data",
            description=(
                "Query comprehensive student performance and engagement data for teacher analysis. "
                "Backed by ClassroomSnapshotStore when available to avoid excessive gRPC calls."
            ),
        )
        # For backward compatibility, allow direct repository usage if snapshot infra is not wired yet.
        self.classroom_repository = classroom_repository
        self.snapshot_updater = snapshot_updater
        self.snapshot_store = snapshot_store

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
        force_mock = bool(parameters.get("force_mock", False))
        analysis_period_days = parameters.get("analysis_period_days")
        if not student_id:
            return json.dumps({"error": "student_id is required"})

        data = await self._get_classroom_data(
            classroom_id=classroom_id,
            student_id=student_id,
            force_mock=force_mock,
            analysis_period_days=analysis_period_days,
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
        force_mock = bool(parameters.get("force_mock", False))
        analysis_period_days = parameters.get("analysis_period_days")
        if not classroom_id:
            return json.dumps({"error": "classroom_id is required"})

        data = await self._get_classroom_data(
            classroom_id=classroom_id,
            student_id=None,
            force_mock=force_mock,
            analysis_period_days=analysis_period_days,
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

    async def _get_classroom_data(
        self,
        *,
        classroom_id: Optional[int],
        student_id: Optional[str],
        force_mock: bool = False,
        analysis_period_days: Optional[int] = None,
    ) -> Dict[str, Any]:
        """
        Fetch classroom data, preferring snapshot-based access when available.

        - If snapshot_updater is configured: use it with per-classroom cooldown.
        - Else: fall back to direct ClassroomRepository access.
        """
        if not force_mock and self.snapshot_updater and self.snapshot_store and classroom_id is not None:
            snapshot = await self.snapshot_updater.get_or_refresh_snapshot(
                classroom_id=classroom_id,
                student_id=student_id,
                analysis_period_days=analysis_period_days,
            )
            return snapshot.data

        if not self.classroom_repository:
            logger.error(
                "[StudentDataTool] Neither snapshot_updater nor classroom_repository is configured"
            )
            return {}

        # Force mock by omitting classroom_id so repository falls back to mock data.
        effective_classroom_id = None if force_mock else classroom_id

        return await self.classroom_repository.get_classroom_data(
            classroom_id=effective_classroom_id,
            student_id=student_id,
            analysis_period_days=analysis_period_days,
        )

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
                "force_mock": {
                    "type": "boolean",
                    "description": "Force using mock data regardless of classroom_id",
                    "default": False,
                },
                "analysis_period_days": {
                    "type": "integer",
                    "description": "Number of days to look back for analysis",
                    "minimum": 1,
                    "maximum": 90,
                },
            },
            "required": [],
        }


