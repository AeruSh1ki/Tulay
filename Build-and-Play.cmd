@echo off
setlocal EnableExtensions DisableDelayedExpansion
pushd "%~dp0" || exit /b 1
set "ROOT=%CD%"
set "EDITOR=%UNITY_EDITOR%"
if not exist "%ROOT%\Assets\Chapter1.unity" (
    echo Extract the entire ZIP before starting this launcher.
    goto failed
)
for /f "tokens=2" %%V in ('findstr /b "m_EditorVersion:" ProjectSettings\ProjectVersion.txt') do set "VER=%%V"
if not exist "%EDITOR%" set "EDITOR=%ProgramFiles%\Unity\Hub\Editor\%VER%\Editor\Unity.exe"
if not exist "%EDITOR%" (
    echo Unity %VER% was not found in Unity Hub's default location.
    echo Drag Unity.exe into this window, then press Enter.
    set /p "EDITOR=Unity editor path: "
)
set "EDITOR=%EDITOR:"=%"
if not exist "%EDITOR%" goto failed
echo Building Chapter 1. First import can take several minutes.
echo Log: "%ROOT%\Tulay-build.log"
start "" /wait "%EDITOR%" -batchmode -nographics -quit -projectPath "%ROOT%" -buildTarget Win64 -executeMethod TulayBuildWindows.Build -logFile "%ROOT%\Tulay-build.log"
if errorlevel 1 goto buildFailed
if not exist "Builds\Windows\Tulay.exe" goto buildFailed
if not exist "Builds\Windows\Tulay_Data\globalgamemanagers" goto buildFailed
start "" /D "%ROOT%\Builds\Windows" "%ROOT%\Builds\Windows\Tulay.exe"
popd
exit /b 0
:buildFailed
echo Build failed. Close this project in Unity and check Unity activation and Windows build support.
if exist "Tulay-build.log" start "" notepad.exe "%ROOT%\Tulay-build.log"
:failed
popd
pause
exit /b 1
