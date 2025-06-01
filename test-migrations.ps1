# Test Migrations Script
Write-Host "=== Testing Database Migrations ===" -ForegroundColor Yellow

# Set connection string for standalone PostgreSQL (port updated to new container)
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=56425;Database=STEMifyIdentity;Username=postgres;Password=admin"

# Navigate to Identity.Web project
Set-Location "src\Services\Identity\Identity.Web"

Write-Host "Applying migrations..." -ForegroundColor Green

# Apply migrations with explicit connection string
dotnet ef database update --connection "Host=localhost;Port=56425;Database=STEMifyIdentity;Username=postgres;Password=admin" --verbose

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Migrations applied successfully!" -ForegroundColor Green
    
    # List applied migrations
    Write-Host "Checking applied migrations..." -ForegroundColor Blue
    dotnet ef migrations list --connection "Host=localhost;Port=56425;Database=STEMifyIdentity;Username=postgres;Password=admin"
} else {
    Write-Host "❌ Migration failed!" -ForegroundColor Red
}

# Return to root directory
Set-Location "..\..\..\.."

Write-Host "=== Migration Test Complete ===" -ForegroundColor Yellow 