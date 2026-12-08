import argparse
import json
import os
import sqlite3
import sys
from pathlib import Path

from reportlab.graphics.barcode import code128
from reportlab.graphics.barcode.qr import QrCodeWidget
from reportlab.graphics import renderPDF
from reportlab.graphics.shapes import Drawing
from reportlab.lib.pagesizes import A4, landscape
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
EJECUTABLES_DIR = PROJECT_DIR / "ejecutables"
EJECUTABLES_DIR.mkdir(exist_ok=True)
DB_PATH = EJECUTABLES_DIR / "etiquetas_db_codigos_logisticos.db"
PROVEEDORES_DB_PATH = EJECUTABLES_DIR / "etiquetas_db_proveedores.db"
PDF_DIR = PROJECT_DIR / "pdf para imprimir"
PDF_DIR.mkdir(exist_ok=True)
PDF_PATH = PDF_DIR / f"{PROJECT_DIR.name}.pdf"

pdfmetrics.registerFont(TTFont("Arial", "C:/Windows/Fonts/arial.ttf"))
pdfmetrics.registerFont(TTFont("Arial-Bold", "C:/Windows/Fonts/arialbd.ttf"))

FUENTE_NORMAL = "Arial"
FUENTE_NEGRITA = "Arial-Bold"

ANCHO_HOJA, ALTO_HOJA = landscape(A4)
COLUMNAS = 2
FILAS = 2

ANCHO_ETIQUETA = ANCHO_HOJA / COLUMNAS
ALTO_ETIQUETA = ALTO_HOJA / FILAS
# =====================================================
# CONTROLES DE POSICION Y TAMANO EN EL PDF
# =====================================================
# Las coordenadas X/Y estan en puntos y se miden desde la
# esquina inferior izquierda de cada cuadro/etiqueta.
#
# X mueve izquierda/derecha.
# Y mueve abajo/arriba.
# W es ancho.
# H es alto.
# TAMANO_LETRA controla el tamano del texto.
# ESTILO puede ser "normal" o "negrita". La familia es Arial.

ESTILO_NORMAL = "normal"
ESTILO_NEGRITA = "negrita"

# =====================================================
# CONTROLES DE LINEAS NEGRAS EN EL PDF
# =====================================================
# Todo lo relacionado con lineas negras esta aqui.
#
# 1) BORDE DE CADA ETIQUETA:
#    Dibuja el rectangulo alrededor de cada cuadro/etiqueta.
#    Tambien ayuda a ver cada una de las 4 etiquetas.
MOSTRAR_BORDE_ETIQUETA = False
BORDE_ETIQUETA_GROSOR = 1

# 2) LINEAS MARCADORAS DENTRO DE CADA ETIQUETA:
#    Control antiguo. Ahora las lineas negras 1 y 2 se controlan
#    en sus bloques propios: "# Linea negra 1" y "# Linea negra 2".
MOSTRAR_LINEAS_MARCADOR = False
LINEAS_MARCADOR_CM = []
LINEA_MARCADOR_GROSOR = 0.25

# 3) LINEAS QUE DIVIDEN TODA LA HOJA EN 4:
#    Dibuja una linea vertical en el centro de la hoja y una
#    linea horizontal en el centro de la hoja.
#    Sirven para ver claramente la division 2 x 2.
DIVIDIR_HOJA_EN_4 = False
LINEA_DIVISION_HOJA_GROSOR = 0.5




# Codigo logistico.
CODIGO_LOGISTICO_X = 24
CODIGO_LOGISTICO_Y = 270
CODIGO_LOGISTICO_TAMANO_LETRA = 20
CODIGO_LOGISTICO_ESTILO = ESTILO_NEGRITA

# Logo.
# X mueve izquierda/derecha. Y mueve arriba/abajo.
# W controla el ancho real. H controla el alto real.
# Para este logo, una proporcion natural aproximada es:
# LOGO_W = 105 y LOGO_H = 25.
LOGO_X = ANCHO_ETIQUETA - 125
LOGO_Y = 262
LOGO_W = 105
LOGO_H = 25

# Denominacion.
NOMBRE_EQUIPO_X = 24
NOMBRE_EQUIPO_Y = 250
NOMBRE_EQUIPO_W = ANCHO_ETIQUETA - 169
NOMBRE_EQUIPO_TAMANO_LETRA = 14
NOMBRE_EQUIPO_ESTILO = ESTILO_NORMAL

# Linea negra 1
MOSTRAR_LINEA_NEGRA_1 = True
LINEA_NEGRA_1_DISTANCIA_CM = 8.5
LINEA_NEGRA_1_X = 0
LINEA_NEGRA_1_W = ANCHO_ETIQUETA
# Grosor en milimetros. Ejemplo: 1 = 1 mm, 0.25 = 0.25 mm.
LINEA_NEGRA_1_GROSOR = 0.50

