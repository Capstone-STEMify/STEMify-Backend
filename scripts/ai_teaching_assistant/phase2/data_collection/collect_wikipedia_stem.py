#!/usr/bin/env python3
"""
Wikipedia STEM Content Collector
Thu thập nội dung giáo dục STEM từ Wikipedia
"""

import wikipediaapi as wikipedia
import json
import time
import argparse
from pathlib import Path
from typing import List, Dict
import logging

# Setup logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

# STEM topics to collect
STEM_TOPICS = {
    'mathematics': [
        'Calculus', 'Linear algebra', 'Statistics', 'Probability',
        'Differential equations', 'Number theory', 'Geometry', 'Trigonometry'
    ],
    'physics': [
        'Classical mechanics', 'Thermodynamics', 'Electromagnetism',
        'Quantum mechanics', 'Relativity', 'Optics', 'Waves'
    ],
    'chemistry': [
        'Organic chemistry', 'Inorganic chemistry', 'Physical chemistry',
        'Biochemistry', 'Chemical bonding', 'Periodic table'
    ],
    'biology': [
        'Cell biology', 'Genetics', 'Evolution', 'Ecology',
        'Molecular biology', 'Physiology', 'Anatomy'
    ],
    'computer_science': [
        'Algorithms', 'Data structures', 'Machine learning',
        'Computer networks', 'Database systems', 'Programming languages'
    ]
}

class WikipediaCollector:
    def __init__(self, output_dir: str = "data/sources/wikipedia"):
        self.output_dir = Path(output_dir)
        self.output_dir.mkdir(parents=True, exist_ok=True)
        
        # Initialize Wikipedia API
        self.wiki = wikipedia.Wikipedia(
            language='en',
            user_agent='STEMify-Educational-Assistant/1.0 (https://github.com/stemify/educational-assistant)'
        )
        
    def collect_topic_content(self, topic: str, max_articles: int = 10) -> List[Dict]:
        """Thu thập nội dung cho một chủ đề cụ thể"""
        logger.info(f"Collecting content for topic: {topic}")
        
        articles = []
        try:
            # Get page directly
            page = self.wiki.page(topic)
            
            if page.exists():
                # Add delay to respect rate limits
                time.sleep(1)
                
                article_data = {
                    'title': page.title,
                    'url': page.fullurl,
                    'content': page.text,
                    'summary': page.summary,
                    'categories': list(page.categories.keys())[:10],  # Limit categories
                    'links': list(page.links.keys())[:20],  # Limit links
                    'topic': topic,
                    'source': 'wikipedia',
                    'collected_at': time.strftime('%Y-%m-%d %H:%M:%S')
                }
                
                articles.append(article_data)
                logger.info(f"Collected: {page.title}")
                
                # Try to get related articles from links
                collected_count = 1
                for link_title in list(page.links.keys())[:max_articles-1]:
                    if collected_count >= max_articles:
                        break
                        
                    try:
                        time.sleep(1)  # Rate limiting
                        
                        link_page = self.wiki.page(link_title)
                        if link_page.exists() and len(link_page.text) > 500:
                            link_article = {
                                'title': link_page.title,
                                'url': link_page.fullurl,
                                'content': link_page.text,
                                'summary': link_page.summary,
                                'categories': list(link_page.categories.keys())[:10],
                                'links': list(link_page.links.keys())[:20],
                                'topic': topic,
                                'source': 'wikipedia',
                                'collected_at': time.strftime('%Y-%m-%d %H:%M:%S')
                            }
                            
                            articles.append(link_article)
                            logger.info(f"Collected related: {link_page.title}")
                            collected_count += 1
                            
                    except Exception as e:
                        logger.warning(f"Error collecting related article {link_title}: {str(e)}")
                        continue
            else:
                logger.warning(f"Page not found: {topic}")
                    
        except Exception as e:
            logger.error(f"Error collecting topic {topic}: {str(e)}")
            
        return articles
    
    def collect_subject_content(self, subject: str, topics: List[str]) -> None:
        """Thu thập nội dung cho một môn học"""
        logger.info(f"Starting collection for subject: {subject}")
        
        all_articles = []
        
        for topic in topics:
            articles = self.collect_topic_content(topic)
            all_articles.extend(articles)
            
        # Save to file
        output_file = self.output_dir / f"{subject}_articles.json"
        with open(output_file, 'w', encoding='utf-8') as f:
            json.dump(all_articles, f, indent=2, ensure_ascii=False)
            
        logger.info(f"Saved {len(all_articles)} articles for {subject} to {output_file}")
    
    def collect_all_subjects(self, subjects: List[str] = None) -> None:
        """Thu thập nội dung cho tất cả môn học"""
        if subjects is None:
            subjects = list(STEM_TOPICS.keys())
            
        for subject in subjects:
            if subject in STEM_TOPICS:
                self.collect_subject_content(subject, STEM_TOPICS[subject])
            else:
                logger.warning(f"Unknown subject: {subject}")
                
        # Create summary report
        self.create_collection_report()
    
    def create_collection_report(self) -> None:
        """Tạo báo cáo tổng kết thu thập"""
        report = {
            'collection_date': time.strftime('%Y-%m-%d %H:%M:%S'),
            'subjects': {},
            'total_articles': 0
        }
        
        for json_file in self.output_dir.glob("*_articles.json"):
            subject = json_file.stem.replace('_articles', '')
            
            with open(json_file, 'r', encoding='utf-8') as f:
                articles = json.load(f)
                
            report['subjects'][subject] = {
                'article_count': len(articles),
                'topics': list(set(article['topic'] for article in articles))
            }
            report['total_articles'] += len(articles)
        
        # Save report
        report_file = self.output_dir / "collection_report.json"
        with open(report_file, 'w', encoding='utf-8') as f:
            json.dump(report, f, indent=2, ensure_ascii=False)
            
        logger.info(f"Collection complete! Total articles: {report['total_articles']}")
        logger.info(f"Report saved to: {report_file}")

def main():
    parser = argparse.ArgumentParser(description="Collect STEM content from Wikipedia")
    parser.add_argument('--subjects', type=str, nargs='+', 
                       help='Subjects to collect (mathematics, physics, chemistry, biology, computer_science)')
    parser.add_argument('--output-dir', type=str, default='data/sources/wikipedia',
                       help='Output directory for collected data')
    parser.add_argument('--max-articles', type=int, default=10,
                       help='Maximum articles per topic')
    
    args = parser.parse_args()
    
    collector = WikipediaCollector(args.output_dir)
    
    if args.subjects:
        subjects = args.subjects
    else:
        subjects = list(STEM_TOPICS.keys())
        
    logger.info(f"Starting Wikipedia collection for subjects: {subjects}")
    collector.collect_all_subjects(subjects)

if __name__ == "__main__":
    main()