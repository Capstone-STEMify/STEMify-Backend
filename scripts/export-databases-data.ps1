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
    $dockerOutput = docker ps --filter "name=stemify-postgres" --format "{{.Ports}}" 2>&1
    if ($dockerOutput -match '127\.0\.0\.1:(\d+)->5432/tcp') {
        $Port = $matches[1]
        Write-Host "Found PostgreSQL on port: $Port" -ForegroundColor Green
    } else {
        Write-Host "Error: Could not detect PostgreSQL port. Please provide with -Port parameter" -ForegroundColor Red
        Write-Host "Run: docker ps --filter 'name=stemify-postgres' --format '{{.Ports}}'" -ForegroundColor Yellow
        exit 1
    }
}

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

# Set password as environment variable
$env:PGPASSWORD = $Password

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
        Write-Host "  Error: $result" -ForegroundColor Red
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
