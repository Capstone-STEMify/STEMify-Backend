from abc import ABC, abstractmethod
from typing import Dict, Any
import logging

logger = logging.getLogger(__name__)


class Tool(ABC):
    """
    Base tool class - MCP-compatible
    
    All tools must inherit from this class and implement the run() method.
    Tools are used by agents to perform specific actions (e.g., graph reasoning, vector search).
    """
    
    def __init__(self, name: str, description: str):
        """
        Initialize tool
        
        Args:
            name: Tool name (must be unique)
            description: Tool description for LLM to understand when to use it
        """
        self.name = name
        self.description = description
        logger.debug(f"Tool '{self.name}' initialized: {self.description}")
    
    @abstractmethod
    async def run(self, parameters: Dict[str, Any]) -> str:
        """
        Execute tool with given parameters
        
        Args:
            parameters: Dictionary of parameters for the tool
        
        Returns:
            String result of tool execution (for LLM consumption)
        """
        pass
    
    def get_parameters_schema(self) -> Dict[str, Any]:
        """
        Get JSON schema for tool parameters
        
        Returns:
            JSON schema dict describing the expected parameters
        """
        return {
            "type": "object",
            "properties": {},
            "required": []
        }
    
    def __repr__(self) -> str:
        return f"Tool(name='{self.name}', description='{self.description}')"

