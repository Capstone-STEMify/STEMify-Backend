"""
Hierarchical text chunking with overlap for better context preservation.
"""

import hashlib
import logging
import re
from dataclasses import dataclass
from typing import Dict, List, Optional, Tuple

from .models import DocumentMetadata, ProcessedDocument, TextChunk

logger = logging.getLogger(__name__)


@dataclass
class ChunkingConfig:
    """Configuration for text chunking."""

    # Basic chunking parameters
    chunk_size: int = 1000  # Target chunk size in characters
    chunk_overlap: int = 200  # Overlap between chunks
    min_chunk_size: int = 100  # Minimum chunk size
    max_chunk_size: int = 2000  # Maximum chunk size

    # Hierarchical chunking
    enable_hierarchical: bool = True
    section_chunk_size: int = 3000  # Size for section-level chunks
    paragraph_chunk_size: int = 800  # Size for paragraph-level chunks

    # Content-aware chunking
    respect_sentence_boundaries: bool = True
    respect_paragraph_boundaries: bool = True
    respect_section_boundaries: bool = True

    # STEM-specific settings
    preserve_math_expressions: bool = True
    preserve_code_blocks: bool = True
    preserve_formulas: bool = True

    # Quality settings
    min_overlap_ratio: float = 0.1  # Minimum overlap as ratio of chunk size
    max_overlap_ratio: float = 0.3  # Maximum overlap as ratio of chunk size


