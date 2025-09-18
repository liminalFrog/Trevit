# Build script for Trevit
Write-Host "Building Trevit using the updated project file..." -ForegroundColor Green

# Backup the original project file
if (Test-Path "Trevit.csproj") {
    Copy-Item "Trevit.csproj" "Trevit_Original.csproj" -Force
    Write-Host "Backed up original project file to Trevit_Original.csproj" -ForegroundColor Yellow
}

# Replace with the new project file
Copy-Item "Trevit_New.csproj" "Trevit.csproj" -Force
Write-Host "Updated project file with Revit API references" -ForegroundColor Green

# Build the project
Write-Host "Building project..." -ForegroundColor Green
& dotnet build Trevit.csproj --configuration Release

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build completed successfully!" -ForegroundColor Green
    Write-Host "Output files are in bin\Release\" -ForegroundColor Cyan
    
    # List the output files
    if (Test-Path "bin\Release") {
        Write-Host "`nOutput files:" -ForegroundColor Cyan
        Get-ChildItem "bin\Release" | ForEach-Object { Write-Host "  $($_.Name)" }
    }
} else {
    Write-Host "Build failed. Please check the error messages above." -ForegroundColor Red
}

Write-Host "`nPress any key to continue..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")