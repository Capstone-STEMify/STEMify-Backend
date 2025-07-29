#!/usr/bin/env python3
"""
Docker setup script for AI Teaching Assistant
Tự động setup Docker containers cho development
"""

import subprocess
import time
import sys
import json

def run_command(command, description, check_output=False):
    """Run command with error handling"""
    print(f"🔧 {description}...")
    try:
        if check_output:
            result = subprocess.run(command, shell=True, capture_output=True, text=True)
            if result.returncode == 0:
                print(f"[OK] {description} - Success")
                return result.stdout.strip()
            else:
                print(f"[ERROR] {description} - Failed")
                print(result.stderr)
                return None
        else:
            result = subprocess.run(command, shell=True)
            if result.returncode == 0:
                print(f"[OK] {description} - Success")
                return True
            else:
                print(f"[ERROR] {description} - Failed")
                return False
    except Exception as e:
        print(f"[ERROR] {description} - Exception: {e}")
        return False

def check_docker():
    """Check if Docker is available"""
    print("🐳 Checking Docker availability...")
    
    # Check Docker
    docker_version = run_command("docker --version", "Check Docker", check_output=True)
    if not docker_version:
        print("[ERROR] Docker is not installed or not running")
        return False
    
    # Check Docker Compose
    compose_version = run_command("docker-compose --version", "Check Docker Compose", check_output=True)
    if not compose_version:
        print("[ERROR] Docker Compose is not installed")
        return False
    
    print(f"[OK] Docker: {docker_version}")
    print(f"[OK] Docker Compose: {compose_version}")
    return True

def create_docker_network():
    """Create Docker network for services"""
    print("🌐 Setting up Docker network...")
    
    # Check if network exists
    existing_networks = run_command("docker network ls --format '{{.Name}}'", "List networks", check_output=True)
    if existing_networks and "stemify-network" in existing_networks:
        print("[OK] Network 'stemify-network' already exists")
        return True
    
    # Create network
    return run_command(
        "docker network create stemify-network",
        "Create stemify-network"
    )

def setup_postgresql():
    """Setup PostgreSQL container"""
    print("🗄️ Setting up PostgreSQL...")
    
    # Check if container exists
    existing_containers = run_command("docker ps -a --format '{{.Names}}'", "List containers", check_output=True)
    if existing_containers and "postgres-ai" in existing_containers:
        print("🔄 PostgreSQL container exists, restarting...")
        run_command("docker stop postgres-ai", "Stop existing PostgreSQL")
        run_command("docker rm postgres-ai", "Remove existing PostgreSQL")
    
    # Run PostgreSQL
    postgres_cmd = ("docker run -d "
                   "--name postgres-ai "
                   "--network stemify-network "
                   "-e POSTGRES_DB=ai_teaching_assistant "
                   "-e POSTGRES_USER=postgres "
                   "-e POSTGRES_PASSWORD=password123 "
                   "-p 5432:5432 "
                   "postgres:15")
    
    if run_command(postgres_cmd, "Start PostgreSQL container"):
        # Wait for PostgreSQL to be ready
        print("⏳ Waiting for PostgreSQL to be ready...")
        time.sleep(10)
        
        # Test connection
        test_cmd = "docker exec postgres-ai pg_isready -U postgres"
        for i in range(5):
            if run_command(test_cmd, f"Test PostgreSQL connection (attempt {i+1})"):
                return True
            time.sleep(2)
        
        print("[WARNING]️ PostgreSQL may not be fully ready, but container is running")
        return True
    
    return False

def setup_redis():
    """Setup Redis container"""
    print("🔴 Setting up Redis...")
    
    # Check if container exists
    existing_containers = run_command("docker ps -a --format '{{.Names}}'", "List containers", check_output=True)
    if existing_containers and "redis-ai" in existing_containers:
        print("🔄 Redis container exists, restarting...")
        run_command("docker stop redis-ai", "Stop existing Redis")
        run_command("docker rm redis-ai", "Remove existing Redis")
    
    # Run Redis
    redis_cmd = ("docker run -d "
                "--name redis-ai "
                "--network stemify-network "
                "-p 6379:6379 "
                "redis:7-alpine")
    
    if run_command(redis_cmd, "Start Redis container"):
        # Test connection
        time.sleep(3)
        test_cmd = "docker exec redis-ai redis-cli ping"
        return run_command(test_cmd, "Test Redis connection")
    
    return False