class HierarchicalTextChunker:
    """
    Advanced text chunker that creates hierarchical chunks with intelligent overlap.

    Features:
    - Hierarchical chunking (document -> section -> paragraph -> sentence)
    - Content-aware boundary detection
    - STEM-specific content preservation
    - Configurable overlap strategies
    - Context preservation across chunks
    - Quality scoring for chunks
    """

    def __init__(self, config: Optional[ChunkingConfig] = None):
        self.config = config or ChunkingConfig()
        self._sentence_endings = re.compile(r"[.!?]+\s+")
        self._paragraph_breaks = re.compile(r"\n\s*\n")
        self._section_headers = re.compile(r"^#+\s+.*$|^[A-Z][^a-z]*$", re.MULTILINE)

    async def chunk_document(self, document: ProcessedDocument) -> List[TextChunk]:
        """
        Chunk a processed document into hierarchical text chunks.

        Args:
            document: ProcessedDocument to chunk

        Returns:
            List of TextChunk objects with hierarchical relationships
        """
        try:
            logger.info(f"Starting chunking for document {document.id}")

            if self.config.enable_hierarchical:
                chunks = await self._hierarchical_chunking(document)
            else:
                chunks = await self._simple_chunking(document)

            # Post-process chunks
            chunks = await self._post_process_chunks(chunks, document)

            logger.info(f"Created {len(chunks)} chunks for document {document.id}")
            return chunks

        except Exception as e:
            logger.error(f"Error chunking document {document.id}: {e}")
            # Fallback to simple chunking
            return await self._simple_chunking(document)

    async def _hierarchical_chunking(
        self, document: ProcessedDocument
    ) -> List[TextChunk]:
        """Create hierarchical chunks with parent-child relationships."""

        content = document.content
        chunks = []

        # Level 1: Section-level chunks
        sections = self._split_into_sections(content)

        for section_idx, section_content in enumerate(sections):
            if len(section_content.strip()) < self.config.min_chunk_size:
                continue

            # Create section chunk if it's large enough
            if len(section_content) > self.config.section_chunk_size:
                section_chunk = await self._create_chunk(
                    document=document,
                    content=section_content,
                    chunk_index=len(chunks),
                    chunk_type="section",
                    start_char=content.find(section_content),
                    end_char=content.find(section_content) + len(section_content),
                )
                chunks.append(section_chunk)
                parent_chunk_id = section_chunk.id
            else:
                parent_chunk_id = None

            # Level 2: Paragraph-level chunks within sections
            paragraphs = self._split_into_paragraphs(section_content)

            for para_content in paragraphs:
                if len(para_content.strip()) < self.config.min_chunk_size:
                    continue

                if len(para_content) <= self.config.paragraph_chunk_size:
                    # Single paragraph chunk
                    para_chunk = await self._create_chunk(
                        document=document,
                        content=para_content,
                        chunk_index=len(chunks),
                        chunk_type="paragraph",
                        parent_chunk_id=parent_chunk_id,
                        start_char=content.find(para_content),
                        end_char=content.find(para_content) + len(para_content),
                    )
                    chunks.append(para_chunk)
                else:
                    # Split large paragraphs into smaller chunks
                    para_chunks = await self._split_large_content(
                        document=document,
                        content=para_content,
                        parent_chunk_id=parent_chunk_id,
                        chunk_type="content",
                        base_index=len(chunks),
                    )
                    chunks.extend(para_chunks)

        return chunks

    async def _simple_chunking(self, document: ProcessedDocument) -> List[TextChunk]:
        """Create simple overlapping chunks."""

        content = document.content
        chunks = []

        # Split content into chunks with overlap
        chunk_starts = []
        current_pos = 0

        while current_pos < len(content):
            chunk_starts.append(current_pos)

            # Find next chunk start position
            next_pos = current_pos + self.config.chunk_size - self.config.chunk_overlap
            if next_pos >= len(content):
                break

            # Adjust to respect boundaries if enabled
            if self.config.respect_sentence_boundaries:
                next_pos = self._find_sentence_boundary(content, next_pos)
            elif self.config.respect_paragraph_boundaries:
                next_pos = self._find_paragraph_boundary(content, next_pos)

            current_pos = next_pos

        # Create chunks
        for i, start_pos in enumerate(chunk_starts):
            end_pos = min(start_pos + self.config.chunk_size, len(content))

            # Adjust end position to respect boundaries
            if i < len(chunk_starts) - 1:  # Not the last chunk
                if self.config.respect_sentence_boundaries:
                    end_pos = self._find_sentence_boundary(
                        content, end_pos, forward=False
                    )
                elif self.config.respect_paragraph_boundaries:
                    end_pos = self._find_paragraph_boundary(
                        content, end_pos, forward=False
                    )

            chunk_content = content[start_pos:end_pos].strip()

            if len(chunk_content) >= self.config.min_chunk_size:
                chunk = await self._create_chunk(
                    document=document,
                    content=chunk_content,
                    chunk_index=i,
                    chunk_type="content",
                    start_char=start_pos,
                    end_char=end_pos,
                )
                chunks.append(chunk)

        return chunks

    async def _split_large_content(
        self,
        document: ProcessedDocument,
        content: str,
        parent_chunk_id: Optional[str],
        chunk_type: str,
        base_index: int,
    ) -> List[TextChunk]:
        """Split large content into smaller chunks with overlap."""

        chunks = []
        current_pos = 0
        chunk_index = 0

        while current_pos < len(content):
            # Determine chunk end position
            end_pos = min(current_pos + self.config.chunk_size, len(content))

            # Adjust for boundaries if not at the end
            if end_pos < len(content):
                if self.config.respect_sentence_boundaries:
                    end_pos = self._find_sentence_boundary(
                        content, end_pos, forward=False
                    )
                elif self.config.respect_paragraph_boundaries:
                    end_pos = self._find_paragraph_boundary(
                        content, end_pos, forward=False
                    )

            chunk_content = content[current_pos:end_pos].strip()

            if len(chunk_content) >= self.config.min_chunk_size:
                chunk = await self._create_chunk(
                    document=document,
                    content=chunk_content,
                    chunk_index=base_index + chunk_index,
                    chunk_type=chunk_type,
                    parent_chunk_id=parent_chunk_id,
                    start_char=current_pos,
                    end_char=end_pos,
                )
                chunks.append(chunk)
                chunk_index += 1

            # Move to next position with overlap
            next_pos = end_pos - self.config.chunk_overlap
            if next_pos <= current_pos:
                next_pos = current_pos + self.config.min_chunk_size

            current_pos = next_pos

            if current_pos >= len(content):
                break

        return chunks

    async def _create_chunk(
        self,
        document: ProcessedDocument,
        content: str,
        chunk_index: int,
        chunk_type: str,
        start_char: int,
        end_char: int,
        parent_chunk_id: Optional[str] = None,
    ) -> TextChunk:
        """Create a TextChunk with all necessary metadata."""

        # Generate chunk ID
        chunk_id = self._generate_chunk_id(document.id, chunk_index, content)

        # Calculate overlap content
        overlap_before, overlap_after = self._calculate_overlap(
            document.content, start_char, end_char
        )

        # Extract STEM-specific annotations
        math_expressions = self._extract_math_expressions(content)
        code_snippets = self._extract_code_snippets(content)
        key_concepts = self._extract_key_concepts(content, document.metadata.subject)

        # Calculate importance score
        importance_score = self._calculate_importance_score(content, document.metadata)

        chunk = TextChunk(
            id=chunk_id,
            document_id=document.id,
            content=content,
            chunk_index=chunk_index,
            parent_chunk_id=parent_chunk_id,
            start_char=start_char,
            end_char=end_char,
            overlap_before=overlap_before,
            overlap_after=overlap_after,
            metadata=document.metadata,
            chunk_type=chunk_type,
            importance_score=importance_score,
            math_expressions=math_expressions,
            code_snippets=code_snippets,
            key_concepts=key_concepts,
        )

        return chunk

    def _split_into_sections(self, content: str) -> List[str]:
        """Split content into sections based on headers."""

        # Find section headers
        headers = list(self._section_headers.finditer(content))

        if not headers:
            return [content]

        sections = []

        for i, header in enumerate(headers):
            start_pos = header.start()
            end_pos = headers[i + 1].start() if i + 1 < len(headers) else len(content)

            section_content = content[start_pos:end_pos].strip()
            if section_content:
                sections.append(section_content)

        # Add content before first header if exists
        if headers[0].start() > 0:
            pre_content = content[: headers[0].start()].strip()
            if pre_content:
                sections.insert(0, pre_content)

        return sections

    def _split_into_paragraphs(self, content: str) -> List[str]:
        """Split content into paragraphs."""
        paragraphs = self._paragraph_breaks.split(content)
        return [p.strip() for p in paragraphs if p.strip()]

    def _find_sentence_boundary(
        self, content: str, position: int, forward: bool = True
    ) -> int:
        """Find the nearest sentence boundary."""

        if forward:
            # Look forward for sentence ending
            match = self._sentence_endings.search(content, position)
            if match:
                return match.end()
            return len(content)
        else:
            # Look backward for sentence ending
            text_before = content[:position]
            matches = list(self._sentence_endings.finditer(text_before))
            if matches:
                return matches[-1].end()
            return 0

    def _find_paragraph_boundary(
        self, content: str, position: int, forward: bool = True
    ) -> int:
        """Find the nearest paragraph boundary."""

        if forward:
            # Look forward for paragraph break
            match = self._paragraph_breaks.search(content, position)
            if match:
                return match.start()
            return len(content)
        else:
            # Look backward for paragraph break
            text_before = content[:position]
            matches = list(self._paragraph_breaks.finditer(text_before))
            if matches:
                return matches[-1].end()
            return 0

    def _calculate_overlap(
        self, full_content: str, start_char: int, end_char: int
    ) -> Tuple[str, str]:
        """Calculate overlap content before and after the chunk."""

        overlap_size = min(
            self.config.chunk_overlap,
            int(self.config.chunk_size * self.config.max_overlap_ratio),
        )

        # Overlap before
        overlap_start = max(0, start_char - overlap_size)
        overlap_before = (
            full_content[overlap_start:start_char] if overlap_start < start_char else ""
        )

        # Overlap after
        overlap_end = min(len(full_content), end_char + overlap_size)
        overlap_after = (
            full_content[end_char:overlap_end] if end_char < overlap_end else ""
        )

        return overlap_before.strip(), overlap_after.strip()

    def _extract_math_expressions(self, content: str) -> List[str]:
        """Extract mathematical expressions from content."""

        math_expressions = []

        # LaTeX math expressions
        latex_patterns = [
            r"\$[^$]+\$",  # Inline math
            r"\$\$[^$]+\$\$",  # Display math
            r"\[MATH:[^\]]+\]",  # Processed math
            r"\[EQUATION:[^\]]+\]",  # Processed equations
        ]

        for pattern in latex_patterns:
            matches = re.findall(pattern, content)
            math_expressions.extend(matches)

        # Mathematical symbols and expressions
        symbol_patterns = [
            r"[a-zA-Z]\s*=\s*[^,\n]+",  # Equations
            r"\b\d+\s*[+\-*/=]\s*\d+",  # Arithmetic
            r"∫|∑|∏|√|∞|π|α|β|γ|δ|θ|λ|μ|σ|φ|ψ|ω",  # Mathematical symbols
        ]

        for pattern in symbol_patterns:
            matches = re.findall(pattern, content)
            math_expressions.extend(matches)

        return list(set(math_expressions))  # Remove duplicates

    def _extract_code_snippets(self, content: str) -> List[str]:
        """Extract code snippets from content."""

        code_snippets = []

        # Code block patterns
        code_patterns = [
            r"```[^`]*```",  # Markdown code blocks
            r"`[^`]+`",  # Inline code
            r"\[CODE:[^\]]+\]",  # Processed code
            r"\[CODE BLOCK[^\]]*\]:[^[]*\[END CODE BLOCK\]",  # Processed code blocks
        ]

        for pattern in code_patterns:
            matches = re.findall(pattern, content, re.DOTALL)
            code_snippets.extend(matches)

        return code_snippets

    def _extract_key_concepts(self, content: str, subject: Optional[str]) -> List[str]:
        """Extract key concepts based on subject and content."""

        key_concepts = []
        content_lower = content.lower()

        # Subject-specific concept extraction
        if subject == "mathematics":
            math_concepts = [
                "theorem",
                "proof",
                "lemma",
                "corollary",
                "definition",
                "equation",
                "formula",
                "function",
                "derivative",
                "integral",
            ]
            key_concepts.extend(
                [concept for concept in math_concepts if concept in content_lower]
            )

        elif subject == "physics":
            physics_concepts = [
                "force",
                "energy",
                "momentum",
                "velocity",
                "acceleration",
                "wave",
                "particle",
                "field",
                "quantum",
                "relativity",
            ]
            key_concepts.extend(
                [concept for concept in physics_concepts if concept in content_lower]
            )

        elif subject == "chemistry":
            chemistry_concepts = [
                "molecule",
                "atom",
                "bond",
                "reaction",
                "catalyst",
                "equilibrium",
                "acid",
                "base",
                "oxidation",
                "reduction",
            ]
            key_concepts.extend(
                [concept for concept in chemistry_concepts if concept in content_lower]
            )

        elif subject == "biology":
            biology_concepts = [
                "cell",
                "organism",
                "species",
                "evolution",
                "genetics",
                "protein",
                "enzyme",
                "metabolism",
                "ecosystem",
                "adaptation",
            ]
            key_concepts.extend(
                [concept for concept in biology_concepts if concept in content_lower]
            )

        # General educational concepts
        general_concepts = [
            "example",
            "definition",
            "explanation",
            "concept",
            "theory",
            "principle",
            "method",
            "process",
            "system",
            "model",
        ]
        key_concepts.extend(
            [concept for concept in general_concepts if concept in content_lower]
        )

        return list(set(key_concepts))  # Remove duplicates

    def _calculate_importance_score(
        self, content: str, metadata: DocumentMetadata
    ) -> float:
        """Calculate importance score for the chunk."""

        score = 1.0
        content_lower = content.lower()

        # Boost score for educational keywords
        educational_keywords = [
            "important",
            "key",
            "main",
            "primary",
            "essential",
            "fundamental",
            "basic",
            "core",
            "critical",
            "significant",
        ]

        keyword_count = sum(
            1 for keyword in educational_keywords if keyword in content_lower
        )
        score += keyword_count * 0.1

        # Boost score for mathematical content
        if metadata.has_math_notation and (
            "equation" in content_lower or "formula" in content_lower
        ):
            score += 0.2

        # Boost score for code content
        if metadata.has_code_snippets and (
            "function" in content_lower or "algorithm" in content_lower
        ):
            score += 0.2

        # Boost score for definitions and examples
        if "definition" in content_lower or "define" in content_lower:
            score += 0.3
        if "example" in content_lower or "for instance" in content_lower:
            score += 0.2

        # Penalize very short or very long chunks
        if len(content) < self.config.min_chunk_size * 1.5:
            score *= 0.8
        elif len(content) > self.config.max_chunk_size * 0.8:
            score *= 0.9

        return min(score, 2.0)  # Cap at 2.0

    async def _post_process_chunks(
        self, chunks: List[TextChunk], document: ProcessedDocument
    ) -> List[TextChunk]:
        """Post-process chunks to establish relationships and improve quality."""

        # Establish parent-child relationships for hierarchical chunks
        if self.config.enable_hierarchical:
            chunks = self._establish_chunk_relationships(chunks)

        # Filter out low-quality chunks
        chunks = self._filter_low_quality_chunks(chunks)

        # Ensure minimum chunk count
        if len(chunks) == 0:
            # Create at least one chunk from the document
            fallback_chunk = await self._create_chunk(
                document=document,
                content=document.content[: self.config.chunk_size],
                chunk_index=0,
                chunk_type="content",
                start_char=0,
                end_char=min(self.config.chunk_size, len(document.content)),
            )
            chunks = [fallback_chunk]

        return chunks

    def _establish_chunk_relationships(
        self, chunks: List[TextChunk]
    ) -> List[TextChunk]:
        """Establish parent-child relationships between chunks."""

        # Create a mapping of parent chunks
        parent_chunks = {
            chunk.id: chunk
            for chunk in chunks
            if chunk.chunk_type in ["section", "paragraph"]
        }

        # Update child chunk IDs in parent chunks
        for chunk in chunks:
            if chunk.parent_chunk_id and chunk.parent_chunk_id in parent_chunks:
                parent_chunk = parent_chunks[chunk.parent_chunk_id]
                if chunk.id not in parent_chunk.child_chunk_ids:
                    parent_chunk.child_chunk_ids.append(chunk.id)

        return chunks

    def _filter_low_quality_chunks(self, chunks: List[TextChunk]) -> List[TextChunk]:
        """Filter out low-quality chunks."""

        filtered_chunks = []

        for chunk in chunks:
            # Skip chunks that are too short
            if len(chunk.content.strip()) < self.config.min_chunk_size:
                continue

            # Skip chunks with very low importance score
            if chunk.importance_score < 0.3:
                continue

            # Skip chunks that are mostly whitespace or formatting
            content_ratio = (
                len(chunk.content.strip()) / len(chunk.content) if chunk.content else 0
            )
            if content_ratio < 0.5:
                continue

            filtered_chunks.append(chunk)

        return filtered_chunks

    def _generate_chunk_id(
        self, document_id: str, chunk_index: int, content: str
    ) -> str:
        """Generate a unique chunk ID."""
        content_hash = hashlib.md5(content.encode()).hexdigest()[:8]
        return f"{document_id}_chunk_{chunk_index}_{content_hash}"
