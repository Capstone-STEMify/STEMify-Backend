#!/usr/bin/env python3
"""
Minimal setup for AI Teaching Assistant (without heavy dependencies)
"""

import os
import sys
import json
from pathlib import Path

def print_header(title):
    print("\n" + "="*50)
    print(f"[SETUP] {title}")
    print("="*50)

def print_step(step, description):
    print(f"\n[Step {step}] {description}")
    print("-" * 30)

def create_directories():
    """Create necessary directories"""
    print_step(1, "Creating Directory Structure")
    
    directories = [
        "models",
        "data", 
        "logs",
        "cache"
    ]
    
    for directory in directories:
        Path(directory).mkdir(parents=True, exist_ok=True)
        print(f"[OK] Created directory: {directory}")
    
    return True

def create_mock_models():
    """Create mock model files for testing"""
    print_step(2, "Creating Mock Models")
    
    # Mock embedding model
    mock_embedding = {
        "model_type": "sentence_transformer",
        "model_name": "all-MiniLM-L6-v2",
        "dimension": 384,
        "status": "mock"
    }
    
    with open("models/embedding_model.json", "w", encoding="utf-8") as f:
        json.dump(mock_embedding, f, indent=2)
    
    print("[OK] Created mock embedding model")
    
    # Mock language model
    mock_language = {
        "model_type": "causal_lm",
        "model_name": "DialoGPT-small", 
        "max_length": 512,
        "status": "mock"
    }
    
    with open("models/language_model.json", "w", encoding="utf-8") as f:
        json.dump(mock_language, f, indent=2)
    
    print("[OK] Created mock language model")
    
    return True

def create_model_config():
    """Create model configuration"""
    print_step(3, "Creating Model Configuration")
    
    config = {
        "models": {
            "embedding": {
                "name": "all-MiniLM-L6-v2",
                "path": "models/embedding_model.json",
                "type": "mock_sentence_transformer",
                "dimension": 384
            },
            "language": {
                "name": "DialoGPT-small",
                "path": "models/language_model.json",
                "type": "mock_causal_lm",
                "max_length": 512
            }
        },
        "settings": {
            "device": "cpu",
            "batch_size": 4,
            "mode": "mock"
        }
    }
    
    with open("models/model_config.json", "w", encoding="utf-8") as f:
        json.dump(config, f, indent=2)
    
    print("[OK] Model configuration created")
    return True

def create_mock_model_manager():
    """Create mock model manager for testing"""
    print_step(4, "Creating Mock Model Manager")
    
    mock_manager = '''
"""
Mock Model Manager for testing without heavy dependencies
"""

import json
import numpy as np
from typing import List, Dict, Any

class MockSentenceTransformer:
    """Mock sentence transformer for testing"""
    
    def __init__(self, model_path: str):
        self.model_path = model_path
        self.dimension = 384
        
        # Load mock config
        with open(model_path, 'r') as f:
            self.config = json.load(f)
    
    def encode(self, texts: List[str]) -> np.ndarray:
        """Mock encoding - returns random embeddings"""
        if isinstance(texts, str):
            texts = [texts]
        
        # Return random embeddings for testing
        embeddings = np.random.rand(len(texts), self.dimension)
        return embeddings
    
    def save(self, path: str):
        """Mock save method"""
        print(f"Mock: Saving model to {path}")

class MockLanguageModel:
    """Mock language model for testing"""
    
    def __init__(self, model_path: str):
        self.model_path = model_path
        
        # Load mock config
        with open(model_path, 'r') as f:
            self.config = json.load(f)
    
    def generate(self, prompt: str, max_length: int = 100) -> str:
        """Mock text generation"""
        responses = [
            f"This is a mock response to: {prompt[:50]}...",
            f"Mock educational answer about the topic in: {prompt[:30]}...",
            f"Generated mock explanation for: {prompt[:40]}..."
        ]
        
        import random
        return random.choice(responses)

class MockModelManager:
    """Mock model manager for testing"""
    
    def __init__(self):
        self.embedding_model = MockSentenceTransformer("models/embedding_model.json")
        self.language_model = MockLanguageModel("models/language_model.json")
    
    async def generate_embeddings(self, texts: List[str]) -> np.ndarray:
        """Generate mock embeddings"""
        return self.embedding_model.encode(texts)
    
    async def generate_response(self, prompt: str, **kwargs) -> Dict[str, Any]:
        """Generate mock response"""
        response = self.language_model.generate(prompt)
        
        return {
            "content": response,
            "confidence": 0.8,
            "model": "mock",
            "tokens": len(response.split())
        }
    
    def get_model_info(self) -> Dict[str, Any]:
        """Get model information"""
        return {
            "embedding_model": self.embedding_model.config,
            "language_model": self.language_model.config,
            "status": "mock_ready"
        }

# Test the mock models
if __name__ == "__main__":
    print("Testing Mock Model Manager...")
    
    manager = MockModelManager()
    
    # Test embeddings
    texts = ["What is photosynthesis?", "Explain gravity"]
    embeddings = manager.embedding_model.encode(texts)
    print(f"Mock embeddings shape: {embeddings.shape}")
    
    # Test language model
    response = manager.language_model.generate("Explain photosynthesis")
    print(f"Mock response: {response}")
    
    print("Mock models working!")
'''
    
    with open("models/mock_model_manager.py", "w", encoding="utf-8") as f:
        f.write(mock_manager)
    
    print("[OK] Created mock model manager")
    return True

