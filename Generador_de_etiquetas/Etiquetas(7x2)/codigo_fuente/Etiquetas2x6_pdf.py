import argparse
import json
import os
import sqlite3
import sys
from pathlib import Path

from reportlab.graphics.barcode import code128
from reportlab.lib.pagesizes import A4
from reportlab.lib.units import mm
from reportlab.lib.utils import ImageReader
from reportlab.pdfbase import pdfmetrics
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.pdfgen import canvas


if getattr(sys, "frozen", False):
    BASE_DIR = Path(sys.executable).resolve().parent
else:
    BASE_DIR = Path(__file__).resolve().parent

PROJECT_DIR = BASE_DIR.parent if BASE_DIR.name.lower() in ("codigo_fuente", "ejecutables") else BASE_DIR
ASSET_DIR = Path(getattr(sys, "_MEIPASS", BASE_DIR))
LOGO_PATH = ASSET_DIR / "logo.png"
DB_PATH = BASE_DIR / "etiquetas_db_codigos_logisticos.db"
PROVEEDORES_DB_PATH = BASE_DIR / "etiquetas_db_proveedores.db"
PDF_DIR = PROJECT_DIR / "pdf para imprimir"
PDF_DIR.mkdir(exist_ok=True)
PDF_PATH = PDF_DIR / f"{PROJECT_DIR.name}.pdf"

pdfmetrics.registerFont(TTFont("Arial", "C:/Windows/Fonts/arial.ttf"))
pdfmetrics.registerFont(TTFont("Arial-Bold", "C:/Windows/Fonts/arialbd.ttf"))

FUENTE_NORMAL = "Arial"
FUENTE_NEGRITA = "Arial-Bold"

ANCHO_HOJA, ALTO_HOJA = A4
COLUMNAS = 2
FILAS = 6

# Ajuste vertical del contenido por fila, en milimetros.
# Positivo sube el contenido; negativo lo baja.
AJUSTE_CONTENIDO_POR_FILA_MM = [
    5,  # Fila 1
    4,  # Fila 2
    3,  # Fila 3
    0,  # Fila 4
    0,  # Fila 5
    0,  # Fila 6
]

if len(AJUSTE_CONTENIDO_POR_FILA_MM) != FILAS:
    raise ValueError("AJUSTE_CONTENIDO_POR_FILA_MM debe tener un valor por cada fila.")

ancho_etiqueta = ANCHO_HOJA / COLUMNAS
alto_etiqueta = ALTO_HOJA / FILAS

# =====================================================
# CONTROLES DEL CODIGO DE BARRAS EN EL PDF
# =====================================================
# El PDF genera el codigo como Code 128 C usando Code128Auto.
# Para que sea 128 C, el valor debe ser solo numerico y tener
# una cantidad par de digitos.
#
# X mueve izquierda/derecha. Y mueve arriba/abajo.
# ALTO controla la altura de las barras.
# ANCHO_BARRA controla el grosor/ancho visual del codigo.

CODIGO_BARRAS_PDF_X = 8
CODIGO_BARRAS_PDF_Y = 17
CODIGO_BARRAS_PDF_ALTO_MM = 9
CODIGO_BARRAS_PDF_ANCHO_BARRA = 1.00

# Numero que se imprime debajo del codigo de barras.
NUMERO_CODIGO_BARRAS_PDF_Y = 7
NUMERO_CODIGO_BARRAS_TAMANO_LETRA = 11

# =====================================================
# CONTROL UNICO DE LINEAS DIVISORAS EN EL PDF
# =====================================================
# Este es el unico control para mostrar u ocultar las
# lineas divisoras del PDF.
#
# True  = aparecen las lineas divisoras.
# False = desaparecen las lineas divisoras.

MOSTRAR_LINEAS_DIVISORAS_PDF = False

# =====================================================
# CONTROLES DE LINEAS INTERNAS EN PDF
# =====================================================
# Estas dependen de MOSTRAR_LINEAS_DIVISORAS_PDF.
# Si MOSTRAR_LINEAS_DIVISORAS_PDF esta en False, tambien
# desaparecen estas lineas.

MOSTRAR_LINEA_SUPERIOR_CANTIDADES_PDF = True
MOSTRAR_LINEA_SUPERIOR_CODIGO_BARRAS_PDF = True

