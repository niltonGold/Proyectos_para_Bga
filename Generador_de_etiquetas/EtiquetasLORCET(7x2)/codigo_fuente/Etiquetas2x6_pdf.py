import argparse
import json
import os
import sqlite3
import sys
from pathlib import Path

from openpyxl import load_workbook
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
EJECUTABLES_DIR = BASE_DIR if BASE_DIR.name.lower() == "ejecutables" else PROJECT_DIR / "ejecutables"
EJECUTABLES_DIR.mkdir(exist_ok=True)
ASSET_DIR = Path(getattr(sys, "_MEIPASS", BASE_DIR))
PROVEEDORES_DB_PATH = EJECUTABLES_DIR / "etiquetas_db_proveedores.db"
PDF_DIR = PROJECT_DIR / "pdf para imprimir"
PDF_DIR.mkdir(exist_ok=True)
PDF_PATH = PDF_DIR / "Etiquetas2x6.pdf"

def buscar_archivo(nombre):
    for carpeta in (ASSET_DIR, BASE_DIR, PROJECT_DIR, PROJECT_DIR / "codigo_fuente", PROJECT_DIR.parent):
        ruta = carpeta / nombre
        if ruta.exists():
            return ruta
    return ASSET_DIR / nombre


LOGO_PATH = buscar_archivo("logo.png")
PROVEEDORES_PATH = buscar_archivo("Codigos_de_proveedores.xlsx")


def registrar_fuente(nombre, ruta, respaldo):
    if ruta.exists():
        pdfmetrics.registerFont(TTFont(nombre, str(ruta)))
        return nombre
    return respaldo


FUENTE_NORMAL = registrar_fuente("Arial", Path("C:/Windows/Fonts/arial.ttf"), "Helvetica")
FUENTE_NEGRITA = registrar_fuente("Arial-Bold", Path("C:/Windows/Fonts/arialbd.ttf"), "Helvetica-Bold")

ANCHO_HOJA, ALTO_HOJA = A4
COLUMNAS = 2
FILAS = 6

ancho_etiqueta = ANCHO_HOJA / COLUMNAS
alto_etiqueta = ALTO_HOJA / FILAS

# =====================================================
# CONTROLES DEL PDF - TOCA AQUI PARA CAMBIAR LA IMPRESION
# =====================================================
# Todas las posiciones estan en puntos PDF dentro de cada etiqueta.
# X mueve izquierda/derecha. Y mueve arriba/abajo.
# W es ancho. H es alto.
# La fuente es Arial para todos los textos.
# Usa NEGRITA = True si quieres Arial-Bold.

PDF_FUENTE = FUENTE_NORMAL
PDF_FUENTE_NEGRITA = FUENTE_NEGRITA

# -----------------------------------------------------
# AJUSTE GLOBAL DE TODA LA HOJA
# -----------------------------------------------------
# Sube o baja toda la plantilla completa.
# y_cm positivo sube todo; negativo lo baja.

PDF_AJUSTE_HOJA_X_CM = 0.0
PDF_AJUSTE_HOJA_Y_CM = 0.0

# -----------------------------------------------------
# AJUSTE DE CADA RECTANGULO POR SEPARADO
# -----------------------------------------------------
# Aqui puedes mover TODO el contenido de cada rectangulo.
# x_cm positivo mueve a la derecha, negativo a la izquierda.
# y_cm positivo sube el contenido, negativo lo baja.
# Orden: de arriba a abajo, izquierda y luego derecha.

PDF_AJUSTE_RECTANGULOS_CM = [
    {"x_cm": 0.0, "y_cm": 0.3},  # Rectangulo 1: fila 1 izquierda
    {"x_cm": 0.0, "y_cm": 0.3},  # Rectangulo 2: fila 1 derecha

    {"x_cm": 0.0, "y_cm": 0.2},  # Rectangulo 3: fila 2 izquierda
    {"x_cm": 0.0, "y_cm": 0.2},  # Rectangulo 4: fila 2 derecha

    {"x_cm": 0.0, "y_cm": 0.2},  # Rectangulo 5: fila 3 izquierda
    {"x_cm": 0.0, "y_cm": 0.2},  # Rectangulo 6: fila 3 derecha

    {"x_cm": 0.0, "y_cm": 0.0},  # Rectangulo 7: fila 4 izquierda
    {"x_cm": 0.0, "y_cm": 0.0},  # Rectangulo 8: fila 4 derecha

    {"x_cm": 0.0, "y_cm": -0.1},  # Rectangulo 9: fila 5 izquierda
    {"x_cm": 0.0, "y_cm": -0.1},  # Rectangulo 10: fila 5 derecha

    {"x_cm": 0.0, "y_cm": -0.2},  # Rectangulo 11: fila 6 izquierda
    {"x_cm": 0.0, "y_cm": -0.2},  # Rectangulo 12: fila 6 derecha
]

