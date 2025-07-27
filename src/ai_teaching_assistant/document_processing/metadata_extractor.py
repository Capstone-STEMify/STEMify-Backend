"""
Metadata extraction for educational documents.
"""

import logging
import re
from datetime import datetime
from pathlib import Path
from typing import Dict, List, Optional, Set

import textstat

from .models import (
    ContentType,
    DifficultyLevel,
    DocumentFormat,
    DocumentMetadata,
    Subject,
)

logger = logging.getLogger(__name__)


class MetadataExtractor:
    """
    Extracts educational metadata from document content and file properties.

    Capabilities:
    - Subject classification based on content analysis
    - Difficulty level assessment using readability metrics
    - Topic extraction using keyword analysis
    - Content type identification
    - Mathematical notation detection
    - Code snippet detection
    """

    def __init__(self):
        self._subject_keywords = self._initialize_subject_keywords()
        self._content_type_patterns = self._initialize_content_type_patterns()
        self._math_patterns = self._initialize_math_patterns()
        self._code_patterns = self._initialize_code_patterns()

    async def extract_metadata(
        self,
        content: str,
        file_path: Optional[Path] = None,
        doc_format: DocumentFormat = DocumentFormat.TEXT,
        course_context: Optional[Dict] = None,
    ) -> DocumentMetadata:
        """
        Extract comprehensive metadata from document content.

        Args:
            content: Document text content
            file_path: Optional file path for additional context
            doc_format: Document format
            course_context: Optional course/lesson context

        Returns:
            DocumentMetadata with extracted information
        """
        metadata = DocumentMetadata()

        try:
            # Basic document properties
            if file_path:
                metadata.title = self._extract_title(content, file_path)
                metadata.created_date = self._get_file_creation_date(file_path)
                metadata.modified_date = self._get_file_modification_date(file_path)
            else:
                metadata.title = self._extract_title_from_content(content)

            # Content analysis
            metadata.word_count = len(content.split())
            metadata.language = self._detect_language(content)
            metadata.reading_level = self._calculate_reading_level(content)

            # Educational classification
            metadata.subject = self._classify_subject(content)
            metadata.topics = self._extract_topics(content, metadata.subject)
            metadata.difficulty_level = self._assess_difficulty_level(
                content, metadata.reading_level
            )
            metadata.content_type = self._identify_content_type(content)
            metadata.grade_level = self._estimate_grade_level(metadata.reading_level)

            # Content characteristics
            metadata.has_math_notation = self._detect_math_notation(content)
            metadata.has_code_snippets = self._detect_code_snippets(content)
            metadata.has_diagrams = self._detect_diagram_references(content)
            metadata.key_terms = self._extract_key_terms(content, metadata.subject)

            # Apply course context if provided
            if course_context:
                self._apply_course_context(metadata, course_context)

            logger.debug(f"Extracted metadata for document: {metadata.title}")

        except Exception as e:
            logger.error(f"Error extracting metadata: {e}")

        return metadata

    def _extract_title(self, content: str, file_path: Path) -> str:
        """Extract title from content or filename."""
        # Try to extract from content first
        title = self._extract_title_from_content(content)
        if title:
            return title

        # Fallback to filename
        return file_path.stem.replace("_", " ").replace("-", " ").title()

    def _extract_title_from_content(self, content: str) -> Optional[str]:
        """Extract title from document content."""
        lines = content.split("\n")

        # Look for markdown headers
        for line in lines[:10]:  # Check first 10 lines
            line = line.strip()
            if line.startswith("#"):
                return line.lstrip("#").strip()
            elif line and len(line) < 100 and not line.startswith(" "):
                # Potential title if it's short and at the beginning
                return line

        return None

    def _get_file_creation_date(self, file_path: Path) -> Optional[datetime]:
        """Get file creation date."""
        try:
            stat = file_path.stat()
            return datetime.fromtimestamp(stat.st_ctime)
        except Exception:
            return None

    def _get_file_modification_date(self, file_path: Path) -> Optional[datetime]:
        """Get file modification date."""
        try:
            stat = file_path.stat()
            return datetime.fromtimestamp(stat.st_mtime)
        except Exception:
            return None

    def _detect_language(self, content: str) -> str:
        """Detect document language (basic implementation)."""
        # Simple heuristic - can be enhanced with proper language detection
        english_indicators = ["the", "and", "or", "but", "in", "on", "at", "to", "for"]
        content_lower = content.lower()

        english_count = sum(1 for word in english_indicators if word in content_lower)

        return "en" if english_count > 3 else "unknown"

    def _calculate_reading_level(self, content: str) -> float:
        """Calculate reading level using textstat."""
        try:
            # Use Flesch-Kincaid grade level
            return textstat.flesch_kincaid_grade(content)
        except Exception:
            return 8.0  # Default to 8th grade level

    def _classify_subject(self, content: str) -> Optional[Subject]:
        """Classify document subject based on content analysis."""
        content_lower = content.lower()
        subject_scores = {}

        for subject, keywords in self._subject_keywords.items():
            score = sum(1 for keyword in keywords if keyword in content_lower)
            if score > 0:
                subject_scores[subject] = score

        if subject_scores:
            # Return subject with highest score
            best_subject = max(subject_scores, key=subject_scores.get)
            return Subject(best_subject)

        return Subject.GENERAL

    def _extract_topics(self, content: str, subject: Optional[Subject]) -> List[str]:
        """Extract topics based on subject and content analysis."""
        topics = []
        content_lower = content.lower()

        # Subject-specific topic extraction
        if subject == Subject.MATHEMATICS:
            math_topics = [
                "algebra",
                "geometry",
                "calculus",
                "statistics",
                "probability",
                "trigonometry",
                "linear algebra",
                "differential equations",
                "number theory",
                "discrete mathematics",
            ]
            topics.extend([topic for topic in math_topics if topic in content_lower])

        elif subject == Subject.PHYSICS:
            physics_topics = [
                "mechanics",
                "thermodynamics",
                "electromagnetism",
                "optics",
                "quantum mechanics",
                "relativity",
                "waves",
                "energy",
                "motion",
                "forces",
            ]
            topics.extend([topic for topic in physics_topics if topic in content_lower])

        elif subject == Subject.CHEMISTRY:
            chemistry_topics = [
                "organic chemistry",
                "inorganic chemistry",
                "physical chemistry",
                "biochemistry",
                "analytical chemistry",
                "stoichiometry",
                "periodic table",
                "chemical bonds",
                "reactions",
            ]
            topics.extend(
                [topic for topic in chemistry_topics if topic in content_lower]
            )

        elif subject == Subject.BIOLOGY:
            biology_topics = [
                "cell biology",
                "genetics",
                "evolution",
                "ecology",
                "molecular biology",
                "anatomy",
                "physiology",
                "botany",
                "zoology",
                "microbiology",
            ]
            topics.extend([topic for topic in biology_topics if topic in content_lower])

        elif subject == Subject.COMPUTER_SCIENCE:
            cs_topics = [
                "algorithms",
                "data structures",
                "programming",
                "software engineering",
                "databases",
                "networks",
                "artificial intelligence",
                "machine learning",
                "cybersecurity",
                "web development",
            ]
            topics.extend([topic for topic in cs_topics if topic in content_lower])

        # Remove duplicates and return
        return list(set(topics))

    def _assess_difficulty_level(
        self, content: str, reading_level: float
    ) -> Optional[DifficultyLevel]:
        """Assess difficulty level based on reading level and content complexity."""
        # Base assessment on reading level
        if reading_level <= 5:
            base_level = DifficultyLevel.ELEMENTARY
        elif reading_level <= 8:
            base_level = DifficultyLevel.MIDDLE
        elif reading_level <= 12:
            base_level = DifficultyLevel.HIGH
        elif reading_level <= 16:
            base_level = DifficultyLevel.COLLEGE
        else:
            base_level = DifficultyLevel.ADVANCED

        # Adjust based on content complexity indicators
        complexity_indicators = [
            "theorem",
            "proof",
            "derivation",
            "advanced",
            "complex",
            "sophisticated",
            "intricate",
            "comprehensive",
        ]

        content_lower = content.lower()
        complexity_count = sum(
            1 for indicator in complexity_indicators if indicator in content_lower
        )

        # Upgrade difficulty if high complexity
        if complexity_count > 5:
            level_order = [
                DifficultyLevel.ELEMENTARY,
                DifficultyLevel.MIDDLE,
                DifficultyLevel.HIGH,
                DifficultyLevel.COLLEGE,
                DifficultyLevel.ADVANCED,
            ]
            current_index = level_order.index(base_level)
            if current_index < len(level_order) - 1:
                return level_order[current_index + 1]

        return base_level

    def _identify_content_type(self, content: str) -> Optional[ContentType]:
        """Identify the type of educational content."""
        content_lower = content.lower()

        for content_type, patterns in self._content_type_patterns.items():
            for pattern in patterns:
                if re.search(pattern, content_lower):
                    return ContentType(content_type)

        return ContentType.LESSON  # Default

    def _estimate_grade_level(self, reading_level: float) -> str:
        """Estimate grade level from reading level."""
        if reading_level <= 1:
            return "K-1"
        elif reading_level <= 3:
            return "2-3"
        elif reading_level <= 5:
            return "4-5"
        elif reading_level <= 8:
            return "6-8"
        elif reading_level <= 12:
            return "9-12"
        elif reading_level <= 16:
            return "College"
        else:
            return "Graduate"

    def _detect_math_notation(self, content: str) -> bool:
        """Detect mathematical notation in content."""
        for pattern in self._math_patterns:
            if re.search(pattern, content):
                return True
        return False

    def _detect_code_snippets(self, content: str) -> bool:
        """Detect code snippets in content."""
        for pattern in self._code_patterns:
            if re.search(pattern, content):
                return True
        return False

    def _detect_diagram_references(self, content: str) -> bool:
        """Detect references to diagrams or figures."""
        diagram_indicators = [
            "figure",
            "diagram",
            "chart",
            "graph",
            "illustration",
            "image",
            "picture",
            "drawing",
            "sketch",
        ]

        content_lower = content.lower()
        return any(indicator in content_lower for indicator in diagram_indicators)

    def _extract_key_terms(self, content: str, subject: Optional[Subject]) -> List[str]:
        """Extract key terms relevant to the subject."""
        # This is a simplified implementation
        # In practice, you might use NLP techniques like named entity recognition

        key_terms = []

        # Look for capitalized terms (potential key concepts)
        capitalized_terms = re.findall(r"\b[A-Z][a-z]+(?:\s+[A-Z][a-z]+)*\b", content)

        # Filter and deduplicate
        for term in capitalized_terms:
            if len(term) > 3 and term not in ["The", "This", "That", "When", "Where"]:
                key_terms.append(term)

        # Remove duplicates and limit to top terms
        return list(set(key_terms))[:20]

    def _apply_course_context(self, metadata: DocumentMetadata, course_context: Dict):
        """Apply course context to metadata."""
        if "course_id" in course_context:
            metadata.course_id = course_context["course_id"]
        if "lesson_id" in course_context:
            metadata.lesson_id = course_context["lesson_id"]
        if "chapter" in course_context:
            metadata.chapter = course_context["chapter"]
        if "section" in course_context:
            metadata.section = course_context["section"]
        if "subject" in course_context:
            metadata.subject = Subject(course_context["subject"])

    def _initialize_subject_keywords(self) -> Dict[str, List[str]]:
        """Initialize subject classification keywords."""
        return {
            "mathematics": [
                "equation",
                "formula",
                "theorem",
                "proof",
                "algebra",
                "geometry",
                "calculus",
                "derivative",
                "integral",
                "matrix",
                "vector",
                "function",
                "polynomial",
                "logarithm",
                "trigonometry",
                "statistics",
                "probability",
            ],
            "physics": [
                "force",
                "energy",
                "momentum",
                "velocity",
                "acceleration",
                "mass",
                "gravity",
                "electromagnetic",
                "quantum",
                "relativity",
                "wave",
                "particle",
                "thermodynamics",
                "mechanics",
                "optics",
            ],
            "chemistry": [
                "molecule",
                "atom",
                "element",
                "compound",
                "reaction",
                "bond",
                "periodic table",
                "electron",
                "proton",
                "neutron",
                "ion",
                "organic",
                "inorganic",
                "catalyst",
                "equilibrium",
            ],
            "biology": [
                "cell",
                "organism",
                "species",
                "evolution",
                "genetics",
                "dna",
                "protein",
                "enzyme",
                "metabolism",
                "ecosystem",
                "photosynthesis",
                "respiration",
                "reproduction",
                "adaptation",
            ],
            "computer_science": [
                "algorithm",
                "data structure",
                "programming",
                "code",
                "software",
                "hardware",
                "database",
                "network",
                "artificial intelligence",
                "machine learning",
                "cybersecurity",
                "web development",
            ],
            "engineering": [
                "design",
                "system",
                "process",
                "optimization",
                "efficiency",
                "manufacturing",
                "construction",
                "materials",
                "circuit",
                "mechanical",
                "electrical",
                "civil",
                "chemical",
            ],
        }

    def _initialize_content_type_patterns(self) -> Dict[str, List[str]]:
        """Initialize content type identification patterns."""
        return {
            "assignment": [
                r"assignment\s*\d+",
                r"homework",
                r"due\s+date",
                r"submit",
                r"turn\s+in",
                r"complete\s+the\s+following",
            ],
            "quiz": [
                r"quiz\s*\d+",
                r"test\s*\d+",
                r"exam",
                r"question\s*\d+",
                r"multiple\s+choice",
                r"true\s+or\s+false",
            ],
            "exercise": [
                r"exercise\s*\d+",
                r"practice\s+problem",
                r"solve",
                r"calculate",
                r"find\s+the",
                r"determine",
            ],
            "reference": [
                r"reference",
                r"appendix",
                r"glossary",
                r"index",
                r"bibliography",
                r"further\s+reading",
            ],
            "example": [
                r"example\s*\d+",
                r"for\s+example",
                r"instance",
                r"illustration",
                r"demonstration",
            ],
        }

    def _initialize_math_patterns(self) -> List[str]:
        """Initialize mathematical notation patterns."""
        return [
            r"\$[^$]+\$",  # LaTeX inline math
            r"\$\$[^$]+\$\$",  # LaTeX display math
            r"\\[a-zA-Z]+\{[^}]*\}",  # LaTeX commands
            r"\b\d+\s*[+\-*/=]\s*\d+",  # Basic arithmetic
            r"[a-zA-Z]\s*=\s*[^,\s]+",  # Variable assignments
            r"∫|∑|∏|√|∞|π|α|β|γ|δ|θ|λ|μ|σ|φ|ψ|ω",  # Mathematical symbols
            r"\b(sin|cos|tan|log|ln|exp)\s*\(",  # Mathematical functions
        ]

    def _initialize_code_patterns(self) -> List[str]:
        """Initialize code detection patterns."""
        return [
            r"```[^`]*```",  # Markdown code blocks
            r"`[^`]+`",  # Inline code
            r"def\s+\w+\s*\(",  # Python function definition
            r"function\s+\w+\s*\(",  # JavaScript function
            r"class\s+\w+\s*[:{]",  # Class definition
            r"import\s+\w+",  # Import statements
            r"#include\s*<[^>]+>",  # C/C++ includes
            r"\b(if|else|for|while|return|print)\s*\(",  # Common keywords
        ]
