@echo off
rem Run this after every Unity "ByteGame -> TTSDKTools -> Build WebGL".
rem It re-compresses the .br packages (lgwin=24), restores the branded
rem loading page and repacks dist/tt-minigame-webgl.zip.
cd /d "%~dp0"
python "%~dp0.workbuddy\generated\finalize_build.py"
pause
