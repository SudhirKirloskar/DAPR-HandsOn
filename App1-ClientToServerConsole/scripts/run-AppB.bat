@echo off

REM Start AppB with Dapr sidecar on 3500

dapr run ^
 --app-id AppB  ^
 --app-port 5000  ^
 --dapr-http-port 3500  ^
 --resources-path ..\components  ^
-- dotnet run --project .\App-B-Server\App-B-Server.csproj

pause
