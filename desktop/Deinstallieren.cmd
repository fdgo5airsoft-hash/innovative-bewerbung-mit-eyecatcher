@echo off
setlocal EnableExtensions DisableDelayedExpansion
title Bewerbungsagent 2027 - Deinstallation
set "APPDIR=%LOCALAPPDATA%\SaschaBrune\Bewerbungsagent"
echo Die App und ihre Verknuepfungen werden entfernt.
echo Gespeicherte Bewerbungen bleiben im lokalen Ordner Bewerbungsdaten erhalten.
echo Bitte schliessen Sie zuerst den Bewerbungsagenten.
choice /C JN /N /M "Deinstallieren? [J/N] "
if errorlevel 2 exit /b 0
powershell.exe -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; foreach($p in @([Environment]::GetFolderPath('DesktopDirectory'),[Environment]::GetFolderPath('Programs'))){if($p){$l=Join-Path $p 'Bewerbungsagent 2027.lnk';if(Test-Path -LiteralPath $l){Remove-Item -LiteralPath $l -Force}}}"
cd /d "%TEMP%"
rmdir /S /Q "%APPDIR%" 2>nul
if exist "%APPDIR%" (
  echo Einige Dateien konnten nicht entfernt werden. Bitte die Anwendung schliessen.
) else (
  echo Deinstallation abgeschlossen.
)
pause
