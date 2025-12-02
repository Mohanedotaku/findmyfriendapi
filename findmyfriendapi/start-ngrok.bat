@echo off
REM Try multiple common ngrok locations
set NGROK_PATH=%LOCALAPPDATA%\Microsoft\WinGet\Packages\Ngrok.Ngrok_Microsoft.Winget.Source_8wekyb3d8bbwe\ngrok.exe
if exist "%NGROK_PATH%" (
    "%NGROK_PATH%" http 5000 --authtoken=31Btonxrq2YsHeZIdK7PkJ26ImW_6JJr4yPfARE8JJy6TFMuf
    goto :end
)

set NGROK_PATH=%LOCALAPPDATA%\Microsoft\WinGet\Links\ngrok.exe
if exist "%NGROK_PATH%" (
    "%NGROK_PATH%" http 5000 --authtoken=31Btonxrq2YsHeZIdK7PkJ26ImW_6JJr4yPfARE8JJy6TFMuf
    goto :end
)

REM Try path command
ngrok http 5000 --authtoken=31Btonxrq2YsHeZIdK7PkJ26ImW_6JJr4yPfARE8JJy6TFMuf

:end