def test_mock_setup():
    """Test the mock setup"""
    print_step(5, "Testing Mock Setup")
    
    test_script = '''
import sys
import os
sys.path.append("models")

try:
    from mock_model_manager import MockModelManager
    
    # Test model manager
    manager = MockModelManager()
    
    # Test embeddings
    texts = ["What is photosynthesis?", "Explain Newton's laws"]
    embeddings = manager.embedding_model.encode(texts)
    print(f"[OK] Mock embeddings generated - shape: {embeddings.shape}")
    
    # Test language model
    response = manager.language_model.generate("What is photosynthesis?")
    print(f"[OK] Mock response generated: {response[:100]}...")
    
    # Test model info
    info = manager.get_model_info()
    print(f"[OK] Model info: {info['status']}")
    
    print("[SUCCESS] All mock tests passed!")
    
except Exception as e:
    print(f"[ERROR] Mock test failed: {e}")
    import traceback
    traceback.print_exc()
    sys.exit(1)
'''
    
    with open("temp_test_mock.py", "w", encoding="utf-8") as f:
        f.write(test_script)
    
    # Run test
    import subprocess
    result = subprocess.run([sys.executable, "temp_test_mock.py"], 
                          capture_output=True, text=True)
    
    if result.returncode == 0:
        print("[OK] Mock setup test passed")
        print(result.stdout)
    else:
        print("[ERROR] Mock setup test failed")
        print(result.stderr)
    
    # Cleanup
    if os.path.exists("temp_test_mock.py"):
        os.remove("temp_test_mock.py")
    
    return result.returncode == 0

def create_demo_script():
    """Create demo script using mock models"""
    print_step(6, "Creating Demo Script")
    
    demo_script = '''
#!/usr/bin/env python3
"""
Demo script using mock models
"""

import sys
import os
sys.path.append("models")

from mock_model_manager import MockModelManager

async def demo_chain_of_thought():
    """Demo Chain of Thought with mock models"""
    print("=== Chain of Thought Demo (Mock) ===")
    
    manager = MockModelManager()
    
    # Demo question
    question = "What is 15 + 23?"
    
    print(f"Question: {question}")
    print("\\nGenerating step-by-step reasoning...")
    
    # Mock CoT steps
    steps = [
        "Step 1: I need to add 15 and 23",
        "Step 2: 15 + 23 = 38", 
        "Step 3: The answer is 38"
    ]
    
    for i, step in enumerate(steps, 1):
        print(f"{i}. {step}")
    
    # Generate mock response
    response = await manager.generate_response(
        f"Solve step by step: {question}"
    )
    
    print(f"\\nMock AI Response: {response['content']}")
    print(f"Confidence: {response['confidence']}")
    
    return True

async def demo_rag_pipeline():
    """Demo RAG pipeline with mock models"""
    print("\\n=== RAG Pipeline Demo (Mock) ===")
    
    manager = MockModelManager()
    
    # Mock documents
    documents = [
        "Photosynthesis is the process by which plants make food using sunlight.",
        "Newton's first law states that objects at rest stay at rest.",
        "The water cycle involves evaporation, condensation, and precipitation."
    ]
    
    print("Mock Knowledge Base:")
    for i, doc in enumerate(documents, 1):
        print(f"{i}. {doc}")
    
    # Mock query
    query = "How do plants make food?"
    print(f"\\nQuery: {query}")
    
    # Generate embeddings for documents and query
    doc_embeddings = await manager.generate_embeddings(documents)
    query_embedding = await manager.generate_embeddings([query])
    
    print(f"Document embeddings shape: {doc_embeddings.shape}")
    print(f"Query embedding shape: {query_embedding.shape}")
    
    # Mock retrieval (just return first document)
    retrieved_doc = documents[0]
    print(f"Retrieved document: {retrieved_doc}")
    
    # Generate response
    prompt = f"Based on this context: {retrieved_doc}\\n\\nAnswer: {query}"
    response = await manager.generate_response(prompt)
    
    print(f"\\nRAG Response: {response['content']}")
    
    return True

async def main():
    """Run all demos"""
    print("AI Teaching Assistant - Mock Demo")
    print("This demo uses mock models to show system capabilities")
    
    try:
        await demo_chain_of_thought()
        await demo_rag_pipeline()
        
        print("\\n" + "="*50)
        print("[SUCCESS] Mock demo completed!")
        print("\\nNext steps:")
        print("1. Fix dependencies: python scripts/fix_dependencies.py")
        print("2. Install real models: python scripts/start_training_phase1_simple.py")
        print("3. Run full system tests")
        
    except Exception as e:
        print(f"\\n[ERROR] Demo failed: {e}")
        import traceback
        traceback.print_exc()

if __name__ == "__main__":
    import asyncio
    asyncio.run(main())
'''
    
    with open("demo_mock.py", "w", encoding="utf-8") as f:
        f.write(demo_script)
    
    print("[OK] Created demo script: demo_mock.py")
    return True