CAMPOS = [
    "codigo_logistico",
    "denominacion",
    "proveedor",
    "pedido",
    "lote",
    "fecha_expedicion",
    "cantidad_estandar",
    "cantidad_presente",
    "peso_aproximado",
    "bultos",
    "cantidad_etiquetas",
]

CAMPOS_DB = [
    "codigo_logistico",
    "denominacion",
]

VALORES_INICIALES = {
    "codigo_logistico": "88818454",
    "denominacion": "J4858C-HPE X121 1G SFP SX Transceiver",
    "proveedor": "0800263584",
    "pedido": "6005870034",
    "lote": "1234",
    "fecha_expedicion": "24/26",
    "cantidad_estandar": "1",
    "cantidad_presente": "000001",
    "peso_aproximado": "0.110",
    "bultos": "1",
    "cantidad_etiquetas": "1",
}


def limpiar_datos(datos):
    if "denominacion" not in datos and "nombre_equipo" in datos:
        datos = dict(datos)
        datos["denominacion"] = datos.get("nombre_equipo", "")

    datos_limpios = {campo: str(datos.get(campo, "")).strip() for campo in CAMPOS}
    if not datos_limpios["cantidad_etiquetas"]:
        datos_limpios["cantidad_etiquetas"] = "1"

    return datos_limpios


def validar_datos(datos):
    obligatorios = ["codigo_logistico", "proveedor", "pedido", "lote", "cantidad_presente"]
    faltantes = [campo for campo in obligatorios if not datos.get(campo)]

    if faltantes:
        raise ValueError("Faltan campos obligatorios: " + ", ".join(faltantes))

    int(datos["cantidad_presente"])

    if not datos["cantidad_etiquetas"].isdigit():
        raise ValueError("Cantidad de etiquetas debe ser numerica.")

    cantidad_etiquetas = int(datos["cantidad_etiquetas"])
    if cantidad_etiquetas < 1 or cantidad_etiquetas > 400:
        raise ValueError("Cantidad de etiquetas debe estar entre 1 y 400.")


def crear_codigo_barras(datos):
    return (
        datos["codigo_logistico"]
        + datos["proveedor"]
        + datos["pedido"]
        + datos["cantidad_presente"]
        + datos["lote"]
    )


def validar_codigo_barras_128c(codigo_barras):
    if not codigo_barras.isdigit():
        raise ValueError("El codigo de barras 128 C solo acepta numeros.")

    if len(codigo_barras) % 2 != 0:
        raise ValueError("El codigo de barras 128 C necesita una cantidad par de digitos.")


