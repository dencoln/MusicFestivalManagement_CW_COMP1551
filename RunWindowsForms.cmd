@echo off
set "festivalGui=%~dp0bin\Debug\MusicLibraryManagement.exe"
if not exist "%festivalGui%" (
    echo Build MusicLibraryManagement.csproj in Visual Studio first.
    pause
    exit /b 1
)
start "" "%festivalGui%"
