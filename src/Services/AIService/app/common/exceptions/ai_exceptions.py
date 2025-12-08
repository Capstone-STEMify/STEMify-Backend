"""
AI Exceptions
Custom exceptions for AI Service
"""


class LLMResponseParseError(Exception):
    """Raised when LLM response cannot be parsed into expected format"""
    pass