def dibujar_etiqueta(pdf, x, y, datos, ajuste_contenido_y=0):
    codigo_barras = crear_codigo_barras(datos)
    validar_codigo_barras_128c(codigo_barras)
    contenido_y = y + ajuste_contenido_y

    if MOSTRAR_LINEAS_DIVISORAS_PDF:
        pdf.setLineWidth(1)
        pdf.rect(x, y, ancho_etiqueta, alto_etiqueta)

    pdf.setFont(FUENTE_NEGRITA, 18)
    pdf.drawString(x + 20, contenido_y + 101, datos["codigo_logistico"])

    pdf.drawImage(
        ImageReader(str(LOGO_PATH)),
        x + 180,
        contenido_y + 100,
        width=90,
        height=20,
        mask="auto",
    )

    pdf.setFont(FUENTE_NORMAL, 8)
    pdf.drawString(x + 20, contenido_y + 92, datos["denominacion"])

    pdf.setFont(FUENTE_NEGRITA, 6)
    pdf.drawString(x + 20, contenido_y + 82, "Proveedor")
    pdf.drawString(x + 220, contenido_y + 85, "Refer.")

    pdf.setFont(FUENTE_NEGRITA, 11)
    pdf.drawString(x + 70, contenido_y + 81, datos["proveedor"])

    label_y = 74
    value_y = 64

    pdf.setFont(FUENTE_NORMAL, 6)
    pdf.drawString(x + 20, contenido_y + label_y, "Lote/Version")
    pdf.drawString(x + 70, contenido_y + label_y, "P.C.I")
    pdf.drawString(x + 95, contenido_y + label_y, "Pedido")
    pdf.drawString(x + 175, contenido_y + label_y, "Fecha Expedicion:")
    pdf.drawString(x + 245, contenido_y + label_y, "Bultos")

    pdf.setFont(FUENTE_NEGRITA, 11)
    pdf.drawString(x + 20, contenido_y + value_y, datos["lote"])
    pdf.drawString(x + 95, contenido_y + value_y, datos["pedido"])
    pdf.drawString(x + 185, contenido_y + value_y, datos["fecha_expedicion"])

    pdf.setFont(FUENTE_NEGRITA, 11)
    pdf.drawString(x + 250, contenido_y + value_y, datos["bultos"])

    if MOSTRAR_LINEAS_DIVISORAS_PDF and MOSTRAR_LINEA_SUPERIOR_CANTIDADES_PDF:
        pdf.setLineWidth(0.1)
        pdf.line(x + 20, contenido_y + 61, x + ancho_etiqueta - 25, contenido_y + 61)

    pdf.setFont(FUENTE_NORMAL, 6)
    pdf.drawString(x + 20, contenido_y + 55, "Cantidad ESTANDAR")
    pdf.drawString(x + 125, contenido_y + 55, "Cantidad PRESENTE")
    pdf.drawString(x + 230, contenido_y + 55, "Peso Aprox.")

    pdf.setFont(FUENTE_NEGRITA, 7)
    pdf.drawString(x + 48, contenido_y + 47, datos["cantidad_estandar"])
    pdf.drawString(x + 151, contenido_y + 47, str(int(datos["cantidad_presente"])))
    pdf.drawString(x + 244, contenido_y + 47, datos["peso_aproximado"])

    if MOSTRAR_LINEAS_DIVISORAS_PDF and MOSTRAR_LINEA_SUPERIOR_CODIGO_BARRAS_PDF:
        pdf.setLineWidth(0.1)
        pdf.line(x + 20, contenido_y + 44, x + ancho_etiqueta - 25, contenido_y + 44)

    barcode = code128.Code128Auto(
        codigo_barras,
        barHeight=CODIGO_BARRAS_PDF_ALTO_MM * mm,
        barWidth=CODIGO_BARRAS_PDF_ANCHO_BARRA,
    )
    barcode.drawOn(pdf, x + CODIGO_BARRAS_PDF_X, contenido_y + CODIGO_BARRAS_PDF_Y)

    pdf.setFont(FUENTE_NEGRITA, NUMERO_CODIGO_BARRAS_TAMANO_LETRA)
    pdf.drawCentredString(x + (ancho_etiqueta / 2), contenido_y + NUMERO_CODIGO_BARRAS_PDF_Y, codigo_barras)


def generar_pdf(datos, abrir_pdf=True):
    datos = limpiar_datos(datos)
    validar_datos(datos)

    pdf = canvas.Canvas(str(PDF_PATH), pagesize=A4)
    cantidad_etiquetas = int(datos["cantidad_etiquetas"]) * 2
    etiquetas_por_pagina = COLUMNAS * FILAS

    for indice in range(cantidad_etiquetas):
        posicion_pagina = indice % etiquetas_por_pagina

        if indice > 0 and posicion_pagina == 0:
            pdf.showPage()

        fila = posicion_pagina // COLUMNAS
        columna = posicion_pagina % COLUMNAS
        x_actual = columna * ancho_etiqueta
        y_actual = ALTO_HOJA - ((fila + 1) * alto_etiqueta)
        ajuste_contenido_y = AJUSTE_CONTENIDO_POR_FILA_MM[fila] * mm
        dibujar_etiqueta(pdf, x_actual, y_actual, datos, ajuste_contenido_y)

    # La plantilla adicional siempre empieza en una hoja nueva y ocupa 12 posiciones.
    pdf.showPage()
    for indice in range(etiquetas_por_pagina):
        fila = indice // COLUMNAS
        columna = indice % COLUMNAS
        x_actual = columna * ancho_etiqueta
        y_actual = ALTO_HOJA - ((fila + 1) * alto_etiqueta)
        ajuste_contenido_y = AJUSTE_CONTENIDO_POR_FILA_MM[fila] * mm
        dibujar_etiqueta(pdf, x_actual, y_actual, datos, ajuste_contenido_y)

    pdf.save()

    if abrir_pdf:
        os.startfile(PDF_PATH)

    return PDF_PATH


def conectar_db():
    conn = sqlite3.connect(DB_PATH)
    conn.execute(
        """
        CREATE TABLE IF NOT EXISTS etiquetas (
            codigo_logistico TEXT PRIMARY KEY,
            denominacion TEXT NOT NULL
        )
        """
    )
    migrar_tabla_etiquetas(conn)
    return conn


