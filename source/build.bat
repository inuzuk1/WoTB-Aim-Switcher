@echo off
rem Build AimSwitcher.exe from the sources in this folder.
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /codepage:65001 /optimize+ /out:..\AimSwitcher.exe /win32icon:..\logo\AimSwitcher.ico /resource:..\logo\logo.png,logo.png /r:System.Windows.Forms.dll /r:System.Drawing.dll AimSwitcher.cs Ui.cs Editor.cs Reticle.cs
