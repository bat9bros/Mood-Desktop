@echo off
cd /d "%~dp0"
set "FW=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319"
if not exist build mkdir build
"%FW%\csc.exe" /nologo /target:winexe /lib:"%FW%\WPF" /r:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll /out:build\MoodDesktop.exe MoodDesktop.cs
exit /b %errorlevel%
