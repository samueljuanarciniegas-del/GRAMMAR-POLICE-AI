@echo off
setlocal
set "DLL=%~1"
if "%DLL%"=="" (
  set /p "DLL=Arrastra aqui PolicingRedefined.dll y pulsa Enter: "
)
set "DLL=%DLL:"=%"
if not exist "%DLL%" (
  echo No se encontro el archivo: %DLL%
  pause
  exit /b 1
)
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0InspectPolicingRedefined.ps1" "%DLL%" "%~dp0PolicingRedefined-API.txt"
if errorlevel 1 (
  echo No se pudo inspeccionar la DLL.
  pause
  exit /b 1
)
echo.
echo Envia el archivo tools\PolicingRedefined-API.txt por este chat.
pause
