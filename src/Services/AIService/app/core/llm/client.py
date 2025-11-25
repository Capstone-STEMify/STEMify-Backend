"""
LLM Client
Unified interface for LLM providers (Local and Remote)
"""

import logging
from typing import Optional, List

from app.core.llm.providers.base_provider import BaseLLMProvider, LLMMessage, LLMResponse
from app.core.llm.providers.ollama_provider import OllamaProvider
from app.core.llm.providers.openai_provider import OpenAIProvider
from app.infrastructure.config.settings import settings

logger = logging.getLogger(__name__)


class LLMClient:
    """
    Unified LLM client that manages both local and remote providers
    
    Automatically selects provider based on use case:
    - Local (Ollama) for simple tasks
    - Remote (OpenAI) for complex tasks
    """
    
    def __init__(
        self,
        local_provider: Optional[BaseLLMProvider] = None,
        remote_provider: Optional[BaseLLMProvider] = None
    ):
        """
        Initialize LLM client with providers
        
        Args:
            local_provider: Local LLM provider (Ollama)
            remote_provider: Remote LLM provider (OpenAI)
        """
        # Initialize local provider (Ollama)
        if local_provider is None:
            self.local_provider = OllamaProvider(
                model=settings.OLLAMA_MODEL if hasattr(settings, 'OLLAMA_MODEL') else "llama3.1:8b",
                base_url=getattr(settings, 'OLLAMA_BASE_URL', 'http://localhost:11434'),
                temperature=settings.LLM_TEMPERATURE,
                max_tokens=settings.LLM_MAX_TOKENS
            )
        else:
            self.local_provider = local_provider
        
        # Initialize remote provider (OpenAI)
        if remote_provider is None:
            if settings.OPENAI_API_KEY:
                self.remote_provider = OpenAIProvider(
                    model=settings.LLM_MODEL,
                    api_key=settings.OPENAI_API_KEY,
                    base_url=settings.OPENAI_BASE_URL,
                    temperature=settings.LLM_TEMPERATURE,
                    max_tokens=settings.LLM_MAX_TOKENS
                )
            else:
                logger.warning("OpenAI API key not set, remote provider unavailable")
                self.remote_provider = None
        else:
            self.remote_provider = remote_provider
    
    async def generate(
        self,
        messages: List[LLMMessage],
        use_remote: bool = False,
        **kwargs
    ) -> LLMResponse:
        """
        Generate text completion
        
        Args:
            messages: List of messages
            use_remote: If True, use remote provider; if False, use local
            **kwargs: Additional parameters
            
        Returns:
            LLMResponse with generated content
        """
        provider = self.remote_provider if use_remote else self.local_provider
        
        if provider is None:
            if use_remote:
                raise ValueError("Remote provider not available")
            else:
                raise ValueError("Local provider not available")
        
        return await provider.generate(messages, **kwargs)
    
    async def generate_local(
        self,
        messages: List[LLMMessage],
        **kwargs
    ) -> LLMResponse:
        """Generate using local provider"""
        return await self.generate(messages, use_remote=False, **kwargs)
    
    async def generate_remote(
        self,
        messages: List[LLMMessage],
        **kwargs
    ) -> LLMResponse:
        """Generate using remote provider"""
        return await self.generate(messages, use_remote=True, **kwargs)
    
    def get_local_provider(self) -> Optional[BaseLLMProvider]:
        """Get local provider instance"""
        return self.local_provider
    
    def get_remote_provider(self) -> Optional[BaseLLMProvider]:
        """Get remote provider instance"""
        return self.remote_provider
    
    async def close(self):
        """Close all providers"""
        if self.local_provider:
            await self.local_provider.close()
        if self.remote_provider:
            await self.remote_provider.close()
