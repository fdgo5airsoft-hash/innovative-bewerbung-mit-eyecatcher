@echo off
setlocal EnableExtensions DisableDelayedExpansion
title Bewerbungsagent 2027 - Installation
echo.
echo    Sascha Brune - Bewerbungsagent 2027
echo    Windows 10/11 - Installation fuer dieses Benutzerkonto
echo.
echo Die App wird in Ihrem lokalen AppData-Ordner installiert.
echo Es werden eine Desktop- und eine Startmenue-Verknuepfung angelegt.
echo Keine Administratorrechte, keine Internetverbindung erforderlich.
echo.
choice /C JN /N /M "Installation starten? [J/N] "
if errorlevel 2 exit /b 0
set "SOURCE=%~dp0"
set "APPDIR=%LOCALAPPDATA%\SaschaBrune\Bewerbungsagent"
set "BUILD=%TEMP%\SB-Bewerbungsagent-%RANDOM%-%RANDOM%"
if not exist "%SOURCE%Assets\pdf\Angebot_Sascha_Brune.pdf" goto missing
if not exist "%SOURCE%Assets\pdf\Typenschild_Sascha_Brune.pdf" goto missing
if not exist "%SOURCE%Assets\pdf\Beipackzettel_Sascha_Brune.pdf" goto missing
if not exist "%SOURCE%Assets\profilseite\index.html" goto missing
if not exist "%SOURCE%Bewerbungsagent.ico" goto missing
mkdir "%BUILD%" || goto failed
if exist "%SOURCE%Bewerbungsagent.exe" (
  copy /Y "%SOURCE%Bewerbungsagent.exe" "%BUILD%\Bewerbungsagent.exe" >nul || goto failed
) else (
  echo Erstelle die Windows-Anwendung aus dem beigefuegten Quellcode ...
  set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
  if not exist "%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
  call :compile
  if errorlevel 1 goto failed
)
echo Pruefe Funktionen und lokale Datenspeicherung ...
start "" /wait "%BUILD%\Bewerbungsagent.exe" --selftest
if errorlevel 1 (
  echo Der Selbsttest ist fehlgeschlagen. Die bestehende Installation wird nicht veraendert.
  goto failed
)
echo Kopiere Anwendung und Bewerbungsunterlagen ...
if not exist "%APPDIR%" mkdir "%APPDIR%" || goto failed
copy /Y "%BUILD%\Bewerbungsagent.exe" "%APPDIR%\Bewerbungsagent.exe" >nul || goto failed
copy /Y "%SOURCE%Bewerbungsagent.ico" "%APPDIR%\Bewerbungsagent.ico" >nul || goto failed
copy /Y "%SOURCE%Deinstallieren.cmd" "%APPDIR%\Deinstallieren.cmd" >nul || goto failed
xcopy "%SOURCE%Assets\*" "%APPDIR%\Assets\" /E /I /Y /Q >nul
if errorlevel 1 goto failed
echo Lege Verknuepfungen an ...
powershell.exe -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $w=New-Object -ComObject WScript.Shell; foreach($p in @([Environment]::GetFolderPath('DesktopDirectory'),[Environment]::GetFolderPath('Programs'))){if($p){$l=$w.CreateShortcut((Join-Path $p 'Bewerbungsagent 2027.lnk'));$l.TargetPath=(Join-Path $env:APPDIR 'Bewerbungsagent.exe');$l.WorkingDirectory=$env:APPDIR;$l.IconLocation=(Join-Path $env:APPDIR 'Bewerbungsagent.ico');$l.Description='Sascha Brune - Bewerbungsagent 2027';$l.Save()}}"
if errorlevel 1 echo Hinweis: Verknuepfungen konnten nicht erstellt werden. Die App liegt unter %APPDIR%.
rmdir /S /Q "%BUILD%" 2>nul
echo.
echo Installation abgeschlossen. Die Anwendung wird jetzt geoeffnet.
start "" "%APPDIR%\Bewerbungsagent.exe"
pause
exit /b 0

:compile
if not exist "%CSC%" (
  echo Der integrierte .NET-Framework-Compiler fehlt auf diesem Windows-PC.
  exit /b 1
)
if not exist "%SOURCE%Bewerbungsagent.cs" exit /b 1
"%CSC%" /nologo /target:winexe /optimize+ /platform:anycpu /codepage:65001 /out:"%BUILD%\Bewerbungsagent.exe" /win32icon:"%SOURCE%Bewerbungsagent.ico" /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Xml.dll /reference:System.Web.Extensions.dll "%SOURCE%Bewerbungsagent.cs"
exit /b %errorlevel%

:missing
echo Die Setup-Dateien sind unvollstaendig. Bitte das gesamte ZIP entpacken und erneut starten.
pause
exit /b 1

:failed
echo.
echo Installation fehlgeschlagen. Bitte die obige Fehlermeldung notieren.
echo Bestehende Bewerbungsdaten werden nicht entfernt.
if defined BUILD if exist "%BUILD%" rmdir /S /Q "%BUILD%" 2>nul
pause
exit /b 1