def setup_chroma():
    """Setup Chroma vector database container"""
    print("[BRAIN] Setting up Chroma Vector Database...")
    
    # Check if container exists
    existing_containers = run_command("docker ps -a --format '{{.Names}}'", "List containers", check_output=True)
    if existing_containers and "chroma-ai" in existing_containers:
        print("🔄 Chroma container exists, restarting...")
        run_command("docker stop chroma-ai", "Stop existing Chroma")
        run_command("docker rm chroma-ai", "Remove existing Chroma")
    
    # Run Chroma
    chroma_cmd = ("docker run -d "
                 "--name chroma-ai "
                 "--network stemify-network "
                 "-p 8000:8000 "
                 "chromadb/chroma:latest")
    
    if run_command(chroma_cmd, "Start Chroma container"):
        # Test connection
        time.sleep(5)
        test_cmd = "curl -s http://localhost:8000/api/v1/heartbeat"
        print("⏳ Testing Chroma connection...")
        for i in range(5):
            result = run_command(test_cmd, f"Test Chroma connection (attempt {i+1})", check_output=True)
            if result:
                return True
            time.sleep(2)
        
        print("[WARNING]️ Chroma may not be fully ready, but container is running")
        return True
    
    return False

def create_env_file():
    """Create .env file with configuration"""
    print("[MEMO] Creating .env configuration file...")
    
    env_content = '''# Database Configuration
DATABASE_URL=postgresql://postgres:password123@localhost:5432/ai_teaching_assistant
REDIS_URL=redis://localhost:6379

# Vector Database
CHROMA_HOST=localhost
CHROMA_PORT=8000

# AI Models
HUGGINGFACE_TOKEN=your_hf_token_here
MODEL_CACHE_DIR=./models

# STEMify Integration
STEMIFY_API_BASE_URL=http://localhost:8080
STEMIFY_API_KEY=your_api_key_here

# Security
JWT_SECRET_KEY=your_secret_key_here_change_in_production
JWT_ALGORITHM=HS256

# Application
APP_NAME=AI Teaching Assistant
APP_VERSION=1.0.0
DEBUG=true

# Logging
LOG_LEVEL=INFO
LOG_FILE=logs/app.log

# Performance
MAX_WORKERS=4
TIMEOUT=30
'''
    
    try:
        with open('.env', 'w') as f:
            f.write(env_content)
        print("[OK] .env file created successfully")
        return True
    except Exception as e:
        print(f"[ERROR] Failed to create .env file: {e}")
        return False

def show_container_status():
    """Show status of all containers"""
    print("[CHART] Container Status:")
    
    containers = ["postgres-ai", "redis-ai", "chroma-ai"]
    
    for container in containers:
        status_cmd = f"docker ps --filter name={container} --format \"table {{.Names}}\\t{{.Status}}\\t{{.Ports}}\""
        result = run_command(status_cmd, f"Check {container} status", check_output=True)
        if result:
            print(f"[OK] {container}: Running")
        else:
            print(f"[ERROR] {container}: Not running")

