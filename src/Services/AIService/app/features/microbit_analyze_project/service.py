"""
Microbit Analyze Project Service
Service for analyzing micro:bit projects
"""

import logging
from typing import Dict, Any, List

from app.core.llm.client import LLMClient
from app.core.llm.providers.base_provider import BaseLLMProvider, LLMMessage
from app.features.microbit_analyze_project.models import (
    MicrobitAnalyzeProjectRequest,
    MicrobitAnalyzeProjectResponse,
    QuestionAnswer,
)
from app.features.microbit_analyze_project.prompts import (
    build_microbit_analyze_project_prompt,
)
from app.infrastructure.config.settings import settings

logger = logging.getLogger(__name__)


class MicrobitAnalyzeProjectService:
    """Service for analyzing micro:bit projects."""
    
    def __init__(self, llm_client: LLMClient):
        self.llm_client = llm_client

    async def analyze_project(
        self, 
        request: MicrobitAnalyzeProjectRequest
    ) -> MicrobitAnalyzeProjectResponse:
        """
        Analyze a micro:bit project and provide comprehensive feedback.
        
        Args:
            request: The analysis request containing project files and parameters
            
        Returns:
            MicrobitAnalyzeProjectResponse with analysis, suggestions, and learning points
        """
        try:
            # Get the remote LLM provider
            remote_provider = self.llm_client.get_remote_provider()
            provider_name = self._resolve_provider_name(remote_provider)

            # Convert project files to dict for prompt building
            project_files_dict = {
                "README.md": request.project_files.readme,
                "main.blocks": request.project_files.main_blocks,
                "main.ts": request.project_files.main_ts,
                "pxt.json": request.project_files.pxt_json,
            }

            # Handle specific_question analysis type with multiple questions
            if request.analysis_type == "specific_question" and isinstance(request.question, list):
                return await self._analyze_multiple_questions(
                    project_files_dict=project_files_dict,
                    questions=request.question,
                    language=request.language,
                    provider_name=provider_name
                )

            # Single question or comprehensive analysis
            question_str = None
            if isinstance(request.question, list) and len(request.question) > 0:
                question_str = request.question[0]  # Use first question if array provided
            else:
                question_str = request.question

            # Build the analysis prompt
            user_prompt = build_microbit_analyze_project_prompt(
                project_files=project_files_dict,
                question=question_str,
                language=request.language,
                analysis_type=request.analysis_type
            )

            # Generate response using LLM
            response = await self.llm_client.generate_remote(
                messages=[
                    LLMMessage(
                        role="system",
                        content=settings.MICROBIT_EVALUATE_PROJECT_SYSTEM_PROMPT,
                    ),
                    LLMMessage(
                        role="user",
                        content=user_prompt
                    )
                ]
            )

            # Parse the response content
            analysis_content = response.content.strip()
            
            # Extract sections from the response (simple parsing)
            parsed_sections = self._parse_analysis_response(analysis_content)

            return MicrobitAnalyzeProjectResponse(
                analysis=parsed_sections.get("analysis", analysis_content),
                answers=None,  # Only populated for multiple questions
                provider=provider_name,
                model=response.model,
            )
            
        except Exception as e:
            logger.error(f"Error analyzing micro:bit project: {e}")
            raise e

    async def _analyze_multiple_questions(
        self,
        project_files_dict: Dict[str, Any],
        questions: List[str],
        language: str,
        provider_name: str
    ) -> MicrobitAnalyzeProjectResponse:
        """
        Handle multiple specific questions about the project.
        
        Args:
            project_files_dict: Project files dictionary
            questions: List of questions to answer
            language: Response language
            provider_name: LLM provider name
            
        Returns:
            Response with answers array populated
        """
        answers_list: List[QuestionAnswer] = []
        all_answers_text = []

        for question in questions:
            # Build prompt for this specific question
            user_prompt = build_microbit_analyze_project_prompt(
                project_files=project_files_dict,
                question=question,
                language=language,
                analysis_type="specific_question"
            )

            # Generate response
            response = await self.llm_client.generate_remote(
                messages=[
                    LLMMessage(
                        role="system",
                        content=settings.MICROBIT_EVALUATE_PROJECT_SYSTEM_PROMPT,
                    ),
                    LLMMessage(
                        role="user",
                        content=user_prompt
                    )
                ]
            )

            answer_text = response.content.strip()
            
            # Store individual Q&A
            answers_list.append(QuestionAnswer(
                question=question,
                answer=answer_text
            ))
            
            # Collect for combined analysis
            all_answers_text.append(f"Q: {question}\nA: {answer_text}")

        # Combine all answers into analysis field
        combined_analysis = "\n\n---\n\n".join(all_answers_text)

        # Get model from last response (they should all be the same)
        model = response.model if 'response' in locals() else "unknown"

        return MicrobitAnalyzeProjectResponse(
            analysis=combined_analysis,
            suggestions=None,
            learning_points=None,
            answer=None,  # Not used for multiple questions
            answers=answers_list,
            provider=provider_name,
            model=model,
        )

    def _parse_analysis_response(self, content: str) -> Dict[str, str]:
        """
        Parse the LLM response to extract different sections.
        
        This is a simple parser that looks for section headers.
        Returns a dict with 'analysis' (full content) and optionally
        'suggestions', 'learning_points', and 'answer'.
        """
        sections = {
            "analysis": content  # Full content as default
        }
        
        return sections

    def _resolve_provider_name(self, provider: BaseLLMProvider | None) -> str:
        """
        Resolve a user-friendly provider name for observability.
        """
        if provider is None:
            return "unknown"
        return getattr(provider, "provider_name", provider.__class__.__name__)