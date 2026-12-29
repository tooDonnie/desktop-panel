@echo off
cd /d "%~dp0"
set FW=C:\Windows\Microsoft.NET\Framework64\v4.0.30319
%FW%\csc.exe /nologo /target:winexe /out:DesktopPanel.exe /win32icon:panel-color.ico /lib:%FW%\WPF /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:System.Xaml.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:Microsoft.VisualBasic.dll /resource:src\Look\Theme.xaml,Theme.xaml /resource:src\Help\Pictures\panel.png,panel.png /resource:src\Help\Pictures\add.png,add.png /resource:src\Help\Pictures\edit.png,edit.png /recurse:src\*.cs
