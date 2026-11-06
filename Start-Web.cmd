@echo off
REM Starts the SecureServices Web app on https://localhost:5001.
REM Start the CampusHub AuthServer and Start-GrpcServer.cmd first.
REM Double-click this file. Leave the window open while you work.
REM Close the window, or press Ctrl+C, to stop the app.
title SecureServices Web app - https://localhost:5001
cd /d "%~dp0"

REM Stop here if something already listens on 5001, instead of failing with a bind error.
powershell -NoProfile -Command "try { (New-Object Net.Sockets.TcpClient('localhost', 5001)).Close(); exit 1 } catch { exit 0 }"
if errorlevel 1 (
    echo Another Web app is still running on https://localhost:5001. Close the previous team's Web app window, then double-click this file again.
    pause
    exit /b 1
)

REM Sign-in fails with invalid_client until the client secret is set.
dotnet user-secrets list --project src\SecureServices.Web | findstr /c:"Oidc:ClientSecret" >nul
if errorlevel 1 (
    echo The client secret is not set. Run these two lines once, from this folder, then double-click this file again:
    echo.
    echo     cd src\SecureServices.Web
    echo     dotnet user-secrets set "Oidc:ClientSecret" "lab2-secret"
    echo.
    pause
    exit /b 1
)

REM Open the app as soon as it accepts connections.
REM The first start also builds the app, so allow up to 3 minutes.
start "" /b powershell -NoProfile -Command "for ($i = 0; $i -lt 180; $i++) { try { (New-Object Net.Sockets.TcpClient('localhost', 5001)).Close(); Start-Process 'https://localhost:5001'; break } catch { Start-Sleep -Seconds 1 } }"

dotnet run --project src\SecureServices.Web
echo.
echo The Web app has stopped. Read any error message above.
pause