# Proveedor y fabricante.
PROVEEDOR_FABRICANTE_ALTURA_Y = 220 

PROVEEDOR_LABEL_X = 24
PROVEEDOR_LABEL_Y = PROVEEDOR_FABRICANTE_ALTURA_Y
PROVEEDOR_LABEL_TAMANO_LETRA = 11
PROVEEDOR_LABEL_ESTILO = ESTILO_NORMAL

PROVEEDOR_VALOR_X = 85
PROVEEDOR_VALOR_Y = PROVEEDOR_FABRICANTE_ALTURA_Y
PROVEEDOR_VALOR_TAMANO_LETRA = 11
PROVEEDOR_VALOR_ESTILO = ESTILO_NEGRITA

FABRICANTE_VALOR_X = 180
FABRICANTE_VALOR_Y = PROVEEDOR_FABRICANTE_ALTURA_Y
FABRICANTE_VALOR_W = ANCHO_ETIQUETA - 260
FABRICANTE_VALOR_TAMANO_LETRA = 11
FABRICANTE_VALOR_ESTILO = ESTILO_NORMAL



# pedido, fecha y bultos.
FILA_LABEL_TAMANO_LETRA = 12
FILA_LABEL_ESTILO = ESTILO_NORMAL
PEDIDO_FECHA_BULTO_ALTURA_Y_LABEL = 200
PEDIDO_FECHA_BULTO_ALTURA_Y_VALOR = 185


PEDIDO_LABEL_X = 24
PEDIDO_LABEL_Y = PEDIDO_FECHA_BULTO_ALTURA_Y_LABEL
PEDIDO_VALOR_X = 24
PEDIDO_VALOR_Y = PEDIDO_FECHA_BULTO_ALTURA_Y_VALOR

FECHA_LABEL_X = 190
FECHA_LABEL_Y = PEDIDO_FECHA_BULTO_ALTURA_Y_LABEL
FECHA_VALOR_X = 190
FECHA_VALOR_Y = PEDIDO_FECHA_BULTO_ALTURA_Y_VALOR

BULTOS_LABEL_X = 300
BULTOS_LABEL_Y = PEDIDO_FECHA_BULTO_ALTURA_Y_LABEL
BULTOS_VALOR_X = 300
BULTOS_VALOR_Y = PEDIDO_FECHA_BULTO_ALTURA_Y_VALOR


# Lote/Version
LOTE_ALTURA_Y = 165
LOTE_FONT_SIZE = 12

LOTE_LABEL_X = 24
LOTE_LABEL_Y = LOTE_ALTURA_Y
LOTE_VALOR_X = 155
LOTE_VALOR_Y = LOTE_ALTURA_Y

FILA_VALOR_TAMANO_LETRA = LOTE_FONT_SIZE
FILA_VALOR_ESTILO = ESTILO_NORMAL


# Grupo/Serie.
GRUPO_SERIE_ALTURA_Y = 140
GRUPO_SERIE_LETRA_SIZE = 12

GRUPO_SERIE_LABEL_X = 24
GRUPO_SERIE_LABEL_Y = GRUPO_SERIE_ALTURA_Y
GRUPO_SERIE_LABEL_TAMANO_LETRA = GRUPO_SERIE_LETRA_SIZE
GRUPO_SERIE_LABEL_ESTILO = ESTILO_NORMAL

GRUPO_SERIE_VALOR_X = 154
GRUPO_SERIE_VALOR_Y = GRUPO_SERIE_ALTURA_Y
GRUPO_SERIE_VALOR_W = ANCHO_ETIQUETA - 145
GRUPO_SERIE_VALOR_TAMANO_LETRA = GRUPO_SERIE_LETRA_SIZE
GRUPO_SERIE_VALOR_ESTILO = ESTILO_NORMAL



# Cantidades y peso.

CANTIDAD_ESTANDAR_PRESENTE_PESO_LABEL_Y = 115
CANTIDAD_ESTANDAR_PRESENTE_PESO_VALOR_Y = 100
CANTIDAD_ESTANDAR_PRESENTE_PESO_FONT_SIZE = 11

CANTIDAD_ESTANDAR_LABEL_X = 77
CANTIDAD_ESTANDAR_LABEL_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_LABEL_Y
CANTIDAD_ESTANDAR_VALOR_X = 25
CANTIDAD_ESTANDAR_VALOR_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_VALOR_Y
CANTIDAD_ESTANDAR_FONT_SIZE = CANTIDAD_ESTANDAR_PRESENTE_PESO_FONT_SIZE


