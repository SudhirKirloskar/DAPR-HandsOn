@echo off

REM Run AppA-Publisher with Dapr sidecar

dapr run ^
  --app-id AppA-Publisher ^
  --dapr-http-port 3500 ^
  --resources-path ..\components ^
  -- dotnet run --project ..\App-A-Publisher\App-A-Publisher.csproj

pause
