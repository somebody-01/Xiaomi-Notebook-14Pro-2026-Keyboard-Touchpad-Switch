@echo off
setlocal EnableExtensions DisableDelayedExpansion
rem Compile only. Do not launch the resulting program or install tools.
set "OUTDIR=%~dp0bin\x64\Release"
if not "%~1"=="" set "OUTDIR=%~f1"
pushd "%~dp0" || exit /b 1

set "CSC="
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if exist "%VSWHERE%" for /f "usebackq delims=" %%I in (`"%VSWHERE%" -latest -products * -find MSBuild\Current\Bin\Roslyn\csc.exe`) do set "CSC=%%I"
if not defined CSC if defined VSINSTALLDIR set "CSC=%VSINSTALLDIR%MSBuild\Current\Bin\Roslyn\csc.exe"
if not exist "%CSC%" (
  echo Visual Studio Roslyn csc.exe not found. No packages were installed.
  goto :fail
)

set "REF=%ProgramFiles(x86)%\Reference Assemblies\Microsoft\Framework\.NETFramework\v4.8"
if not exist "%REF%\mscorlib.dll" set "REF=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
if not exist "%REF%\mscorlib.dll" (
  echo .NET Framework assemblies not found.
  goto :fail
)
set "NAME="
for %%I in (*.csproj) do set "NAME=%%~nI"
if not defined NAME goto :fail
if not exist "%OUTDIR%\." mkdir "%OUTDIR%" || goto :fail

echo Compiler: "%CSC%"
echo References: "%REF%"
"%CSC%" /nologo /noconfig /nostdlib+ /target:winexe /platform:x64 /optimize+ /deterministic+ /langversion:8.0 /codepage:65001 ^
  "/reference:%REF%\mscorlib.dll" "/reference:%REF%\System.dll" "/reference:%REF%\System.Core.dll" ^
  "/reference:%REF%\System.Drawing.dll" "/reference:%REF%\System.Windows.Forms.dll" ^
  "/reference:%REF%\System.Net.Http.dll" "/reference:%REF%\System.Web.Extensions.dll" ^
  /win32icon:app.ico /win32manifest:app.manifest "/out:%OUTDIR%\%NAME%.exe" ^
  Devices.cs OperationResult.cs Program.cs SwitchForm.cs ReleaseChecker.cs Properties\AssemblyInfo.cs
if errorlevel 1 goto :fail
echo Built: "%OUTDIR%\%NAME%.exe"
popd
exit /b 0

:fail
popd
exit /b 1