if len(PDF_AJUSTE_RECTANGULOS_CM) != FILAS * COLUMNAS:
    raise ValueError("PDF_AJUSTE_RECTANGULOS_CM debe tener 12 ajustes, uno por cada rectangulo.")

# Lineas que dividen la hoja completa en 12 rectangulos.
# True = aparecen todas. False = desaparecen todas.
PDF_DIVISION_12_RECTANGULOS_MOSTRAR = False
PDF_MARCO_X = 0
PDF_MARCO_Y = 0
PDF_MARCO_W = ancho_etiqueta
PDF_MARCO_H = alto_etiqueta
PDF_MARCO_GROSOR = 1

# -----------------------------------------------------
# LINEA NEGRA 1
# -----------------------------------------------------
# Divide la parte superior de cada rectangulo.
# y_cm se mide desde la parte inferior del rectangulo.

PDF_LINEA_NEGRA_1_MOSTRAR = True
PDF_LINEA_NEGRA_1_X_CM = 0.10
PDF_LINEA_NEGRA_1_Y_CM = 2.45
PDF_LINEA_NEGRA_1_W_CM = 10.30
PDF_LINEA_NEGRA_1_GROSOR = 0.5

# -----------------------------------------------------
# LINEA NEGRA 2
# -----------------------------------------------------
# Divide la parte inferior de cada rectangulo.
# y_cm se mide desde la parte inferior del rectangulo.

PDF_LINEA_NEGRA_2_MOSTRAR = True
PDF_LINEA_NEGRA_2_X_CM = 0.10
PDF_LINEA_NEGRA_2_Y_CM = 1.6
PDF_LINEA_NEGRA_2_W_CM = 10.30
PDF_LINEA_NEGRA_2_GROSOR = 0.5

# -----------------------------------------------------
# 1) Referencia: texto, codigo 128 y valor alfanumerico.
# -----------------------------------------------------

# -----------------------------------------------------
# CONTROL DE TAMANO DE CODIGOS DE BARRAS SUPERIORES
# -----------------------------------------------------
# Estos valores controlan SOLO los codigos de barras de:
# Referencia, Version y Num. Serie.
#
# ancho_barra:
#   Numero mayor = barras mas anchas y mas separadas, mejor lectura.
#   Numero menor = codigo mas compacto, peor lectura si se imprime pequeno.
#   Si subes mucho este valor y el codigo se sale de la etiqueta,
#   mueve su X hacia la izquierda o baja un poco el ancho_barra.
#
# alto_mm:
#   Altura del codigo de barras en milimetros.
#
# x:
#   Posicion horizontal del codigo dentro de cada etiqueta.
PDF_REFERENCIA_BARRAS_X = 65
PDF_REFERENCIA_BARRAS_ALTO_MM = 4
PDF_REFERENCIA_BARRAS_ANCHO = 0.77

PDF_VERSION_BARRAS_X = 80
PDF_VERSION_BARRAS_ALTO_MM = 4
PDF_VERSION_BARRAS_ANCHO = 0.70

PDF_NUM_SERIE_BARRAS_X = 100
PDF_NUM_SERIE_BARRAS_ALTO_MM = 4
PDF_NUM_SERIE_BARRAS_ANCHO = 0.90

REFERENCIA_POCISION_Y = 122

PDF_REFERENCIA_LABEL = {"texto": "Referencia", "x": 25, "y": REFERENCIA_POCISION_Y, "tam": 8, "negrita": True}
PDF_REFERENCIA_BARRAS = {
    "campo": "referencia",
    "x": PDF_REFERENCIA_BARRAS_X,
    "y": REFERENCIA_POCISION_Y-3,
    "alto_mm": PDF_REFERENCIA_BARRAS_ALTO_MM,
    "ancho_barra": PDF_REFERENCIA_BARRAS_ANCHO,
}
PDF_REFERENCIA_VALOR = {"campo": "referencia", "x": 130, "y": REFERENCIA_POCISION_Y-10, "w": 104, "tam": 7, "negrita": False}

# -----------------------------------------------------
# 2) Version: texto, codigo 128 y valor alfanumerico.
# -----------------------------------------------------

