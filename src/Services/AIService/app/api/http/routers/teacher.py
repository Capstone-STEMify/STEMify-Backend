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
    use_agent: bool = False


class BuildGraphRequest(BaseModel):
    classroom_id: int
    force_rebuild: bool = False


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
            use_agent=request.use_agent,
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


@router.post("/build-graph")
async def build_graph(
    request: BuildGraphRequest,
    teacher_id: str = "teacher_123",
    teacher_service: TeacherService = Depends(get_teacher_service),
):
    """
    Build or rebuild the knowledge graph for a classroom.
    
    This creates all graph nodes and relationships including:
    - Level 1-4: Curriculum, Course, Lesson, Section, Content, Quiz, Assignment, Attempts
    - Level 5: Performance relationships (STRUGGLES_WITH, EXCELS_AT)
    
    This is required before using pattern recognition features that rely on
    STRUGGLES_WITH and EXCELS_AT relationships.
    """
    try:
        result = await teacher_service.build_classroom_graph(
            classroom_id=request.classroom_id,
            force_rebuild=request.force_rebuild,
        )
        return result
    except Exception as e:
        logger.error("[TeacherRouter] Error in build-graph: %s", e, exc_info=True)
        raise HTTPException(status_code=500, detail=str(e))


