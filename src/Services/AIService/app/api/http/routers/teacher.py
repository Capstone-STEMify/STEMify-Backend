from typing import Optional
from fastapi import APIRouter, Depends, HTTPException
from pydantic import BaseModel
import logging

from app.api.http.dependencies import get_teacher_service
from app.features.teacher.service import TeacherService
from app.features.recommendations.models import InterventionResponse

logger = logging.getLogger(__name__)

router = APIRouter(prefix="/teacher", tags=["teacher"])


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
    assignmentattemptId: int
    student_id: Optional[str] = None
    query: Optional[str] = None
    session_id: Optional[str] = None


@router.post("/student-analysis", response_model=InterventionResponse)
async def student_analysis(
    request: StudentAnalysisRequest,
    teacher_id: str = "teacher_123",
    teacher_service: TeacherService = Depends(get_teacher_service),
) -> InterventionResponse:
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
    Run automated grading for a specific assignment attempt.
    
    Request body:
    - assignmentattemptId: ID of the assignment attempt to grade (required)
    - student_id: Optional student ID for personalized context from memory
    - query: Optional query/focus for grading
    - session_id: Optional session ID for context building
    """
    try:
        result = await teacher_service.auto_grade(
            teacher_id=teacher_id,
            assignment_attempt_id=request.assignmentattemptId,
            student_id=request.student_id,
            query=request.query,
            session_id=request.session_id,
        )
        return result
    except ValueError as e:
        error_msg = str(e)
        logger.error("[TeacherRouter] Validation error in auto-grading: %s", error_msg, exc_info=True)
        if "AssignmentAttemptClient" in error_msg:
            raise HTTPException(
                status_code=503,
                detail="Auto-grading service is currently unavailable. AssignmentAttempt proto files may not be generated yet."
            )
        raise HTTPException(status_code=400, detail=error_msg)
    except Exception as e:
        logger.error("[TeacherRouter] Error in auto-grading: %s", e, exc_info=True)
        raise HTTPException(status_code=500, detail=str(e))


