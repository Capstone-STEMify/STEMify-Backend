#!/usr/bin/env python3
#python scripts/run_complete_training_pipeline.py --quick-test
"""
Complete Training Pipeline Runner
Chạy toàn bộ Phase 2 và Phase 3 training pipeline
"""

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

class CompleteTrainingPipeline:
    def __init__(self, subjects=None, max_articles=10, base_model="microsoft/DialoGPT-medium", epochs=3):
        self.subjects = subjects or ['mathematics', 'physics', 'chemistry', 'biology']
        self.max_articles = max_articles
        self.base_model = base_model
        self.epochs = epochs
        
        # Create main directories
        self.data_dir = Path("data")
        self.models_dir = Path("models")
        self.reports_dir = Path("reports")
        
        for dir_path in [self.data_dir, self.models_dir, self.reports_dir]:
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
            return True, result.stdout
            
        except subprocess.CalledProcessError as e:
            logger.error(f"❌ Failed: {description}")
            logger.error(f"Error: {e.stderr}")
            return False, e.stderr
        except FileNotFoundError:
            logger.error(f"❌ Script not found for: {description}")
            return False, "Script not found"
    
    def check_prerequisites(self):
        """Kiểm tra prerequisites"""
        logger.info("🔍 Checking prerequisites...")
        
        # Check Python packages
        required_packages = [
            'wikipedia-api', 'beautifulsoup4', 'requests', 'pandas', 'numpy'
        ]
        
        missing_packages = []
        for package in required_packages:
            try:
                __import__(package.replace('-', '_'))
            except ImportError:
                missing_packages.append(package)
        
        if missing_packages:
            logger.warning(f"Missing packages: {', '.join(missing_packages)}")
            logger.info("Install with: pip install " + " ".join(missing_packages))
        else:
            logger.info("✅ All basic packages available")
        
        # Check if scripts exist
        required_scripts = [
            'scripts/ai_teaching_assistant/phase2/run_phase2_pipeline.py',
            'scripts/ai_teaching_assistant/phase3/run_phase3_pipeline.py'
        ]
        
        missing_scripts = []
        for script in required_scripts:
            if not Path(script).exists():
                missing_scripts.append(script)
        
        if missing_scripts:
            logger.error(f"Missing scripts: {', '.join(missing_scripts)}")
            return False
        
        logger.info("✅ All required scripts available")
        return True
    
    def run_phase2(self):
        """Chạy Phase 2 pipeline"""
        logger.info("🚀 Starting Phase 2: Educational Data Collection & Processing")
        
        command = [
            sys.executable, "scripts/ai_teaching_assistant/phase2/run_phase2_pipeline.py",
            "--subjects"] + self.subjects + [
            "--max-articles", str(self.max_articles)
        ]
        
        success, output = self.run_command(command, "Phase 2 Pipeline")
        
        if success:
            logger.info("✅ Phase 2 completed successfully")
        else:
            logger.error("❌ Phase 2 failed")
        
        return success
    
    def run_phase3(self):
        """Chạy Phase 3 pipeline"""
        logger.info("🚀 Starting Phase 3: Model Fine-tuning")
        
        command = [
            sys.executable, "scripts/ai_teaching_assistant/phase3/run_phase3_pipeline.py",
            "--base_model", self.base_model,
            "--epochs", str(self.epochs)
        ]
        
        success, output = self.run_command(command, "Phase 3 Pipeline")
        
        if success:
            logger.info("✅ Phase 3 completed successfully")
        else:
            logger.error("❌ Phase 3 failed")
        
        return success
    
    def generate_final_report(self, phase2_success, phase3_success):
        """Tạo báo cáo tổng kết"""
        logger.info("📊 Generating final training report...")
        
        # Collect statistics
        stats = {
            "pipeline_completion": {
                "start_time": time.strftime('%Y-%m-%d %H:%M:%S'),
                "phase2_success": phase2_success,
                "phase3_success": phase3_success,
                "overall_success": phase2_success and phase3_success
            },
            "configuration": {
                "subjects": self.subjects,
                "max_articles_per_topic": self.max_articles,
                "base_model": self.base_model,
                "training_epochs": self.epochs
            },
            "outputs": {
                "data_directory": str(self.data_dir),
                "models_directory": str(self.models_dir),
                "reports_directory": str(self.reports_dir)
            }
        }
        
        # Count generated files
        if self.data_dir.exists():
            processed_files = list((self.data_dir / "processed").glob("*.json")) if (self.data_dir / "processed").exists() else []
            training_files = list((self.data_dir / "training").glob("*.jsonl")) if (self.data_dir / "training").exists() else []
            
            stats["data_statistics"] = {
                "processed_files": len(processed_files),
                "training_files": len(training_files)
            }
        
        # Model information
        if self.models_dir.exists():
            model_dirs = [d for d in self.models_dir.iterdir() if d.is_dir()]
            stats["model_outputs"] = [str(d) for d in model_dirs]
        
        # Save comprehensive report
        report_file = self.reports_dir / "complete_training_report.json"
        with open(report_file, 'w', encoding='utf-8') as f:
            json.dump(stats, f, indent=2)
        
        # Create human-readable summary
        summary_file = self.reports_dir / "training_summary.md"
        with open(summary_file, 'w', encoding='utf-8') as f:
            f.write("# AI Teaching Assistant Training Summary\n\n")
            f.write(f"**Training Date:** {stats['pipeline_completion']['start_time']}\n\n")
            f.write(f"**Overall Status:** {'✅ SUCCESS' if stats['pipeline_completion']['overall_success'] else '❌ FAILED'}\n\n")
            
            f.write("## Configuration\n")
            f.write(f"- **Subjects:** {', '.join(self.subjects)}\n")
            f.write(f"- **Articles per topic:** {self.max_articles}\n")
            f.write(f"- **Base model:** {self.base_model}\n")
            f.write(f"- **Training epochs:** {self.epochs}\n\n")
            
            f.write("## Phase Results\n")
            f.write(f"- **Phase 2 (Data Collection):** {'✅ Success' if phase2_success else '❌ Failed'}\n")
            f.write(f"- **Phase 3 (Model Fine-tuning):** {'✅ Success' if phase3_success else '❌ Failed'}\n\n")
            
            if stats['pipeline_completion']['overall_success']:
                f.write("## Next Steps\n")
                f.write("1. Review the fine-tuned models in `models/` directory\n")
                f.write("2. Test the models with sample queries\n")
                f.write("3. Deploy to production environment\n")
                f.write("4. Setup monitoring and feedback collection\n")
                f.write("5. Consider continuous learning pipeline\n")
            else:
                f.write("## Troubleshooting\n")
                f.write("1. Check individual phase logs for detailed error messages\n")
                f.write("2. Ensure all required packages are installed\n")
                f.write("3. Verify data directory permissions\n")
                f.write("4. Consider running phases individually for debugging\n")
        
        logger.info(f"📊 Final report saved to: {report_file}")
        logger.info(f"📄 Summary saved to: {summary_file}")
    
    def run_complete_pipeline(self):
        """Chạy toàn bộ training pipeline"""
        logger.info("🎯 Starting Complete AI Teaching Assistant Training Pipeline")
        logger.info("=" * 70)
        logger.info(f"Configuration:")
        logger.info(f"  - Subjects: {', '.join(self.subjects)}")
        logger.info(f"  - Max articles per topic: {self.max_articles}")
        logger.info(f"  - Base model: {self.base_model}")
        logger.info(f"  - Training epochs: {self.epochs}")
        logger.info("=" * 70)
        
        start_time = time.time()
        
        # Check prerequisites
        if not self.check_prerequisites():
            logger.error("❌ Prerequisites check failed. Please install required packages and scripts.")
            return False
        
        # Run Phase 2
        logger.info("\n" + "="*50)
        logger.info("PHASE 2: EDUCATIONAL DATA PIPELINE")
        logger.info("="*50)
        phase2_success = self.run_phase2()
        
        # Run Phase 3 (even if Phase 2 failed, for testing)
        logger.info("\n" + "="*50)
        logger.info("PHASE 3: MODEL FINE-TUNING PIPELINE")
        logger.info("="*50)
        phase3_success = self.run_phase3()
        
        # Generate final report
        self.generate_final_report(phase2_success, phase3_success)
        
        # Final summary
        end_time = time.time()
        duration = end_time - start_time
        
        logger.info("\n" + "="*70)
        logger.info("COMPLETE TRAINING PIPELINE SUMMARY")
        logger.info("="*70)
        logger.info(f"Total duration: {duration/60:.2f} minutes")
        logger.info(f"Phase 2 (Data): {'✅ Success' if phase2_success else '❌ Failed'}")
        logger.info(f"Phase 3 (Models): {'✅ Success' if phase3_success else '❌ Failed'}")
        
        overall_success = phase2_success and phase3_success
        if overall_success:
            logger.info("🎉 TRAINING PIPELINE COMPLETED SUCCESSFULLY!")
            logger.info("\nYour AI Teaching Assistant is ready for deployment!")
            logger.info("Check the reports/ directory for detailed results.")
        else:
            logger.warning("⚠️  Training pipeline completed with some failures.")
            logger.info("Check individual phase logs and reports for troubleshooting.")
        
        return overall_success

def main():
    parser = argparse.ArgumentParser(description="Run Complete AI Teaching Assistant Training Pipeline")
    parser.add_argument('--subjects', nargs='+', 
                       default=['mathematics', 'physics', 'chemistry', 'biology'],
                       help='STEM subjects to include in training')
    parser.add_argument('--max-articles', type=int, default=10,
                       help='Maximum articles to collect per topic')
    parser.add_argument('--base-model', default='microsoft/DialoGPT-medium',
                       help='Base language model for fine-tuning')
    parser.add_argument('--epochs', type=int, default=3,
                       help='Number of training epochs')
    parser.add_argument('--quick-test', action='store_true',
                       help='Run with minimal data for quick testing')
    
    args = parser.parse_args()
    
    # Quick test configuration
    if args.quick_test:
        logger.info("🚀 Running in QUICK TEST mode")
        args.subjects = ['mathematics']
        args.max_articles = 3
        args.epochs = 1
    
    pipeline = CompleteTrainingPipeline(
        subjects=args.subjects,
        max_articles=args.max_articles,
        base_model=args.base_model,
        epochs=args.epochs
    )
    
    success = pipeline.run_complete_pipeline()
    sys.exit(0 if success else 1)

if __name__ == "__main__":
    main()