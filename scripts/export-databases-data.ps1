# Export Data-Only Script for All Databases
# Usage: .\export-databases-data-only.ps1

param(
    [Parameter(Mandatory=$false)]
    [string]$OutputPath = ".\exports",
    
    [Parameter(Mandatory=$false)]
    [int]$Port = 0,  # 0 means auto-detect
    
    [Parameter(Mandatory=$false)]
    [string]$Password = ""
)

# Get PostgreSQL password from user secrets if not provided
if ([string]::IsNullOrEmpty($Password)) {
    Write-Host "Getting PostgreSQL password from user secrets..." -ForegroundColor Yellow
    $secretsOutput = dotnet user-secrets list --project "src/Services/STEMify-Backend/STEMify-Backend.AppHost" 2>&1
    $passwordLine = $secretsOutput | Select-String "stemify-postgres-password"
    if ($passwordLine) {
        $Password = ($passwordLine -split " = ")[1]
        Write-Host "Password retrieved from user secrets" -ForegroundColor Green
    } else {
        Write-Host "Error: Could not find password in user secrets" -ForegroundColor Red
        Write-Host "Please provide password with -Password parameter" -ForegroundColor Yellow
        exit 1
    }
}

# Auto-detect port if not provided
if ($Port -eq 0) {
    Write-Host "Detecting PostgreSQL port..." -ForegroundColor Yellow
    
    # Try multiple container name patterns
    $containerPatterns = @("stemify-postgres", "stemify-postgres-local", "postgres")
    $foundPort = $null
    $foundContainer = $null
    
    foreach ($pattern in $containerPatterns) {
        Write-Host "  Checking container pattern: $pattern" -ForegroundColor Gray
        $dockerOutput = docker ps --filter "name=$pattern" --format "{{.Names}}|{{.Ports}}" 2>&1
        
        if ($dockerOutput) {
            $lines = $dockerOutput -split "`n" | Where-Object { $_ -match "postgres" }
            foreach ($line in $lines) {
                # Try multiple port mapping formats:
                # 127.0.0.1:5433->5432/tcp
                # 0.0.0.0:5433->5432/tcp
                # ::1:5433->5432/tcp
                # 5433->5432/tcp
                if ($line -match '(?:127\.0\.0\.1|0\.0\.0\.0|::1|)(?::|)(\d+)->5432/tcp') {
                    $foundPort = $matches[1]
                    if ($line -match '^([^|]+)\|') {
                        $foundContainer = $matches[1]
                    }
                    Write-Host "  [OK] Found PostgreSQL container: $foundContainer on port: $foundPort" -ForegroundColor Green
                    break
                }
            }
            if ($foundPort) { break }
        }
    }
    
    if ($foundPort) {
        $Port = [int]$foundPort
        Write-Host "Using port: $Port" -ForegroundColor Green
    } else {
        Write-Host "Error: Could not detect PostgreSQL port automatically" -ForegroundColor Red
        Write-Host "Available PostgreSQL containers:" -ForegroundColor Yellow
        docker ps --filter "name=postgres" --format "  {{.Names}} - {{.Ports}}" 2>&1
        Write-Host "`nPlease provide port with -Port parameter" -ForegroundColor Yellow
        Write-Host "Example: .\export-databases-data.ps1 -Port 5433 -Password 'your-password'" -ForegroundColor Yellow
        exit 1
    }
}

# Test connection before exporting
Write-Host "`nTesting PostgreSQL connection..." -ForegroundColor Yellow
$env:PGPASSWORD = $Password
$testResult = psql -h localhost -p $Port -U postgres -d postgres -c "SELECT version();" 2>&1
if ($LASTEXITCODE -eq 0) {
    Write-Host "  [OK] Connection successful!" -ForegroundColor Green
    $version = ($testResult | Select-String "PostgreSQL").ToString()
    if ($version) {
        Write-Host "  $version" -ForegroundColor Gray
    }
} else {
    Write-Host "  [FAIL] Connection failed!" -ForegroundColor Red
    Write-Host "  Error: $testResult" -ForegroundColor Red
    Write-Host "`nPlease verify:" -ForegroundColor Yellow
    Write-Host "  - Port: $Port (check with: docker ps --filter 'name=postgres')" -ForegroundColor Yellow
    Write-Host "  - Password is correct" -ForegroundColor Yellow
    Write-Host "  - PostgreSQL container is running" -ForegroundColor Yellow
    Remove-Item Env:\PGPASSWORD -ErrorAction SilentlyContinue
    exit 1
}
Write-Host ""

