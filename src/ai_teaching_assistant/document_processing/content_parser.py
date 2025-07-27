"""
STEM-specific content parser for educational documents.
"""

import asyncio
import logging
import re
from typing import Dict, List, Optional, Tuple

from .models import DocumentMetadata

logger = logging.getLogger(__name__)


class STEMContentParser:
    """
    Specialized parser for STEM educational content.

    Features:
    - Mathematical notation normalization
    - Code snippet extraction and formatting
    - Scientific notation handling
    - Formula and equation parsing
    - Unit conversion and standardization
    - Chemical formula parsing
    - Technical term highlighting
    """

    def __init__(self):
        self.math_patterns = self._initialize_math_patterns()
        self.code_patterns = self._initialize_code_patterns()
        self.unit_patterns = self._initialize_unit_patterns()
        self.chemical_patterns = self._initialize_chemical_patterns()

    async def parse_content(self, content: str, metadata: DocumentMetadata) -> str:
        """
        Parse and enhance STEM content for better RAG performance.

        Args:
            content: Raw text content
            metadata: Document metadata for context

        Returns:
            Enhanced and normalized content
        """
        try:
            # Start with original content
            parsed_content = content

            # Apply subject-specific parsing
            if metadata.subject:
                if metadata.subject.value == "mathematics":
                    parsed_content = await self._parse_mathematical_content(
                        parsed_content
                    )
                elif metadata.subject.value == "physics":
                    parsed_content = await self._parse_physics_content(parsed_content)
                elif metadata.subject.value == "chemistry":
                    parsed_content = await self._parse_chemistry_content(parsed_content)
                elif metadata.subject.value == "computer_science":
                    parsed_content = await self._parse_computer_science_content(
                        parsed_content
                    )

            # Apply general STEM enhancements
            parsed_content = await self._normalize_scientific_notation(parsed_content)
            parsed_content = await self._standardize_units(parsed_content)
            parsed_content = await self._enhance_technical_terms(parsed_content)
            parsed_content = await self._clean_and_format(parsed_content)

            logger.debug(
                f"Successfully parsed STEM content ({len(parsed_content)} chars)"
            )
            return parsed_content

        except Exception as e:
            logger.error(f"Error parsing STEM content: {e}")
            return content  # Return original content on error

    async def _parse_mathematical_content(self, content: str) -> str:
        """Parse mathematical content with equation normalization."""

        # Normalize LaTeX math expressions
        content = self._normalize_latex_math(content)

        # Convert common mathematical symbols to text equivalents
        math_symbol_replacements = {
            "∫": " integral of ",
            "∑": " sum of ",
            "∏": " product of ",
            "√": " square root of ",
            "∞": " infinity ",
            "π": " pi ",
            "≤": " less than or equal to ",
            "≥": " greater than or equal to ",
            "≠": " not equal to ",
            "≈": " approximately equal to ",
            "∂": " partial derivative ",
            "∇": " gradient ",
            "α": " alpha ",
            "β": " beta ",
            "γ": " gamma ",
            "δ": " delta ",
            "θ": " theta ",
            "λ": " lambda ",
            "μ": " mu ",
            "σ": " sigma ",
            "φ": " phi ",
            "ψ": " psi ",
            "ω": " omega ",
        }

        for symbol, replacement in math_symbol_replacements.items():
            content = content.replace(symbol, replacement)

        # Enhance mathematical expressions with context
        content = self._enhance_mathematical_expressions(content)

        return content

    async def _parse_physics_content(self, content: str) -> str:
        """Parse physics content with unit standardization."""

        # Standardize physics units and constants
        physics_replacements = {
            "c": "speed of light",
            "h": "Planck constant",
            "k": "Boltzmann constant",
            "e": "elementary charge",
            "G": "gravitational constant",
            "R": "gas constant",
        }

        # Apply replacements in physics context
        for symbol, meaning in physics_replacements.items():
            # Only replace if it appears to be a physics constant
            pattern = rf"\b{re.escape(symbol)}\b(?=\s*[=≈]|\s+is\s+|\s+equals\s+)"
            content = re.sub(pattern, f"{symbol} ({meaning})", content)

        # Enhance physics formulas
        content = self._enhance_physics_formulas(content)

        return content

    async def _parse_chemistry_content(self, content: str) -> str:
        """Parse chemistry content with chemical formula enhancement."""

        # Enhance chemical formulas
        content = self._enhance_chemical_formulas(content)

        # Standardize chemical notation
        content = self._standardize_chemical_notation(content)

        return content

    async def _parse_computer_science_content(self, content: str) -> str:
        """Parse computer science content with code enhancement."""

        # Extract and format code snippets
        content = self._enhance_code_snippets(content)

        # Enhance algorithm descriptions
        content = self._enhance_algorithm_descriptions(content)

        return content

    def _normalize_latex_math(self, content: str) -> str:
        """Normalize LaTeX mathematical expressions."""

        # Convert inline math $...$ to readable format
        def replace_inline_math(match):
            math_expr = match.group(1)
            return f" [MATH: {math_expr}] "

        content = re.sub(r"\$([^$]+)\$", replace_inline_math, content)

        # Convert display math $$...$$ to readable format
        def replace_display_math(match):
            math_expr = match.group(1)
            return f"\n[EQUATION: {math_expr}]\n"

        content = re.sub(r"\$\$([^$]+)\$\$", replace_display_math, content)

        # Convert common LaTeX commands
        latex_replacements = {
            r"\\frac\{([^}]+)\}\{([^}]+)\}": r"(\1)/(\2)",
            r"\\sqrt\{([^}]+)\}": r"sqrt(\1)",
            r"\\sum_\{([^}]+)\}\^\{([^}]+)\}": r"sum from \1 to \2 of",
            r"\\int_\{([^}]+)\}\^\{([^}]+)\}": r"integral from \1 to \2 of",
            r"\\lim_\{([^}]+)\}": r"limit as \1 of",
            r"\\alpha": "alpha",
            r"\\beta": "beta",
            r"\\gamma": "gamma",
            r"\\delta": "delta",
            r"\\theta": "theta",
            r"\\lambda": "lambda",
            r"\\mu": "mu",
            r"\\sigma": "sigma",
            r"\\phi": "phi",
            r"\\psi": "psi",
            r"\\omega": "omega",
        }

        for pattern, replacement in latex_replacements.items():
            content = re.sub(pattern, replacement, content)

        return content

    def _enhance_mathematical_expressions(self, content: str) -> str:
        """Enhance mathematical expressions with context."""

        # Add context to equations
        equation_patterns = [
            (r"([a-zA-Z])\s*=\s*([^,\n]+)", r"\1 equals \2"),
            (r"([a-zA-Z])\s*>\s*([^,\n]+)", r"\1 is greater than \2"),
            (r"([a-zA-Z])\s*<\s*([^,\n]+)", r"\1 is less than \2"),
        ]

        for pattern, replacement in equation_patterns:
            content = re.sub(pattern, replacement, content)

        return content

    def _enhance_physics_formulas(self, content: str) -> str:
        """Enhance physics formulas with explanations."""

        # Common physics formulas with explanations
        formula_explanations = {
            r"F\s*=\s*ma": "F = ma (Newton's second law: force equals mass times acceleration)",
            r"E\s*=\s*mc²": "E = mc² (Einstein's mass-energy equivalence)",
            r"v\s*=\s*u\s*\+\s*at": "v = u + at (kinematic equation for velocity)",
            r"PV\s*=\s*nRT": "PV = nRT (ideal gas law)",
            r"F\s*=\s*kx": "F = kx (Hooke's law for springs)",
        }

        for pattern, explanation in formula_explanations.items():
            content = re.sub(pattern, explanation, content, flags=re.IGNORECASE)

        return content

    def _enhance_chemical_formulas(self, content: str) -> str:
        """Enhance chemical formulas with readable names."""

        # Common chemical formulas
        chemical_names = {
            "H2O": "H2O (water)",
            "CO2": "CO2 (carbon dioxide)",
            "NaCl": "NaCl (sodium chloride)",
            "H2SO4": "H2SO4 (sulfuric acid)",
            "HCl": "HCl (hydrochloric acid)",
            "NH3": "NH3 (ammonia)",
            "CH4": "CH4 (methane)",
            "C6H12O6": "C6H12O6 (glucose)",
        }

        for formula, name in chemical_names.items():
            content = re.sub(rf"\b{re.escape(formula)}\b", name, content)

        return content

    def _standardize_chemical_notation(self, content: str) -> str:
        """Standardize chemical notation for better understanding."""

        # Convert subscripts to readable format
        content = re.sub(r"([A-Z][a-z]?)(\d+)", r"\1 subscript \2", content)

        # Convert superscripts (charges) to readable format
        content = re.sub(r"([A-Z][a-z]?)(\+|\-)(\d*)", r"\1 with charge \2\3", content)

        return content

    def _enhance_code_snippets(self, content: str) -> str:
        """Enhance code snippets with context."""

        # Mark code blocks for better retrieval
        def replace_code_block(match):
            code = match.group(1)
            language = match.group(1) if match.group(1) else "code"
            return f"\n[CODE BLOCK - {language}]:\n{code}\n[END CODE BLOCK]\n"

        # Handle markdown code blocks
        content = re.sub(
            r"```(\w+)?\n(.*?)\n```", replace_code_block, content, flags=re.DOTALL
        )

        # Handle inline code
        content = re.sub(r"`([^`]+)`", r"[CODE: \1]", content)

        return content

    def _enhance_algorithm_descriptions(self, content: str) -> str:
        """Enhance algorithm descriptions."""

        # Add context to algorithm steps
        algorithm_keywords = [
            "algorithm",
            "procedure",
            "function",
            "method",
            "step",
            "iterate",
            "loop",
            "recursive",
        ]

        for keyword in algorithm_keywords:
            pattern = rf"\b{keyword}\b"
            replacement = f"[ALGORITHM CONCEPT: {keyword}]"
            content = re.sub(pattern, replacement, content, flags=re.IGNORECASE)

        return content

    async def _normalize_scientific_notation(self, content: str) -> str:
        """Normalize scientific notation."""

        # Convert scientific notation to readable format
        def replace_scientific(match):
            base = match.group(1)
            exponent = match.group(2)
            return f"{base} times 10 to the power of {exponent}"

        content = re.sub(r"(\d+\.?\d*)[eE]([+-]?\d+)", replace_scientific, content)

        return content

    async def _standardize_units(self, content: str) -> str:
        """Standardize units for better understanding."""

        unit_expansions = {
            "kg": "kilograms",
            "g": "grams",
            "m": "meters",
            "cm": "centimeters",
            "mm": "millimeters",
            "s": "seconds",
            "min": "minutes",
            "h": "hours",
            "N": "Newtons",
            "J": "Joules",
            "W": "Watts",
            "V": "Volts",
            "A": "Amperes",
            "Ω": "Ohms",
            "°C": "degrees Celsius",
            "°F": "degrees Fahrenheit",
            "K": "Kelvin",
            "mol": "moles",
            "L": "liters",
            "mL": "milliliters",
        }

        for unit, expansion in unit_expansions.items():
            # Only replace when unit appears after a number
            pattern = rf"(\d+\.?\d*)\s*{re.escape(unit)}\b"
            replacement = rf"\1 {expansion}"
            content = re.sub(pattern, replacement, content)

        return content

    async def _enhance_technical_terms(self, content: str) -> str:
        """Enhance technical terms with context."""

        # This is a placeholder for more sophisticated term enhancement
        # In practice, you might use a technical dictionary or NLP models

        technical_terms = {
            "DNA": "DNA (deoxyribonucleic acid)",
            "RNA": "RNA (ribonucleic acid)",
            "ATP": "ATP (adenosine triphosphate)",
            "CPU": "CPU (central processing unit)",
            "GPU": "GPU (graphics processing unit)",
            "RAM": "RAM (random access memory)",
            "API": "API (application programming interface)",
            "HTTP": "HTTP (hypertext transfer protocol)",
            "SQL": "SQL (structured query language)",
        }

        for term, expansion in technical_terms.items():
            pattern = rf"\b{re.escape(term)}\b"
            content = re.sub(pattern, expansion, content)

        return content

    async def _clean_and_format(self, content: str) -> str:
        """Clean and format the content for better readability."""

        # Remove excessive whitespace
        content = re.sub(r"\n\s*\n\s*\n", "\n\n", content)
        content = re.sub(r" +", " ", content)

        # Ensure proper sentence spacing
        content = re.sub(r"\.([A-Z])", r". \1", content)

        # Clean up any remaining formatting artifacts
        content = content.strip()

        return content

    def _initialize_math_patterns(self) -> Dict[str, str]:
        """Initialize mathematical pattern recognition."""
        return {
            "equation": r"[a-zA-Z]\s*=\s*[^,\n]+",
            "function": r"[a-zA-Z]\([^)]+\)",
            "derivative": r"d[a-zA-Z]/d[a-zA-Z]",
            "integral": r"∫[^∫]*d[a-zA-Z]",
            "summation": r"∑[^∑]*",
            "limit": r"lim[^→]*→[^→]*",
        }

    def _initialize_code_patterns(self) -> Dict[str, str]:
        """Initialize code pattern recognition."""
        return {
            "function_def": r"def\s+\w+\s*\([^)]*\):",
            "class_def": r"class\s+\w+\s*[:\(]",
            "import": r"import\s+\w+|from\s+\w+\s+import",
            "variable": r"\w+\s*=\s*[^,\n]+",
            "loop": r"for\s+\w+\s+in\s+|while\s+[^:]+:",
            "conditional": r"if\s+[^:]+:|elif\s+[^:]+:|else:",
        }

    def _initialize_unit_patterns(self) -> Dict[str, str]:
        """Initialize unit pattern recognition."""
        return {
            "length": r"\d+\.?\d*\s*(m|cm|mm|km|ft|in)",
            "mass": r"\d+\.?\d*\s*(kg|g|mg|lb|oz)",
            "time": r"\d+\.?\d*\s*(s|min|h|ms|μs)",
            "energy": r"\d+\.?\d*\s*(J|kJ|cal|kcal|eV)",
            "power": r"\d+\.?\d*\s*(W|kW|MW|hp)",
            "temperature": r"\d+\.?\d*\s*(°C|°F|K)",
        }

    def _initialize_chemical_patterns(self) -> Dict[str, str]:
        """Initialize chemical pattern recognition."""
        return {
            "formula": r"[A-Z][a-z]?\d*(?:[A-Z][a-z]?\d*)*",
            "reaction": r"[^→]+→[^→]+",
            "ion": r"[A-Z][a-z]?\d*[+-]\d*",
            "compound": r"[A-Z][a-z]?(?:\d+[A-Z][a-z]?\d*)*",
        }
