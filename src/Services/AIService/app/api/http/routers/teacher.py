from typing import Optional
from fastapi import APIRouter, Depends, HTTPException
from pydantic import BaseModel
import logging

from app.api.http.dependencies import get_teacher_service
from app.features.teacher.service import TeacherService
from app.features.recommendations.models import InterventionResponse

logger = logging.getLogger(__name__)

router = APIRouter(prefix="/api/v1/teacher", tags=["teacher"])


class StudentAnalysisRequest(BaseModel):

    classroom_id: Optional[int] = None
    student_id: Optional[str] = None
    force_mock: bool = False
    analysis_period_days: Optional[int] = 7
    lang: Optional[str] = "vi"

    query: Optional[str] = None
    session_id: Optional[str] = None


class LessonAnalyticsRequest(BaseModel):
    lesson_id: str
    classroom_id: Optional[int] = None
    query: Optional[str] = None
    session_id: Optional[str] = None


class AutoGradingRequest(BaseModel):
    classroom_id: int
    student_id: str
    assignment_id: str
    rubric_id: str
    query: Optional[str] = None
    session_id: Optional[str] = None


@router.post("/student-analysis", response_model=InterventionResponse)
async def student_analysis(
    request: StudentAnalysisRequest,
    teacher_id: str = "teacher_123",
    teacher_service: TeacherService = Depends(get_teacher_service),
) -> InterventionResponse:
    """
    Run student analysis for a given student in a classroom.
    """
    try:
        result = await teacher_service.analyze_student(
            teacher_id=teacher_id,
            classroom_id=request.classroom_id,
            student_id=request.student_id,
            query=request.query,
            session_id=request.session_id,
            force_mock=request.force_mock,
            analysis_period_days=request.analysis_period_days,
            lang=request.lang,
        )
        return result
    except Exception as e:
        logger.error("[TeacherRouter] Error in student-analysis: %s", e, exc_info=True)
        raise HTTPException(status_code=500, detail=str(e))

@router.post("/auto-grading")
async def auto_grading(
    request: AutoGradingRequest,
    teacher_id: str = "teacher_123",
    teacher_service: TeacherService = Depends(get_teacher_service),
):
    """
    Run automated grading for a specific submission.
    """
    try:
        result = await teacher_service.auto_grade(
            teacher_id=teacher_id,
            classroom_id=request.classroom_id,
            student_id=request.student_id,
            assignment_id=request.assignment_id,
            rubric_id=request.rubric_id,
            query=request.query,
            session_id=request.session_id,
        )
        return result
    except Exception as e:
        logger.error("[TeacherRouter] Error in auto-grading: %s", e, exc_info=True)
        raise HTTPException(status_code=500, detail=str(e))


