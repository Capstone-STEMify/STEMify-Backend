# PostgreSQL Authentication in Azure CI/CD Deployments

## Learning Objectives
- Understand PostgreSQL authentication failures in containerized environments
- Learn how to debug environment variable propagation in Azure deployments
- Master PostgreSQL password synchronization across multiple services
- Understand container restart vs. data persistence patterns
- Learn systematic troubleshooting for authentication issues in microservices

## Code Context

This learning material covers the resolution of PostgreSQL authentication failures that occurred during Azure Container Apps deployment. The issue manifested as "password authentication failed for user 'postgres'" errors across multiple services after fixing the initial template processing problem.

## Detailed Explanation

### The Problem: PostgreSQL Authentication Cascade Failure

When deploying microservices with shared PostgreSQL instances, authentication failures can cascade across all dependent services. The specific error pattern was:

```
FATAL: password authentication failed for user "postgres"
DETAIL: Connection matched file "/var/lib/postgresql/data/pg_hba.conf" line 124: "host all all all scram-sha-256"
```

**Why this happens in container environments:**
- PostgreSQL data persists across container restarts
- Initial database setup uses one password
- Environment variable changes don't automatically update existing data
- Multiple services may have cached connection strings

### The Root Cause: Data Persistence vs Configuration Updates

**Problem Flow:**
1. **Initial Deployment**: PostgreSQL container creates data volume with initial password
2. **Configuration Change**: Environment variable `POSTGRES_PASSWORD` updated
3. **Container Restart**: New container uses new environment variable
4. **Data Persistence**: Existing data volume still has old password hash
5. **Authentication Failure**: New password doesn't match stored hash

### The Solution: Synchronized Redeployment Strategy

**Step 1: PostgreSQL-First Redeployment**
```powershell
# Force PostgreSQL redeployment to reset data
$env:POSTGRES_PASSWORD="admin"
azd deploy stemify-postgres --no-prompt

# Then redeploy all dependent services
azd deploy --no-prompt
```

## Key Takeaways

- **Container data persistence** can cause authentication mismatches after password changes
- **Deployment order matters** - database services should be deployed before dependent applications
- **Environment variable consistency** across all services is critical for authentication success
- **Redeployment strategy** should consider service dependencies and data persistence
- **Health checks** are essential for verifying authentication success

## Code Example

```powershell
# Complete PostgreSQL Authentication Fix Workflow
function Fix-PostgreSQLAuthentication {
    param(
        [string]$Password = "admin",
        [string]$Environment = "stemify"
    )
    
    Write-Host "🔧 Fixing PostgreSQL Authentication Issues..." -ForegroundColor Green
    
    # Step 1: Set environment variable consistently
    $env:POSTGRES_PASSWORD = $Password
    Write-Host "✅ Environment variable set: POSTGRES_PASSWORD" -ForegroundColor Green
    
    # Step 2: Deploy PostgreSQL first to reset data
    Write-Host "🗄️ Redeploying PostgreSQL to reset authentication..." -ForegroundColor Yellow
    azd deploy stemify-postgres --no-prompt
    
    # Step 3: Deploy all services to synchronize passwords
    Write-Host "🚀 Deploying all services with synchronized passwords..." -ForegroundColor Yellow  
    azd deploy --no-prompt
    
    Write-Host "✅ PostgreSQL authentication fix completed!" -ForegroundColor Green
}

# Usage
Fix-PostgreSQLAuthentication -Password "admin" -Environment "stemify"
``` 