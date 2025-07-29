#!/usr/bin/env python3
"""
Phase 1: Setup Base Models for AI Teaching Assistant (Windows Compatible)
Download va setup cac base models can thiet
"""

import os
import sys
import subprocess
from pathlib import Path
import json

def print_header(title):
    print("\n" + "="*60)
    print(f"[SETUP] {title}")
    print("="*60)

def print_step(step, description):
    print(f"\n[Step {step}] {description}")
    print("-" * 40)

def run_command(command, description):
    """Run command with error handling"""
    print(f"Running: {description}")
    try:
        result = subprocess.run(command, shell=True, capture_output=True, text=True)
        if result.returncode == 0:
            print(f"[SUCCESS] {description}")
            return True
        else:
            print(f"[ERROR] {description}")
            print(result.stderr)
            return False
    except Exception as e:
        print(f"[EXCEPTION] {e}")
        return False

def check_requirements():
    """Check system requirements"""
    print_step(1, "Checking Requirements")
    
    requirements = [
        ("python", "Python 3.11+"),
        ("pip", "Python package manager")
    ]
    
    all_good = True
    for cmd, desc in requirements:
        if run_command(f"{cmd} --version", f"Check {desc}"):
            print(f"[OK] {desc} available")
        else:
            print(f"[FAIL] {desc} not available")
            all_good = False
    
    return all_good

def install_ai_dependencies():
    """Install AI/ML dependencies"""
    print_step(2, "Installing AI Dependencies")
    
    dependencies = [
        "torch",
        "transformers",
        "sentence-transformers", 
        "datasets",
        "numpy"
    ]
    
    print("Installing AI/ML packages...")
    for dep in dependencies:
        if run_command(f"pip install {dep}", f"Install {dep}"):
            print(f"[OK] {dep} installed")
        else:
            print(f"[WARNING] {dep} installation had issues")
    
    return True

def create_directories():
    """Create necessary directories"""
    print_step(3, "Creating Directory Structure")
    
    directories = [
        "models",
        "models/embedding_model",
        "models/language_model", 
        "data",
        "logs"
    ]
    
    for directory in directories:
        Path(directory).mkdir(parents=True, exist_ok=True)
        print(f"[OK] Created directory: {directory}")
    
    return True

def download_embedding_model():
    """Download sentence transformer model"""
    print_step(4, "Downloading Embedding Model")
    
    download_script = '''
import sys
from sentence_transformers import SentenceTransformer

def download_embedding_model():
    try:
        print("Downloading sentence-transformers/all-MiniLM-L6-v2...")
        model = SentenceTransformer('all-MiniLM-L6-v2')
        
        # Save model
        model_path = "models/embedding_model"
        model.save(model_path)
        
        print(f"Embedding model saved to {model_path}")
        
        # Test model
        test_texts = ["What is photosynthesis?", "Explain Newton's laws"]
        embeddings = model.encode(test_texts)
        print(f"Model test successful - embedding shape: {embeddings.shape}")
        
        return True
        
    except Exception as e:
        print(f"Error downloading embedding model: {e}")
        return False

if __name__ == "__main__":
    success = download_embedding_model()
    sys.exit(0 if success else 1)
'''
    
    # Write and run script
    with open("temp_download_embedding.py", "w", encoding="utf-8") as f:
        f.write(download_script)
    
    success = run_command("python temp_download_embedding.py", "Download embedding model")
    
    # Cleanup
    if os.path.exists("temp_download_embedding.py"):
        os.remove("temp_download_embedding.py")
    
    return success

