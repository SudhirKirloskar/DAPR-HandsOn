@echo off
set INSTANCEID=%1
set URL=http://localhost:5300/status/%INSTANCEID%

powershell -Command "Invoke-WebRequest -Uri %URL% -Method GET -UseBasicParsing | Select-Object -ExpandProperty Content"

pause
