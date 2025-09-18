@echo off
echo Installing Trevit Add-in for Revit 2026...

set REVIT_ADDINS_DIR=%ProgramData%\Autodesk\Revit\AddIns\2026
set TREVIT_DIR=%REVIT_ADDINS_DIR%\Trevit

REM Check if build output exists (try Release first, then Debug)
if exist "bin\Release\Trevit.dll" (
    set BUILD_DIR=bin\Release
    echo Using Release build...
) else if exist "bin\Debug\Trevit.dll" (
    set BUILD_DIR=bin\Debug
    echo Using Debug build...
) else (
    echo Error: Trevit.dll not found in bin\Release\ or bin\Debug\
    echo Please build the project first using build.bat
    pause
    exit /b 1
)

REM Create directories if they don't exist
if not exist "%REVIT_ADDINS_DIR%" (
    mkdir "%REVIT_ADDINS_DIR%"
)

if not exist "%TREVIT_DIR%" (
    mkdir "%TREVIT_DIR%"
)

REM Copy files
echo Copying Trevit.dll to %TREVIT_DIR%\
copy "%BUILD_DIR%\Trevit.dll" "%TREVIT_DIR%\"

echo Copying Trevit.addin to %REVIT_ADDINS_DIR%\
copy "Trevit.addin" "%REVIT_ADDINS_DIR%\"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo Installation completed successfully!
    echo Restart Revit to see the Trevit tab.
) else (
    echo.
    echo Installation failed. Please check permissions and try running as administrator.
)

pause