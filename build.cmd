@echo off
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo C# compiler not found. Install the .NET Framework development tools.
  exit /b 1
)
pushd "%~dp0" || exit /b 1
if not exist "build" mkdir "build"
"%CSC%" /nologo /target:winexe /optimize+ /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /out:"build\Smash Ultimate Menu.exe" "src\SmashMenu.cs"
if errorlevel 1 goto failed
"%CSC%" /nologo /target:winexe /optimize+ /reference:System.Windows.Forms.dll /out:"build\Smooth Launch.exe" "src\SmoothLaunch.cs"
if errorlevel 1 goto failed
"%CSC%" /nologo /target:winexe /optimize+ /define:OFFLINE /reference:System.Windows.Forms.dll /out:"build\Play Smash Ultimate 9.0.2.exe" "src\NetworkLauncher.cs"
if errorlevel 1 goto failed
"%CSC%" /nologo /target:winexe /optimize+ /define:HOST /reference:System.Windows.Forms.dll /out:"build\Host Radmin Match.exe" "src\NetworkLauncher.cs"
if errorlevel 1 goto failed
"%CSC%" /nologo /target:winexe /optimize+ /define:JOIN /reference:System.Windows.Forms.dll /out:"build\Join Radmin Match.exe" "src\NetworkLauncher.cs"
if errorlevel 1 goto failed
echo Built launcher tools in build\. Game files are not included.
popd
exit /b 0
:failed
popd
exit /b 1
