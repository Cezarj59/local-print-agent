@echo off
setlocal
dotnet publish -c Release -r win-x64 --self-contained true ^
  -p:PublishSingleFile=false ^
  -p:PublishTrimmed=false ^
  -p:DebugType=None ^
  -p:DebugSymbols=false ^
  -o publish
if errorlevel 1 exit /b 1
echo.
echo Publicacao concluida em .\publish
