@echo off
set URL=http://localhost:5300/start-order

powershell -Command "Invoke-WebRequest -Uri %URL% -Method POST -UseBasicParsing | Select-Object -ExpandProperty Content"

pause
