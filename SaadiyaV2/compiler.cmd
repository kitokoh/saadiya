@echo off
cd /d "%~dp0"
set "F=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
"%F%\csc.exe" /nologo /target:winexe /out:Saadiya.exe /r:System.Web.Extensions.dll /r:System.Xaml.dll /r:"%F%\WPF\WindowsBase.dll" /r:"%F%\WPF\PresentationCore.dll" /r:"%F%\WPF\PresentationFramework.dll" /resource:Window.xaml,Window.xaml *.cs
exit /b %errorlevel%
