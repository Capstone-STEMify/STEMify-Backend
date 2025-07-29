#!/usr/bin/env python3
"""
Educational Conversation Dataset Creator
Tạo dataset hội thoại giáo dục từ nội dung đã xử lý
"""

import json
import random
import argparse
from pathlib import Path
from typing import List, Dict, Tuple
import logging
import re

# Setup logging
logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

class ConversationDatasetCreator:
    def __init__(self, input_dir: str, output_dir: str):
        self.input_dir = Path(input_dir)
        self.output_dir = Path(output_dir)
        self.output_dir.mkdir(parents=True, exist_ok=True)
        
        # Conversation templates
        self.question_templates = {
            'explanation': [
                "Can you explain {concept}?",
                "What is {concept}?",
                "How does {concept} work?",
                "Help me understand {concept}",
                "I'm confused about {concept}. Can you clarify?"
            ],
            'problem_solving': [
                "How do I solve this problem: {problem}?",
                "I'm stuck on this: {problem}",
                "Can you walk me through {problem}?",
                "What's the approach for {problem}?"
            ],
            'application': [
                "When would I use {concept}?",
                "What are the applications of {concept}?",
                "How is {concept} used in real life?",
                "Can you give me examples of {concept}?"
            ]
        }
        
        self.teaching_strategies = [
            'step_by_step',
            'analogy',
            'example_based',
            'socratic',
            'visual_explanation'
        ]
    
    def extract_key_concepts(self, content: str, title: str) -> List[str]:
        """Trích xuất các khái niệm chính từ nội dung"""
        concepts = []
        
        # Extract from title
        title_concepts = re.findall(r'\b[A-Z][a-z]+(?:\s+[A-Z][a-z]+)*\b', title)
        concepts.extend(title_concepts)
        
        # Look for definition patterns
        definition_patterns = [
            r'(\w+(?:\s+\w+)*)\s+is\s+(?:a|an|the)',
            r'(?:A|An|The)\s+(\w+(?:\s+\w+)*)\s+is',
            r'(\w+(?:\s+\w+)*)\s+refers\s+to',
            r'(\w+(?:\s+\w+)*)\s+can\s+be\s+defined\s+as'
        ]
        
        for pattern in definition_patterns:
            matches = re.findall(pattern, content, re.IGNORECASE)
            concepts.extend(matches)
        
        # Clean and filter concepts
        cleaned_concepts = []
        for concept in concepts:
            concept = concept.strip()
            if len(concept.split()) <= 3 and len(concept) > 3:
                cleaned_concepts.append(concept)
        
        return list(set(cleaned_concepts))[:10]  # Limit to 10 concepts
    
    def generate_explanation_qa(self, article: Dict) -> List[Dict]:
        """Tạo Q&A pairs cho giải thích khái niệm"""
        conversations = []
        
        content = article['clean_content']
        title = article['title']
        concepts = self.extract_key_concepts(content, title)
        
        for concept in concepts[:3]:  # Limit to 3 concepts per article
            # Random question template
            template = random.choice(self.question_templates['explanation'])
            question = template.format(concept=concept)
            
            # Extract relevant content for answer
            sentences = content.split('.')
            relevant_sentences = []
            
            for sentence in sentences:
                if concept.lower() in sentence.lower():
                    relevant_sentences.append(sentence.strip())
                    
            if relevant_sentences:
                answer = '. '.join(relevant_sentences[:3]) + '.'
                
                # Create conversation
                conversation = {
                    'instruction': question,
                    'input': '',
                    'output': answer,
                    'metadata': {
                        'concept': concept,
                        'subject': article['metadata'].get('subject_tags', []),
                        'difficulty': article['metadata'].get('difficulty', 'intermediate'),
                        'source_title': title,
                        'conversation_type': 'explanation',
                        'teaching_strategy': random.choice(self.teaching_strategies)
                    }
                }
                
                conversations.append(conversation)
        
        return conversations
    
    def generate_problem_solving_dialogue(self, article: Dict) -> List[Dict]:
        """Tạo dialogue giải quyết vấn đề"""
        conversations = []
        
        content = article['clean_content']
        segments = article.get('segments', [])
        
        # Find example or problem segments
        problem_segments = [
            seg for seg in segments 
            if seg['type'] == 'example' or 'problem' in seg['content'].lower()
        ]
        
        for segment in problem_segments[:2]:  # Limit to 2 problems per article
            problem_text = segment['content']
            
            # Create multi-turn dialogue
            dialogue = [
                {
                    'role': 'student',
                    'content': f"I need help with this problem: {problem_text[:200]}..."
                },
                {
                    'role': 'teacher',
                    'content': "Let me help you break this down step by step. First, let's identify what we know and what we need to find."
                },
                {
                    'role': 'student',
                    'content': "Okay, I think I understand the setup, but I'm not sure about the next step."
                },
                {
                    'role': 'teacher',
                    'content': "That's a great start! Now, let's think about which principle or formula applies here..."
                }
            ]
            
            conversation = {
                'conversation': dialogue,
                'metadata': {
                    'subject': article['metadata'].get('subject_tags', []),
                    'difficulty': article['metadata'].get('difficulty', 'intermediate'),
                    'source_title': article['title'],
                    'conversation_type': 'problem_solving',
                    'teaching_strategy': 'socratic'
                }
            }
            
            conversations.append(conversation)
        
        return conversations
    
    def generate_chain_of_thought_examples(self, article: Dict) -> List[Dict]:
        """Tạo ví dụ Chain of Thought reasoning"""
        conversations = []
        
        content = article['clean_content']
        title = article['title']
        
        # Look for step-by-step content
        step_patterns = [
            r'(?:Step\s+\d+|First|Second|Third|Next|Finally|Then)',
            r'(?:\d+\.|•|\*)\s+',
            r'(?:Therefore|Thus|Hence|So|Consequently)'
        ]
        
        has_steps = any(re.search(pattern, content, re.IGNORECASE) for pattern in step_patterns)
        
        if has_steps:
            # Extract reasoning steps
            sentences = content.split('.')
            reasoning_steps = []
            
            for sentence in sentences:
                sentence = sentence.strip()
                if any(re.search(pattern, sentence, re.IGNORECASE) for pattern in step_patterns):
                    reasoning_steps.append(sentence)
            
            if len(reasoning_steps) >= 3:
                question = f"Explain the reasoning behind {title}"
                
                # Format as chain of thought
                cot_answer = "Let me think through this step by step:\n\n"
                for i, step in enumerate(reasoning_steps[:5], 1):
                    cot_answer += f"Step {i}: {step}\n"
                
                conversation = {
                    'instruction': question,
                    'input': '',
                    'output': cot_answer,
                    'reasoning_steps': reasoning_steps[:5],
                    'metadata': {
                        'subject': article['metadata'].get('subject_tags', []),
                        'difficulty': article['metadata'].get('difficulty', 'intermediate'),
                        'source_title': title,
                        'conversation_type': 'chain_of_thought',
                        'teaching_strategy': 'step_by_step'
                    }
                }
                
                conversations.append(conversation)
        
        return conversations
    
    def generate_difficulty_adapted_content(self, article: Dict) -> List[Dict]:
        """Tạo nội dung thích ứng với độ khó"""
        conversations = []
        
        difficulty = article['metadata'].get('difficulty', 'intermediate')
        content = article['clean_content']
        title = article['title']
        
        # Adapt explanation style based on difficulty
        if difficulty == 'beginner':
            instruction = f"Explain {title} in simple terms for a beginner"
            style_prompt = "Use simple language, analogies, and everyday examples."
        elif difficulty == 'intermediate':
            instruction = f"Provide a detailed explanation of {title}"
            style_prompt = "Include technical details but keep it accessible."
        else:  # advanced
            instruction = f"Give an advanced analysis of {title}"
            style_prompt = "Use technical terminology and assume prior knowledge."
        
        # Extract appropriate content length
        sentences = content.split('.')
        if difficulty == 'beginner':
            answer_sentences = sentences[:5]  # Shorter for beginners
        elif difficulty == 'intermediate':
            answer_sentences = sentences[:8]
        else:
            answer_sentences = sentences[:12]  # More detailed for advanced
        
        answer = '. '.join(answer_sentences) + '.'
        
        conversation = {
            'instruction': instruction,
            'input': style_prompt,
            'output': answer,
            'metadata': {
                'subject': article['metadata'].get('subject_tags', []),
                'difficulty': difficulty,
                'source_title': title,
                'conversation_type': 'difficulty_adapted',
                'teaching_strategy': 'adaptive_explanation'
            }
        }
        
        conversations.append(conversation)
        return conversations
    
    def process_article(self, article: Dict) -> List[Dict]:
        """Xử lý một bài viết để tạo conversations"""
        all_conversations = []
        
        try:
            # Generate different types of conversations
            all_conversations.extend(self.generate_explanation_qa(article))
            all_conversations.extend(self.generate_problem_solving_dialogue(article))
            all_conversations.extend(self.generate_chain_of_thought_examples(article))
            all_conversations.extend(self.generate_difficulty_adapted_content(article))
            
        except Exception as e:
            logger.error(f"Error processing article {article.get('title', 'Unknown')}: {str(e)}")
        
        return all_conversations
    
    def process_subject_file(self, input_file: Path) -> List[Dict]:
        """Xử lý file của một môn học"""
        logger.info(f"Processing conversations for: {input_file}")
        
        with open(input_file, 'r', encoding='utf-8') as f:
            articles = json.load(f)
        
        all_conversations = []
        
        for article in articles:
            conversations = self.process_article(article)
            all_conversations.extend(conversations)
        
        logger.info(f"Generated {len(all_conversations)} conversations from {input_file}")
        return all_conversations
    
    def create_training_dataset(self) -> None:
        """Tạo dataset training hoàn chỉnh"""
        all_conversations = []
        
        # Process all subject files
        for json_file in self.input_dir.glob("processed_*.json"):
            conversations = self.process_subject_file(json_file)
            all_conversations.extend(conversations)
        
        # Shuffle conversations
        random.shuffle(all_conversations)
        
        # Split into train/validation/test
        total = len(all_conversations)
        train_size = int(0.8 * total)
        val_size = int(0.1 * total)
        
        train_data = all_conversations[:train_size]
        val_data = all_conversations[train_size:train_size + val_size]
        test_data = all_conversations[train_size + val_size:]
        
        # Save datasets
        datasets = {
            'train': train_data,
            'validation': val_data,
            'test': test_data
        }
        
        for split, data in datasets.items():
            # Save as JSONL for training
            jsonl_file = self.output_dir / f"{split}_conversations.jsonl"
            with open(jsonl_file, 'w', encoding='utf-8') as f:
                for conversation in data:
                    f.write(json.dumps(conversation, ensure_ascii=False) + '\n')
            
            # Save as JSON for analysis
            json_file = self.output_dir / f"{split}_conversations.json"
            with open(json_file, 'w', encoding='utf-8') as f:
                json.dump(data, f, indent=2, ensure_ascii=False)
            
            logger.info(f"Saved {len(data)} {split} conversations")
        
        # Create dataset report
        self.create_dataset_report(datasets)
    
    def create_dataset_report(self, datasets: Dict) -> None:
        """Tạo báo cáo dataset"""
        report = {
            'dataset_stats': {},
            'conversation_types': {},
            'subject_distribution': {},
            'difficulty_distribution': {},
            'teaching_strategies': {}
        }
        
        for split, data in datasets.items():
            report['dataset_stats'][split] = len(data)
            
            # Analyze conversation types
            type_counts = {}
            subject_counts = {}
            difficulty_counts = {}
            strategy_counts = {}
            
            for conv in data:
                metadata = conv.get('metadata', {})
                
                # Conversation type
                conv_type = metadata.get('conversation_type', 'unknown')
                type_counts[conv_type] = type_counts.get(conv_type, 0) + 1
                
                # Subjects
                subjects = metadata.get('subject', [])
                if isinstance(subjects, list):
                    for subject in subjects:
                        subject_counts[subject] = subject_counts.get(subject, 0) + 1
                
                # Difficulty
                difficulty = metadata.get('difficulty', 'unknown')
                difficulty_counts[difficulty] = difficulty_counts.get(difficulty, 0) + 1
                
                # Teaching strategy
                strategy = metadata.get('teaching_strategy', 'unknown')
                strategy_counts[strategy] = strategy_counts.get(strategy, 0) + 1
            
            if split == 'train':  # Use train split for overall stats
                report['conversation_types'] = type_counts
                report['subject_distribution'] = subject_counts
                report['difficulty_distribution'] = difficulty_counts
                report['teaching_strategies'] = strategy_counts
        
        # Save report
        report_file = self.output_dir / "dataset_report.json"
        with open(report_file, 'w', encoding='utf-8') as f:
            json.dump(report, f, indent=2, ensure_ascii=False)
        
        logger.info(f"Dataset creation complete!")
        logger.info(f"Total conversations: {sum(report['dataset_stats'].values())}")
        logger.info(f"Report saved to: {report_file}")

def main():
    parser = argparse.ArgumentParser(description="Create educational conversation dataset")
    parser.add_argument('--input', type=str, required=True,
                       help='Input directory with processed data')
    parser.add_argument('--output', type=str, required=True,
                       help='Output directory for conversation dataset')
    parser.add_argument('--seed', type=int, default=42,
                       help='Random seed for reproducibility')
    
    args = parser.parse_args()
    
    # Set random seed
    random.seed(args.seed)
    
    creator = ConversationDatasetCreator(args.input, args.output)
    creator.create_training_dataset()

if __name__ == "__main__":
    main()