def create_next_steps():
    """Create next steps guide"""
    print_step(7, "Creating Next Steps Guide")
    
    guide = '''# Minimal Setup Complete

## What You Have Now

1. **Directory Structure**: models/, data/, logs/, cache/
2. **Mock Models**: Fake AI models for testing system architecture
3. **Model Configuration**: JSON configs for model management
4. **Demo Script**: demo_mock.py to test system flow

## Test Current Setup

```bash
# Run mock demo
python demo_mock.py

# Test mock models directly
python models/mock_model_manager.py
```

## Fix Dependencies (Recommended)

```bash
# Fix NumPy compatibility issues
python scripts/fix_dependencies.py

# Then install real models
python scripts/start_training_phase1_simple.py
```

## Alternative: Manual Fix

```bash
# Downgrade NumPy
pip uninstall numpy
pip install "numpy<2.0"

# Reinstall AI packages
pip install torch transformers sentence-transformers --no-deps
```

## Current Status

- [OK] Basic system architecture working
- [OK] Mock models for testing
- [OK] Directory structure ready
- [TODO] Real AI models (after fixing dependencies)
- [TODO] Educational data collection
- [TODO] Fine-tuning and optimization

## Next Phase

Once dependencies are fixed:
1. Download real AI models
2. Collect educational data
3. Train domain-specific models
4. Deploy production system

---
**Mock setup complete! Fix dependencies to continue with real models.**
'''
    
    with open("MINIMAL_SETUP_COMPLETE.md", "w", encoding="utf-8") as f:
        f.write(guide)
    
    print("[OK] Created guide: MINIMAL_SETUP_COMPLETE.md")
    return True

def main():
    """Main minimal setup function"""
    print_header("AI Teaching Assistant - Minimal Setup")
    
    print("This creates a minimal setup with mock models for testing")
    print("Use this if you're having dependency issues")
    
    try:
        steps = [
            ("Create Directories", create_directories),
            ("Create Mock Models", create_mock_models),
            ("Create Configuration", create_model_config),
            ("Create Mock Manager", create_mock_model_manager),
            ("Test Mock Setup", test_mock_setup),
            ("Create Demo Script", create_demo_script),
            ("Create Next Steps", create_next_steps)
        ]
        
        for step_name, step_func in steps:
            print(f"\\n[RUNNING] {step_name}")
            if not step_func():
                print(f"[FAILED] {step_name}")
                return False
        
        print_header("Minimal Setup Complete!")
        
        print("[OK] Mock system ready for testing")
        print("[OK] Directory structure created")
        print("[OK] Demo script available")
        
        print("\\nWhat you can do now:")
        print("  1. Test mock system: python demo_mock.py")
        print("  2. Fix dependencies: python scripts/fix_dependencies.py")
        print("  3. Install real models: python scripts/start_training_phase1_simple.py")
        
        print("\\nNext Steps:")
        print("  - Read: MINIMAL_SETUP_COMPLETE.md")
        print("  - Fix dependencies to use real AI models")
        print("  - Continue with Phase 2: Data collection")
        
        return True
        
    except Exception as e:
        print(f"\\n[ERROR] Setup failed: {e}")
        import traceback
        traceback.print_exc()
        return False

if __name__ == "__main__":
    success = main()
    sys.exit(0 if success else 1)