CANTIDAD_PRESENTE_LABEL_X = 210
CANTIDAD_PRESENTE_LABEL_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_LABEL_Y
CANTIDAD_PRESENTE_VALOR_X = 159
CANTIDAD_PRESENTE_VALOR_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_VALOR_Y
CANTIDAD_PRESENTE_FONT_SIZE = CANTIDAD_ESTANDAR_PRESENTE_PESO_FONT_SIZE



PESO_APROX_LABEL_X = 358
PESO_APROX_LABEL_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_LABEL_Y
PESO_APROX_VALOR_X = 326
PESO_APROX_VALOR_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_VALOR_Y
PESO_APROX_FONT_SIZE = CANTIDAD_ESTANDAR_PRESENTE_PESO_FONT_SIZE


# Linea negra 2
MOSTRAR_LINEA_NEGRA_2 = False
LINEA_NEGRA_2_DISTANCIA_CM = 3
LINEA_NEGRA_2_X = 0
LINEA_NEGRA_2_W = ANCHO_ETIQUETA
# Grosor en milimetros. Ejemplo: 1 = 1 mm, 0.25 = 0.25 mm.
LINEA_NEGRA_2_GROSOR = 0.25

# Codigo de barras.
# CODIGO_BARRAS_X mueve las barras negras en el PDF.
# Mas pequeno = mas a la izquierda. Mas grande = mas a la derecha.
CODIGO_BARRAS_X = 18
CODIGO_BARRAS_Y = 40

# Alto del codigo de barras en centimetros.
# Sube este valor para hacerlo mas alto.
CODIGO_BARRAS_ALTO_CM = 1.6

# Ancho/grosor de las barras en puntos PDF.
# Sube este valor para hacer el codigo mas grande/ancho.
# Bajalo si el codigo se sale por la derecha.
CODIGO_BARRAS_ANCHO_BARRA = 1.50

# NUMERO_CODIGO_BARRAS_CENTRO_X mueve el numero que aparece debajo.
# Ojo: este valor es el centro del texto, no el borde izquierdo.
NUMERO_CODIGO_BARRAS_CENTRO_X = ANCHO_ETIQUETA / 2
NUMERO_CODIGO_BARRAS_Y = 20
NUMERO_CODIGO_BARRAS_TAMANO_LETRA = 12
NUMERO_CODIGO_BARRAS_ESTILO = ESTILO_NORMAL

# =====================================================
# QR OPCIONAL EN EL PDF
# =====================================================
# El QR solo aparece si en la interfaz escribes algo en
# el campo "Valor del QR". Si ese campo esta vacio, no se
# dibuja nada en el PDF.
#
# Las coordenadas se miden desde la esquina inferior izquierda
# de cada etiqueta.
#
# QR_X mueve el QR a la izquierda/derecha.
#   - Numero mas pequeno = mas a la izquierda.
#   - Numero mas grande  = mas a la derecha.
#
# QR_Y mueve el QR abajo/arriba.
#   - Numero mas pequeno = mas abajo.
#   - Numero mas grande  = mas arriba.
#
# QR_TAMANO_CM controla el cuadro total del QR en centimetros.
# El codigo lo convierte a puntos PDF con esta formula:
#   centimetros * 10 * mm
#
# Ejemplos:
#   1.0 = 1 cm x 1 cm
#   1.5 = 1.5 cm x 1.5 cm
#
# IMPORTANTE:
# ReportLab agrega por defecto un margen blanco interno al QR
# llamado "barBorder". Ese margen hace que la parte negra visible
# mida menos que QR_TAMANO_CM.
#
# QR_MARGEN_BLANCO_MODULOS controla ese margen interno:
#   0 = la parte negra del QR usa todo el cuadro de 1 cm.
#   4 = margen blanco estandar de QR, pero lo negro se ve mas pequeno.
#
# Como estas midiendo el QR visible con regla, lo dejamos en 0.
#
# Al imprimir, usa escala 100% / "Tamano real".
# Si imprimes con "Ajustar a pagina", Windows o el visor PDF puede
# agrandar o reducir el QR aunque aqui este definido como 1 cm.
QR_X = ANCHO_ETIQUETA - 70
QR_Y = 160
QR_TAMANO_CM = 1.0
QR_MARGEN_BLANCO_MODULOS = 0

CAMPOS = [
    "codigo_logistico",
    "nombre_equipo",
    "proveedor",
    "fabricante",
    "pedido",
    "lote",
    "grupo_serie",
    "fecha_expedicion",
    "cantidad_estandar",
    "cantidad_presente",
    "peso_aproximado",
    "bultos",
    "qr_valor",
    "cantidad_etiquetas",
]

VALORES_INICIALES = {
    "codigo_logistico": "88818454",
    "nombre_equipo": "J4858C-HPE X121 1G SFP SX Transceiver",
    "proveedor": "0000800263",
    "fabricante": "TALLER BGA",
    "pedido": "5024647",
    "lote": "0000",
    "grupo_serie": "ABC1234567890ABC1234567890ABC123",
    "fecha_expedicion": "25/26",
    "cantidad_estandar": "285",
    "cantidad_presente": "30",
    "peso_aproximado": "31.0",
    "bultos": "30",
    "qr_valor": "",
    "cantidad_etiquetas": "4",
}

