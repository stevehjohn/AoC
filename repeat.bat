@echo off
setlocal

set count=%1
shift

set args=

:collect
if "%~1"=="" goto run
set args=%args% %1
shift
goto collect

:run
echo.
for /L %%i in (1,1,%count%) do (
    echo  Run %%i
    call "%~dp0run.bat" %args%
)