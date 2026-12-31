@echo off
cd /d "%~dp0"
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
"%CSC%" /nologo /target:winexe /out:MokalaqeobisTesti.exe /resource:index.html,app.html app.cs
if errorlevel 1 (
  echo BUILD FAILED
  pause
  exit /b 1
)
start "" MokalaqeobisTesti.exe
echo OK
pause