CAMPOS_BUSQUEDA = ["codigo_logistico", "nombre_equipo"]
CAMPOS_DB = CAMPOS_BUSQUEDA + ["actualizado_en"]
CAMPOS_PROVEEDOR = ["proveedor", "fabricante"]
CAMPOS_PROVEEDOR_DB = CAMPOS_PROVEEDOR + ["actualizado_en"]
LONGITUD_CODIGO_BARRAS = 38


def limpiar_datos(datos):
    datos_limpios = {campo: str(datos.get(campo, "")).strip() for campo in CAMPOS}
    if not datos_limpios["cantidad_etiquetas"]:
        datos_limpios["cantidad_etiquetas"] = "4"
    if datos_limpios["proveedor"].isdigit():
        datos_limpios["proveedor"] = datos_limpios["proveedor"].zfill(10)
    if datos_limpios["pedido"].isdigit():
        datos_limpios["pedido"] = datos_limpios["pedido"].zfill(10)
    return datos_limpios


def validar_datos(datos):
    obligatorios = ["codigo_logistico", "proveedor", "pedido", "lote", "grupo_serie", "cantidad_presente"]
    faltantes = [campo for campo in obligatorios if not datos.get(campo)]

    if faltantes:
        raise ValueError("Faltan campos obligatorios: " + ", ".join(faltantes))

    if not datos["codigo_logistico"].isdigit() or len(datos["codigo_logistico"]) != 8:
        raise ValueError("Codigo logistico debe tener exactamente 8 digitos numericos.")

    if not datos["nombre_equipo"]:
        raise ValueError("Denominacion es obligatoria. Debes escribir un valor.")

    if len(datos["nombre_equipo"]) > 100:
        raise ValueError("Denominacion no puede tener mas de 100 caracteres.")

    if not datos["proveedor"].isdigit() or len(datos["proveedor"]) != 10:
        raise ValueError("Proveedor debe tener exactamente 10 digitos numericos.")

    if len(datos["fabricante"]) > 50:
        raise ValueError("Fabricante no puede tener mas de 50 caracteres.")

    if not datos["pedido"].isdigit() or len(datos["pedido"]) > 10:
        raise ValueError("Pedido debe ser numerico y tener maximo 10 digitos.")

    if not datos["lote"].isdigit() or len(datos["lote"]) > 4:
        raise ValueError("Lote/Version solo acepta numeros y maximo 4 digitos.")

    if len(datos["grupo_serie"]) != 32 or not datos["grupo_serie"].isalnum():
        raise ValueError("Grupo/Serie debe tener exactamente 32 caracteres alfanumericos.")

    validar_fecha_expedicion(datos["fecha_expedicion"])
    validar_entero_rango(datos["bultos"], "Bultos", 1, 999)
    validar_entero_rango(datos["cantidad_estandar"], "Cantidad estandar", 1, 9999)
    validar_entero_rango(datos["cantidad_presente"], "Cantidad presente", 1, 9999)
    validar_decimal(datos["peso_aproximado"], "Peso aproximado")
    validar_entero_rango(datos["cantidad_etiquetas"], "Cantidad de etiquetas", 1, 400)


def validar_fecha_expedicion(valor):
    if len(valor) != 5 or valor[2] != "/":
        raise ValueError("Fecha expedicion debe tener el formato 01/00 hasta 52/99, por ejemplo 23/02.")

    primera = valor[:2]
    segunda = valor[3:]
    if not primera.isdigit() or not segunda.isdigit():
        raise ValueError("Fecha expedicion solo acepta numeros separados por /.")

    primera_num = int(primera)
    segunda_num = int(segunda)
    if primera_num < 1 or primera_num > 52 or segunda_num < 0 or segunda_num > 99:
        raise ValueError("Fecha expedicion debe estar entre 01/00 y 52/99.")


def validar_entero_rango(valor, etiqueta, minimo, maximo):
    if not valor.isdigit():
        raise ValueError(f"{etiqueta} debe ser numerico.")

    numero = int(valor)
    if numero < minimo or numero > maximo:
        raise ValueError(f"{etiqueta} debe estar entre {minimo} y {maximo}.")


def validar_decimal(valor, etiqueta):
    if not valor or valor.startswith((",", ".")) or valor.endswith((",", ".")):
        raise ValueError(f"{etiqueta} debe ser decimal, por ejemplo 31.0.")

    normalizado = valor.replace(",", ".")
    try:
        float(normalizado)
    except ValueError:
        raise ValueError(f"{etiqueta} solo acepta numeros y separador decimal.")


