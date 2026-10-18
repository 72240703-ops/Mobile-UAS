@echo off
REM build-safe.bat - Build aman untuk UTS_Akademik
REM Kill AcademicApi.exe dulu supaya file tidak terkunci, lalu build.

echo ========================================
echo  Build Safe - UTS_Akademik
echo ========================================
echo.

echo [1/3] Menghentikan AcademicApi.exe...
taskkill /F /T /IM AcademicApi.exe >nul 2>&1
taskkill /F /T /IM AcademicHybridApp.exe >nul 2>&1
echo       Selesai.
echo.

echo [2/3] Menunggu 3 detik supaya file terlepas...
timeout /t 3 /nobreak >nul
echo       Selesai.
echo.

echo [3/3] Build solution...
cd /d "%~dp0"
dotnet build UTS_Akademik.slnx -c Debug
echo.

if %ERRORLEVEL% EQU 0 (
    echo ========================================
    echo  BUILD BERHASIL
    echo ========================================
) else (
    echo ========================================
    echo  BUILD GAGAL - cek pesan error di atas
    echo ========================================
)

pause
