@echo off
setlocal
for %%I in ("%~dp0.") do set "SOURCE_DIR=%%~fI"
cd /d "%SOURCE_DIR%"

for %%I in ("%SOURCE_DIR%\..") do set "RAIZ=%%~fI"
set "EJECUTABLES=%RAIZ%\ejecutables"
set "PDF_DIR=%RAIZ%\pdf para imprimir"
set "BUILD_TOOLS=%SOURCE_DIR%\.build_tools"
set "DIST=%SOURCE_DIR%\dist"

rem El Python incluido con Codex se busca para el usuario actual.
set "PYTHON=%USERPROFILE%\.cache\codex-runtimes\codex-primary-runtime\dependencies\python\python.exe"
if not exist "%PYTHON%" (
    set "PYTHON="
    for /f "delims=" %%P in ('where python.exe 2^>nul') do if not defined PYTHON set "PYTHON=%%P"
)
if not defined PYTHON (
    echo No se encontro Python. Instala Python 3 y vuelve a ejecutar este archivo.
    goto error
)

echo Usando Python: %PYTHON%
"%PYTHON%" -c "import reportlab" >nul 2>nul
if errorlevel 1 (
    echo Instalando ReportLab...
    "%PYTHON%" -m pip install --target "%BUILD_TOOLS%" reportlab
    if errorlevel 1 goto error
)

set "PYTHONPATH=%BUILD_TOOLS%"
"%PYTHON%" -m PyInstaller --version >nul 2>nul
if errorlevel 1 (
    echo Instalando PyInstaller en codigo_fuente\.build_tools...
    "%PYTHON%" -m pip install --target "%BUILD_TOOLS%" pyinstaller
    if errorlevel 1 goto error
)

if not exist "%DIST%" mkdir "%DIST%"
if not exist "%EJECUTABLES%" mkdir "%EJECUTABLES%"
if not exist "%PDF_DIR%" mkdir "%PDF_DIR%"

echo Compilando motor Python...
"%PYTHON%" -m PyInstaller --onefile --clean --noconfirm --name Etiquetas2x6_motor --distpath "%DIST%" --workpath "%SOURCE_DIR%\build" --specpath "%SOURCE_DIR%" --add-data "%SOURCE_DIR%\logo.png;." --collect-submodules reportlab.graphics.barcode "%SOURCE_DIR%\Etiquetas2x6_pdf.py"
if errorlevel 1 goto error

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo No se encontro el compilador C# de .NET Framework.
    goto error
)

echo Compilando interfaz Windows...
"%CSC%" /nologo /target:winexe /out:"%DIST%\Etiquetas2x6.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll "%SOURCE_DIR%\Etiquetas2x6_app.cs"
if errorlevel 1 goto error

echo Cerrando la aplicacion anterior para actualizarla...
powershell -NoProfile -Command "Get-Process -Name 'Etiquetas2x6','Etiquetas2x6_motor' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue; Start-Sleep -Milliseconds 800; if (Get-Process -Name 'Etiquetas2x6','Etiquetas2x6_motor' -ErrorAction SilentlyContinue) { exit 1 }"
if errorlevel 1 (
    echo No se pudo cerrar la aplicacion. Cierrala manualmente y vuelve a ejecutar este archivo.
    goto error
)

echo Actualizando ejecutables y recursos...
copy /Y "%DIST%\Etiquetas2x6_motor.exe" "%EJECUTABLES%\Etiquetas2x6_motor.exe" >nul
if errorlevel 1 goto error
copy /Y "%DIST%\Etiquetas2x6.exe" "%EJECUTABLES%\Etiquetas2x6.exe" >nul
if errorlevel 1 goto error
copy /Y "%SOURCE_DIR%\logo.png" "%EJECUTABLES%\logo.png" >nul
if errorlevel 1 goto error
if exist "%SOURCE_DIR%\etiqueta.ico" copy /Y "%SOURCE_DIR%\etiqueta.ico" "%EJECUTABLES%\etiqueta.ico" >nul
if exist "%SOURCE_DIR%\bgadirect.ico" copy /Y "%SOURCE_DIR%\bgadirect.ico" "%EJECUTABLES%\bgadirect.ico" >nul

echo Compilacion terminada. Ejecutables en: %EJECUTABLES%
if /I "%~1"=="--no-launch" exit /b 0
start "" /D "%EJECUTABLES%" "%EJECUTABLES%\Etiquetas2x6.exe"
pause
exit /b 0

:error
echo Ocurrio un error al recompilar. Los ejecutables anteriores se conservaron si fallo la compilacion.
if /I "%~1"=="--no-launch" exit /b 1
pause
exit /b 1