def migrar_tabla_etiquetas(conn):
    columnas = [fila[1] for fila in conn.execute("PRAGMA table_info(etiquetas)").fetchall()]
    columnas_esperadas = CAMPOS_DB

    if columnas == columnas_esperadas:
        return

    conn.execute("DROP TABLE IF EXISTS etiquetas_anterior")
    conn.execute("ALTER TABLE etiquetas RENAME TO etiquetas_anterior")
    conn.execute(
        """
        CREATE TABLE etiquetas (
            codigo_logistico TEXT PRIMARY KEY,
            denominacion TEXT NOT NULL
        )
        """
    )

    columnas_anteriores = [fila[1] for fila in conn.execute("PRAGMA table_info(etiquetas_anterior)").fetchall()]
    if "codigo_logistico" in columnas_anteriores:
        denominacion_origen = "denominacion" if "denominacion" in columnas_anteriores else "nombre_equipo"
        if denominacion_origen in columnas_anteriores:
            conn.execute(
                f"""
                INSERT OR REPLACE INTO etiquetas (codigo_logistico, denominacion)
                SELECT codigo_logistico, {denominacion_origen}
                FROM etiquetas_anterior
                WHERE codigo_logistico IS NOT NULL
                """
            )

    conn.execute("DROP TABLE etiquetas_anterior")


def cargar_desde_db(codigo_logistico):
    with conectar_db() as conn:
        fila = conn.execute(
            f"SELECT {', '.join(CAMPOS_DB)} FROM etiquetas WHERE codigo_logistico = ?",
            (codigo_logistico,),
        ).fetchone()

    if not fila:
        return None

    return dict(zip(CAMPOS_DB, fila))


def listar_codigos_logisticos():
    with conectar_db() as conn:
        filas = conn.execute(
            "SELECT codigo_logistico, denominacion FROM etiquetas ORDER BY codigo_logistico"
        ).fetchall()

    return [f"{codigo} - {denominacion}" for codigo, denominacion in filas]


def conectar_db_proveedores():
    if not PROVEEDORES_DB_PATH.exists():
        raise FileNotFoundError(f"No se encontro la base de proveedores: {PROVEEDORES_DB_PATH}")

    return sqlite3.connect(PROVEEDORES_DB_PATH)


def listar_proveedores_guardados():
    with conectar_db_proveedores() as conn:
        filas = conn.execute(
            "SELECT proveedor, fabricante FROM proveedores ORDER BY proveedor"
        ).fetchall()

    return [f"{proveedor} - {fabricante}" for proveedor, fabricante in filas]


def cargar_proveedor_desde_db(proveedor):
    proveedor = str(proveedor).strip()
    if proveedor.isdigit() and len(proveedor) < 10:
        proveedor = proveedor.zfill(10)

    with conectar_db_proveedores() as conn:
        fila = conn.execute(
            "SELECT proveedor, fabricante FROM proveedores WHERE proveedor = ?",
            (proveedor,),
        ).fetchone()

    if not fila:
        return None

    return {"proveedor": fila[0], "fabricante": fila[1]}


def leer_json(ruta):
    return json.loads(Path(ruta).read_text(encoding="utf-8-sig"))


def escribir_json(datos):
    print(json.dumps(datos, ensure_ascii=False))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--defaults", action="store_true")
    parser.add_argument("--logistic-codes", action="store_true")
    parser.add_argument("--provider-codes", action="store_true")
    parser.add_argument("--load-provider")
    parser.add_argument("--load")
    parser.add_argument("--generate")
    parser.add_argument("--no-open", action="store_true")
    args = parser.parse_args()

    conectar_db().close()

    if args.defaults:
        escribir_json(VALORES_INICIALES)
    elif args.logistic_codes:
        escribir_json(listar_codigos_logisticos())
    elif args.provider_codes:
        escribir_json(listar_proveedores_guardados())
    elif args.load_provider:
        escribir_json(cargar_proveedor_desde_db(args.load_provider) or {})
    elif args.load:
        escribir_json(cargar_desde_db(args.load) or {})
    elif args.generate:
        datos = leer_json(args.generate)
        ruta_pdf = generar_pdf(datos, abrir_pdf=not args.no_open)
        escribir_json({"ok": True, "pdf": str(ruta_pdf)})
    else:
        generar_pdf(VALORES_INICIALES)


if __name__ == "__main__":
    main()
