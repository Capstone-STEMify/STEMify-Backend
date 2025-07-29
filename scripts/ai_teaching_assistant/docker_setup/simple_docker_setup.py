#!/usr/bin/env python3
"""
Simple Docker setup for AI Teaching Assistant (Windows compatible)
"""

import subprocess
import time
import sys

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
            if result.stderr:
                print(f"Error details: {result.stderr}")
            return False
    except Exception as e:
        print(f"[EXCEPTION] {e}")
        return False

def check_docker():
    """Check if Docker is available"""
    print("=== Checking Docker ===")
    
    if not run_command("docker --version", "Check Docker"):
        print("[FAIL] Docker is not installed or not running")
        print("Please install Docker Desktop and make sure it's running")
        return False
    
    if not run_command("docker-compose --version", "Check Docker Compose"):
        print("[FAIL] Docker Compose is not available")
        return False
    
    return True

def setup_network():
    """Create Docker network"""
    print("\n=== Setting up Network ===")
    
    # Check if network exists
    result = subprocess.run("docker network ls", shell=True, capture_output=True, text=True)
    if "stemify-network" in result.stdout:
        print("[OK] Network 'stemify-network' already exists")
        return True
    
    return run_command("docker network create stemify-network", "Create network")

def setup_postgresql():
    """Setup PostgreSQL container"""
    print("\n=== Setting up PostgreSQL ===")
    
    # Stop and remove existing container
    run_command("docker stop postgres-ai", "Stop existing PostgreSQL")
    run_command("docker rm postgres-ai", "Remove existing PostgreSQL")
    
    # Run PostgreSQL
    postgres_cmd = ("docker run -d --name postgres-ai --network stemify-network "
                   "-e POSTGRES_DB=ai_teaching_assistant "
                   "-e POSTGRES_USER=postgres "
                   "-e POSTGRES_PASSWORD=password123 "
                   "-p 5432:5432 postgres:15")
    
    if run_command(postgres_cmd, "Start PostgreSQL"):
        print("[INFO] Waiting for PostgreSQL to be ready...")
        time.sleep(10)
        
        # Test connection
        for i in range(5):
            if run_command("docker exec postgres-ai pg_isready -U postgres", f"Test PostgreSQL (attempt {i+1})"):
                return True
            time.sleep(2)
        
        print("[WARNING] PostgreSQL may not be fully ready")
        return True
    
    return False

def setup_redis():
    """Setup Redis container"""
    print("\n=== Setting up Redis ===")
    
    # Stop and remove existing container
    run_command("docker stop redis-ai", "Stop existing Redis")
    run_command("docker rm redis-ai", "Remove existing Redis")
    
    # Run Redis
    redis_cmd = "docker run -d --name redis-ai --network stemify-network -p 6379:6379 redis:7-alpine"
    
    if run_command(redis_cmd, "Start Redis"):
        time.sleep(3)
        return run_command("docker exec redis-ai redis-cli ping", "Test Redis")
    
    return False

def test_chroma_connection():
    """Test Chroma connection (Windows compatible)"""
    try:
        import urllib.request
        import urllib.error
        
        response = urllib.request.urlopen("http://localhost:8000/api/v1/heartbeat", timeout=5)
        if response.getcode() == 200:
            return True
    except:
        pass
    
    # Fallback to curl if available
    try:
        result = subprocess.run(["curl", "-s", "http://localhost:8000/api/v1/heartbeat"], 
                              capture_output=True, text=True, timeout=5)
        return result.returncode == 0
    except:
        pass
    
    return False

def setup_chroma():
    """Setup Chroma vector database"""
    print("\n=== Setting up Chroma ===")
    
    # Stop and remove existing container
    run_command("docker stop chroma-ai", "Stop existing Chroma")
    run_command("docker rm chroma-ai", "Remove existing Chroma")
    
    # Run Chroma
    chroma_cmd = "docker run -d --name chroma-ai --network stemify-network -p 8000:8000 chromadb/chroma:latest"
    
    if run_command(chroma_cmd, "Start Chroma"):
        print("[INFO] Waiting for Chroma to be ready...")
        time.sleep(5)
        
        # Test connection
        for i in range(3):
            if test_chroma_connection():
                print("[OK] Chroma is responding")
                return True
            print(f"[INFO] Chroma not ready yet, waiting... (attempt {i+1}/3)")
            time.sleep(3)
        
        print("[WARNING] Chroma may not be fully ready, but container is running")
        return True
    
    return