def crear_codigo_barras(datos):
    codigo_logistico = str(datos["codigo_logistico"]).zfill(8)
    proveedor = str(datos["proveedor"]).zfill(10)
    pedido = str(datos["pedido"]).zfill(10)
    cantidad_presente = str(int(datos["cantidad_presente"])).zfill(6)
    lote = str(datos["lote"]).zfill(4)
    return (
        codigo_logistico
        + proveedor
        + pedido
        + cantidad_presente
        + lote
    )


def mostrar_numero_sin_ceros_izquierda(valor):
    if not str(valor).isdigit():
        return str(valor)

    return str(int(valor))


def mostrar_blanco_si_solo_ceros(valor):
    texto = str(valor).strip()
    if texto and set(texto) == {"0"}:
        return ""

    return texto


def mostrar_fecha_con_espacios(valor):
    return str(valor).replace("/", " / ")


def validar_codigo_barras_128c(codigo_barras):
    if not codigo_barras.isdigit():
        raise ValueError("El codigo de barras solo acepta numeros.")
    if len(codigo_barras) != LONGITUD_CODIGO_BARRAS:
        raise ValueError(f"El codigo de barras debe tener exactamente {LONGITUD_CODIGO_BARRAS} digitos.")


def fuente_por_estilo(estilo):
    return FUENTE_NEGRITA if estilo == ESTILO_NEGRITA else FUENTE_NORMAL


def fijar_fuente(pdf, tamano, estilo):
    pdf.setFont(fuente_por_estilo(estilo), tamano)


def dibujar_texto(pdf, texto, base_x, base_y, x, y, tamano, estilo):
    fijar_fuente(pdf, tamano, estilo)
    pdf.drawString(base_x + x, base_y + y, texto)


def dibujar_texto_centrado(pdf, texto, base_x, base_y, centro_x, y, tamano, estilo):
    fijar_fuente(pdf, tamano, estilo)
    pdf.drawCentredString(base_x + centro_x, base_y + y, texto)


def dibujar_texto_ajustado(pdf, texto, x, y, ancho_maximo, estilo, tamano):
    pdf.setFont(fuente_por_estilo(estilo), tamano)
    pdf.drawString(x, y, texto)


def dibujar_qr(pdf, texto, x, y, tamano_cm):
    if not texto:
        return

    tamano = tamano_cm * 10 * mm
    qr = QrCodeWidget(
        texto,
        barWidth=tamano,
        barHeight=tamano,
        barBorder=QR_MARGEN_BLANCO_MODULOS,
    )
    drawing = Drawing(tamano, tamano)
    drawing.add(qr)
    renderPDF.draw(drawing, pdf, x, y)


