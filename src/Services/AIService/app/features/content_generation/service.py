"""
Content Generation Service
Business logic for generating educational content
"""

import json
import logging
import time
from typing import Dict, Any, List

from openai import AsyncOpenAI

from tests.fixtures.mock_classroom_data import get_mock_lec_sec_data
from app.features.content_generation.models import (
    LessonSectionRequest,
    LessonSectionResponse,
    GeneratedLessonSection,
)
from app.infrastructure.config.settings import settings

logger = logging.getLogger(__name__)


class ContentGenerationService:
    """
    Service for generating educational content (e.g., new lesson sections).

    NOTE: Hiện tại dùng mock lesson data (`get_mock_lec_sec_data`) để thử nghiệm.
    """

    async def generate_mock_lesson_section(
        self, request: LessonSectionRequest
    ) -> LessonSectionResponse:
        """
        Generate a new lesson section from mock lesson data using DeepSeek.
        """
        # 1. Load mock lesson data
        lesson_data = get_mock_lec_sec_data()

        # 2. Build context text from lesson + sections (simple RAG-style context)
        context_text = self._build_context_text(lesson_data)

        # 3. Build prompt (giống ý tưởng trong test_rag_performance.py)
        prompt = self._build_prompt(lesson_data, context_text)
        logger.info("Generating lesson section with DeepSeek")

        # 4. Call DeepSeek (OpenAI-compatible client)
        if not settings.DEEPSEEK_API_KEY:
            raise ValueError(
                "DEEPSEEK_API_KEY is not set. Please configure it in environment or .env file."
            )

        client = AsyncOpenAI(
            api_key=settings.DEEPSEEK_API_KEY,
            base_url=settings.DEEPSEEK_BASE_URL,
        )

        try:
            start = time.perf_counter()
            response = await client.chat.completions.create(
                model=settings.DEEPSEEK_MODEL,
                messages=[
                    {"role": "system", "content": "You are a helpful educational designer."},
                    {"role": "user", "content": prompt},
                ],
                temperature=settings.LLM_TEMPERATURE,
                max_tokens=settings.LLM_MAX_TOKENS,
            )
            elapsed = (time.perf_counter() - start) * 1000
            logger.info("DeepSeek call completed in %.0f ms", elapsed)
        finally:
            await client.close()

        content = response.choices[0].message.content or ""

        # 5. Parse JSON answer into structured model
        section = self._parse_section_from_answer(content)

        return LessonSectionResponse(
            section=section,
            provider="DeepSeek",
            model=settings.DEEPSEEK_MODEL,
        )

    # ---------- Internal helpers ----------

    def _build_context_text(self, lesson_data: Dict[str, Any]) -> str:
        """Create a plain-text context from lesson + sections."""
        lines: List[str] = []

        lines.append(f"Lesson Title: {lesson_data.get('title', 'N/A')}")
        lines.append(f"Description: {lesson_data.get('description', '')}")
        lines.append(
            "Learning Outcomes: "
            + ", ".join(lesson_data.get("learningOutcomes", []))
        )
        lines.append("Skills: " + ", ".join(lesson_data.get("skills", [])))
        lines.append("Topics: " + ", ".join(lesson_data.get("topics", [])))
        lines.append("Standards: " + ", ".join(lesson_data.get("standards", [])))
        lines.append("")
        lines.append("Existing Sections:")

        for idx, section in enumerate(lesson_data.get("sections", []), start=1):
            lines.append(f"[Section {idx}]")
            lines.append(f"Title: {section.get('title', 'N/A')}")
            lines.append(f"Duration: {section.get('durationMinutes', 0)} minutes")
            lines.append(f"Description: {section.get('description', '')}")
            lines.append("")

        return "\n".join(lines)

    def _build_prompt(self, lesson_data: Dict[str, Any], context_text: str) -> str:
        """Build the DeepSeek prompt (tách riêng khỏi API layer)."""

        prompt = f"""You are an educational content designer.

You are given a STEM lesson and its existing sections.

CONTEXT:
{context_text}

TASK:
- Propose EXACTLY ONE NEW SECTION for this lesson.
- The new section MUST:
  - Fit logically with the overall lesson description and learning outcomes.
  - Not duplicate existing sections (title or description).
  - Add real value (e.g. reflection, assessment, extension activity,
    debrief, connecting to real-world, or cross-curricular link).

REQUIREMENTS:
- The section should be realistic for a classroom setting.
- Duration should be a reasonable integer number of minutes.

OUTPUT FORMAT (MUST be valid JSON, no extra text, no explanation):
{{
  "title": "string",
  "durationMinutes": integer,
  "description": "string"
}}
"""
        return prompt

    def _parse_section_from_answer(self, answer: str) -> GeneratedLessonSection:
        """
        Parse the LLM answer into a GeneratedLessonSection.
        Tries to be robust to code fences or extra text.
        """
        raw = answer.strip()

        # Strip Markdown code fences if present
        if raw.startswith("```"):
            # remove leading/trailing backticks
            raw = raw.strip("`")
            # Drop language tag if present
            if "\n" in raw:
                first_line, rest = raw.split("\n", 1)
                if first_line.strip().startswith("{"):
                    raw = first_line + "\n" + rest
                else:
                    raw = rest

        # Find first JSON object in the text
        json_str = raw
        start = raw.find("{")
        end = raw.rfind("}")
        if start != -1 and end != -1 and end > start:
            json_str = raw[start : end + 1]

        try:
            data = json.loads(json_str)
        except json.JSONDecodeError:
            logger.warning("DeepSeek output is not valid JSON, falling back to defaults")
            return GeneratedLessonSection(
                title="New Section",
                durationMinutes=10,
                description=answer.strip(),
                raw_answer=answer,
            )

        title = str(data.get("title", "New Section"))
        duration = data.get("durationMinutes", 10)
        try:
            duration_int = int(duration)
        except (TypeError, ValueError):
            duration_int = 10

        description = str(data.get("description", "")).strip() or answer.strip()

        return GeneratedLessonSection(
            title=title,
            durationMinutes=duration_int,
            description=description,
            raw_answer=answer,
        )