def create_test_script():
    """Create a test script to verify setup"""
    print("🧪 Creating connection test script...")
    
    test_script = '''#!/usr/bin/env python3
"""
Test script to verify Docker setup
"""

import psycopg2
import redis
import requests
import sys

def test_postgresql():
    """Test PostgreSQL connection"""
    try:
        conn = psycopg2.connect(
            host="localhost",
            port=5432,
            database="ai_teaching_assistant",
            user="postgres",
            password="password123"
        )
        cursor = conn.cursor()
        cursor.execute("SELECT version();")
        version = cursor.fetchone()
        print(f"[OK] PostgreSQL: {version[0][:50]}...")
        conn.close()
        return True
    except Exception as e:
        print(f"[ERROR] PostgreSQL connection failed: {e}")
        return False

def test_redis():
    """Test Redis connection"""
    try:
        r = redis.Redis(host='localhost', port=6379, decode_responses=True)
        r.ping()
        r.set('test_key', 'test_value')
        value = r.get('test_key')
        r.delete('test_key')
        print(f"[OK] Redis: Connected and tested (value: {value})")
        return True
    except Exception as e:
        print(f"[ERROR] Redis connection failed: {e}")
        return False

def test_chroma():
    """Test Chroma connection"""
    try:
        response = requests.get("http://localhost:8000/api/v1/heartbeat", timeout=5)
        if response.status_code == 200:
            print("[OK] Chroma: Connected and responding")
            return True
        else:
            print(f"[ERROR] Chroma: Bad response ({response.status_code})")
            return False
    except Exception as e:
        print(f"[ERROR] Chroma connection failed: {e}")
        return False

def main():
    """Run all tests"""
    print("🧪 Testing Docker Setup...")
    print("=" * 50)
    
    tests = [
        ("PostgreSQL", test_postgresql),
        ("Redis", test_redis),
        ("Chroma", test_chroma)
    ]
    
    results = []
    for name, test_func in tests:
        print(f"\\nTesting {name}...")
        result = test_func()
        results.append((name, result))
    
    print("\\n" + "=" * 50)
    print("[CHART] Test Results:")
    
    all_passed = True
    for name, result in results:
        status = "[OK] PASS" if result else "[ERROR] FAIL"
        print(f"  {name}: {status}")
        if not result:
            all_passed = False
    
    if all_passed:
        print("\\n🎉 All tests passed! Docker setup is working correctly.")
        print("\\n📋 Next steps:")
        print("  1. Run: python scripts/quick_demo.py")
        print("  2. Check: docs/QUICK_START_GUIDE.md")
        print("  3. Start development!")
    else:
        print("\\n[WARNING]️ Some tests failed. Check the error messages above.")
        print("\\n🔧 Troubleshooting:")
        print("  1. Wait a few minutes for containers to fully start")
        print("  2. Check container logs: docker logs <container-name>")
        print("  3. Restart containers: docker restart <container-name>")
    
    return all_passed

if __name__ == "__main__":
    main()
'''
    
    try:
        with open('test_docker_setup.py', 'w') as f:
            f.write(test_script)
        print("[OK] Test script created: test_docker_setup.py")
        return True
    except Exception as e:
        print(f"[ERROR] Failed to create test script: {e}")
        return False

def main():
    """Main setup function"""
    print("[ROCKET] AI Teaching Assistant - Docker Setup")
    print("=" * 50)
    
    try:
        # Check Docker
        if not check_docker():
            print("[ERROR] Docker setup failed. Please install Docker and Docker Compose.")
            return False
        
        # Create network
        if not create_docker_network():
            print("[ERROR] Failed to create Docker network")
            return False
        
        # Setup services
        services = [
            ("PostgreSQL", setup_postgresql),
            ("Redis", setup_redis),
            ("Chroma", setup_chroma)
        ]
        
        for name, setup_func in services:
            print(f"\\n🔧 Setting up {name}...")
            if not setup_func():
                print(f"[ERROR] Failed to setup {name}")
                return False
        
        # Create configuration
        create_env_file()
        
        # Show status
        print("\\n" + "=" * 50)
        show_container_status()
        
        # Create test script
        create_test_script()
        
        print("\\n🎉 Docker setup completed successfully!")
        print("\\n📋 Next steps:")
        print("  1. Test setup: python test_docker_setup.py")
        print("  2. Run demos: python scripts/quick_demo.py")
        print("  3. Check documentation: docs/QUICK_START_GUIDE.md")
        
        print("\\n🐳 Container URLs:")
        print("  - PostgreSQL: localhost:5432")
        print("  - Redis: localhost:6379")
        print("  - Chroma: http://localhost:8000")
        
        return True
        
    except KeyboardInterrupt:
        print("\\n\\n[WARNING]️ Setup interrupted by user")
        return False
    except Exception as e:
        print(f"\\n\\n[ERROR] Setup failed with error: {e}")
        import traceback
        traceback.print_exc()
        return False

if __name__ == "__main__":
    success = main()
    sys.exit(0 if success else 1)