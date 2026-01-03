@echo off
REM Runs App4 with Dapr sidecar and shared components

dapr run ^
  --app-id app4-cron ^
  --app-port 5299 ^
  --resources-path ..\components ^
  -- dotnet run --project ..\App4-CronBindingConsole\App4-CronBindingConsole.csproj
