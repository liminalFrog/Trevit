@echo off
echo Building Trevit using the updated project file...

REM Backup the original project file
if exist Trevit.csproj (
    copy Trevit.csproj Trevit_Original.csproj
    echo Backed up original project file to Trevit_Original.csproj
)

REM Replace with the new project file
copy Trevit_New.csproj Trevit.csproj
echo Updated project file with Revit API references

REM Build the project
echo Building project...
dotnet build Trevit.csproj --configuration Release

if %ERRORLEVEL% EQU 0 (
    echo Build completed successfully!
    echo Output files are in bin\Release\
) else (
    echo Build failed. Please check the error messages above.
)

pause