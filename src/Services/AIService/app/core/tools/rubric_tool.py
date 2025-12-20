from typing import Dict, Any, List
import logging
import json

from app.core.tools.base import Tool
from app.core.memory.memory_manager import MemoryManager

logger = logging.getLogger(__name__)


class RubricTool(Tool):
    """
    Retrieve grading rubrics from semantic memory.

    Rubrics are stored as structured JSON under a rubric_id key.
    """

    def __init__(self, memory_manager: MemoryManager):
        super().__init__(
            name="rubric",
            description="Fetch grading rubric definition from semantic memory",
        )
        self.memory_manager = memory_manager

    async def run(self, parameters: Dict[str, Any]) -> str:
        """
        Parameters:
        - rubric_id: str (required)
        """
        rubric_id = parameters.get("rubric_id")
        if not rubric_id:
            return json.dumps({"error": "rubric_id is required"})

        try:
            # High-level: search semantic memory for rubric document
            results = await self.memory_manager.semantic.search(
                query=f"grading rubric {rubric_id}",
                limit=1,
                metadata_filter={"rubric_id": rubric_id},
            )
        except Exception as e:
            logger.error("[RubricTool] Error querying semantic memory: %s", e, exc_info=True)
            return json.dumps({"error": str(e)})

        if not results:
            # Return a default rubric if not found (for mock/testing)
            logger.warning(
                "[RubricTool] Rubric not found, returning default rubric",
                extra={"rubric_id": rubric_id}
            )
            default_rubric = {
                "title": "Default Grading Rubric",
                "criteria": [
                    {
                        "criterion": "Accuracy",
                        "description": "Correctness of the answer",
                        "max_points": 10,
                        "weight": 1.0
                    },
                    {
                        "criterion": "Completeness",
                        "description": "All required parts addressed",
                        "max_points": 5,
                        "weight": 0.8
                    },
                    {
                        "criterion": "Clarity",
                        "description": "Clear explanation and presentation",
                        "max_points": 5,
                        "weight": 0.5
                    }
                ]
            }
            return json.dumps({
                "rubric_id": rubric_id,
                "rubric": default_rubric,
                "note": "Default rubric used - original rubric not found"
            })

        doc = results[0]
        # Expect rubric stored as JSON in doc.payload or text
        payload = getattr(doc, "payload", None) or {}
        rubric = payload.get("rubric")
        if rubric is None:
            # Try parse text as JSON
            try:
                rubric = json.loads(doc.text)  # type: ignore[attr-defined]
            except Exception:
                rubric = {"raw_text": getattr(doc, "text", "")}

        return json.dumps(
            {
                "rubric_id": rubric_id,
                "rubric": rubric,
            }
        )

    def get_parameters_schema(self) -> Dict[str, Any]:
        return {
            "type": "object",
            "properties": {
                "rubric_id": {
                    "type": "string",
                    "description": "Rubric identifier",
                },
            },
            "required": ["rubric_id"],
        }