VERSION_POCISION_Y = 102
PDF_VERSION_LABEL = {"texto": "Versión", "x": 25, "y": VERSION_POCISION_Y, "tam": 8, "negrita": True}
PDF_VERSION_BARRAS = {
    "campo": "version",
    "x": PDF_VERSION_BARRAS_X,
    "y": VERSION_POCISION_Y-3,
    "alto_mm": PDF_VERSION_BARRAS_ALTO_MM,
    "ancho_barra": PDF_VERSION_BARRAS_ANCHO,
}
PDF_VERSION_VALOR = {"campo": "version", "x": 130, "y": VERSION_POCISION_Y-10, "w": 104, "tam": 7, "negrita": False}

# -----------------------------------------------------
# 3) Numero de serie: texto, codigo 128 y valor alfanumerico.
# -----------------------------------------------------

NUM_SERIE_POCISION_Y = 80
PDF_NUM_SERIE_LABEL = {"texto": "Num. Serie", "x": 25, "y": NUM_SERIE_POCISION_Y, "tam": 8, "negrita": True}
PDF_NUM_SERIE_BARRAS = {
    "campo": "num_serie",
    "x": PDF_NUM_SERIE_BARRAS_X,
    "y": NUM_SERIE_POCISION_Y-2,
    "alto_mm": PDF_NUM_SERIE_BARRAS_ALTO_MM,
    "ancho_barra": PDF_NUM_SERIE_BARRAS_ANCHO,
}
PDF_NUM_SERIE_VALOR = {"campo": "num_serie", "x": 130, "y": NUM_SERIE_POCISION_Y-9, "w": 104, "tam": 7, "negrita": False}




# -----------------------------------------------------
# 4) Codigo Lorcet y denominacion del equipo.
# -----------------------------------------------------

CODIGO_LOGISTICO_DENOMINACION_LOGO_POCISION_Y = 56
PDF_CODIGO_LOGISTICO = {"campo": "codigo_logistico", "x": 25, "y": CODIGO_LOGISTICO_DENOMINACION_LOGO_POCISION_Y, "tam": 16, "negrita": True}
PDF_DENOMINACION = {"campo": "descripcion", "x": 105, "y": CODIGO_LOGISTICO_DENOMINACION_LOGO_POCISION_Y+4, "tam": 8, "negrita": False}


# -----------------------------------------------------
# Logo encima de Expedicion.
# -----------------------------------------------------
PDF_LOGO_MOSTRAR = True
PDF_LOGO_X = 232
PDF_LOGO_Y = CODIGO_LOGISTICO_DENOMINACION_LOGO_POCISION_Y
PDF_LOGO_W = 55
PDF_LOGO_H = 11


# -----------------------------------------------------
# 5) Proveedor y codigo del proveedor.
# -----------------------------------------------------

PROVEEDOR_PEDIDO_EXPEDICION_POSICION_Y = 47.5

PDF_PROVEEDOR_LABEL = {"texto": "Proveed.", "x": 25, "y": PROVEEDOR_PEDIDO_EXPEDICION_POSICION_Y, "tam": 8, "negrita": True}
PDF_PROVEEDOR_VALOR = {"campo": "proveedor", "x": 62, "y": PROVEEDOR_PEDIDO_EXPEDICION_POSICION_Y, "tam": 8, "negrita": True}

# -----------------------------------------------------
# 6) Pedido y codigo de pedido.
# -----------------------------------------------------
PDF_PEDIDO_LABEL = {"texto": "Ped.", "x": 140, "y": PROVEEDOR_PEDIDO_EXPEDICION_POSICION_Y, "tam": 8, "negrita": True}
PDF_PEDIDO_VALOR = {"campo": "pedido", "x": 160, "y": PROVEEDOR_PEDIDO_EXPEDICION_POSICION_Y, "tam": 8, "negrita": True}

# -----------------------------------------------------
# Expedicion. Esta forma parte del valor numerico inferior.
# -----------------------------------------------------
PDF_EXPEDICION_LABEL = {"texto": "Exp.", "x": 235, "y": PROVEEDOR_PEDIDO_EXPEDICION_POSICION_Y, "tam": 8, "negrita": True}
PDF_EXPEDICION_VALOR = {"campo": "expedicion", "x": 255, "y": PROVEEDOR_PEDIDO_EXPEDICION_POSICION_Y, "tam": 8, "negrita": True}


# -----------------------------------------------------
# LINEA NEGRA 2
# -----------------------------------------------------



