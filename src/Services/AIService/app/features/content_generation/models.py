"""
Content Generation Models
Domain models for content generation
"""

from typing import Optional

from pydantic import BaseModel, Field


class LessonSectionRequest(BaseModel):
    """
    Request model for generating a new lesson section.

    Hiện tại luôn dùng mock lesson, nhưng model sẵn sàng
    để sau này truyền lesson_id thật.
    """
    use_mock_lesson: bool = Field(
        default=True,
        description="Whether to use mock lesson data (currently always True).",
    )


class GeneratedLessonSection(BaseModel):
    """Structured representation of a generated lesson section."""

    title: str = Field(..., description="Section title")
    durationMinutes: int = Field(..., ge=0, description="Section duration in minutes")
    description: str = Field(..., description="Section description")

    raw_answer: Optional[str] = Field(
        default=None,
        description="Raw LLM answer (for debugging / inspection).",
    )


class LessonSectionResponse(BaseModel):
    """API response wrapper for generated lesson section."""

    section: GeneratedLessonSection
    provider: str = Field(default="DeepSeek", description="LLM provider used")
    model: str = Field(default="deepseek-chat", description="Model name used")