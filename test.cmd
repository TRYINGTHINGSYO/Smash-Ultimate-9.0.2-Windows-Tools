@echo off
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
pushd "%~dp0" || exit /b 1
call build.cmd
if errorlevel 1 goto failed
"%CSC%" /nologo /target:exe /out:"build\LauncherTests.exe" "tests\LauncherTests.cs"
if errorlevel 1 goto failed
"build\LauncherTests.exe"
if errorlevel 1 goto failed
popd
exit /b 0
:failed
popd
exit /b 1
