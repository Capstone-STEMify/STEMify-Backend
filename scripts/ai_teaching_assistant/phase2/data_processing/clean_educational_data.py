#!/usr/bin/env python3
"""
Educational Data Cleaning Pipeline
Làm sạch và xử lý dữ liệu giáo dục thu thập được
"""

import json
import re
import argparse
from pathlib import Path
from typing import List, Dict, Tuple
import logging
from bs4 import BeautifulSoup
import unicodedata

# Setup logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

class EducationalDataCleaner:
    def __init__(self, input_dir: str, output_dir: str):
        self.input_dir = Path(input_dir)
        self.output_dir = Path(output_dir)
        self.output_dir.mkdir(parents=True, exist_ok=True)
        
        # Subject difficulty mapping
        self.difficulty_keywords = {
            'beginner': ['introduction', 'basic', 'elementary', 'simple', 'overview'],
            'intermediate': ['advanced', 'complex', 'detailed', 'theory'],
            'advanced': ['research', 'graduate', 'doctoral', 'specialized', 'expert']
        }
        
    def clean_html_content(self, text: str) -> str:
        """Loại bỏ HTML tags và formatting artifacts"""
        if not text:
            return ""
            
        # Parse HTML
        soup = BeautifulSoup(text, 'html.parser')
        
        # Remove script and style elements
        for script in soup(["script", "style"]):
            script.decompose()
            
        # Get text content
        text = soup.get_text()
        
        # Clean up whitespace
        lines = (line.strip() for line in text.splitlines())
        chunks = (phrase.strip() for line in lines for phrase in line.split("  "))
        text = ' '.join(chunk for chunk in chunks if chunk)
        
        return text
    
    def normalize_mathematical_notation(self, text: str) -> str:
        """Chuẩn hóa ký hiệu toán học"""
        # Common mathematical symbol replacements
        replacements = {
            '×': '*',
            '÷': '/',
            '≤': '<=',
            '≥': '>=',
            '≠': '!=',
            '∞': 'infinity',
            'π': 'pi',
            '∑': 'sum',
            '∫': 'integral',
            '∂': 'partial',
            '√': 'sqrt',
            '²': '^2',
            '³': '^3',
        }
        
        for symbol, replacement in replacements.items():
            text = text.replace(symbol, replacement)
            
        # Normalize unicode characters
        text = unicodedata.normalize('NFKD', text)
        
        return text
    
    def extract_mathematical_expressions(self, text: str) -> Tuple[str, List[str]]:
        """Trích xuất và bảo tồn biểu thức toán học"""
        # Pattern for LaTeX expressions
        latex_pattern = r'\$\$?([^$]+)\$\$?'
        
        expressions = []
        matches = re.finditer(latex_pattern, text)
        
        for match in matches:
            expressions.append(match.group(1))
            
        # Replace with placeholders
        text = re.sub(latex_pattern, '[MATH_EXPRESSION]', text)
        
        return text, expressions
    
    def segment_content(self, text: str) -> List[Dict]:
        """Chia nội dung thành các đoạn logic"""
        # Split by paragraphs
        paragraphs = text.split('\n\n')
        
        segments = []
        for i, paragraph in enumerate(paragraphs):
            paragraph = paragraph.strip()
            if len(paragraph) < 50:  # Skip very short paragraphs
                continue
                
            # Determine segment type
            segment_type = 'paragraph'
            if paragraph.startswith('=') or paragraph.isupper():
                segment_type = 'heading'
            elif any(keyword in paragraph.lower() for keyword in ['example:', 'problem:', 'solution:']):
                segment_type = 'example'
            elif any(keyword in paragraph.lower() for keyword in ['definition:', 'theorem:', 'lemma:']):
                segment_type = 'definition'
                
            segments.append({
                'content': paragraph,
                'type': segment_type,
                'position': i,
                'word_count': len(paragraph.split())
            })
            
        return segments
    
    def determine_difficulty_level(self, content: str, title: str = "") -> str:
        """Xác định mức độ khó của nội dung"""
        text = (content + " " + title).lower()
        
        scores = {level: 0 for level in self.difficulty_keywords}
        
        for level, keywords in self.difficulty_keywords.items():
            for keyword in keywords:
                scores[level] += text.count(keyword)
                
        # Additional heuristics
        if len(content.split()) > 1000:
            scores['advanced'] += 1
        if any(word in text for word in ['phd', 'research', 'journal']):
            scores['advanced'] += 2
        if any(word in text for word in ['undergraduate', 'college']):
            scores['intermediate'] += 1
        if any(word in text for word in ['high school', 'grade']):
            scores['beginner'] += 1
            
        # Return level with highest score
        return max(scores, key=scores.get) if max(scores.values()) > 0 else 'intermediate'
    
    def extract_subject_tags(self, content: str, categories: List[str] = None) -> List[str]:
        """Trích xuất tags chủ đề"""
        tags = set()
        
        # Subject keywords
        subject_keywords = {
            'mathematics': ['math', 'equation', 'formula', 'theorem', 'proof', 'calculus', 'algebra'],
            'physics': ['physics', 'force', 'energy', 'momentum', 'wave', 'particle', 'quantum'],
            'chemistry': ['chemistry', 'molecule', 'atom', 'reaction', 'compound', 'element'],
            'biology': ['biology', 'cell', 'organism', 'evolution', 'genetics', 'protein', 'dna'],
            'computer_science': ['algorithm', 'programming', 'computer', 'software', 'data', 'network']
        }
        
        content_lower = content.lower()
        
        for subject, keywords in subject_keywords.items():
            if any(keyword in content_lower for keyword in keywords):
                tags.add(subject)
                
        # Extract from categories if available
        if categories:
            for category in categories:
                category_lower = category.lower()
                for subject in subject_keywords:
                    if subject in category_lower:
                        tags.add(subject)
                        
        return list(tags)
    
    def quality_filter(self, content: str) -> bool:
        """Lọc nội dung chất lượng thấp"""
        # Minimum length check
        if len(content.split()) < 100:
            return False
            
        # Check for educational indicators
        educational_indicators = [
            'definition', 'example', 'theorem', 'proof', 'explanation',
            'concept', 'principle', 'theory', 'method', 'formula'
        ]
        
        content_lower = content.lower()
        if not any(indicator in content_lower for indicator in educational_indicators):
            return False
            
        # Check for too many special characters (might be corrupted)
        special_char_ratio = len(re.findall(r'[^a-zA-Z0-9\s]', content)) / len(content)
        if special_char_ratio > 0.3:
            return False
            
        return True
    
    def process_article(self, article: Dict) -> Dict:
        """Xử lý một bài viết"""
        try:
            # Clean HTML content
            clean_content = self.clean_html_content(article.get('content', ''))
            clean_summary = self.clean_html_content(article.get('summary', ''))
            
            # Normalize mathematical notation
            clean_content = self.normalize_mathematical_notation(clean_content)
            clean_summary = self.normalize_mathematical_notation(clean_summary)
            
            # Extract mathematical expressions
            clean_content, math_expressions = self.extract_mathematical_expressions(clean_content)
            
            # Quality filter
            if not self.quality_filter(clean_content):
                logger.warning(f"Article filtered out: {article.get('title', 'Unknown')}")
                return None
                
            # Segment content
            segments = self.segment_content(clean_content)
            
            # Extract metadata
            difficulty = self.determine_difficulty_level(clean_content, article.get('title', ''))
            subject_tags = self.extract_subject_tags(
                clean_content, 
                article.get('categories', [])
            )
            
            processed_article = {
                'title': article.get('title', ''),
                'url': article.get('url', ''),
                'clean_content': clean_content,
                'clean_summary': clean_summary,
                'segments': segments,
                'math_expressions': math_expressions,
                'metadata': {
                    'difficulty': difficulty,
                    'subject_tags': subject_tags,
                    'word_count': len(clean_content.split()),
                    'segment_count': len(segments),
                    'source': article.get('source', ''),
                    'topic': article.get('topic', ''),
                    'processed_at': article.get('collected_at', '')
                }
            }
            
            return processed_article
            
        except Exception as e:
            logger.error(f"Error processing article {article.get('title', 'Unknown')}: {str(e)}")
            return None
    
    def process_subject_file(self, input_file: Path) -> None:
        """Xử lý file của một môn học"""
        logger.info(f"Processing file: {input_file}")
        
        with open(input_file, 'r', encoding='utf-8') as f:
            articles = json.load(f)
            
        processed_articles = []
        
        for article in articles:
            processed = self.process_article(article)
            if processed:
                processed_articles.append(processed)
                
        # Save processed data
        output_file = self.output_dir / f"processed_{input_file.name}"
        with open(output_file, 'w', encoding='utf-8') as f:
            json.dump(processed_articles, f, indent=2, ensure_ascii=False)
            
        logger.info(f"Processed {len(processed_articles)}/{len(articles)} articles from {input_file}")
        logger.info(f"Saved to: {output_file}")
    
    def process_all_files(self) -> None:
        """Xử lý tất cả files"""
        json_files = list(self.input_dir.glob("*.json"))
        
        if not json_files:
            logger.error(f"No JSON files found in {self.input_dir}")
            return
            
        for json_file in json_files:
            if json_file.name == 'collection_report.json':
                continue
                
            self.process_subject_file(json_file)
            
        # Create processing report
        self.create_processing_report()
    
    def create_processing_report(self) -> None:
        """Tạo báo cáo xử lý"""
        report = {
            'processing_date': Path(__file__).stat().st_mtime,
            'subjects': {},
            'total_processed': 0,
            'quality_stats': {
                'difficulty_distribution': {},
                'subject_distribution': {},
                'avg_word_count': 0
            }
        }
        
        all_word_counts = []
        difficulty_counts = {}
        subject_counts = {}
        
        for json_file in self.output_dir.glob("processed_*.json"):
            subject = json_file.stem.replace('processed_', '').replace('_articles', '')
            
            with open(json_file, 'r', encoding='utf-8') as f:
                articles = json.load(f)
                
            report['subjects'][subject] = len(articles)
            report['total_processed'] += len(articles)
            
            # Collect stats
            for article in articles:
                metadata = article.get('metadata', {})
                
                # Difficulty stats
                difficulty = metadata.get('difficulty', 'unknown')
                difficulty_counts[difficulty] = difficulty_counts.get(difficulty, 0) + 1
                
                # Subject stats
                for tag in metadata.get('subject_tags', []):
                    subject_counts[tag] = subject_counts.get(tag, 0) + 1
                    
                # Word count
                word_count = metadata.get('word_count', 0)
                if word_count > 0:
                    all_word_counts.append(word_count)
        
        # Calculate averages
        report['quality_stats']['difficulty_distribution'] = difficulty_counts
        report['quality_stats']['subject_distribution'] = subject_counts
        report['quality_stats']['avg_word_count'] = sum(all_word_counts) / len(all_word_counts) if all_word_counts else 0
        
        # Save report
        report_file = self.output_dir / "processing_report.json"
        with open(report_file, 'w', encoding='utf-8') as f:
            json.dump(report, f, indent=2, ensure_ascii=False)
            
        logger.info(f"Processing complete! Total processed articles: {report['total_processed']}")
        logger.info(f"Report saved to: {report_file}")

def main():
    parser = argparse.ArgumentParser(description="Clean educational data")
    parser.add_argument('--input', type=str, required=True,
                       help='Input directory with raw data')
    parser.add_argument('--output', type=str, required=True,
                       help='Output directory for processed data')
    
    args = parser.parse_args()
    
    cleaner = EducationalDataCleaner(args.input, args.output)
    cleaner.process_all_files()

if __name__ == "__main__":
    main()