def check_container_status(container_name):
    """Check if a specific container is running"""
    try:
        # Check if container is running
        result = subprocess.run(["docker", "ps", "--filter", f"name={container_name}", "--quiet"], 
                              capture_output=True, text=True)
        if result.stdout.strip():
            return "running"
        
        # Check if container exists but stopped
        result = subprocess.run(["docker", "ps", "-a", "--filter", f"name={container_name}", "--quiet"], 
                              capture_output=True, text=True)
        if result.stdout.strip():
            return "stopped"
        
        return "not_found"
    except Exception as e:
        print(f"[ERROR] Failed to check {container_name}: {e}")
        return "error"

def check_containers():
    """Check container status"""
    print("\n=== Container Status ===")
    
    containers = ["postgres-ai", "redis-ai", "chroma-ai"]
    all_running = True
    
    for container in containers:
        status = check_container_status(container)
        
        if status == "running":
            print(f"[OK] {container}: Running")
        elif status == "stopped":
            print(f"[FAIL] {container}: Stopped")
            all_running = False
        elif status == "not_found":
            print(f"[FAIL] {container}: Not found")
            all_running = False
        else:
            print(f"[ERROR] {container}: Cannot check status")
            all_running = False
    
    return all_running

def create_env_file():
    """Create .env file"""
    print("\n=== Creating Configuration ===")
    
    env_content = """# Database Configuration
DATABASE_URL=postgresql://postgres:password123@localhost:5432/ai_teaching_assistant
REDIS_URL=redis://localhost:6379

# Vector Database
CHROMA_HOST=localhost
CHROMA_PORT=8000

# Application
APP_NAME=AI Teaching Assistant
DEBUG=true
LOG_LEVEL=INFO
"""
    
    try:
        with open(".env", "w", encoding="utf-8") as f:
            f.write(env_content)
        print("[OK] Created .env file")
        return True
    except Exception as e:
        print(f"[ERROR] Failed to create .env file: {e}")
        return False

def create_test_script():
    """Create simple test script"""
    print("\n=== Creating Test Script ===")
    
    test_script = """#!/usr/bin/env python3
import subprocess
import sys

def test_chroma_http():
    \"\"\"Test Chroma HTTP connection (Windows compatible)\"\"\"
    try:
        import urllib.request
        response = urllib.request.urlopen("http://localhost:8000/api/v1/heartbeat", timeout=5)
        return response.getcode() == 200
    except:
        # Fallback to curl
        try:
            result = subprocess.run(["curl", "-s", "http://localhost:8000/api/v1/heartbeat"], 
                                  capture_output=True, text=True, timeout=5)
            return result.returncode == 0
        except:
            return False

def test_container(container_name, test_command, description):
    print(f"Testing {description}...")
    try:
        if description == "Chroma":
            # Special handling for Chroma HTTP test
            if test_chroma_http():
                print(f"[OK] {description} is working")
                return True
            else:
                print(f"[FAIL] {description} test failed")
                return False
        else:
            # Regular docker exec tests
            if isinstance(test_command, str):
                result = subprocess.run(test_command, shell=True, capture_output=True, text=True)
            else:
                result = subprocess.run(test_command, capture_output=True, text=True)
            
            if result.returncode == 0:
                print(f"[OK] {description} is working")
                return True
            else:
                print(f"[FAIL] {description} test failed")
                if result.stderr:
                    print(f"Error: {result.stderr.strip()}")
                return False
    except Exception as e:
        print(f"[ERROR] {description} test error: {e}")
        return False

def main():
    print("=== Testing Docker Setup ===")
    
    tests = [
        ("postgres-ai", ["docker", "exec", "postgres-ai", "pg_isready", "-U", "postgres"], "PostgreSQL"),
        ("redis-ai", ["docker", "exec", "redis-ai", "redis-cli", "ping"], "Redis"),
        ("chroma-ai", None, "Chroma")  # Special case handled in test_container
    ]
    
    all_passed = True
    for container, command, description in tests:
        if not test_container(container, command, description):
            all_passed = False
    
    print("\\n" + "="*40)
    if all_passed:
        print("[SUCCESS] All services are working!")
        print("\\nNext steps:")
        print("1. Run: python scripts/ai_teaching_assistant/docker_setup/minimal_setup.py")
        print("2. Test: python demo_mock.py")
        print("3. Fix dependencies: python scripts/ai_teaching_assistant/docker_setup/fix_dependencies.py")
    else:
        print("[WARNING] Some services failed")
        print("Check container logs: docker logs <container-name>")
    
    return all_passed

if __name__ == "__main__":
    main()
"""
    
    try:
        with open("test_docker_simple.py", "w", encoding="utf-8") as f:
            f.write(test_script)
        print("[OK] Created test script: test_docker_simple.py")
        return True
    except Exception as e:
        print(f"[ERROR] Failed to create test script: {e}")
        return False