def dibujar_etiqueta(pdf, x, y, datos):
    codigo_barras = crear_codigo_barras(datos)
    validar_codigo_barras_128c(codigo_barras)

    if MOSTRAR_BORDE_ETIQUETA:
        pdf.setLineWidth(BORDE_ETIQUETA_GROSOR)
        pdf.rect(x, y, ANCHO_ETIQUETA, ALTO_ETIQUETA)

    if MOSTRAR_LINEAS_MARCADOR:
        pdf.setLineWidth(LINEA_MARCADOR_GROSOR)
        for distancia_cm in LINEAS_MARCADOR_CM:
            marcador_y = y + (distancia_cm * 10 * mm)
            pdf.line(x, marcador_y, x + ANCHO_ETIQUETA, marcador_y)

    if MOSTRAR_LINEA_NEGRA_1:
        pdf.setLineWidth(LINEA_NEGRA_1_GROSOR * mm)
        linea_negra_1_y = y + (LINEA_NEGRA_1_DISTANCIA_CM * 10 * mm)
        pdf.line(x + LINEA_NEGRA_1_X, linea_negra_1_y, x + LINEA_NEGRA_1_X + LINEA_NEGRA_1_W, linea_negra_1_y)

    if MOSTRAR_LINEA_NEGRA_2:
        pdf.setLineWidth(LINEA_NEGRA_2_GROSOR * mm)
        linea_negra_2_y = y + (LINEA_NEGRA_2_DISTANCIA_CM * 10 * mm)
        pdf.line(x + LINEA_NEGRA_2_X, linea_negra_2_y, x + LINEA_NEGRA_2_X + LINEA_NEGRA_2_W, linea_negra_2_y)

    dibujar_texto(
        pdf,
        datos["codigo_logistico"],
        x,
        y,
        CODIGO_LOGISTICO_X,
        CODIGO_LOGISTICO_Y,
        CODIGO_LOGISTICO_TAMANO_LETRA,
        CODIGO_LOGISTICO_ESTILO,
    )

    if LOGO_PATH.exists():
        pdf.drawImage(
            ImageReader(str(LOGO_PATH)),
            x + LOGO_X,
            y + LOGO_Y,
            width=LOGO_W,
            height=LOGO_H,
            mask="auto",
        )

    dibujar_texto_ajustado(
        pdf,
        datos["nombre_equipo"],
        x + NOMBRE_EQUIPO_X,
        y + NOMBRE_EQUIPO_Y,
        NOMBRE_EQUIPO_W,
        NOMBRE_EQUIPO_ESTILO,
        NOMBRE_EQUIPO_TAMANO_LETRA,
    )

    dibujar_texto(pdf, "Proveedor:", x, y, PROVEEDOR_LABEL_X, PROVEEDOR_LABEL_Y, PROVEEDOR_LABEL_TAMANO_LETRA, PROVEEDOR_LABEL_ESTILO)
    dibujar_texto(pdf, datos["proveedor"], x, y, PROVEEDOR_VALOR_X, PROVEEDOR_VALOR_Y, PROVEEDOR_VALOR_TAMANO_LETRA, PROVEEDOR_VALOR_ESTILO)
    dibujar_texto_ajustado(
        pdf,
        datos["fabricante"],
        x + FABRICANTE_VALOR_X,
        y + FABRICANTE_VALOR_Y,
        FABRICANTE_VALOR_W,
        FABRICANTE_VALOR_ESTILO,
        FABRICANTE_VALOR_TAMANO_LETRA,
    )

    
    dibujar_texto(pdf, "PEDIDO", x, y, PEDIDO_LABEL_X, PEDIDO_LABEL_Y, FILA_LABEL_TAMANO_LETRA, FILA_LABEL_ESTILO)
    dibujar_texto(pdf, "F. EXPED.", x, y, FECHA_LABEL_X, FECHA_LABEL_Y, FILA_LABEL_TAMANO_LETRA, FILA_LABEL_ESTILO)
    dibujar_texto(pdf, "BULTOS", x, y, BULTOS_LABEL_X, BULTOS_LABEL_Y, FILA_LABEL_TAMANO_LETRA, FILA_LABEL_ESTILO)
    
    dibujar_texto(pdf, datos["pedido"], x, y, PEDIDO_VALOR_X, PEDIDO_VALOR_Y, FILA_LABEL_TAMANO_LETRA, FILA_VALOR_ESTILO)
    dibujar_texto(pdf, mostrar_fecha_con_espacios(datos["fecha_expedicion"]), x, y, FECHA_VALOR_X, FECHA_VALOR_Y, FILA_LABEL_TAMANO_LETRA, FILA_VALOR_ESTILO)
    dibujar_texto(pdf, datos["bultos"], x, y, BULTOS_VALOR_X, BULTOS_VALOR_Y, FILA_LABEL_TAMANO_LETRA, FILA_VALOR_ESTILO)
    
    dibujar_texto(pdf, "Lote/Version", x, y, LOTE_LABEL_X, LOTE_LABEL_Y, FILA_LABEL_TAMANO_LETRA, FILA_LABEL_ESTILO)
    dibujar_texto(pdf, mostrar_blanco_si_solo_ceros(datos["lote"]), x, y, LOTE_VALOR_X, LOTE_VALOR_Y, FILA_LABEL_TAMANO_LETRA, FILA_VALOR_ESTILO)

    dibujar_texto(
        pdf,
        "Grupo/Serie:",
        x,
        y,
        GRUPO_SERIE_LABEL_X,
        GRUPO_SERIE_LABEL_Y,
        GRUPO_SERIE_LABEL_TAMANO_LETRA,
        GRUPO_SERIE_LABEL_ESTILO,
    )
    dibujar_texto_ajustado(
        pdf,
        mostrar_blanco_si_solo_ceros(datos["grupo_serie"]),
        x + GRUPO_SERIE_VALOR_X,
        y + GRUPO_SERIE_VALOR_Y,
        GRUPO_SERIE_VALOR_W,
        GRUPO_SERIE_VALOR_ESTILO,
        GRUPO_SERIE_VALOR_TAMANO_LETRA,
    )

    dibujar_texto_centrado(pdf, "Cantidad ESTANDAR", x, y, CANTIDAD_ESTANDAR_LABEL_X, CANTIDAD_ESTANDAR_LABEL_Y, CANTIDAD_ESTANDAR_FONT_SIZE, ESTILO_NORMAL)
    dibujar_texto_centrado(pdf, "Cantidad PRESENTE", x, y, CANTIDAD_PRESENTE_LABEL_X, CANTIDAD_PRESENTE_LABEL_Y, CANTIDAD_PRESENTE_FONT_SIZE, ESTILO_NORMAL)
    dibujar_texto_centrado(pdf, "Peso APROX", x, y, PESO_APROX_LABEL_X, PESO_APROX_LABEL_Y, PESO_APROX_FONT_SIZE, ESTILO_NORMAL)

    dibujar_texto(pdf, mostrar_numero_sin_ceros_izquierda(datos["cantidad_estandar"]), x, y, CANTIDAD_ESTANDAR_VALOR_X, CANTIDAD_ESTANDAR_VALOR_Y, CANTIDAD_ESTANDAR_FONT_SIZE, ESTILO_NORMAL)
    dibujar_texto(pdf, str(int(datos["cantidad_presente"])), x, y, CANTIDAD_PRESENTE_VALOR_X, CANTIDAD_PRESENTE_VALOR_Y, CANTIDAD_PRESENTE_FONT_SIZE, ESTILO_NORMAL)
    dibujar_texto(pdf, datos["peso_aproximado"], x, y, PESO_APROX_VALOR_X, PESO_APROX_VALOR_Y, PESO_APROX_FONT_SIZE, ESTILO_NORMAL)

    dibujar_qr(
        pdf,
        datos.get("qr_valor", ""),
        x + QR_X,
        y + QR_Y,
        QR_TAMANO_CM,
    )

















    barcode = code128.Code128Auto(
        codigo_barras,
        barHeight=CODIGO_BARRAS_ALTO_CM * 10 * mm,
        barWidth=CODIGO_BARRAS_ANCHO_BARRA,
    )
    barcode.drawOn(pdf, x + CODIGO_BARRAS_X, y + CODIGO_BARRAS_Y)

    dibujar_texto_centrado(
        pdf,
        codigo_barras,
        x,
        y,
        NUMERO_CODIGO_BARRAS_CENTRO_X,
        NUMERO_CODIGO_BARRAS_Y,
        NUMERO_CODIGO_BARRAS_TAMANO_LETRA,
        NUMERO_CODIGO_BARRAS_ESTILO,
    )