# -----------------------------------------------------
# 7) Codigo de barras inferior y su valor.
#    Usa Code 128 automatico para aceptar referencias alfanumericas.
# -----------------------------------------------------
# x indica el centro horizontal deseado dentro de cada etiqueta.
PDF_BARRAS_INFERIOR = {"x": ancho_etiqueta / 2, "y": 21, "alto_mm": 8, "ancho_barra": 0.90}
PDF_VALOR_INFERIOR = {"x": ancho_etiqueta / 2, "y": 11, "tam": 11, "negrita": True}


CAMPOS = [
    "referencia",
    "codigo_logistico",
    "version",
    "num_serie",
    "descripcion",
    "proveedor",
    "pedido",
    "cantidad",
    "expedicion",
]

CAMPOS_DB = CAMPOS
LIMITE_REFERENCIA = 70
LIMITE_VERSION = 20
LIMITE_NUM_SERIE = 20
LIMITE_CODIGO_LOGISTICO = 8
LIMITE_DENOMINACION = 70
COLUMNAS_EQUIPOS_LORCET = ["numero_de_serie", "codigo_lorcet", "denominacion_lorcet", "numero_de_pedido"]
COLUMNAS_PROVEEDORES = ["CODIGO_PROVEEDOR", "FABRICANTE"]
COPIAS_POR_EQUIPO = 2

VALORES_INICIALES = {
    "referencia": "00000000000000000000",
    "codigo_logistico": "",
    "version": "00000000000000000000",
    "num_serie": "00000000000000000000",
    "descripcion": "",
    "proveedor": "",
    "pedido": "",
    "cantidad": "000001",
    "expedicion": "",
    "copias_por_etiqueta": str(COPIAS_POR_EQUIPO),
}


def es_solo_ceros(valor):
    return bool(valor) and set(valor) == {"0"}


def texto_celda(valor):
    if valor is None:
        return ""
    if isinstance(valor, float) and valor.is_integer():
        return str(int(valor))
    return str(valor).strip()


def leer_encabezados_excel(ruta):
    wb = load_workbook(ruta, read_only=True, data_only=True)
    ws = wb.active
    try:
        fila = next(ws.iter_rows(min_row=1, max_row=1, values_only=True))
    except StopIteration:
        return []
    return [texto_celda(valor) for valor in fila]


def validar_columnas_exactas(encabezados, esperadas, nombre_archivo):
    if encabezados != esperadas:
        raise ValueError(
            f"Las columnas del Excel {nombre_archivo} no son correctas. "
            "Debe tener exactamente: " + ", ".join(esperadas)
        )


def leer_equipos_lorcet(ruta_excel):
    ruta = Path(ruta_excel)
    if not ruta.exists():
        raise ValueError("No se encontro el Excel de equipos Lorcet.")

    wb = load_workbook(ruta, read_only=True, data_only=True)
    ws = wb.active
    filas = list(ws.iter_rows(values_only=True))
    if not filas:
        raise ValueError("El Excel de equipos Lorcet esta vacio.")

    encabezados = [texto_celda(valor) for valor in filas[0]]
    validar_columnas_exactas(encabezados, COLUMNAS_EQUIPOS_LORCET, "de equipos Lorcet")

    equipos = []
    for numero_fila, fila in enumerate(filas[1:], start=2):
        valores = [texto_celda(valor) for valor in fila]
        if not any(valores):
            continue

        datos = dict(zip(COLUMNAS_EQUIPOS_LORCET, valores))
        faltantes = [campo for campo in COLUMNAS_EQUIPOS_LORCET if not datos.get(campo)]
        if faltantes:
            raise ValueError(f"Fila {numero_fila}: faltan datos en " + ", ".join(faltantes))

        equipos.append(datos)

    if not equipos:
        raise ValueError("El Excel de equipos Lorcet no tiene filas de equipos.")

    return equipos


def leer_proveedores_desde_excel(ruta_excel):
    wb = load_workbook(ruta_excel, read_only=True, data_only=True)
    ws = wb.active
    filas = list(ws.iter_rows(values_only=True))
    if not filas:
        return []

    encabezados = [texto_celda(valor) for valor in filas[0]]
    validar_columnas_exactas(encabezados, COLUMNAS_PROVEEDORES, "de proveedores")

    proveedores = []
    for fila in filas[1:]:
        valores = [texto_celda(valor) for valor in fila]
        if not any(valores):
            continue
        datos = dict(zip(COLUMNAS_PROVEEDORES, valores))
        codigo = datos["CODIGO_PROVEEDOR"]
        proveedor = datos["FABRICANTE"]
        if codigo and proveedor:
            proveedores.append({"proveedor": proveedor, "codigo": codigo.zfill(10)})

    return proveedores