def download_language_model():
    """Download base language model"""
    print_step(5, "Downloading Language Model")
    
    download_script = '''
import sys
from transformers import AutoTokenizer, AutoModelForCausalLM

def download_language_model():
    try:
        model_name = "microsoft/DialoGPT-small"
        print(f"Downloading {model_name}...")
        
        # Download tokenizer
        tokenizer = AutoTokenizer.from_pretrained(model_name)
        tokenizer.save_pretrained("models/language_model")
        print("Tokenizer downloaded")
        
        # Download model
        model = AutoModelForCausalLM.from_pretrained(model_name)
        model.save_pretrained("models/language_model")
        print("Language model downloaded")
        
        # Test model
        inputs = tokenizer("Hello, how can I help you learn?", return_tensors="pt")
        outputs = model.generate(**inputs, max_length=50, do_sample=True)
        response = tokenizer.decode(outputs[0], skip_special_tokens=True)
        print(f"Model test successful - response: {response[:100]}...")
        
        return True
        
    except Exception as e:
        print(f"Error downloading language model: {e}")
        return False

if __name__ == "__main__":
    success = download_language_model()
    sys.exit(0 if success else 1)
'''
    
    # Write and run script
    with open("temp_download_language.py", "w", encoding="utf-8") as f:
        f.write(download_script)
    
    success = run_command("python temp_download_language.py", "Download language model")
    
    # Cleanup
    if os.path.exists("temp_download_language.py"):
        os.remove("temp_download_language.py")
    
    return success

def create_model_config():
    """Create model configuration file"""
    print_step(6, "Creating Model Configuration")
    
    config = {
        "models": {
            "embedding": {
                "name": "all-MiniLM-L6-v2",
                "path": "models/embedding_model",
                "type": "sentence_transformer",
                "dimension": 384
            },
            "language": {
                "name": "DialoGPT-small",
                "path": "models/language_model", 
                "type": "causal_lm",
                "max_length": 512
            }
        },
        "settings": {
            "device": "auto",
            "batch_size": 8
        }
    }
    
    with open("models/model_config.json", "w", encoding="utf-8") as f:
        json.dump(config, f, indent=2)
    
    print("[OK] Model configuration created")
    return True

def test_models():
    """Test downloaded models"""
    print_step(7, "Testing Models")
    
    test_script = '''
import sys
import json
from sentence_transformers import SentenceTransformer
from transformers import AutoTokenizer, AutoModelForCausalLM

def test_models():
    try:
        # Test embedding model
        print("Testing embedding model...")
        embedding_model = SentenceTransformer("models/embedding_model")
        
        test_texts = [
            "What is photosynthesis?",
            "Explain Newton's first law",
            "How do you solve quadratic equations?"
        ]
        
        embeddings = embedding_model.encode(test_texts)
        print(f"Embedding model working - shape: {embeddings.shape}")
        
        # Test language model
        print("Testing language model...")
        tokenizer = AutoTokenizer.from_pretrained("models/language_model")
        model = AutoModelForCausalLM.from_pretrained("models/language_model")
        
        # Add padding token
        if tokenizer.pad_token is None:
            tokenizer.pad_token = tokenizer.eos_token
        
        prompt = "Student: What is photosynthesis? Teacher:"
        inputs = tokenizer(prompt, return_tensors="pt")
        
        outputs = model.generate(
            **inputs,
            max_length=inputs['input_ids'].shape[1] + 50,
            temperature=0.7,
            do_sample=True,
            pad_token_id=tokenizer.eos_token_id
        )
        
        response = tokenizer.decode(outputs[0], skip_special_tokens=True)
        print(f"Language model working - response: {response}")
        
        # Save test results
        results = {
            "embedding_model": {
                "status": "working",
                "test_shape": str(embeddings.shape),
                "test_texts": len(test_texts)
            },
            "language_model": {
                "status": "working", 
                "test_prompt": prompt,
                "test_response": response
            }
        }
        
        with open("models/test_results.json", "w", encoding="utf-8") as f:
            json.dump(results, f, indent=2)
        
        print("All models tested successfully!")
        return True
        
    except Exception as e:
        print(f"Model testing failed: {e}")
        import traceback
        traceback.print_exc()
        return False

if __name__ == "__main__":
    success = test_models()
    sys.exit(0 if success else 1)
'''
    
    # Write and run script
    with open("temp_test_models.py", "w", encoding="utf-8") as f:
        f.write(test_script)
    
    success = run_command("python temp_test_models.py", "Test models")
    
    # Cleanup
    if os.path.exists("temp_test_models.py"):
        os.remove("temp_test_models.py")
    
    return success

