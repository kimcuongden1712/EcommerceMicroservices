@echo off
chcp 65001 > nul
setlocal

:: Tu dong chuyen thu muc lam viec ve dung noi chua file .bat (ke ca o dia mang)
pushd "%~dp0"

:: --- CAU HINH KET NOI ---
set "SERVER=localhost,1436"
set "DATABASE=EcommerceIdentity"
set "USER=sa"
set "PASS=Passw0rd!"
set "LOGFILE=ket_qua_chay.log"

echo Bat dau thuc thi luc %date% %time% > "%LOGFILE%"

for /r %%f in (*.sql) do (
    echo Dang chay: "%%f"
    echo ========================================== >> "%LOGFILE%"
    echo File: "%%f" >> "%LOGFILE%"
    
    sqlcmd -S "%SERVER%" -d "%DATABASE%" -U "%USER%" -P "%PASS%" -C -l 30 -f 65001 -i "%%f" >> "%LOGFILE%" 2>&1
)

echo.
echo Hoan thanh! Kiem tra chi tiet tai file %LOGFILE%.

:: Tra lai thu muc ban dau
popd
pause