def conectar_db_proveedores():
    conn = sqlite3.connect(PROVEEDORES_DB_PATH)
    conn.execute(
        """
        CREATE TABLE IF NOT EXISTS proveedores (
            codigo_proveedor TEXT PRIMARY KEY,
            proveedor TEXT NOT NULL
        )
        """
    )
    return conn


def importar_proveedores_desde_excel(ruta_excel=PROVEEDORES_PATH):
    if not Path(ruta_excel).exists():
        raise ValueError("No se encontro el Excel de proveedores.")

    proveedores = leer_proveedores_desde_excel(ruta_excel)
    with conectar_db_proveedores() as conn:
        conn.execute("DELETE FROM proveedores")
        conn.executemany(
            """
            INSERT OR REPLACE INTO proveedores (codigo_proveedor, proveedor)
            VALUES (?, ?)
            """,
            [(item["codigo"], item["proveedor"]) for item in proveedores],
        )

    return proveedores


def leer_proveedores():
    with conectar_db_proveedores() as conn:
        total = conn.execute("SELECT COUNT(*) FROM proveedores").fetchone()[0]

    if total == 0 and PROVEEDORES_PATH.exists():
        importar_proveedores_desde_excel(PROVEEDORES_PATH)

    with conectar_db_proveedores() as conn:
        filas = conn.execute(
            """
            SELECT proveedor, codigo_proveedor
            FROM proveedores
            ORDER BY proveedor
            """
        ).fetchall()

    return [{"proveedor": proveedor, "codigo": codigo} for proveedor, codigo in filas]


def limpiar_datos(datos):
    if "codigo_logistico" not in datos and "codigo_lorcet" in datos:
        datos = dict(datos)
        datos["codigo_logistico"] = datos.get("codigo_lorcet", "")
    if "codigo_lorcet" not in datos and "codigo_logistico" in datos:
        datos = dict(datos)
        datos["codigo_lorcet"] = datos.get("codigo_logistico", "")
    if "referencia" not in datos and "codigo_logistico" in datos:
        datos = dict(datos)
        datos["referencia"] = datos.get("referencia", "")
    if "codigo_logistico" not in datos and "referencia" in datos:
        datos = dict(datos)
        datos["codigo_logistico"] = datos.get("codigo_lorcet", "")
    if "descripcion" not in datos and "denominacion" in datos:
        datos = dict(datos)
        datos["descripcion"] = datos.get("denominacion", "")
    if "expedicion" not in datos and "lote" in datos:
        datos = dict(datos)
        datos["expedicion"] = datos.get("lote", "")

    limpios = {campo: str(datos.get(campo, VALORES_INICIALES.get(campo, ""))).strip() for campo in CAMPOS}
    for campo in ("referencia", "version"):
        if es_solo_ceros(limpios[campo]):
            limpios[campo] = ""

    for campo, longitud in (("proveedor", 10), ("pedido", 10), ("cantidad", 6)):
        if limpios[campo] and limpios[campo].isdigit() and len(limpios[campo]) < longitud:
            limpios[campo] = limpios[campo].zfill(longitud)

    return limpios


def validar_datos(datos):
    obligatorios = ["codigo_logistico", "num_serie", "descripcion", "proveedor", "pedido", "cantidad", "expedicion"]
    faltantes = [campo for campo in obligatorios if not datos.get(campo)]

    if faltantes:
        raise ValueError("Faltan campos obligatorios: " + ", ".join(faltantes))

    if datos["referencia"]:
        if not es_ascii(datos["referencia"]):
            raise ValueError("El campo referencia solo acepta caracteres ASCII.")
        if len(datos["referencia"]) > LIMITE_REFERENCIA:
            raise ValueError(f"El campo referencia no puede tener mas de {LIMITE_REFERENCIA} caracteres.")

    if datos["version"]:
        if not es_alfanumerico_ascii(datos["version"]):
            raise ValueError("El campo version solo acepta letras y numeros.")
        if len(datos["version"]) > LIMITE_VERSION:
            raise ValueError(f"El campo version no puede tener mas de {LIMITE_VERSION} caracteres.")

    requerir_digitos_maximos(datos, "codigo_logistico", LIMITE_CODIGO_LOGISTICO, "codigo lorcet")

    if not es_alfanumerico_ascii(datos["num_serie"]):
        raise ValueError("El campo num serie solo acepta letras y numeros.")
    if len(datos["num_serie"]) > LIMITE_NUM_SERIE:
        raise ValueError(f"El campo num_serie no puede tener mas de {LIMITE_NUM_SERIE} caracteres.")

    if len(datos["descripcion"]) > LIMITE_DENOMINACION:
        raise ValueError(f"El campo descripcion no puede tener mas de {LIMITE_DENOMINACION} caracteres.")

    requerir_digitos_exactos(datos, "proveedor", 10, "proveedor")
    requerir_digitos_exactos(datos, "pedido", 10, "pedido")
    requerir_digitos_exactos(datos, "cantidad", 6, "cantidad")
    requerir_expedicion_valida(datos)


