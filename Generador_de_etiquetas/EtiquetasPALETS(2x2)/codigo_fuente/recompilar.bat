@echo off
setlocal

cd /d "%~dp0"

set PYTHON=C:\Users\Nilton\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe
if not exist "%PYTHON%" (
    for /f "delims=" %%P in ('where python 2^>nul') do (
        set PYTHON=%%P
        goto python_encontrado
    )
)
:python_encontrado

if not exist "%PYTHON%" (
    echo No se encontro Python.
    echo Revisa que exista esta ruta:
    echo C:\Users\Nilton\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe
    goto error
)
for %%I in ("%~dp0..") do set RAIZ=%%~fI
set EJECUTABLES=%RAIZ%\ejecutables
set PDF_DIR=%RAIZ%\pdf para imprimir

if not exist "%EJECUTABLES%" mkdir "%EJECUTABLES%"
if not exist "%PDF_DIR%" mkdir "%PDF_DIR%"

echo Cerrando la aplicacion si esta abierta...
powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-Process -Name 'Etiquetas2x2','Etiquetas2x2_motor' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue; Start-Sleep -Milliseconds 800; if (Get-Process -Name 'Etiquetas2x2' -ErrorAction SilentlyContinue) { Write-Host 'No se pudo cerrar Etiquetas2x2.exe. Cierra la ventana manualmente y vuelve a ejecutar este .bat.'; exit 1 }"
if errorlevel 1 goto error

echo Compilando motor Python...
"%PYTHON%" -m PyInstaller --version >nul 2>nul
if errorlevel 1 (
    echo PyInstaller no esta instalado. Intentando instalarlo...
    "%PYTHON%" -m pip install pyinstaller
    if errorlevel 1 (
        echo.
        echo No se pudo instalar PyInstaller.
        echo El motor Python NO se puede recompilar sin PyInstaller.
        if exist "%EJECUTABLES%\Etiquetas2x2_motor.exe" (
            echo Se conserva el motor existente, pero los cambios del archivo .py no se aplicaran.
        ) else (
            echo No existe Etiquetas2x2_motor.exe anterior para conservar.
            goto error
        )
    ) else (
        "%PYTHON%" -m PyInstaller --onefile --clean --name Etiquetas2x2_motor --add-data "logo.png;." --collect-submodules reportlab.graphics.barcode Etiquetas2x2_pdf.py
        if errorlevel 1 goto error
    )
) else (
    "%PYTHON%" -m PyInstaller --onefile --clean --name Etiquetas2x2_motor --add-data "logo.png;." --collect-submodules reportlab.graphics.barcode Etiquetas2x2_pdf.py
    if errorlevel 1 goto error
)

echo Compilando interfaz Windows...
powershell -NoProfile -ExecutionPolicy Bypass -Command "Add-Type -Path '.\Etiquetas2x2_app.cs' -ReferencedAssemblies System.Windows.Forms,System.Drawing,System.Web.Extensions -OutputAssembly '%EJECUTABLES%\Etiquetas2x2.exe' -OutputType WindowsApplication"
if errorlevel 1 goto error

echo Copiando motor y logo a la carpeta de ejecutables...
if exist ".\dist\Etiquetas2x2_motor.exe" copy /Y ".\dist\Etiquetas2x2_motor.exe" "%EJECUTABLES%\Etiquetas2x2_motor.exe"
copy /Y ".\logo.png" "%EJECUTABLES%\logo.png"

if not exist "%EJECUTABLES%\etiquetas_db_codigos_logisticos.db" (
    echo Creando base de datos inicial...
    pushd "%EJECUTABLES%"
    "%EJECUTABLES%\Etiquetas2x2_motor.exe" --codes >nul
    popd
)

echo Limpiando archivos temporales de compilacion...
if exist ".\build" rmdir /S /Q ".\build"
if exist ".\dist" rmdir /S /Q ".\dist"
if exist ".\Etiquetas2x2_motor.spec" del /Q ".\Etiquetas2x2_motor.spec"

echo.
echo Listo. Archivos ordenados:
echo Ejecutables: %EJECUTABLES%
echo PDF: %PDF_DIR%
echo.
echo Abriendo la aplicacion actualizada...
start "" /D "%EJECUTABLES%" "%EJECUTABLES%\Etiquetas2x2.exe"
pause
exit /b 0

:error
echo.
echo Ocurrio un error al recompilar.
pause
exit /b 1
