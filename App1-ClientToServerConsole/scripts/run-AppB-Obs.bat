@echo off
REM Observability wrapper for AppB

set DAPR_TRACING_ZIPKIN=http://localhost:9411/api/v2/spans

call ".\scripts\Run-AppB.bat"
