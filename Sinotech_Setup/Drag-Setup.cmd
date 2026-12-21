@echo off
if "%~1"=="" (
  echo Drop the extracted installation folder or Sinotech folder here.
  pause
  exit /b 1
)
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0New-SetupFiles.ps1" "%~1"
if errorlevel 1 (
  pause
  exit /b 1
)
echo Open Sinotech_Files.vdproj in VS 2022 and rebuild the project.
pause
