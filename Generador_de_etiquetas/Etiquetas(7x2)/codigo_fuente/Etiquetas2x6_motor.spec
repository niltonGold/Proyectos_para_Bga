# -*- mode: python ; coding: utf-8 -*-
from PyInstaller.utils.hooks import collect_submodules

hiddenimports = []
hiddenimports += collect_submodules('reportlab.graphics.barcode')


a = Analysis(
    ['C:/Users/nmedina/Desktop/personal/generador_etiquetas_movistar/Etiquetas2x6/codigo_fuente/Etiquetas2x6_pdf.py'],
    pathex=[],
    binaries=[],
    datas=[('C:/Users/nmedina/Desktop/personal/generador_etiquetas_movistar/Etiquetas2x6/codigo_fuente/logo.png', '.')],
    hiddenimports=hiddenimports,
    hookspath=[],
    hooksconfig={},
    runtime_hooks=[],
    excludes=[],
    noarchive=False,
    optimize=0,
)
pyz = PYZ(a.pure)

exe = EXE(
    pyz,
    a.scripts,
    a.binaries,
    a.datas,
    [],
    name='Etiquetas2x6_motor',
    debug=False,
    bootloader_ignore_signals=False,
    strip=False,
    upx=True,
    upx_exclude=[],
    runtime_tmpdir=None,
    console=True,
    disable_windowed_traceback=False,
    argv_emulation=False,
    target_arch=None,
    codesign_identity=None,
    entitlements_file=None,
)
