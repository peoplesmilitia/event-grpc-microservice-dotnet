@echo off
REM Starts the SecureServices gRPC server on https://localhost:7001.
REM Start the CampusHub AuthServer first, then this, then Start-Web.cmd.
REM Double-click this file. Leave the window open while you work.
REM Close the window, or press Ctrl+C, to stop the server.
title SecureServices gRPC server - https://localhost:7001
cd /d "%~dp0"

REM Stop here if something already listens on 7001, instead of failing with a bind error.
powershell -NoProfile -Command "try { (New-Object Net.Sockets.TcpClient('localhost', 7001)).Close(); exit 1 } catch { exit 0 }"
if errorlevel 1 (
    echo Another gRPC server is still running on https://localhost:7001. Close the previous team's gRPC server window, then double-click this file again.
    pause
    exit /b 1
)

dotnet run --project src\SecureServices.GrpcServer
echo.
echo The gRPC server has stopped. Read any error message above.
pause