def crear_codigo_barras(datos):
    return (
        datos["codigo_logistico"]
        + datos["proveedor"]
        + datos["pedido"]
        + datos["cantidad"]
        + datos["expedicion"]
    )


def requerir_digitos_exactos(datos, campo, longitud, nombre=None):
    nombre = nombre or campo
    valor = datos[campo]
    if not valor.isdigit() or len(valor) != longitud:
        raise ValueError(f"El campo {nombre} debe tener exactamente {longitud} digitos.")


def requerir_expedicion_valida(datos):
    requerir_digitos_exactos(datos, "expedicion", 4, "exp")
    valor = datos["expedicion"]
    semana = int(valor[:2])
    anio = int(valor[2:])
    if semana < 1 or semana > 52 or anio < 20 or anio > 99:
        raise ValueError("El campo exp debe tener los dos primeros digitos entre 01 y 52, y los dos ultimos entre 20 y 99.")


def requerir_digitos_maximos(datos, campo, longitud, nombre=None):
    nombre = nombre or campo
    valor = datos[campo]
    if not valor.isdigit():
        raise ValueError(f"El campo {nombre} solo acepta numeros.")
    if len(valor) > longitud:
        raise ValueError(f"El campo {nombre} no puede tener mas de {longitud} digitos.")


def es_alfanumerico_ascii(valor):
    return bool(valor) and all(caracter.isascii() and caracter.isalnum() for caracter in valor)


def es_ascii(valor):
    return bool(valor) and valor.isascii()


def validar_codigo_barras_128(codigo_barras):
    if not codigo_barras:
        raise ValueError("El codigo de barras no puede estar vacio.")

    if not codigo_barras.isascii():
        raise ValueError("El codigo de barras solo acepta caracteres ASCII.")


def cm(valor):
    return valor * 10 * mm


def fuente_config(negrita=False):
    return PDF_FUENTE_NEGRITA if negrita else PDF_FUENTE


def dibujar_texto(pdf, x, y, texto, tam, negrita=False):
    pdf.setFont(fuente_config(negrita), tam)
    pdf.drawString(x, y, texto)


def formato_visual_campo(campo, valor):
    if campo == "expedicion" and len(valor) == 4 and valor.isdigit():
        return valor[:2] + " / " + valor[2:]

    return valor


def dibujar_texto_campo(pdf, x, y, datos, config):
    campo = config["campo"]
    dibujar_texto(
        pdf,
        x + config["x"],
        y + config["y"],
        formato_visual_campo(campo, datos[campo]),
        config["tam"],
        config.get("negrita", False),
    )


def dibujar_texto_fijo(pdf, x, y, config):
    dibujar_texto(
        pdf,
        x + config["x"],
        y + config["y"],
        config["texto"],
        config["tam"],
        config.get("negrita", False),
    )


def dibujar_texto_centrado(pdf, x, y, texto, config):
    pdf.setFont(fuente_config(config.get("negrita", False)), config["tam"])
    pdf.drawCentredString(x + config["x"] + (config["w"] / 2), y + config["y"], texto)


def crear_codigo128(valor, config):
    return code128.Code128Auto(
        valor,
        barHeight=config["alto_mm"] * mm,
        barWidth=config["ancho_barra"],
    )


def dibujar_codigo128(pdf, x, y, valor, config):
    barcode = crear_codigo128(valor, config)
    barcode.drawOn(pdf, x + config["x"], y + config["y"])
    return barcode


def dibujar_texto_centrado_en_x(pdf, centro_x, y, texto, config):
    pdf.setFont(fuente_config(config.get("negrita", False)), config["tam"])
    pdf.drawCentredString(centro_x, y + config["y"], texto)


