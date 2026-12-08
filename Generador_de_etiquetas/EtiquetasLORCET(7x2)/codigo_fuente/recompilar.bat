@echo off
setlocal

cd /d "%~dp0"

set "PYTHON=%USERPROFILE%\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe"
if not exist "%PYTHON%" set "PYTHON=python"
for %%I in ("%~dp0..") do set RAIZ=%%~fI
set EJECUTABLES=%RAIZ%\ejecutables
set PDF_DIR=%RAIZ%\pdf para imprimir
set APP_EXE=Etiquetas2x6(Lorcet).exe

if not exist "%EJECUTABLES%" mkdir "%EJECUTABLES%"
if not exist "%PDF_DIR%" mkdir "%PDF_DIR%"

echo Cerrando la aplicacion si esta abierta...
taskkill /F /T /IM Etiquetas2x6.exe >nul 2>nul
taskkill /F /T /IM "%APP_EXE%" >nul 2>nul
taskkill /F /T /IM Etiquetas2x6_motor.exe >nul 2>nul
powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-Process -Name 'Etiquetas2x6','Etiquetas2x6(Lorcet)','Etiquetas2x6_motor' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue; Start-Sleep -Milliseconds 800; if (Get-Process -Name 'Etiquetas2x6','Etiquetas2x6(Lorcet)' -ErrorAction SilentlyContinue) { Write-Host 'No se pudo cerrar la aplicacion. Cierra la ventana manualmente y vuelve a ejecutar este .bat.'; exit 1 }"
if errorlevel 1 goto error

echo Compilando motor Python...
"%PYTHON%" -c "import PyInstaller" >nul 2>nul
if errorlevel 1 (
    echo No se encontro Python con PyInstaller.
    echo Instala PyInstaller o usa el runtime de Codex en este usuario.
    goto error
)
"%PYTHON%" -m PyInstaller --onefile --clean --name Etiquetas2x6_motor --add-data "logo.png;." --collect-submodules reportlab.graphics.barcode Etiquetas2x6_pdf.py
if errorlevel 1 goto error

echo Compilando interfaz Windows...
powershell -NoProfile -ExecutionPolicy Bypass -Command "Add-Type -Path '.\Etiquetas2x6_app.cs' -ReferencedAssemblies System.Windows.Forms,System.Drawing,System.Web.Extensions -OutputAssembly '%EJECUTABLES%\%APP_EXE%' -OutputType WindowsApplication"
if errorlevel 1 goto error

echo Copiando motor y logo a la carpeta de ejecutables...
copy /Y ".\dist\Etiquetas2x6_motor.exe" "%EJECUTABLES%\Etiquetas2x6_motor.exe"
copy /Y ".\logo.png" "%EJECUTABLES%\logo.png"
if exist ".\etiqueta.ico" copy /Y ".\etiqueta.ico" "%EJECUTABLES%\etiqueta.ico"
if exist ".\bgadirect.ico" copy /Y ".\bgadirect.ico" "%EJECUTABLES%\bgadirect.ico"

echo Limpiando archivos temporales de compilacion...
if exist ".\build" rmdir /S /Q ".\build"
if exist ".\dist" rmdir /S /Q ".\dist"
if exist ".\Etiquetas2x6_motor.spec" del /Q ".\Etiquetas2x6_motor.spec"

echo.
echo Listo. Archivos ordenados:
echo Ejecutables: %EJECUTABLES%
echo PDF: %PDF_DIR%
echo.
echo Abriendo la aplicacion actualizada...
start "" /D "%EJECUTABLES%" "%EJECUTABLES%\%APP_EXE%"
pause
exit /b 0

:error
echo.
echo Ocurrio un error al recompilar.
pause
exit /b 1
