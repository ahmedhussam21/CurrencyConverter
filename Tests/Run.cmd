@echo off
setlocal
cd /d "%~dp0.."
if not exist bin mkdir bin
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:exe /out:bin\Checks.exe /reference:System.Runtime.Serialization.dll /reference:System.Xml.dll Services.cs Tests\Checks.cs
if errorlevel 1 goto done
bin\Checks.exe
:done
pause