def create_next_steps_guide():
    """Create guide for next steps"""
    print_step(8, "Creating Next Steps Guide")
    
    guide = '''# Phase 1 Complete - Next Steps

## What You Now Have

1. **Base Models Downloaded**:
   - Embedding model: models/embedding_model/
   - Language model: models/language_model/

2. **Directory Structure**:
   - models/ - AI models storage
   - data/ - Training data storage
   - logs/ - Application logs

3. **Configuration**:
   - models/model_config.json - Model settings
   - models/test_results.json - Test results

## Test Current Setup

```bash
# Test embedding generation
python -c "from sentence_transformers import SentenceTransformer; model = SentenceTransformer('models/embedding_model'); embeddings = model.encode(['What is photosynthesis?']); print(f'Embedding shape: {embeddings.shape}')"

# Test language model
python -c "from transformers import AutoTokenizer, AutoModelForCausalLM; tokenizer = AutoTokenizer.from_pretrained('models/language_model'); model = AutoModelForCausalLM.from_pretrained('models/language_model'); print('Language model loaded successfully')"
```

## Ready for Production Use?

**Current Capabilities**:
- [OK] Basic text embedding
- [OK] Simple conversation generation
- [OK] Model infrastructure ready

**Still Need**:
- [TODO] Educational domain knowledge
- [TODO] STEM-specific training data
- [TODO] Fine-tuned models
- [TODO] Production optimization

**Estimated Time to Production**: 6-8 weeks

---
**Congratulations! Phase 1 Complete!**
**See docs/TRAINING_ROADMAP.md for full roadmap**
'''
    
    with open("PHASE1_COMPLETE.md", "w", encoding="utf-8") as f:
        f.write(guide)
    
    print("[OK] Next steps guide created: PHASE1_COMPLETE.md")
    return True

def main():
    """Main Phase 1 setup function"""
    print_header("AI Teaching Assistant - Phase 1: Base Models Setup")
    
    print("This will download and setup base AI models for the teaching assistant")
    print("Estimated time: 30-60 minutes (depending on internet speed)")
    print("Disk space needed: ~2-3 GB")
    
    try:
        # Run all setup steps
        steps = [
            ("Check Requirements", check_requirements),
            ("Install Dependencies", install_ai_dependencies),
            ("Create Directories", create_directories),
            ("Download Embedding Model", download_embedding_model),
            ("Download Language Model", download_language_model),
            ("Create Configuration", create_model_config),
            ("Test Models", test_models),
            ("Create Next Steps Guide", create_next_steps_guide)
        ]
        
        for step_name, step_func in steps:
            print(f"\n[RUNNING] {step_name}")
            if not step_func():
                print(f"[FAILED] Failed at step: {step_name}")
                return False
        
        print_header("Phase 1 Setup Complete!")
        
        print("[OK] Base models downloaded and tested")
        print("[OK] Directory structure created")
        print("[OK] Configuration files ready")
        
        print("\nWhat you can do now:")
        print("  1. Test models: python -c \"from sentence_transformers import SentenceTransformer; print('Working!')\"")
        print("  2. Run demos: python examples/simple_cot_demo.py")
        print("  3. Start Phase 2: See PHASE1_COMPLETE.md")
        
        print("\nNext Steps:")
        print("  - Read: PHASE1_COMPLETE.md")
        print("  - Full roadmap: docs/TRAINING_ROADMAP.md")
        print("  - Start Phase 2: Data collection and processing")
        
        return True
        
    except KeyboardInterrupt:
        print("\n\n[WARNING] Setup interrupted by user")
        return False
    except Exception as e:
        print(f"\n\n[ERROR] Setup failed with error: {e}")
        import traceback
        traceback.print_exc()
        return False

if __name__ == "__main__":
    success = main()
    sys.exit(0 if success else 1)