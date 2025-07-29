#!/usr/bin/env python3

import subprocess
import sys
import time
import argparse
from pathlib import Path
import logging
import json

# Setup logging
logging.basicConfig(level=logging.INFO, format='%(asctime)s - %(levelname)s - %(message)s')
logger = logging.getLogger(__name__)

class Phase2Pipeline:
    def __init__(self, subjects=None, max_articles=10):
        self.subjects = subjects or ['mathematics', 'physics', 'chemistry', 'biology']
        self.max_articles = max_articles
        
        # Directory structure
        self.data_dir = Path("data")
        self.raw_dir = self.data_dir / "raw"
        self.processed_dir = self.data_dir / "processed"
        self.vectors_dir = self.data_dir / "vectors"
        
        # Create directories
        for dir_path in [self.raw_dir, self.processed_dir, self.vectors_dir]:
            dir_path.mkdir(parents=True, exist_ok=True)
    
    def run_command(self, command, description):
        """Chạy command và log kết quả"""
        logger.info(f"Starting: {description}")
        logger.info(f"Command: {' '.join(command)}")
        
        try:
            result = subprocess.run(
                command,
                capture_output=True,
                text=True,
                check=True
            )
            
            logger.info(f"✅ Completed: {description}")
            if result.stdout:
                logger.info(f"Output: {result.stdout}")
            
            return True
            
        except subprocess.CalledProcessError as e:
            logger.error(f"❌ Failed: {description}")
            logger.error(f"Error: {e.stderr}")
            return False
        except FileNotFoundError:
            logger.error(f"❌ Script not found for: {description}")
            return False
    
    def step1_collect_wikipedia(self):
        """Bước 1: Thu thập dữ liệu Wikipedia"""
        logger.info("=" * 50)
        logger.info("STEP 1: Collecting Wikipedia STEM Content")
        logger.info("=" * 50)
        
        command = [
            sys.executable, "scripts/ai_teaching_assistant/phase2/data_collection/collect_wikipedia_stem.py",
            "--subjects"] + self.subjects + [
            "--output-dir", str(self.raw_dir / "wikipedia"),
            "--max-articles", str(self.max_articles)
        ]
        
        return self.run_command(command, "Wikipedia content collection")
    
    def step2_collect_khan_academy(self):
        """Bước 2: Thu thập Khan Academy (placeholder)"""
        logger.info("=" * 50)
        logger.info("STEP 2: Collecting Khan Academy Content")
        logger.info("=" * 50)
        
        # For now, create placeholder
        khan_dir = self.raw_dir / "khan_academy"
        khan_dir.mkdir(exist_ok=True)
        
        placeholder_file = khan_dir / "placeholder.json"
        with open(placeholder_file, 'w') as f:
            f.write('{"note": "Khan Academy collection to be implemented"}')
        
        logger.info("✅ Khan Academy placeholder created")
        return True
    
    def step3_process_textbooks(self):
        """Bước 3: Xử lý textbooks (placeholder)"""
        logger.info("=" * 50)
        logger.info("STEP 3: Processing Textbooks")
        logger.info("=" * 50)
        
        # Create placeholder
        textbooks_dir = self.raw_dir / "textbooks"
        textbooks_dir.mkdir(exist_ok=True)
        
        placeholder_file = textbooks_dir / "placeholder.json"
        with open(placeholder_file, 'w') as f:
            f.write('{"note": "Textbook processing to be implemented"}')
        
        logger.info("✅ Textbooks placeholder created")
        return True
    
    def step4_clean_data(self):
        """Bước 4: Làm sạch dữ liệu"""
        logger.info("=" * 50)
        logger.info("STEP 4: Cleaning Educational Data")
        logger.info("=" * 50)
        
        command = [
            sys.executable, "scripts/ai_teaching_assistant/phase2/data_processing/clean_educational_data.py",
            "--input", str(self.raw_dir / "wikipedia"),
            "--output", str(self.processed_dir)
        ]
        
        return self.run_command(command, "Data cleaning")
    
    def step5_populate_vector_db(self):
        """Bước 5: Populate vector database"""
        logger.info("=" * 50)
        logger.info("STEP 5: Populating Vector Database")
        logger.info("=" * 50)
        
        # Check if populate script exists, if not create a simple one
        populate_script = Path("scripts/ai_teaching_assistant/phase2/vector_database/populate_vector_db.py")
        if not populate_script.exists():
            self.create_populate_vector_script()
        
        command = [
            sys.executable, "scripts/ai_teaching_assistant/phase2/vector_database/populate_vector_db.py",
            "--data", str(self.processed_dir),
            "--db", str(self.vectors_dir)
        ]
        
        return self.run_command(command, "Vector database population")
    
    def create_populate_vector_script(self):
        """Tạo script populate vector database"""
        script_content = '''#!/usr/bin/env python3
"""
Simple Vector Database Population Script
"""

import json
import argparse
from pathlib import Path
import logging

logging.basicConfig(level=logging.INFO)
logger = logging.getLogger(__name__)

def populate_vector_db(data_dir, db_dir):
    """Populate vector database with processed data"""
    data_path = Path(data_dir)
    db_path = Path(db_dir)
    db_path.mkdir(parents=True, exist_ok=True)
    
    try:
        # Try to import required libraries
        from sentence_transformers import SentenceTransformer
        import chromadb
        
        # Initialize embedding model
        model = SentenceTransformer('all-MiniLM-L6-v2')
        
        # Initialize ChromaDB
        client = chromadb.PersistentClient(path=str(db_path))
        collection = client.get_or_create_collection("educational_content")
        
        # Process all JSON files
        total_docs = 0
        for json_file in data_path.glob("processed_*.json"):
            logger.info(f"Processing {json_file}")
            
            with open(json_file, 'r', encoding='utf-8') as f:
                articles = json.load(f)
            
            for i, article in enumerate(articles):
                doc_id = f"{json_file.stem}_{i}"
                content = article.get('clean_content', '')
                
                if len(content) > 100:  # Only process substantial content
                    # Generate embedding
                    embedding = model.encode(content)
                    
                    # Add to collection
                    collection.add(
                        embeddings=[embedding.tolist()],
                        documents=[content],
                        metadatas=[article.get('metadata', {})],
                        ids=[doc_id]
                    )
                    total_docs += 1
        
        logger.info(f"✅ Successfully populated vector DB with {total_docs} documents")
        
    except ImportError as e:
        logger.warning(f"Required libraries not installed: {e}")
        logger.info("Creating placeholder vector database")
        
        # Create placeholder
        placeholder_file = db_path / "placeholder.json"
        with open(placeholder_file, 'w') as f:
            json.dump({"note": "Vector DB placeholder - install sentence-transformers and chromadb"}, f)
        
        logger.info("✅ Placeholder vector database created")

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--data', required=True, help='Processed data directory')
    parser.add_argument('--db', required=True, help='Vector database directory')
    
    args = parser.parse_args()
    populate_vector_db(args.data, args.db)

if __name__ == "__main__":
    main()
'''
        
        with open("scripts/ai_teaching_assistant/phase2/vector_database/populate_vector_db.py", 'w') as f:
            f.write(script_content)
        
        logger.info("Created populate_vector_db.py script")
    
    def step6_generate_report(self):
        """Bước 6: Tạo báo cáo tổng kết"""
        logger.info("=" * 50)
        logger.info("STEP 6: Generating Phase 2 Report")
        logger.info("=" * 50)
        
        report = {
            "phase": "Phase 2 - Educational Data Collection & Processing",
            "completion_time": time.strftime('%Y-%m-%d %H:%M:%S'),
            "subjects_processed": self.subjects,
            "directories": {
                "raw_data": str(self.raw_dir),
                "processed_data": str(self.processed_dir),
                "vector_database": str(self.vectors_dir)
            },
            "status": "completed"
        }
        
        # Count processed files
        processed_files = list(self.processed_dir.glob("processed_*.json"))
        report["processed_files"] = len(processed_files)
        
        # Save report
        report_file = self.data_dir / "phase2_completion_report.json"
        with open(report_file, 'w') as f:
            json.dump(report, f, indent=2)
        
        logger.info(f"✅ Phase 2 report saved to: {report_file}")
        return True
    
    def run_full_pipeline(self):
        """Chạy toàn bộ pipeline Phase 2"""
        logger.info("🚀 Starting Phase 2 Educational Data Pipeline")
        logger.info(f"Subjects: {', '.join(self.subjects)}")
        logger.info(f"Max articles per topic: {self.max_articles}")
        
        start_time = time.time()
        
        steps = [
            ("Collect Wikipedia", self.step1_collect_wikipedia),
            ("Collect Khan Academy", self.step2_collect_khan_academy),
            ("Process Textbooks", self.step3_process_textbooks),
            ("Clean Data", self.step4_clean_data),
            ("Populate Vector DB", self.step5_populate_vector_db),
            ("Generate Report", self.step6_generate_report)
        ]
        
        failed_steps = []
        
        for step_name, step_func in steps:
            try:
                success = step_func()
                if not success:
                    failed_steps.append(step_name)
            except Exception as e:
                logger.error(f"❌ Unexpected error in {step_name}: {str(e)}")
                failed_steps.append(step_name)
        
        # Final summary
        end_time = time.time()
        duration = end_time - start_time
        
        logger.info("=" * 60)
        logger.info("PHASE 2 PIPELINE SUMMARY")
        logger.info("=" * 60)
        logger.info(f"Total duration: {duration:.2f} seconds")
        logger.info(f"Successful steps: {len(steps) - len(failed_steps)}/{len(steps)}")
        
        if failed_steps:
            logger.warning(f"Failed steps: {', '.join(failed_steps)}")
        else:
            logger.info("🎉 All steps completed successfully!")
        
        logger.info("\nNext steps:")
        logger.info("1. Review the generated data in data/processed/")
        logger.info("2. Check the vector database in data/vectors/")
        logger.info("3. Run Phase 3 pipeline: python scripts/ai_teaching_assistant/phase3/run_phase3_pipeline.py")

def main():
    parser = argparse.ArgumentParser(description="Run Phase 2 Educational Data Pipeline")
    parser.add_argument('--subjects', nargs='+', 
                       default=['mathematics', 'physics', 'chemistry', 'biology'],
                       help='Subjects to process')
    parser.add_argument('--max-articles', type=int, default=10,
                       help='Maximum articles per topic')
    
    args = parser.parse_args()
    
    pipeline = Phase2Pipeline(args.subjects, args.max_articles)
    pipeline.run_full_pipeline()

if __name__ == "__main__":
    main()