def dibujar_lineas_divisorias(pdf, x, y):
    if PDF_LINEA_NEGRA_1_MOSTRAR:
        linea_1_x = x + cm(PDF_LINEA_NEGRA_1_X_CM)
        linea_1_y = y + cm(PDF_LINEA_NEGRA_1_Y_CM)
        linea_1_w = cm(PDF_LINEA_NEGRA_1_W_CM)
        pdf.setLineWidth(PDF_LINEA_NEGRA_1_GROSOR)
        pdf.line(linea_1_x, linea_1_y, linea_1_x + linea_1_w, linea_1_y)

    if PDF_LINEA_NEGRA_2_MOSTRAR:
        linea_2_x = x + cm(PDF_LINEA_NEGRA_2_X_CM)
        linea_2_y = y + cm(PDF_LINEA_NEGRA_2_Y_CM)
        linea_2_w = cm(PDF_LINEA_NEGRA_2_W_CM)
        pdf.setLineWidth(PDF_LINEA_NEGRA_2_GROSOR)
        pdf.line(linea_2_x, linea_2_y, linea_2_x + linea_2_w, linea_2_y)


def dibujar_logo(pdf, x, y):
    if not PDF_LOGO_MOSTRAR or not LOGO_PATH.exists():
        return

    pdf.drawImage(
        ImageReader(str(LOGO_PATH)),
        x + PDF_LOGO_X,
        y + PDF_LOGO_Y,
        width=PDF_LOGO_W,
        height=PDF_LOGO_H,
        mask="auto",
    )


def dibujar_bloque_codigo_superior(pdf, x, y, datos, label_config, barras_config, valor_config):
    valor = datos[barras_config["campo"]]
    dibujar_texto_fijo(pdf, x, y, label_config)
    if not valor:
        return
    barcode = dibujar_codigo128(pdf, x, y, valor, barras_config)
    centro_barras = x + barras_config["x"] + (barcode.width / 2)
    dibujar_texto_centrado_en_x(pdf, centro_barras, y, valor, valor_config)


def dibujar_etiqueta(pdf, x, y, datos, ajuste_x=0, ajuste_y=0):
    codigo_barras = crear_codigo_barras(datos)
    validar_codigo_barras_128(codigo_barras)
    contenido_x = x + ajuste_x
    contenido_y = y + ajuste_y

    if PDF_DIVISION_12_RECTANGULOS_MOSTRAR:
        pdf.setLineWidth(PDF_MARCO_GROSOR)
        pdf.rect(x + PDF_MARCO_X, y + PDF_MARCO_Y, PDF_MARCO_W, PDF_MARCO_H)

    dibujar_lineas_divisorias(pdf, contenido_x, contenido_y)

    dibujar_bloque_codigo_superior(
        pdf, contenido_x, contenido_y, datos,
        PDF_REFERENCIA_LABEL, PDF_REFERENCIA_BARRAS, PDF_REFERENCIA_VALOR,
    )
    dibujar_bloque_codigo_superior(
        pdf, contenido_x, contenido_y, datos,
        PDF_VERSION_LABEL, PDF_VERSION_BARRAS, PDF_VERSION_VALOR,
    )
    dibujar_bloque_codigo_superior(
        pdf, contenido_x, contenido_y, datos,
        PDF_NUM_SERIE_LABEL, PDF_NUM_SERIE_BARRAS, PDF_NUM_SERIE_VALOR,
    )

    dibujar_texto_campo(pdf, contenido_x, contenido_y, datos, PDF_CODIGO_LOGISTICO)
    dibujar_texto_campo(pdf, contenido_x, contenido_y, datos, PDF_DENOMINACION)
    dibujar_logo(pdf, contenido_x, contenido_y)

    dibujar_texto_fijo(pdf, contenido_x, contenido_y, PDF_PROVEEDOR_LABEL)
    dibujar_texto_campo(pdf, contenido_x, contenido_y, datos, PDF_PROVEEDOR_VALOR)
    dibujar_texto_fijo(pdf, contenido_x, contenido_y, PDF_PEDIDO_LABEL)
    dibujar_texto_campo(pdf, contenido_x, contenido_y, datos, PDF_PEDIDO_VALOR)
    dibujar_texto_fijo(pdf, contenido_x, contenido_y, PDF_EXPEDICION_LABEL)
    dibujar_texto_campo(pdf, contenido_x, contenido_y, datos, PDF_EXPEDICION_VALOR)

    barras_inferiores = crear_codigo128(codigo_barras, PDF_BARRAS_INFERIOR)
    barras_inferiores_x = contenido_x + PDF_BARRAS_INFERIOR["x"] - (barras_inferiores.width / 2)
    barras_inferiores.drawOn(
        pdf,
        barras_inferiores_x,
        contenido_y + PDF_BARRAS_INFERIOR["y"],
    )

    pdf.setFont(fuente_config(PDF_VALOR_INFERIOR.get("negrita", False)), PDF_VALOR_INFERIOR["tam"])
    pdf.drawCentredString(
        contenido_x + PDF_VALOR_INFERIOR["x"],
        contenido_y + PDF_VALOR_INFERIOR["y"],
        codigo_barras,
    )


