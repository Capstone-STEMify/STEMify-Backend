#!/usr/bin/env pwsh

<#
.SYNOPSIS
    Fixes PostgreSQL authentication issues in Azure Container Apps deployment

.DESCRIPTION
    This script resolves PostgreSQL "password authentication failed" errors by:
    1. Setting the correct environment variable
    2. Force redeploying PostgreSQL to reset data volume
    3. Redeploying all dependent services with synchronized passwords

.PARAMETER Password
    The PostgreSQL password to use (default: admin)

.PARAMETER Environment
    The Azure environment name (default: stemify)

.EXAMPLE
    .\fix-postgres-auth.ps1 -Password "admin"
#>

param(
    [string]$Password = "admin",
    [string]$Environment = "stemify"
)

# Color output functions
function Write-Info { param($Message) Write-Host "ℹ️  $Message" -ForegroundColor Blue }
function Write-Success { param($Message) Write-Host "✅ $Message" -ForegroundColor Green }
function Write-Warning { param($Message) Write-Host "⚠️  $Message" -ForegroundColor Yellow }
function Write-Error { param($Message) Write-Host "❌ $Message" -ForegroundColor Red }

Write-Info "🔧 Starting PostgreSQL Authentication Fix..."
Write-Info "📊 Configuration:"
Write-Info "   - Password: ${Password:0:3}***"
Write-Info "   - Environment: $Environment"

try {
    # Step 1: Set environment variable consistently
    Write-Info "🔑 Setting POSTGRES_PASSWORD environment variable..."
    $env:POSTGRES_PASSWORD = $Password
    Write-Success "Environment variable set successfully"
    
    # Step 2: Verify azd is logged in
    Write-Info "🔐 Checking Azure authentication..."
    $azdAuth = azd auth login --check-status 2>&1
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "Not logged in to Azure. Please run: azd auth login"
        azd auth login
        if ($LASTEXITCODE -ne 0) {
            throw "Failed to authenticate with Azure"
        }
    }
    Write-Success "Azure authentication verified"
    
    # Step 3: Set environment variable in azd as well
    Write-Info "🔧 Setting azd environment variable..."
    azd env set POSTGRES_PASSWORD $Password
    if ($LASTEXITCODE -eq 0) {
        Write-Success "azd environment variable set"
    } else {
        Write-Warning "Failed to set azd environment variable, but continuing..."
    }
    
    # Step 4: Force PostgreSQL redeployment first
    Write-Warning "🗄️  Force redeploying PostgreSQL to reset authentication data..."
    Write-Info "This will recreate the PostgreSQL container and data volume"
    
    azd deploy stemify-postgres --no-prompt
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to deploy PostgreSQL service"
    }
    Write-Success "PostgreSQL redeployed successfully"
    
    # Step 5: Wait for PostgreSQL to be ready
    Write-Info "⏳ Waiting for PostgreSQL to be ready..."
    Start-Sleep -Seconds 30
    
    # Step 6: Deploy all dependent services
    Write-Info "🚀 Deploying all services with synchronized passwords..."
    azd deploy --no-prompt
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to deploy all services"
    }
    Write-Success "All services deployed successfully"
    
    # Step 7: Verify deployment
    Write-Info "📊 Checking deployment status..."
    azd show --output table
    
    Write-Success "🎉 PostgreSQL authentication fix completed successfully!"
    Write-Info "🔗 Access your deployed services:"
    try {
        $deploymentInfo = azd show --output json | ConvertFrom-Json
        Write-Info "   Check deployment info with: azd show --output table"
    } catch {
        Write-Warning "Could not retrieve service endpoints, but deployment may still be successful"
    }
    
} catch {
    Write-Error "Fix failed: $($_.Exception.Message)"
    Write-Error "Please check the logs above for more details"
    exit 1
} 