def show_troubleshooting():
    """Show troubleshooting information"""
    print("\n" + "=" * 50)
    print("TROUBLESHOOTING")
    print("=" * 50)
    print("\nIf containers are not working:")
    print("1. Check Docker Desktop is running")
    print("2. Check container logs:")
    print("   docker logs postgres-ai")
    print("   docker logs redis-ai") 
    print("   docker logs chroma-ai")
    print("\n3. Manual container check:")
    print("   docker ps                    # Running containers")
    print("   docker ps -a                 # All containers")
    print("\n4. Restart containers:")
    print("   docker restart postgres-ai redis-ai chroma-ai")
    print("\n5. Clean restart:")
    print("   docker stop postgres-ai redis-ai chroma-ai")
    print("   docker rm postgres-ai redis-ai chroma-ai")
    print("   python scripts/simple_docker_setup.py")

def main():
    """Main setup function"""
    print("AI Teaching Assistant - Simple Docker Setup")
    print("=" * 50)
    
    try:
        # Check Docker
        if not check_docker():
            return False
        
        # Setup network
        if not setup_network():
            print("[ERROR] Failed to setup network")
            return False
        
        # Setup services
        services = [
            ("PostgreSQL", setup_postgresql),
            ("Redis", setup_redis),
            ("Chroma", setup_chroma)
        ]
        
        failed_services = []
        for name, setup_func in services:
            print(f"\n[SETUP] {name}")
            if not setup_func():
                print(f"[ERROR] Failed to setup {name}")
                failed_services.append(name)
        
        # Check final status
        all_running = check_containers()
        
        # Create configuration
        create_env_file()
        create_test_script()
        
        print("\n" + "=" * 50)
        if all_running and not failed_services:
            print("[SUCCESS] Docker setup completed successfully!")
        else:
            print("[PARTIAL] Docker setup completed with some issues")
            if failed_services:
                print(f"Failed services: {', '.join(failed_services)}")
        
        print("\nContainer URLs:")
        print("- PostgreSQL: localhost:5432")
        print("- Redis: localhost:6379")
        print("- Chroma: http://localhost:8000")
        
        print("\nNext steps:")
        print("1. Test: python test_docker_simple.py")
        print("2. Setup AI: python scripts/ai_teaching_assistant/docker_setup/minimal_setup.py")
        print("3. Run demo: python demo_mock.py")
        
        if failed_services or not all_running:
            show_troubleshooting()
        
        return True
        
    except KeyboardInterrupt:
        print("\n[WARNING] Setup interrupted")
        show_troubleshooting()
        return False
    except Exception as e:
        print(f"\n[ERROR] Setup failed: {e}")
        show_troubleshooting()
        return False

if __name__ == "__main__":
    success = main()
    sys.exit(0 if success else 1)