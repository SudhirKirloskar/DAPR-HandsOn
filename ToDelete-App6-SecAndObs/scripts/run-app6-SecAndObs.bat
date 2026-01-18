@echo off
REM Run App6 (Secrets demo only) with Dapr

dapr run ^
  --app-id App6Client ^
  --dapr-http-port 3501 ^
  --resources-path .\components ^
  -- dotnet run --project .\App-SecAndObs-Client\App-SecAndObs-Client.csproj