def preparar_etiquetas_desde_excel(datos):
    ruta_excel = datos.get("equipos_excel", "")
    equipos = leer_equipos_lorcet(ruta_excel)

    etiquetas = []
    for equipo in equipos:
        etiqueta = dict(datos)
        etiqueta["referencia"] = equipo["denominacion_lorcet"]
        etiqueta["codigo_logistico"] = equipo["codigo_lorcet"]
        etiqueta["codigo_lorcet"] = equipo["codigo_lorcet"]
        etiqueta["num_serie"] = equipo["numero_de_serie"]
        etiqueta["descripcion"] = equipo["denominacion_lorcet"]
        etiqueta["pedido"] = equipo["numero_de_pedido"]
        etiqueta_limpia = limpiar_datos(etiqueta)
        for _ in range(COPIAS_POR_EQUIPO):
            etiquetas.append(dict(etiqueta_limpia))

    return etiquetas


def generar_pdf_etiquetas(etiquetas, abrir_pdf=True):
    if not etiquetas:
        raise ValueError("No hay etiquetas para generar.")

    for etiqueta in etiquetas:
        validar_datos(etiqueta)

    pdf = canvas.Canvas(str(PDF_PATH), pagesize=A4)

    for indice, datos_etiqueta in enumerate(etiquetas):
        indice_pagina = indice % (FILAS * COLUMNAS)
        if indice > 0 and indice_pagina == 0:
            pdf.showPage()

        fila = indice_pagina // COLUMNAS
        columna = indice_pagina % COLUMNAS
        y_actual = ALTO_HOJA - ((fila + 1) * alto_etiqueta)
        ajuste = PDF_AJUSTE_RECTANGULOS_CM[indice_pagina]
        ajuste_x = cm(ajuste["x_cm"])
        ajuste_y = cm(ajuste["y_cm"])
        x_actual = columna * ancho_etiqueta + cm(PDF_AJUSTE_HOJA_X_CM)
        y_actual_ajustado = y_actual + cm(PDF_AJUSTE_HOJA_Y_CM)
        dibujar_etiqueta(pdf, x_actual, y_actual_ajustado, datos_etiqueta, ajuste_x, ajuste_y)

    pdf.save()

    if abrir_pdf:
        os.startfile(PDF_PATH)

    return PDF_PATH


def generar_pdf(datos, abrir_pdf=True):
    if datos.get("equipos_excel"):
        return generar_pdf_etiquetas(preparar_etiquetas_desde_excel(datos), abrir_pdf=abrir_pdf)

    datos = limpiar_datos(datos)
    validar_datos(datos)

    return generar_pdf_etiquetas(
        [dict(datos) for _ in range(COPIAS_POR_EQUIPO)],
        abrir_pdf=abrir_pdf,
    )


def leer_json(ruta):
    return json.loads(Path(ruta).read_text(encoding="utf-8-sig"))


def escribir_json(datos):
    print(json.dumps(datos, ensure_ascii=False))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--defaults", action="store_true")
    parser.add_argument("--providers", action="store_true")
    parser.add_argument("--import-providers", action="store_true")
    parser.add_argument("--count-equipment")
    parser.add_argument("--generate")
    parser.add_argument("--no-open", action="store_true")
    args = parser.parse_args()

    if args.defaults:
        escribir_json(VALORES_INICIALES)
    elif args.providers:
        escribir_json(leer_proveedores())
    elif args.import_providers:
        escribir_json({"ok": True, "proveedores": len(importar_proveedores_desde_excel())})
    elif args.count_equipment:
        equipos = leer_equipos_lorcet(args.count_equipment)
        escribir_json({
            "ok": True,
            "equipos": len(equipos),
            "etiquetas": len(equipos) * COPIAS_POR_EQUIPO,
            "copias_por_equipo": COPIAS_POR_EQUIPO,
        })
    elif args.generate:
        datos = leer_json(args.generate)
        ruta_pdf = generar_pdf(datos, abrir_pdf=not args.no_open)
        escribir_json({"ok": True, "pdf": str(ruta_pdf)})
    else:
        generar_pdf(VALORES_INICIALES, abrir_pdf=not args.no_open)


if __name__ == "__main__":
    main()
