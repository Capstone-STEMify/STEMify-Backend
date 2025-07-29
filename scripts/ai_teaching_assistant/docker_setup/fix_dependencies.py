#!/usr/bin/env python3
"""
Fix NumPy compatibility issues for AI Teaching Assistant
"""

import subprocess
import sys
import os

def run_command(command, description):
    """Run command with error handling"""
    print(f"[RUNNING] {description}")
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

def fix_numpy_compatibility():
    """Fix NumPy compatibility issues"""
    print("=== Fixing NumPy Compatibility Issues ===")
    
    # Step 1: Uninstall problematic packages
    print("\n[STEP 1] Uninstalling problematic packages...")
    packages_to_remove = [
        "numpy",
        "tensorflow", 
        "transformers",
        "sentence-transformers",
        "torch",
        "torchvision",
        "torchaudio"
    ]
    
    for package in packages_to_remove:
        run_command(f"pip uninstall {package} -y", f"Uninstall {package}")
    
    # Step 2: Install compatible NumPy
    print("\n[STEP 2] Installing compatible NumPy...")
    run_command("pip install \"numpy<2.0\"", "Install NumPy 1.x")
    
    # Step 3: Install PyTorch (CPU version)
    print("\n[STEP 3] Installing PyTorch...")
    run_command(
        "pip install torch torchvision torchaudio --index-url https://download.pytorch.org/whl/cpu",
        "Install PyTorch CPU"
    )
    
    # Step 4: Install Transformers without dependencies
    print("\n[STEP 4] Installing Transformers...")
    run_command("pip install transformers --no-deps", "Install Transformers")
    
    # Step 5: Install sentence-transformers
    print("\n[STEP 5] Installing Sentence Transformers...")
    run_command("pip install sentence-transformers --no-deps", "Install Sentence Transformers")
    
    # Step 6: Install missing dependencies manually
    print("\n[STEP 6] Installing missing dependencies...")
    dependencies = [
        "tokenizers",
        "huggingface-hub",
        "safetensors",
        "regex",
        "requests",
        "tqdm",
        "packaging",
        "filelock",
        "pyyaml",
        "scikit-learn",
        "scipy",
        "pillow"
    ]
    
    for dep in dependencies:
        run_command(f"pip install {dep}", f"Install {dep}")
    
    return True

def test_installation():
    """Test if installation works"""
    print("\n=== Testing Installation ===")
    
    test_script = '''
import sys

def test_imports():
    try:
        import numpy
        print(f"[OK] NumPy {numpy.__version__}")
        
        import torch
        print(f"[OK] PyTorch {torch.__version__}")
        
        import transformers
        print(f"[OK] Transformers {transformers.__version__}")
        
        # Test sentence-transformers import
        try:
            import sentence_transformers
            print(f"[OK] Sentence Transformers {sentence_transformers.__version__}")
        except Exception as e:
            print(f"[WARNING] Sentence Transformers import issue: {e}")
            return False
        
        return True
        
    except Exception as e:
        print(f"[ERROR] Import failed: {e}")
        return False

if __name__ == "__main__":
    success = test_imports()
    sys.exit(0 if success else 1)
'''
    
    # Write and run test
    with open("temp_test_imports.py", "w", encoding="utf-8") as f:
        f.write(test_script)
    
    success = run_command("python temp_test_imports.py", "Test imports")
    
    # Cleanup
    if os.path.exists("temp_test_imports.py"):
        os.remove("temp_test_imports.py")
    
    return success

def create_requirements_fixed():
    """Create fixed requirements file"""
    print("\n[STEP 7] Creating fixed requirements...")
    
    requirements = '''# Fixed requirements for AI Teaching Assistant
# NumPy compatibility version
numpy<2.0

# PyTorch CPU version
torch
torchvision 
torchaudio

# Transformers and NLP
transformers
sentence-transformers
tokenizers
huggingface-hub
safetensors

# Scientific computing
scipy
scikit-learn

# Utilities
requests
tqdm
packaging
filelock
pyyaml
pillow
regex

# Optional for development
datasets
accelerate
'''
    
    with open("requirements_fixed.txt", "w", encoding="utf-8") as f:
        f.write(requirements)
    
    print("[OK] Created requirements_fixed.txt")
    return True

def main():
    """Main fix function"""
    print("AI Teaching Assistant - Dependency Fix Tool")
    print("This will fix NumPy compatibility issues")
    
    try:
        # Fix dependencies
        if not fix_numpy_compatibility():
            print("[FAILED] Dependency fix failed")
            return False
        
        # Test installation
        if not test_installation():
            print("[FAILED] Installation test failed")
            return False
        
        # Create fixed requirements
        create_requirements_fixed()
        
        print("\n" + "="*50)
        print("[SUCCESS] Dependencies fixed successfully!")
        print("\nNext steps:")
        print("1. Test: python scripts/quick_test.py")
        print("2. Run setup: python scripts/start_training_phase1_simple.py")
        print("3. If issues persist, use: pip install -r requirements_fixed.txt")
        
        return True
        
    except KeyboardInterrupt:
        print("\n[WARNING] Fix interrupted by user")
        return False
    except Exception as e:
        print(f"\n[ERROR] Fix failed: {e}")
        import traceback
        traceback.print_exc()
        return False

if __name__ == "__main__":
    success = main()
    sys.exit(0 if success else 1)