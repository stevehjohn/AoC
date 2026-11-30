@echo off
setlocal

set project=AoC.Games\AoC.Games.csproj
set framework=net11.0
set output=AoC.Games\bin\Release\%framework%
set options=-c Release /p:PublishReadyToRun=true /p:TieredCompilation=false --self-contained /p:PublishReadyToRunShowWarnings=true

del /q *.zip 2>nul

dotnet publish %project% -r osx-x64 %options%
if errorlevel 1 exit /b 1

dotnet publish %project% -r osx-arm64 %options%
if errorlevel 1 exit /b 1

dotnet publish %project% -r win-x64 %options%
if errorlevel 1 exit /b 1

tar -a -cf AoC.Games.macOS.Intel.zip -C "%output%\osx-x64\publish" .
if errorlevel 1 exit /b 1

tar -a -cf AoC.Games.macOS.Apple.zip -C "%output%\osx-arm64\publish" .
if errorlevel 1 exit /b 1

tar -a -cf AoC.Games.Windows.Intel.zip -C "%output%\win-x64\publish" .
if errorlevel 1 exit /b 1

echo.
echo Publishing complete.