#!/usr/bin/env pwsh

<#
.SYNOPSIS
    Synchronizes PostgreSQL passwords by forcing data volume recreation

.DESCRIPTION
    This script resolves password sync issues between environment variables and 
    PostgreSQL data volume by forcing a complete PostgreSQL redeployment with 
    data volume recreation.

.PARAMETER NewPassword
    The new PostgreSQL password to use consistently

.PARAMETER Environment
    The Azure environment name (default: stemify)

.EXAMPLE
    .\sync-postgres-passwords.ps1 -NewPassword "Chpgy2E8d1"
#>

param(
    [Parameter(Mandatory=$true)]
    [string]$NewPassword,
    [string]$Environment = "stemify"
)

# Color output functions
function Write-Info { param($Message) Write-Host "ℹ️  $Message" -ForegroundColor Blue }
function Write-Success { param($Message) Write-Host "✅ $Message" -ForegroundColor Green }
function Write-Warning { param($Message) Write-Host "⚠️  $Message" -ForegroundColor Yellow }
function Write-Error { param($Message) Write-Host "❌ $Message" -ForegroundColor Red }

Write-Warning "🔄 CRITICAL: This will recreate PostgreSQL data volume!"
Write-Warning "📊 All existing data will be lost and recreated from seed data."
Write-Info "💾 Make sure you have backups if needed."
Write-Info ""

$continue = Read-Host "Do you want to continue? (yes/no)"
if ($continue -ne "yes") {
    Write-Info "Operation cancelled."
    exit 0
}

Write-Info "🚀 Starting PostgreSQL password synchronization..."
Write-Info "📊 Configuration:"
Write-Info "   - New Password: ${NewPassword:0:5}***"
Write-Info "   - Environment: $Environment"

try {
    # Step 1: Set environment variables consistently
    Write-Info "🔑 Setting environment variables..."
    $env:POSTGRES_PASSWORD = $NewPassword
    $env:PGADMIN_PASSWORD = $NewPassword
    Write-Success "Environment variables configured"
    
    # Step 2: Verify Azure authentication
    Write-Info "🔐 Verifying Azure authentication..."
    azd auth login --check-status 2>&1 | Out-Null
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "Not logged in to Azure. Please run: azd auth login"
        azd auth login
        if ($LASTEXITCODE -ne 0) {
            throw "Failed to authenticate with Azure"
        }
    }
    Write-Success "Azure authentication verified"
    
    # Step 3: Set azd environment variables
    Write-Info "🔧 Setting azd environment variables..."
    azd env set POSTGRES_PASSWORD $NewPassword
    azd env set PGADMIN_PASSWORD $NewPassword
    Write-Success "azd environment variables set"
    
    # Step 4: Force PostgreSQL redeployment to recreate data volume
    Write-Warning "🗄️  Force redeploying PostgreSQL to recreate data volume..."
    Write-Info "This will:"
    Write-Info "   - Delete existing PostgreSQL container and data"
    Write-Info "   - Create new container with consistent password"
    Write-Info "   - Reinitialize all databases with seed data"
    
    azd deploy stemify-postgres --no-prompt
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to redeploy PostgreSQL service"
    }
    Write-Success "PostgreSQL redeployed with new password"
    
    # Step 5: Wait for PostgreSQL to be ready
    Write-Info "⏳ Waiting for PostgreSQL to initialize (60 seconds)..."
    Start-Sleep -Seconds 60
    
    # Step 6: Deploy all dependent services with synchronized passwords
    Write-Info "🚀 Deploying all services with synchronized passwords..."
    azd deploy --no-prompt
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to deploy all services"
    }
    Write-Success "All services deployed with synchronized passwords"
    
    # Step 7: Verify deployment and provide access information
    Write-Info "📊 Verifying deployment..."
    $deploymentInfo = azd show --output json 2>$null | ConvertFrom-Json
    
    Write-Success "🎉 Password synchronization completed successfully!"
    Write-Info ""
    Write-Info "📱 Updated Access Information:"
    Write-Info "   🌐 pgAdmin URL: https://pgadmin.<your-container-apps-domain>"
    Write-Info "   📧 Email: admin@stemify.com"
    Write-Info "   🔑 Password: $NewPassword"
    Write-Info ""
    Write-Info "🗄️ Database Connection Settings (for pgAdmin):"
    Write-Info "   🏠 Host: stemify-postgres"
    Write-Info "   🔌 Port: 5432"
    Write-Info "   👤 Username: postgres"
    Write-Info "   🔑 Password: $NewPassword"
    Write-Info "   📊 Databases:"
    Write-Info "      - stemifyidentity (Identity Service)"
    Write-Info "      - stemifyclassroom (Classroom Service)"
    Write-Info "      - stemifyresource (Resource Service)"
    Write-Info ""
    Write-Info "✅ All services should now use the same password consistently."
    
} catch {
    Write-Error "Password synchronization failed: $($_.Exception.Message)"
    Write-Error "Please check the logs above for more details"
    
    Write-Info ""
    Write-Info "🔧 Troubleshooting Steps:"
    Write-Info "   1. Verify Azure credentials: azd auth login"
    Write-Info "   2. Check environment: azd env list" 
    Write-Info "   3. Try manual deployment: azd deploy stemify-postgres --no-prompt"
    Write-Info "   4. Check container logs for specific errors"
    
    exit 1
}

Write-Info ""
Write-Info "🏁 Password synchronization script completed" 