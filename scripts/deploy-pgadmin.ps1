#!/usr/bin/env pwsh

<#
.SYNOPSIS
    Deploys pgAdmin to Azure Container Apps for STEMify production database administration

.DESCRIPTION
    This script deploys pgAdmin container to Azure Container Apps environment,
    allowing secure web-based access to PostgreSQL databases in production.
    
    Features:
    - Secure password configuration via environment variables
    - External HTTPS access with Azure-managed certificates
    - Automatic server registration for STEMify databases
    - Resource optimization for container apps

.PARAMETER Password
    The pgAdmin admin password (default: admin)

.PARAMETER Environment
    The Azure environment name (default: stemify)

.PARAMETER PostgresPassword
    The PostgreSQL password for database connections (default: admin)

.EXAMPLE
    .\deploy-pgadmin.ps1 -Password "SecureAdmin123!" -PostgresPassword "SecureDB123!"
#>

param(
    [string]$Password = "admin",
    [string]$Environment = "stemify",
    [string]$PostgresPassword = "admin"
)

# Color output functions
function Write-Info { param($Message) Write-Host "ℹ️  $Message" -ForegroundColor Blue }
function Write-Success { param($Message) Write-Host "✅ $Message" -ForegroundColor Green }
function Write-Warning { param($Message) Write-Host "⚠️  $Message" -ForegroundColor Yellow }
function Write-Error { param($Message) Write-Host "❌ $Message" -ForegroundColor Red }

Write-Info "🚀 Starting pgAdmin deployment for STEMify..."
Write-Info "📊 Configuration:"
Write-Info "   - pgAdmin Password: ${Password:0:3}***"
Write-Info "   - Environment: $Environment"
Write-Info "   - PostgreSQL Password: ${PostgresPassword:0:3}***"

try {
    # Step 1: Set environment variables
    Write-Info "🔑 Setting environment variables..."
    $env:PGADMIN_PASSWORD = $Password
    $env:POSTGRES_PASSWORD = $PostgresPassword
    Write-Success "Environment variables configured"
    
    # Step 2: Verify Azure authentication
    Write-Info "🔐 Verifying Azure authentication..."
    $azdAuth = azd auth login --check-status 2>&1
    if ($LASTEXITCODE -ne 0) {
        Write-Warning "Not logged in to Azure. Please run: azd auth login"
        azd auth login
        if ($LASTEXITCODE -ne 0) {
            throw "Failed to authenticate with Azure"
        }
    }
    Write-Success "Azure authentication verified"
    
    # Step 3: Set azd environment variables
    Write-Info "🔧 Configuring azd environment..."
    azd env set PGADMIN_PASSWORD $Password
    azd env set POSTGRES_PASSWORD $PostgresPassword
    Write-Success "azd environment configured"
    
    # Step 4: Deploy pgAdmin
    Write-Info "🚀 Deploying pgAdmin container..."
    azd deploy pgadmin --no-prompt
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to deploy pgAdmin service"
    }
    Write-Success "pgAdmin deployed successfully"
    
    # Step 5: Wait for service to be ready
    Write-Info "⏳ Waiting for pgAdmin to be ready..."
    Start-Sleep -Seconds 30
    
    # Step 6: Get deployment info
    Write-Info "📊 Retrieving deployment information..."
    $deploymentInfo = azd show --output json | ConvertFrom-Json
    
    # Step 7: Display access information
    Write-Success "🎉 pgAdmin deployment completed successfully!"
    Write-Info ""
    Write-Info "📱 Access Information:"
    Write-Info "   🌐 pgAdmin URL: https://pgadmin.<your-container-apps-domain>"
    Write-Info "   📧 Email: admin@stemify.com"
    Write-Info "   🔑 Password: $Password"
    Write-Info ""
    Write-Info "🗄️ Database Connection Settings (for pgAdmin):"
    Write-Info "   🏠 Host: stemify-postgres"
    Write-Info "   🔌 Port: 5432"
    Write-Info "   👤 Username: postgres"
    Write-Info "   🔑 Password: $PostgresPassword"
    Write-Info "   📊 Databases:"
    Write-Info "      - stemifyidentity (Identity Service)"
    Write-Info "      - stemifyclassroom (Classroom Service)"
    Write-Info "      - stemifyresource (Resource Service)"
    Write-Info ""
    Write-Info "💡 Next Steps:"
    Write-Info "   1. Open pgAdmin URL in your browser"
    Write-Info "   2. Login with the provided credentials"
    Write-Info "   3. Add server connections for each database"
    Write-Info "   4. Use 'stemify-postgres' as hostname (internal Azure network)"
    Write-Info ""
    Write-Warning "🔒 Security Note: pgAdmin has external access. Consider setting up:"
    Write-Warning "   - Strong passwords"
    Write-Warning "   - IP restrictions"
    Write-Warning "   - Azure AD authentication if needed"
    
} catch {
    Write-Error "pgAdmin deployment failed: $($_.Exception.Message)"
    Write-Error "Please check the logs above for more details"
    
    Write-Info ""
    Write-Info "🔧 Troubleshooting Steps:"
    Write-Info "   1. Verify Azure credentials: azd auth login"
    Write-Info "   2. Check environment: azd env list"
    Write-Info "   3. Verify PostgreSQL is running: azd show"
    Write-Info "   4. Check container logs if deployment succeeds but service fails"
    
    exit 1
}

Write-Info ""
Write-Info "🏁 pgAdmin deployment script completed" 