# Create output directory if it doesn't exist
if (-not (Test-Path $OutputPath)) {
    New-Item -ItemType Directory -Path $OutputPath -Force | Out-Null
    Write-Host "Created output directory: $OutputPath" -ForegroundColor Green
}

# List of all databases to export
$databases = @(
    "stemifyidentity",
    "stemifyclassroom",
    "stemifyresource",
    "stemifynotification",
    "stemifyproduct",
    "stemifyorder",
    "stemifypayment",
    "stemifycart",
    "stemifyhangfire",
    "stemifyaimemory"
)

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "Exporting Data-Only for All Databases" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Host: localhost" -ForegroundColor White
Write-Host "Port: $Port" -ForegroundColor White
Write-Host "Output Path: $OutputPath" -ForegroundColor White
Write-Host "Databases: $($databases.Count)" -ForegroundColor White
Write-Host "========================================`n" -ForegroundColor Cyan

# Password already set in environment variable from connection test

$successCount = 0
$failedCount = 0
$failedDatabases = @()

foreach ($db in $databases) {
    $timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
    $backupFileName = "${db}_data_${timestamp}.sql"
    $backupPath = Join-Path $OutputPath $backupFileName
    
    Write-Host "[$($databases.IndexOf($db) + 1)/$($databases.Count)] Exporting data from: $db" -ForegroundColor Yellow
    
    # Export data-only (no schema)
    # Options:
    # --data-only: Only export data, not schema
    # --inserts: Use INSERT statements instead of COPY (more portable)
    # --column-inserts: Include column names in INSERT statements
    # --no-owner: Don't output commands to set ownership
    # --no-privileges: Don't output commands to set privileges
    $result = pg_dump `
        -h localhost `
        -p $Port `
        -U postgres `
        -d $db `
        --data-only `
        --inserts `
        --column-inserts `
        --no-owner `
        --no-privileges `
        -f $backupPath `
        2>&1
    
    if ($LASTEXITCODE -eq 0) {
        $fileSize = (Get-Item $backupPath).Length / 1KB
        $fileSizeFormatted = [math]::Round($fileSize, 2)
        Write-Host "  [OK] Success: $backupFileName ($fileSizeFormatted KB)" -ForegroundColor Green
        $successCount++
    } else {
        Write-Host "  [FAIL] Failed: $db" -ForegroundColor Red
        Write-Host "  Error details:" -ForegroundColor Red
        $result | ForEach-Object { Write-Host "    $_" -ForegroundColor Red }
        
        # Additional debug info for authentication errors
        if ($result -match "password authentication failed" -or $result -match "FATAL") {
            Write-Host "  [DEBUG] Connection info:" -ForegroundColor Yellow
            Write-Host "    Host: localhost" -ForegroundColor Yellow
            Write-Host "    Port: $Port" -ForegroundColor Yellow
            Write-Host "    User: postgres" -ForegroundColor Yellow
            Write-Host "    Database: $db" -ForegroundColor Yellow
        }
        
        $failedCount++
        $failedDatabases += $db
    }
}

# Clear password from environment
Remove-Item Env:\PGPASSWORD

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "Export Summary" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Total Databases: $($databases.Count)" -ForegroundColor White
Write-Host "Successful: $successCount" -ForegroundColor Green
Write-Host "Failed: $failedCount" -ForegroundColor $(if ($failedCount -gt 0) { "Red" } else { "Green" })

if ($failedDatabases.Count -gt 0) {
    Write-Host "`nFailed Databases:" -ForegroundColor Red
    foreach ($db in $failedDatabases) {
        Write-Host "  - $db" -ForegroundColor Red
    }
}

Write-Host "`nOutput Location: $OutputPath" -ForegroundColor Cyan
Write-Host "========================================`n" -ForegroundColor Cyan

if ($failedCount -eq 0) {
    Write-Host "All databases exported successfully! [OK]" -ForegroundColor Green
} else {
    Write-Host "Some databases failed to export. Please check errors above." -ForegroundColor Yellow
    exit 1
}

# DROP DB PRODUCTION
# DO $$
# DECLARE
#     r RECORD;
# BEGIN
#     FOR r IN (
#         SELECT tablename
#         FROM pg_tables
#         WHERE schemaname = 'public'
#     )
#     LOOP
#         EXECUTE 'TRUNCATE TABLE public.' || quote_ident(r.tablename) || ' CASCADE';
#     END LOOP;
# END $$;
