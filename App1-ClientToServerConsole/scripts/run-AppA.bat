@echo off

REM Start AppA with Dapr sidecar on 3501

dapr run --app-id AppA --dapr-http-port 3501 --resources-path ..\components -- dotnet run --project .\App-A-Client\App-A-Client.csproj

pause
