@echo off
setlocal
pushd "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /target:winexe /out:Josh.exe /resource:Josh.html,Josh.html /resource:Josh-25.build,Josh-25.build /resource:Josh-40.build,Josh-40.build /resource:Josh-60.build,Josh-60.build /resource:Josh-80.build,Josh-80.build /resource:Josh-100.build,Josh-100.build /resource:Josh-100-plus.build,Josh-100-plus.build Launcher.cs
if errorlevel 1 exit /b 1
start "" /wait Josh.exe --check
if errorlevel 1 exit /b 1
popd
echo Package self-check passed.
