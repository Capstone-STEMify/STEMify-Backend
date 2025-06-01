#!/usr/bin/env pwsh

<#
.SYNOPSIS
    STEMify Identity Service Runner
.DESCRIPTION
    Script to run Identity service in different modes: Aspire, Standalone, or Production
.PARAMETER Mode
    Running mode: aspire, standalone, production
.PARAMETER Action
    Action to perform: start, stop, restart, logs
.EXAMPLE
    .\run-identity.ps1 aspire start
    .\run-identity.ps1 standalone stop
    .\run-identity.ps1 production start
#>

param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("aspire", "standalone", "production")]
    [string]$Mode,
    
    [Parameter(Mandatory = $true)]
    [ValidateSet("start", "stop", "restart", "logs", "status")]
    [string]$Action
)

# Colors for output
$Green = "`e[32m"
$Yellow = "`e[33m"
$Red = "`e[31m"
$Blue = "`e[34m"
$Reset = "`e[0m"

function Write-ColorOutput {
    param([string]$Message, [string]$Color = $Reset)
    Write-Host "$Color$Message$Reset"
}

function Show-Banner {
    Write-ColorOutput @"
🔐 STEMify Identity Service Runner
===================================
Mode: $Mode
Action: $Action
"@ -Color $Blue
}

function Start-AspireMode {
    Write-ColorOutput "🚀 Starting Aspire Development Mode..." -Color $Green
    Write-ColorOutput "Features: Auto PostgreSQL, Service Discovery, Monitoring" -Color $Yellow
    
    Set-Location "src/Services/STEMify-Backend/STEMify-Backend.AppHost"
    
    Write-ColorOutput "Starting Aspire AppHost..." -Color $Green
    dotnet run
}

function Start-StandaloneMode {
    Write-ColorOutput "🔧 Starting Standalone Development Mode..." -Color $Green
    Write-ColorOutput "Features: Isolated Development, Direct DB Access" -Color $Yellow
    
    # Start PostgreSQL container
    Write-ColorOutput "Starting PostgreSQL container..." -Color $Green
    Set-Location "src/Services/Identity"
    docker-compose -f docker-compose.dev.yml up -d
    
    # Wait for PostgreSQL to be ready
    Write-ColorOutput "Waiting for PostgreSQL to be ready..." -Color $Yellow
    do {
        Start-Sleep -Seconds 2
        $ready = docker-compose -f docker-compose.dev.yml exec -T stemify-identity-postgres pg_isready -U postgres -d STEMifyIdentity
    } while ($LASTEXITCODE -ne 0)
    
    Write-ColorOutput "✅ PostgreSQL is ready!" -Color $Green
    
    # Start Identity service
    Write-ColorOutput "Starting Identity service..." -Color $Green
    Set-Location "Identity.Web"
    
    Write-ColorOutput @"
🌐 Access URLs:
- Identity Service: https://localhost:7001
- PostgreSQL: localhost:5432
- pgAdmin: http://localhost:8080 (admin@stemify.local / admin)
"@ -Color $Blue
    
    dotnet run
}

function Start-ProductionMode {
    Write-ColorOutput "🏭 Starting Production Mode..." -Color $Green
    Write-ColorOutput "Features: External Database, Environment Variables" -Color $Yellow
    
    # Check required environment variables
    $requiredVars = @("POSTGRES_CONNECTION_STRING", "OPENIDDICT_SIGNING_KEY", "OPENIDDICT_ENCRYPTION_KEY")
    $missingVars = @()
    
    foreach ($var in $requiredVars) {
        if (-not (Test-Path "env:$var")) {
            $missingVars += $var
        }
    }
    
    if ($missingVars.Count -gt 0) {
        Write-ColorOutput "❌ Missing required environment variables:" -Color $Red
        foreach ($var in $missingVars) {
            Write-ColorOutput "  - $var" -Color $Red
        }
        Write-ColorOutput @"

Set them like this:
`$env:POSTGRES_CONNECTION_STRING = "Host=your-db;Port=5432;Database=STEMifyIdentity;Username=user;Password=pass"
`$env:OPENIDDICT_SIGNING_KEY = "your-signing-key"
`$env:OPENIDDICT_ENCRYPTION_KEY = "your-encryption-key"
"@ -Color $Yellow
        exit 1
    }
    
    Set-Location "src/Services/Identity/Identity.Web"
    
    Write-ColorOutput "Starting Identity service in Production mode..." -Color $Green
    dotnet run --environment Production
}

function Stop-StandaloneMode {
    Write-ColorOutput "🛑 Stopping Standalone Mode..." -Color $Yellow
    
    Set-Location "src/Services/Identity"
    docker-compose -f docker-compose.dev.yml down
    
    Write-ColorOutput "✅ Standalone services stopped" -Color $Green
}

function Show-Logs {
    switch ($Mode) {
        "aspire" {
            Write-ColorOutput "📋 Aspire logs available in Aspire Dashboard: https://localhost:17001" -Color $Blue
        }
        "standalone" {
            Write-ColorOutput "📋 Showing PostgreSQL logs..." -Color $Blue
            Set-Location "src/Services/Identity"
            docker-compose -f docker-compose.dev.yml logs -f stemify-identity-postgres
        }
        "production" {
            Write-ColorOutput "📋 Production logs location: /app/logs/identity-*.txt" -Color $Blue
        }
    }
}

function Show-Status {
    switch ($Mode) {
        "aspire" {
            Write-ColorOutput "📊 Check Aspire Dashboard: https://localhost:17001" -Color $Blue
        }
        "standalone" {
            Set-Location "src/Services/Identity"
            Write-ColorOutput "📊 Standalone Services Status:" -Color $Blue
            docker-compose -f docker-compose.dev.yml ps
        }
        "production" {
            Write-ColorOutput "📊 Check application logs and health endpoints" -Color $Blue
        }
    }
}

# Main execution
Show-Banner

try {
    switch ($Action) {
        "start" {
            switch ($Mode) {
                "aspire" { Start-AspireMode }
                "standalone" { Start-StandaloneMode }
                "production" { Start-ProductionMode }
            }
        }
        "stop" {
            switch ($Mode) {
                "aspire" { Write-ColorOutput "Use Ctrl+C to stop Aspire" -Color $Yellow }
                "standalone" { Stop-StandaloneMode }
                "production" { Write-ColorOutput "Use Ctrl+C to stop Production service" -Color $Yellow }
            }
        }
        "restart" {
            if ($Mode -eq "standalone") {
                Stop-StandaloneMode
                Start-Sleep -Seconds 3
                Start-StandaloneMode
            } else {
                Write-ColorOutput "Restart: Stop and start again manually for $Mode mode" -Color $Yellow
            }
        }
        "logs" { Show-Logs }
        "status" { Show-Status }
    }
}
catch {
    Write-ColorOutput "❌ Error: $($_.Exception.Message)" -Color $Red
    exit 1
} 