@echo off

REM Run AppC-Subscriber with Dapr sidecar

dapr run ^
  --app-id AppC-Subscriber ^
  --app-port 5001 ^
  --dapr-http-port 3501 ^
  --resources-path ..\components ^
  -- dotnet run --project ..\App-C-Subscriber\App-C-Subscriber.csproj

pause
