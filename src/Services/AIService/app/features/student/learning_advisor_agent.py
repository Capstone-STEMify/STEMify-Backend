from typing import Dict, Any, Optional
import logging

from app.core.agent.react_agent import ReActTeachingAgent
from app.core.tools.registry import ToolRegistry
from app.core.tools.memory_tool import MemoryTool
from app.core.tools.learning_progress_tool import LearningProgressTool
from app.core.tools.performance_analysis_tool import PerformanceAnalysisTool
from app.core.tools.goal_tracking_tool import GoalTrackingTool
from app.core.tools.recommendation_tool import RecommendationTool
from app.core.tools.sentiment_analysis_tool import SentimentAnalysisTool
from app.core.data.classroom_repository import ClassroomRepository
from app.core.graph.client import GraphClient
from app.core.rag.hybrid_retriever import HybridRetriever
from app.core.memory.memory_manager import MemoryManager
from app.core.llm.client import LLMClient

logger = logging.getLogger(__name__)


class LearningAdvisorAgent(ReActTeachingAgent):
    """
    Learning Advisor Agent for Students
    
    ReAct paradigm for interactive learning guidance.
    Provides personalized advice based on:
    - Learning progress
    - Performance analysis
    - Learning goals
    - Recommended content
    """
    
    def __init__(
        self,
        student_id: str,
        llm: LLMClient,
        classroom_repository: Optional[ClassroomRepository] = None,
        graph_client: Optional[GraphClient] = None,
        hybrid_retriever: Optional[HybridRetriever] = None,
        memory_manager: Optional[MemoryManager] = None,
        sentiment_tool: Optional[SentimentAnalysisTool] = None,
        use_remote: bool = False
    ):
        system_prompt = f"""You are a personalized learning advisor for student {student_id}.

Your role:
- Understand student's learning progress, strengths, and weaknesses
- Track short-term and long-term learning goals
- Suggest personalized learning paths
- Explain difficult concepts
- Remind about study schedules
- Provide encouragement and motivation

Use tools to get real-time learning data before making recommendations.
Always be supportive, clear, and educational."""

        super().__init__(
            name=f"LearningAdvisor_{student_id}",
            llm=llm,
            tool_registry=ToolRegistry(),
            system_prompt=system_prompt,
            max_steps=8,  # More steps for complex learning advice
            use_remote=use_remote
        )
        
        self.student_id = student_id
        

        if classroom_repository:
            self.tool_registry.register_tool(
                LearningProgressTool(student_id=student_id, classroom_repository=classroom_repository)
            )
        
        if graph_client:
            self.tool_registry.register_tool(
                PerformanceAnalysisTool(student_id=student_id, graph_client=graph_client)
            )
        
        if memory_manager:
            self.tool_registry.register_tool(
                GoalTrackingTool(student_id=student_id, memory_manager=memory_manager)
            )
            self.tool_registry.register_tool(
                MemoryTool(memory_manager=memory_manager)
            )
        
        if hybrid_retriever and memory_manager:
            self.tool_registry.register_tool(
                RecommendationTool(
                    student_id=student_id,
                    hybrid_retriever=hybrid_retriever,
                    memory_manager=memory_manager
                )
            )
        
        if sentiment_tool:
            self.tool_registry.register_tool(sentiment_tool)
        
        logger.info(f"LearningAdvisorAgent initialized for student {student_id}")
    
    async def advise(self, query: str) -> Dict[str, Any]:
        result = await self.run(query)
        
        result["agent_type"] = "learning_advisor"
        result["student_id"] = self.student_id
        result["metadata"] = result.get("metadata", {})
        result["metadata"]["tools_used"] = list(self.tool_registry.list_tools())
        
        return result