def dibujar_lineas_division_hoja(pdf):
    if not DIVIDIR_HOJA_EN_4:
        return

    pdf.setLineWidth(LINEA_DIVISION_HOJA_GROSOR)
    pdf.line(ANCHO_ETIQUETA, 0, ANCHO_ETIQUETA, ALTO_HOJA)
    pdf.line(0, ALTO_ETIQUETA, ANCHO_HOJA, ALTO_ETIQUETA)


def generar_pdf(datos, abrir_pdf=False):
    datos = limpiar_datos(datos)
    validar_datos(datos)

    pdf = canvas.Canvas(str(PDF_PATH), pagesize=landscape(A4))
    cantidad_etiquetas = int(datos["cantidad_etiquetas"])
    etiquetas_por_pagina = COLUMNAS * FILAS

    for indice in range(cantidad_etiquetas):
        posicion_pagina = indice % etiquetas_por_pagina

        if indice > 0 and posicion_pagina == 0:
            dibujar_lineas_division_hoja(pdf)
            pdf.showPage()

        fila = posicion_pagina // COLUMNAS
        columna = posicion_pagina % COLUMNAS
        x_actual = columna * ANCHO_ETIQUETA
        y_actual = ALTO_HOJA - ((fila + 1) * ALTO_ETIQUETA)
        dibujar_etiqueta(pdf, x_actual, y_actual, datos)

    dibujar_lineas_division_hoja(pdf)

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
            nombre_equipo TEXT NOT NULL DEFAULT '',
            actualizado_en TEXT DEFAULT CURRENT_TIMESTAMP
        )
        """
    )
    migrar_tabla_etiquetas(conn)
    return conn


def conectar_proveedores_db():
    conn = sqlite3.connect(PROVEEDORES_DB_PATH)
    conn.execute(
        """
        CREATE TABLE IF NOT EXISTS proveedores (
            proveedor TEXT PRIMARY KEY,
            fabricante TEXT NOT NULL DEFAULT '',
            actualizado_en TEXT DEFAULT CURRENT_TIMESTAMP
        )
        """
    )
    migrar_tabla_proveedores(conn)
    return conn


def migrar_tabla_etiquetas(conn):
    columnas = [fila[1] for fila in conn.execute("PRAGMA table_info(etiquetas)").fetchall()]

    if columnas == CAMPOS_DB:
        return

    conn.execute("DROP TABLE IF EXISTS etiquetas_anterior")
    conn.execute("ALTER TABLE etiquetas RENAME TO etiquetas_anterior")
    conn.execute(
        """
        CREATE TABLE etiquetas (
            codigo_logistico TEXT PRIMARY KEY,
            nombre_equipo TEXT NOT NULL DEFAULT '',
            actualizado_en TEXT DEFAULT CURRENT_TIMESTAMP
        )
        """
    )

    columnas_anteriores = [fila[1] for fila in conn.execute("PRAGMA table_info(etiquetas_anterior)").fetchall()]
    columnas_copiables = [campo for campo in CAMPOS_BUSQUEDA if campo in columnas_anteriores]

    if "codigo_logistico" in columnas_copiables:
        columnas_insert = ", ".join(columnas_copiables)
        valores_select = ", ".join(columnas_copiables)
        conn.execute(
            f"""
            INSERT OR REPLACE INTO etiquetas ({columnas_insert})
            SELECT {valores_select}
            FROM etiquetas_anterior
            WHERE codigo_logistico IS NOT NULL
            """
        )

    conn.execute("DROP TABLE etiquetas_anterior")


def migrar_tabla_proveedores(conn):
    columnas = [fila[1] for fila in conn.execute("PRAGMA table_info(proveedores)").fetchall()]

    if columnas == CAMPOS_PROVEEDOR_DB:
        return

    conn.execute("DROP TABLE IF EXISTS proveedores_anterior")
    conn.execute("ALTER TABLE proveedores RENAME TO proveedores_anterior")
    conn.execute(
        """
        CREATE TABLE proveedores (
            proveedor TEXT PRIMARY KEY,
            fabricante TEXT NOT NULL DEFAULT '',
            actualizado_en TEXT DEFAULT CURRENT_TIMESTAMP
        )
        """
    )

    columnas_anteriores = [fila[1] for fila in conn.execute("PRAGMA table_info(proveedores_anterior)").fetchall()]
    columnas_copiables = [campo for campo in CAMPOS_PROVEEDOR if campo in columnas_anteriores]

    if "proveedor" in columnas_copiables:
        columnas_insert = ", ".join(columnas_copiables)
        valores_select = ", ".join(columnas_copiables)
        conn.execute(
            f"""
            INSERT OR REPLACE INTO proveedores ({columnas_insert})
            SELECT {valores_select}
            FROM proveedores_anterior
            WHERE proveedor IS NOT NULL
            """
        )

    conn.execute("DROP TABLE proveedores_anterior")


def listar_codigos_guardados():
    with conectar_db() as conn:
        filas = conn.execute(
            "SELECT codigo_logistico, nombre_equipo FROM etiquetas ORDER BY actualizado_en DESC, codigo_logistico"
        ).fetchall()

    return [f"{fila[0]} - {fila[1]}" for fila in filas]


def listar_proveedores_guardados():
    with conectar_proveedores_db() as conn:
        filas = conn.execute(
            "SELECT proveedor, fabricante FROM proveedores ORDER BY actualizado_en DESC, proveedor"
        ).fetchall()

    return [f"{fila[0]} - {fila[1]}" for fila in filas]


def cargar_desde_db(codigo_logistico):
    with conectar_db() as conn:
        fila = conn.execute(
            "SELECT codigo_logistico, nombre_equipo FROM etiquetas WHERE codigo_logistico = ?",
            (codigo_logistico,),
        ).fetchone()

    if not fila:
        return None

    return dict(zip(CAMPOS_BUSQUEDA, fila))


def cargar_proveedor_desde_db(proveedor):
    proveedor = str(proveedor).strip()
    if proveedor.isdigit():
        proveedor = proveedor.zfill(10)

    with conectar_proveedores_db() as conn:
        fila = conn.execute(
            "SELECT proveedor, fabricante FROM proveedores WHERE proveedor = ?",
            (proveedor,),
        ).fetchone()

    if not fila:
        return None

    return dict(zip(CAMPOS_PROVEEDOR, fila))


def leer_json(ruta):
    return json.loads(Path(ruta).read_text(encoding="utf-8-sig"))


def escribir_json(datos):
    print(json.dumps(datos, ensure_ascii=False))


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--defaults", action="store_true")
    parser.add_argument("--codes", action="store_true")
    parser.add_argument("--provider-codes", action="store_true")
    parser.add_argument("--load")
    parser.add_argument("--load-provider")
    parser.add_argument("--generate")
    parser.add_argument("--no-open", action="store_true")
    args = parser.parse_args()

    conectar_db().close()
    conectar_proveedores_db().close()

    if args.defaults:
        escribir_json(VALORES_INICIALES)
    elif args.codes:
        escribir_json(listar_codigos_guardados())
    elif args.provider_codes:
        escribir_json(listar_proveedores_guardados())
    elif args.load:
        escribir_json(cargar_desde_db(args.load) or {})
    elif args.load_provider:
        escribir_json(cargar_proveedor_desde_db(args.load_provider) or {})
    elif args.generate:
        ruta_pdf = generar_pdf(leer_json(args.generate), abrir_pdf=not args.no_open)
        escribir_json({"ok": True, "pdf": str(ruta_pdf)})
    else:
        print(generar_pdf(VALORES_INICIALES))


if __name__ == "__main__":
    main()
