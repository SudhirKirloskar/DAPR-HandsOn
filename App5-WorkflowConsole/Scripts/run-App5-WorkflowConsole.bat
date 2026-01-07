@echo off
set LOGFILE=App5log.txt

REM Run Dapr + app, show output AND write to file

powershell -Command "dapr run --app-id app5-workflow --app-port 5300 -- dotnet run --project ..\App5-WorkflowConsole\App5-WorkflowConsole.csproj | Tee-Object -FilePath %LOGFILE%"
