using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

public class EtiquetasApp : Form
{
    private const string FUENTE_APP = "Arial";

    // =====================================================
    // CONTROLES DE DISENO DE LA VENTANA
    // =====================================================
    // Cambia estos valores para mover o redimensionar la
    // interfaz. X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto.

    private const int VENTANA_W = 760;
    private const int VENTANA_H = 830;
    private const int VENTANA_MIN_W = 760;
    private const int VENTANA_MIN_H = 830;
    private const int CONTENIDO_W = 760;
    private const int CONTENIDO_H = 800;

    private const string TITULO_TEXTO = "Generador de Etiquetas 2 x 2";
    private const int TITULO_X = 0;
    private const int TITULO_Y = 18;
    private const int TITULO_W = CONTENIDO_W;
    private const int TITULO_H = 28;

    private const int ETIQUETA_X = 40;
    private const int ETIQUETA_Y = 52;
    private const int ETIQUETA_W = 680;
    private const int ETIQUETA_H = 480;

    // =====================================================
    // LINEAS NEGRAS DE LA PREVISUALIZACION
    // =====================================================
    // Cambia MOSTRAR_LINEA_X a true para verla o false para ocultarla.
    // X/Y mueven la linea. W controla el ancho. H controla el grosor.

    private const bool MOSTRAR_LINEA_1 = false;
    private const int LINEA_1_X = 0;
    private const int LINEA_1_Y = 74;
    private const int LINEA_1_W = ETIQUETA_W;
    private const int LINEA_1_H = 1;

    private const bool MOSTRAR_LINEA_2 = false;
    private const int LINEA_2_X = 0;
    private const int LINEA_2_Y = 370;
    private const int LINEA_2_W = ETIQUETA_W;
    private const int LINEA_2_H = 1;

    private const bool MOSTRAR_LINEA_3 = false;
    private const int LINEA_3_X = 0;
    private const int LINEA_3_Y = 0;
    private const int LINEA_3_W = ETIQUETA_W;
    private const int LINEA_3_H = 1;

    // =====================================================
    // COLORES DE CAMPOS EDITABLES
    // =====================================================
    // Estos colores marcan los cuadros donde debes escribir.
    //
    // Cambia los valores RGB para elegir el color.
    // Ejemplos:
    // Amarillo claro: 255, 249, 196
    // Azul claro:     230, 245, 255
    // Verde claro:    232, 255, 232
    // Blanco:         255, 255, 255

    private const int COLOR_CAMPO_R = 240;
    private const int COLOR_CAMPO_G = 240;
    private const int COLOR_CAMPO_B = 240;

    // Color cuando el campo esta seleccionado.
    private const int COLOR_CAMPO_ACTIVO_R = 215;
    private const int COLOR_CAMPO_ACTIVO_G = 215;
    private const int COLOR_CAMPO_ACTIVO_B = 215;

    private static readonly Color COLOR_CAMPO_EDITABLE = MakeColor(COLOR_CAMPO_R, COLOR_CAMPO_G, COLOR_CAMPO_B);
    private static readonly Color COLOR_CAMPO_EDITABLE_ACTIVO = MakeColor(COLOR_CAMPO_ACTIVO_R, COLOR_CAMPO_ACTIVO_G, COLOR_CAMPO_ACTIVO_B);
    private static readonly Color COLOR_TEXTO_NORMAL = Color.Black;

    // Color de las frases guia dentro de los cuadros.
    // Ejemplo gris: 128, 128, 128
    // Ejemplo negro: 0, 0, 0
    // Ejemplo azul: 40, 80, 180
    private const int COLOR_GUIA_R = 128;
    private const int COLOR_GUIA_G = 128;
    private const int COLOR_GUIA_B = 128;

    private static readonly Color COLOR_TEXTO_GUIA = MakeColor(COLOR_GUIA_R, COLOR_GUIA_G, COLOR_GUIA_B);

    // =====================================================
    // RESTRICCIONES DE CAMPOS
    // =====================================================
    // El codigo logistico debe tener exactamente 8 caracteres.
    // El texto guia aparece solo cuando el campo esta vacio.

    private const int LIMITE_CODIGO_LOGISTICO = 8;
    private const int LIMITE_NOMBRE_EQUIPO = 55;
    private const int LIMITE_PROVEEDOR = 10;
    private const int LIMITE_FABRICANTE = 40;
    private const int LIMITE_LOTE_VERSION = 4;
    private const int LIMITE_PEDIDO = 10;
    private const int LIMITE_FECHA_EXPEDICION = 5;
    private const int LIMITE_BULTOS = 3;
    private const int LIMITE_CANTIDAD_ESTANDAR = 4;
    private const int LIMITE_CANTIDAD_PRESENTE_VISIBLE = 4;
    private const int LIMITE_PESO_APROX = 10;
    private const int LIMITE_GRUPO_SERIE = 32;
    private const int LIMITE_QR_VALOR = 250;
    private const int LIMITE_CANTIDAD_ETIQUETAS = 3;
    private const int CANTIDAD_ETIQUETAS_MINIMA = 1;
    private const int CANTIDAD_ETIQUETAS_MAXIMA = 400;
    private const string CANTIDAD_ETIQUETAS_VALOR_DEFECTO = "4";
    private const int LONGITUD_CODIGO_BARRAS = 38;
    private static readonly string GRUPO_SERIE_VALOR_DEFECTO = new string('0', LIMITE_GRUPO_SERIE);

    // =====================================================
    // FRASES GUIA DE LOS CUADROS EDITABLES
    // =====================================================
    // Estas frases aparecen cuando el campo esta vacio.
    // Si no quieres frase guia en un campo, deja el texto vacio: "".

    private const string GUIA_CODIGO_LOGISTICO = "Codigo Logistico";
    private const string GUIA_NOMBRE_EQUIPO = "Denominacion";
    private const string GUIA_PROVEEDOR = "Proveedor";
    private const string GUIA_FABRICANTE = "Fabricante";
    private const string GUIA_LOTE_VERSION = "";
    private const string GUIA_GRUPO_SERIE = "Grupo/Serie";
    private const string GUIA_PEDIDO = "Pedido";
    private const string GUIA_FECHA_EXPEDICION = "__ / __";
    private const string GUIA_BULTOS = "Bultos";
    private const string GUIA_CANTIDAD_ESTANDAR = "Cant.";
    private const string GUIA_CANTIDAD_PRESENTE = "Cant.";
    private const string GUIA_PESO_APROX = "Peso";
    private const string GUIA_QR_VALOR = "Valor del QR";
    private const string GUIA_CANTIDAD_ETIQUETAS = "";
    private static readonly ContentAlignment ALINEACION_FRASES_GUIA = ContentAlignment.MiddleCenter;

    // =====================================================
    // TAMANOS DE LETRA
    // =====================================================
    // Cambia estos valores para controlar cada texto.
    //
    // LABEL = texto fijo/descriptivo, por ejemplo "Proveedor".
    // VALOR = dato editable, por ejemplo "0800263".

    private const int TAM_ESTANDAR_1 = 10;
    private const int TAM_ESTANDAR_2 = 15;


    private const int TAM_TITULO = 16;
    private const int TAM_LOGO_TEXTO = 22;

    // =====================================================
    // CONTROLES DEL QR EN LA VENTANA
    // =====================================================
    // QR_PREVIEW controla el QR dentro de la etiqueta.
    // QR_VALOR controla el cuadro inferior donde escribes el valor.
    // Si QR_VALOR esta vacio, el QR no aparece.

    private const int QR_PREVIEW_X = 595;
    private const int QR_PREVIEW_Y = 173;
    private const int QR_PREVIEW_W = 38;
    private const int QR_PREVIEW_H = 38;

    // =====================================================
    // CONTROLES DEL LOGO EN LA VENTANA
    // =====================================================
    // El logo se carga desde logo.png, ubicado junto al .exe.
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto.

    private const int LOGO_X = 455;
    private const int LOGO_Y = 3;
    private const int LOGO_W = 200;
    private const int LOGO_H = 66;

    // =====================================================
    // CUADROS EDITABLES: POSICION Y TAMANO
    // =====================================================
    // Estos son los espacios donde escribes datos.
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W controla el ancho. H controla el alto.

    // Alto de todos los cuadros editables
    private const int CUADRO_ALTO_NORMAL = 30;




    // **********************************************************************************
    // **********************************************************************************
    // Codigo Logistico
    // **********************************************************************************
    // **********************************************************************************
    private const int CODIGO_LOGISTICO_X = 28;
    private const int CODIGO_LOGISTICO_Y = 10;
    private const int CODIGO_LOGISTICO_W = 220;
    private const int CODIGO_LOGISTICO_H = CUADRO_ALTO_NORMAL;
    private const int CODIGO_LOGISTICO_TAMANO_LETRA = 20;
    private const int CODIGO_LOGISTICO_GUIA_TAMANO_LETRA = 12;




    // **********************************************************************************
    // **********************************************************************************
    // Denominacion
    // **********************************************************************************
    // **********************************************************************************
    private const int NOMBRE_EQUIPO_X = 28;
    private const int NOMBRE_EQUIPO_Y = 50;
    private const int NOMBRE_EQUIPO_W = 410;
    private const int NOMBRE_EQUIPO_H = CUADRO_ALTO_NORMAL;
    private const int NOMBRE_EQUIPO_TAMANO_LETRA = 11;
    private const int NOMBRE_EQUIPO_GUIA_TAMANO_LETRA = 11;




    // **********************************************************************************
    // **********************************************************************************
    // Proveedor
    // **********************************************************************************
    // **********************************************************************************
    private const int PROVEEDOR_LABEL_CAMPO_Y = 105;

    private const int PROVEEDOR_LABEL_X = 28;
    private const int PROVEEDOR_LABEL_Y = PROVEEDOR_LABEL_CAMPO_Y;
    private const int PROVEEDOR_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int PROVEEDOR_X = 105;
    private const int PROVEEDOR_Y = PROVEEDOR_LABEL_CAMPO_Y - 6;
    private const int PROVEEDOR_W = 150;
    private const int PROVEEDOR_H = CUADRO_ALTO_NORMAL;
    private const int PROVEEDOR_TAMANO_LETRA = 15;
    private const int PROVEEDOR_GUIA_TAMANO_LETRA = 11;

    // **********************************************************************************
    // **********************************************************************************
    // Fabricante
    // **********************************************************************************
    // **********************************************************************************
    private const int FABRICANTE_X = 310;
    private const int FABRICANTE_Y = PROVEEDOR_LABEL_CAMPO_Y - 6;
    private const int FABRICANTE_W = 350;
    private const int FABRICANTE_H = CUADRO_ALTO_NORMAL;
    private const int FABRICANTE_TAMANO_LETRA = 10;
    private const int FABRICANTE_GUIA_TAMANO_LETRA = 10;




    // **********************************************************************************
    // **********************************************************************************
    // Pedido
    // **********************************************************************************
    // **********************************************************************************
    private const int PEDIDO_FECHA_BULTOS_Y = 140;

    private const int PEDIDO_LABEL_X = 28;
    private const int PEDIDO_LABEL_Y = PEDIDO_FECHA_BULTOS_Y;
    private const int PEDIDO_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int PEDIDO_X = 28;
    private const int PEDIDO_Y = PEDIDO_FECHA_BULTOS_Y + 20;
    private const int PEDIDO_W = 130;
    private const int PEDIDO_H = CUADRO_ALTO_NORMAL;
    private const int PEDIDO_TAMANO_LETRA = 15;
    private const int PEDIDO_GUIA_TAMANO_LETRA = 11;




    // **********************************************************************************
    // **********************************************************************************
    // Fecha Expedicion
    // **********************************************************************************
    // **********************************************************************************
    private const int FECHA_EXPEDICION_LABEL_X = 300;
    private const int FECHA_EXPEDICION_LABEL_Y = PEDIDO_FECHA_BULTOS_Y;
    private const int FECHA_EXPEDICION_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int FECHA_EXPEDICION_X = 300;
    private const int FECHA_EXPEDICION_Y = PEDIDO_FECHA_BULTOS_Y + 20;
    private const int FECHA_EXPEDICION_W = 70;
    private const int FECHA_EXPEDICION_H = CUADRO_ALTO_NORMAL;
    private const int FECHA_EXPEDICION_TAMANO_LETRA = 15;
    private const int FECHA_EXPEDICION_GUIA_TAMANO_LETRA = 13;

    // Divide visualmente el campo F. EXPED. en dos partes: __ / __.
    private const bool MOSTRAR_FECHA_EXPEDICION_DIVISOR = true;
    private const int FECHA_EXPEDICION_DIVISOR_X = FECHA_EXPEDICION_X + (FECHA_EXPEDICION_W / 2);
    private const int FECHA_EXPEDICION_DIVISOR_Y = FECHA_EXPEDICION_Y + 4;
    private const int FECHA_EXPEDICION_DIVISOR_W = 1;
    private const int FECHA_EXPEDICION_DIVISOR_H = FECHA_EXPEDICION_H - 8;




    // **********************************************************************************
    // **********************************************************************************
    // Bultos
    // **********************************************************************************
    // **********************************************************************************
    private const int BULTOS_LABEL_X = 510;
    private const int BULTOS_LABEL_Y = PEDIDO_FECHA_BULTOS_Y;
    private const int BULTOS_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int BULTOS_X = 510;
    private const int BULTOS_Y = PEDIDO_FECHA_BULTOS_Y + 20;
    private const int BULTOS_W = 60;
    private const int BULTOS_H = CUADRO_ALTO_NORMAL;
    private const int BULTOS_TAMANO_LETRA = 15;
    private const int BULTOS_GUIA_TAMANO_LETRA = 11;




    // **********************************************************************************
    // **********************************************************************************
    // Lote/Version
    // **********************************************************************************
    // **********************************************************************************
    private const int LOTE_VERSION_LABEL_CAMPO_Y = 220;

    private const int LOTE_VERSION_LABEL_X = 28;
    private const int LOTE_VERSION_LABEL_Y = LOTE_VERSION_LABEL_CAMPO_Y;
    private const int LOTE_VERSION_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int LOTE_VERSION_X = 170;
    private const int LOTE_VERSION_Y = LOTE_VERSION_LABEL_CAMPO_Y - 11;
    private const int LOTE_VERSION_W = 60;
    private const int LOTE_VERSION_H = CUADRO_ALTO_NORMAL;
    private const int LOTE_VERSION_TAMANO_LETRA = 15;
    private const int LOTE_VERSION_GUIA_TAMANO_LETRA = 11;




    // **********************************************************************************
    // **********************************************************************************
    // Grupo Serie
    // **********************************************************************************
    // **********************************************************************************
    private const int GRUPO_SERIE_LABEL_CAMPO_Y = 260;

    private const int GRUPO_SERIE_LABEL_X = 28;
    private const int GRUPO_SERIE_LABEL_Y = GRUPO_SERIE_LABEL_CAMPO_Y;
    private const int GRUPO_SERIE_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int GRUPO_SERIE_X = 170;
    private const int GRUPO_SERIE_Y_CAMPO = GRUPO_SERIE_LABEL_CAMPO_Y - 11;

    private const int GRUPO_SERIE_W = 410;
    private const int GRUPO_SERIE_H = CUADRO_ALTO_NORMAL;
    private const int GRUPO_SERIE_TAMANO_LETRA = 10;
    private const int GRUPO_SERIE_GUIA_TAMANO_LETRA = 10;




    // **********************************************************************************
    // **********************************************************************************
    // Cantidad Estandar
    // **********************************************************************************
    // **********************************************************************************
    private const int CANTIDAD_ESTANDAR_PRESENTE_PESO_Y = 310;


    private const int CANTIDAD_ESTANDAR_LABEL_X = 28;
    private const int CANTIDAD_ESTANDAR_LABEL_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_Y;
    private const int CANTIDAD_ESTANDAR_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int CANTIDAD_ESTANDAR_X = 28;
    private const int CANTIDAD_ESTANDAR_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_Y + 20;

    private const int CANTIDAD_ESTANDAR_W = 75;
    private const int CANTIDAD_ESTANDAR_H = CUADRO_ALTO_NORMAL;
    private const int CANTIDAD_ESTANDAR_TAMANO_LETRA = 15;
    private const int CANTIDAD_ESTANDAR_GUIA_TAMANO_LETRA = 10;




    // **********************************************************************************
    // **********************************************************************************
    // Cantidad Presente
    // **********************************************************************************
    // **********************************************************************************
    private const int CANTIDAD_PRESENTE_LABEL_X = 250;
    private const int CANTIDAD_PRESENTE_LABEL_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_Y;
    private const int CANTIDAD_PRESENTE_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int CANTIDAD_PRESENTE_X = 250;
    private const int CANTIDAD_PRESENTE_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_Y + 20;
    private const int CANTIDAD_PRESENTE_W = 95;
    private const int CANTIDAD_PRESENTE_H = CUADRO_ALTO_NORMAL;
    private const int CANTIDAD_PRESENTE_TAMANO_LETRA = 15;
    private const int CANTIDAD_PRESENTE_GUIA_TAMANO_LETRA = 10;




    // **********************************************************************************
    // **********************************************************************************
    // Peso Aproximado
    // **********************************************************************************
    // **********************************************************************************
    private const int PESO_APROX_LABEL_X = 500;
    private const int PESO_APROX_LABEL_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_Y;
    private const int PESO_APROX_LABEL_TAMANO_LETRA = TAM_ESTANDAR_1;

    private const int PESO_APROX_X = 500;
    private const int PESO_APROX_Y = CANTIDAD_ESTANDAR_PRESENTE_PESO_Y + 20;

    private const int PESO_APROX_W = 85;
    private const int PESO_APROX_H = CUADRO_ALTO_NORMAL;
    private const int PESO_APROX_TAMANO_LETRA = 15;
    private const int PESO_APROX_GUIA_TAMANO_LETRA = 10;



    // **********************************************************************************
    // **********************************************************************************
    // Codigo de Barras
    // **********************************************************************************
    // **********************************************************************************
    // DIBUJO controla el codigo de barras negro.
    // VALOR controla el numero que aparece debajo del codigo de barras.
    private static readonly bool CENTRAR_CODIGO_BARRAS = true;
    private static readonly bool CENTRAR_BARRAS_DENTRO_DEL_CUADRO = true;
    private const int X_CODIGO_BARRAS_DIBUJO = 60;
    private const int Y_CODIGO_BARRAS_DIBUJO = 385;

    private const int W_CODIGO_BARRAS_DIBUJO = 500;
    private const int H_CODIGO_BARRAS_DIBUJO = 52;
    
    private const int X_CODIGO_BARRAS_VALOR = 60;
    private const int Y_CODIGO_BARRAS_VALOR = 440;
    
    private const int W_CODIGO_BARRAS_VALOR = 660;
    private const int H_CODIGO_BARRAS_VALOR = 32;
    private const int TAM_VALOR_CODIGO_BARRAS = 20;







    // **********************************************************************************
    // **********************************************************************************
    // Botones y Deplegables
    // **********************************************************************************
    // **********************************************************************************

    // Label "Codigos Logisticos guardados"
    private const string CODIGOS_GUARDADOS_LABEL_TEXTO = "Codigos Logisticos Guardados:";
    private const int CODIGOS_GUARDADOS_LABEL_X = 40;
    private const int CODIGOS_GUARDADOS_LABEL_Y = 558;
    private const int CODIGOS_GUARDADOS_LABEL_W = 200;
    private const int CODIGOS_GUARDADOS_LABEL_H = 20;
    private const int CODIGOS_GUARDADOS_LABEL_TAMANO_LETRA = 8;
    private const FontStyle CODIGOS_GUARDADOS_LABEL_ESTILO = FontStyle.Regular;

    // Desplegable "Codigos guardados"
    private const int CODIGOS_GUARDADOS_COMBO_X = 255;
    private const int CODIGOS_GUARDADOS_COMBO_Y = 554;
    private const int CODIGOS_GUARDADOS_COMBO_W = 325;
    private const int CODIGOS_GUARDADOS_COMBO_H = 24;
    private const int CODIGOS_GUARDADOS_COMBO_DESPLEGABLE_W = 480;
    private const int CODIGOS_GUARDADOS_COMBO_TAMANO_LETRA = 8;
    private const FontStyle CODIGOS_GUARDADOS_COMBO_ESTILO = FontStyle.Regular;

    // Label "Codigos de Proveedores Guardados"
    private const string PROVEEDORES_GUARDADOS_LABEL_TEXTO = "Codigos de Proveedores guardados:";
    private const int PROVEEDORES_GUARDADOS_LABEL_X = 40;
    private const int PROVEEDORES_GUARDADOS_LABEL_Y = 596;
    private const int PROVEEDORES_GUARDADOS_LABEL_W = 200;
    private const int PROVEEDORES_GUARDADOS_LABEL_H = 20;
    private const int PROVEEDORES_GUARDADOS_LABEL_TAMANO_LETRA = 8;
    private const FontStyle PROVEEDORES_GUARDADOS_LABEL_ESTILO = FontStyle.Regular;

    // Desplegable "Proveedores guardados"
    private const int PROVEEDORES_GUARDADOS_COMBO_X = 255;
    private const int PROVEEDORES_GUARDADOS_COMBO_Y = 592;
    private const int PROVEEDORES_GUARDADOS_COMBO_W = 325;
    private const int PROVEEDORES_GUARDADOS_COMBO_H = 24;
    private const int PROVEEDORES_GUARDADOS_COMBO_DESPLEGABLE_W = 480;
    private const int PROVEEDORES_GUARDADOS_COMBO_TAMANO_LETRA = 8;
    private const FontStyle PROVEEDORES_GUARDADOS_COMBO_ESTILO = FontStyle.Regular;

    // Generar PDF
    private const string BOTON_GENERAR_TEXTO = "Generar PDF";
    private const int BOTON_GENERAR_X = 620;
    private const int BOTON_GENERAR_Y = 550;
    private const int BOTON_GENERAR_W = 100;
    private const int BOTON_GENERAR_H = 34;
    private const int BOTON_GENERAR_TAMANO_LETRA = 8;
    private const FontStyle BOTON_GENERAR_ESTILO = FontStyle.Bold;
    private const int BOTON_GENERAR_FONDO_R = 0;
    private const int BOTON_GENERAR_FONDO_G = 120;
    private const int BOTON_GENERAR_FONDO_B = 215;
    private const int BOTON_GENERAR_TEXTO_R = 255;
    private const int BOTON_GENERAR_TEXTO_G = 255;
    private const int BOTON_GENERAR_TEXTO_B = 255;
    private const int BOTON_GENERAR_BORDE_R = 0;
    private const int BOTON_GENERAR_BORDE_G = 75;
    private const int BOTON_GENERAR_BORDE_B = 170;
    private const int BOTON_GENERAR_BORDE_GROSOR = 2;



    // Limpiar
    private const string BOTON_LIMPIAR_TEXTO = "Limpiar";
    private const int BOTON_LIMPIAR_X = 620;
    private const int BOTON_LIMPIAR_Y = 588;
    private const int BOTON_LIMPIAR_W = 100;
    private const int BOTON_LIMPIAR_H = 34;
    private const int BOTON_LIMPIAR_TAMANO_LETRA = 8;
    private const FontStyle BOTON_LIMPIAR_ESTILO = FontStyle.Regular;





    // Label del QR inferior
    private const string QR_LABEL_TEXTO = "Escribe aqui el valor del QR (opcional)";
    private const int QR_LABEL_X = 130;
    private const int QR_LABEL_Y = 625;
    private const int QR_LABEL_W = 500;
    private const int QR_LABEL_H = 22;
    private const int QR_LABEL_TAMANO_LETRA = 11;
    private const FontStyle QR_LABEL_ESTILO = FontStyle.Bold;

    // Cuadro inferior donde escribes el valor del QR
    private const int QR_VALOR_X = 130;
    private const int QR_VALOR_Y = 650;
    private const int QR_VALOR_W = 500;
    private const int QR_VALOR_H = 30;
    private const int QR_VALOR_TAMANO_LETRA = 10;
    private const int QR_VALOR_GUIA_TAMANO_LETRA = 10;
    private const FontStyle QR_VALOR_ESTILO = FontStyle.Regular;

    // Cantidad total de copias que se repartiran en hojas de 4 etiquetas.
    private const string CANTIDAD_ETIQUETAS_LABEL_TEXTO = "Cantidad de etiquetas que se imprimirán";
    private const int CANTIDAD_ETIQUETAS_LABEL_X = 130;
    private const int CANTIDAD_ETIQUETAS_LABEL_Y = 690;
    private const int CANTIDAD_ETIQUETAS_LABEL_W = 500;
    private const int CANTIDAD_ETIQUETAS_LABEL_H = 22;
    private const int CANTIDAD_ETIQUETAS_LABEL_TAMANO_LETRA = 11;

    private const int CANTIDAD_ETIQUETAS_X = 330;
    private const int CANTIDAD_ETIQUETAS_Y = 716;
    private const int CANTIDAD_ETIQUETAS_W = 100;
    private const int CANTIDAD_ETIQUETAS_H = 30;
    private const int CANTIDAD_ETIQUETAS_TAMANO_LETRA = 12;
    private const int CANTIDAD_ETIQUETAS_GUIA_TAMANO_LETRA = 10;

    private const int CANTIDAD_ETIQUETAS_MENOS_X = 294;
    private const int CANTIDAD_ETIQUETAS_MAS_X = 436;
    private const int CANTIDAD_ETIQUETAS_BOTON_Y = CANTIDAD_ETIQUETAS_Y;
    private const int CANTIDAD_ETIQUETAS_BOTON_W = 30;
    private const int CANTIDAD_ETIQUETAS_BOTON_H = CANTIDAD_ETIQUETAS_H;
    private const int CANTIDAD_ETIQUETAS_BOTON_TAMANO_LETRA = 12;

    private const string CANTIDAD_ETIQUETAS_INFO_TEXTO = "Mínimo: 1     Máximo: 400";
    private const int CANTIDAD_ETIQUETAS_INFO_X = 130;
    private const int CANTIDAD_ETIQUETAS_INFO_Y = 750;
    private const int CANTIDAD_ETIQUETAS_INFO_W = 500;
    private const int CANTIDAD_ETIQUETAS_INFO_H = 20;
    private const int CANTIDAD_ETIQUETAS_INFO_TAMANO_LETRA = 9;


    // =====================================================
    // POSICIONES DE LOS CAMPOS DENTRO DE LA ETIQUETA
    // =====================================================
    // UiBox:  X, Y, W, H, TAMANO_LETRA, ESTILO
    // UiText: TEXTO, X, Y, TAMANO_LETRA, ESTILO

    // Linea superior: codigo logistico, denominacion y logo.
    private static readonly UiBox CODIGO_LOGISTICO_VALOR = new UiBox(CODIGO_LOGISTICO_X, CODIGO_LOGISTICO_Y, CODIGO_LOGISTICO_W, CODIGO_LOGISTICO_H, CODIGO_LOGISTICO_TAMANO_LETRA, FontStyle.Bold);
    private static readonly UiBox NOMBRE_EQUIPO_VALOR = new UiBox(NOMBRE_EQUIPO_X, NOMBRE_EQUIPO_Y, NOMBRE_EQUIPO_W, NOMBRE_EQUIPO_H, NOMBRE_EQUIPO_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiText LOGO_TEXTO = new UiText("movistar", LOGO_X, LOGO_Y, TAM_LOGO_TEXTO, FontStyle.Bold);

    // Proveedor y fabricante.
    private static readonly UiText PROVEEDOR_TEXTO = new UiText("Proveedor:", PROVEEDOR_LABEL_X, PROVEEDOR_LABEL_Y, PROVEEDOR_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox PROVEEDOR_VALOR = new UiBox(PROVEEDOR_X, PROVEEDOR_Y, PROVEEDOR_W, PROVEEDOR_H, PROVEEDOR_TAMANO_LETRA, FontStyle.Bold);
    private static readonly UiBox FABRICANTE_VALOR = new UiBox(FABRICANTE_X, FABRICANTE_Y, FABRICANTE_W, FABRICANTE_H, FABRICANTE_TAMANO_LETRA, FontStyle.Regular);

    // Pedido, fecha, bultos, lote y grupo/serie.
    private static readonly UiText PEDIDO_TEXTO = new UiText("PEDIDO", PEDIDO_LABEL_X, PEDIDO_LABEL_Y, PEDIDO_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox PEDIDO_VALOR = new UiBox(PEDIDO_X, PEDIDO_Y, PEDIDO_W, PEDIDO_H, PEDIDO_TAMANO_LETRA, FontStyle.Bold);
    private static readonly UiText FECHA_EXPEDICION_TEXTO = new UiText("F. EXPED.", FECHA_EXPEDICION_LABEL_X, FECHA_EXPEDICION_LABEL_Y, FECHA_EXPEDICION_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox FECHA_EXPEDICION_VALOR = new UiBox(FECHA_EXPEDICION_X, FECHA_EXPEDICION_Y, FECHA_EXPEDICION_W, FECHA_EXPEDICION_H, FECHA_EXPEDICION_TAMANO_LETRA, FontStyle.Bold);
    private static readonly UiText BULTOS_TEXTO = new UiText("BULTOS", BULTOS_LABEL_X, BULTOS_LABEL_Y, BULTOS_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox BULTOS_VALOR = new UiBox(BULTOS_X, BULTOS_Y, BULTOS_W, BULTOS_H, BULTOS_TAMANO_LETRA, FontStyle.Bold);
    private static readonly UiText LOTE_VERSION_TEXTO = new UiText("Lote/Version", LOTE_VERSION_LABEL_X, LOTE_VERSION_LABEL_Y, LOTE_VERSION_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox LOTE_VERSION_VALOR = new UiBox(LOTE_VERSION_X, LOTE_VERSION_Y, LOTE_VERSION_W, LOTE_VERSION_H, LOTE_VERSION_TAMANO_LETRA, FontStyle.Bold);
    private static readonly UiText GRUPO_SERIE_TEXTO = new UiText("Grupo/Serie:", GRUPO_SERIE_LABEL_X, GRUPO_SERIE_LABEL_Y, GRUPO_SERIE_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox GRUPO_SERIE_VALOR = new UiBox(GRUPO_SERIE_X, GRUPO_SERIE_Y_CAMPO, GRUPO_SERIE_W, GRUPO_SERIE_H, GRUPO_SERIE_TAMANO_LETRA, FontStyle.Bold);

    // Cantidades y peso.
    private static readonly UiText CANTIDAD_ESTANDAR_TEXTO = new UiText("Cantidad ESTANDAR", CANTIDAD_ESTANDAR_LABEL_X, CANTIDAD_ESTANDAR_LABEL_Y, CANTIDAD_ESTANDAR_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox CANTIDAD_ESTANDAR_VALOR = new UiBox(CANTIDAD_ESTANDAR_X, CANTIDAD_ESTANDAR_Y, CANTIDAD_ESTANDAR_W, CANTIDAD_ESTANDAR_H, CANTIDAD_ESTANDAR_TAMANO_LETRA, FontStyle.Bold);
    private static readonly UiText CANTIDAD_PRESENTE_TEXTO = new UiText("Cantidad PRESENTE", CANTIDAD_PRESENTE_LABEL_X, CANTIDAD_PRESENTE_LABEL_Y, CANTIDAD_PRESENTE_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox CANTIDAD_PRESENTE_VALOR = new UiBox(CANTIDAD_PRESENTE_X, CANTIDAD_PRESENTE_Y, CANTIDAD_PRESENTE_W, CANTIDAD_PRESENTE_H, CANTIDAD_PRESENTE_TAMANO_LETRA, FontStyle.Bold);
    private static readonly UiText PESO_APROX_TEXTO = new UiText("Peso APROX", PESO_APROX_LABEL_X, PESO_APROX_LABEL_Y, PESO_APROX_LABEL_TAMANO_LETRA, FontStyle.Regular);
    private static readonly UiBox PESO_APROX_VALOR = new UiBox(PESO_APROX_X, PESO_APROX_Y, PESO_APROX_W, PESO_APROX_H, PESO_APROX_TAMANO_LETRA, FontStyle.Bold);

    // Codigo de barras visual y numero inferior.
    private static readonly UiBox CODIGO_BARRAS_DIBUJO = new UiBox(X_CODIGO_BARRAS_DIBUJO, Y_CODIGO_BARRAS_DIBUJO, W_CODIGO_BARRAS_DIBUJO, H_CODIGO_BARRAS_DIBUJO, 1, FontStyle.Regular);
    private static readonly UiBox CODIGO_BARRAS_VALOR = new UiBox(X_CODIGO_BARRAS_VALOR, Y_CODIGO_BARRAS_VALOR, W_CODIGO_BARRAS_VALOR, H_CODIGO_BARRAS_VALOR, TAM_VALOR_CODIGO_BARRAS, FontStyle.Bold, HorizontalAlignment.Center);
    private static readonly UiBox QR_VALOR = new UiBox(QR_VALOR_X, QR_VALOR_Y, QR_VALOR_W, QR_VALOR_H, QR_VALOR_TAMANO_LETRA, QR_VALOR_ESTILO);
    private static readonly UiBox CANTIDAD_ETIQUETAS_VALOR = new UiBox(CANTIDAD_ETIQUETAS_X, CANTIDAD_ETIQUETAS_Y, CANTIDAD_ETIQUETAS_W, CANTIDAD_ETIQUETAS_H, CANTIDAD_ETIQUETAS_TAMANO_LETRA, FontStyle.Bold, HorizontalAlignment.Center);

    // =====================================================
    // CODIGO INTERNO
    // =====================================================

    private readonly string baseDir;
    private readonly string enginePath;
    private readonly Dictionary<string, TextBox> fields = new Dictionary<string, TextBox>();
    private readonly Dictionary<string, Panel> fieldFrames = new Dictionary<string, Panel>();
    private readonly Dictionary<string, Label> guideLabels = new Dictionary<string, Label>();
    private readonly Dictionary<string, string> proveedoresCache = new Dictionary<string, string>();
    private readonly ComboBox savedCodes = new ComboBox();
    private readonly ComboBox savedProviders = new ComboBox();
    private readonly Panel barcodePanel = new Panel();
    private readonly Panel qrPanel = new Panel();
    private readonly Panel contentPanel = new Panel();
    private readonly Label barcodeText = new Label();
    private Button initialFocusButton;
    private bool updatingFieldText;
    private string lastCodigoLookup = "";
    private string lastProveedorLookup = "";
    private readonly Timer proveedorLookupTimer = new Timer();
    private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

    private readonly string[] fieldNames = new string[] {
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
        "cantidad_etiquetas"
    };

    private readonly string[] tabOrder = new string[] {
        "codigo_logistico",
        "nombre_equipo",
        "proveedor",
        "fabricante",
        "pedido",
        "fecha_expedicion",
        "bultos",
        "lote",
        "grupo_serie",
        "cantidad_estandar",
        "cantidad_presente",
        "peso_aproximado",
        "qr_valor",
        "cantidad_etiquetas"
    };

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new EtiquetasApp());
    }

    public EtiquetasApp()
    {
        baseDir = AppDomain.CurrentDomain.BaseDirectory;
        enginePath = Path.Combine(baseDir, "Etiquetas2x2_motor.exe");

        Text = "";
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(VENTANA_W, VENTANA_H);
        MinimumSize = new Size(VENTANA_MIN_W, VENTANA_MIN_H);
        BackColor = Color.FromArgb(242, 242, 242);

        Resize += delegate { CenterContentPanel(); };
        proveedorLookupTimer.Interval = 250;
        proveedorLookupTimer.Tick += delegate
        {
            proveedorLookupTimer.Stop();
            LookupFabricanteFromProveedor();
        };
        BuildUi();
        LoadDefaults();
        RefreshCodes();
        RefreshProviders();
        Shown += delegate { MoveInitialFocus(); };
    }

    private void BuildUi()
    {
        contentPanel.Size = new Size(CONTENIDO_W, CONTENIDO_H);
        contentPanel.BackColor = BackColor;
        Controls.Add(contentPanel);
        CenterContentPanel();

        AddMainTitle();

        Panel label = new Panel();
        label.BackColor = Color.White;
        label.BorderStyle = BorderStyle.FixedSingle;
        label.Location = new Point(ETIQUETA_X, ETIQUETA_Y);
        label.Size = new Size(ETIQUETA_W, ETIQUETA_H);
        contentPanel.Controls.Add(label);

        AddField(label, "codigo_logistico", CODIGO_LOGISTICO_VALOR);
        AddField(label, "nombre_equipo", NOMBRE_EQUIPO_VALOR);
        AddLogo(label);

        AddLabel(label, PROVEEDOR_TEXTO);
        AddField(label, "proveedor", PROVEEDOR_VALOR);
        AddField(label, "fabricante", FABRICANTE_VALOR);

        AddLabel(label, LOTE_VERSION_TEXTO);
        AddField(label, "lote", LOTE_VERSION_VALOR);
        AddLabel(label, PEDIDO_TEXTO);
        AddField(label, "pedido", PEDIDO_VALOR);
        AddLabel(label, FECHA_EXPEDICION_TEXTO);
        AddField(label, "fecha_expedicion", FECHA_EXPEDICION_VALOR);
        AddLine(label, MOSTRAR_FECHA_EXPEDICION_DIVISOR, FECHA_EXPEDICION_DIVISOR_X, FECHA_EXPEDICION_DIVISOR_Y, FECHA_EXPEDICION_DIVISOR_W, FECHA_EXPEDICION_DIVISOR_H);
        AddLabel(label, BULTOS_TEXTO);
        AddField(label, "bultos", BULTOS_VALOR);
        AddLabel(label, GRUPO_SERIE_TEXTO);
        AddField(label, "grupo_serie", GRUPO_SERIE_VALOR);

        AddLine(label, MOSTRAR_LINEA_1, LINEA_1_X, LINEA_1_Y, LINEA_1_W, LINEA_1_H);

        AddLabel(label, CANTIDAD_ESTANDAR_TEXTO);
        AddField(label, "cantidad_estandar", CANTIDAD_ESTANDAR_VALOR);
        AddLabel(label, CANTIDAD_PRESENTE_TEXTO);
        AddField(label, "cantidad_presente", CANTIDAD_PRESENTE_VALOR);
        AddLabel(label, PESO_APROX_TEXTO);
        AddField(label, "peso_aproximado", PESO_APROX_VALOR);

        AddLine(label, MOSTRAR_LINEA_2, LINEA_2_X, LINEA_2_Y, LINEA_2_W, LINEA_2_H);
        AddLine(label, MOSTRAR_LINEA_3, LINEA_3_X, LINEA_3_Y, LINEA_3_W, LINEA_3_H);
        AddQrPreview(label);
        AddBarcode(label);
        AddActionControls();
        ApplyTabOrder();
    }

    private void AddMainTitle()
    {
        Label title = new Label();
        title.Text = TITULO_TEXTO;
        title.Font = new Font(FUENTE_APP, TAM_TITULO, FontStyle.Bold);
        title.Location = new Point(TITULO_X, TITULO_Y);
        title.Size = new Size(TITULO_W, TITULO_H);
        title.TextAlign = ContentAlignment.MiddleCenter;
        contentPanel.Controls.Add(title);
    }

    private void AddLogo(Control parent)
    {
        string logoPath = Path.Combine(baseDir, "logo.png");
        if (!File.Exists(logoPath))
        {
            AddLabel(parent, LOGO_TEXTO);
            return;
        }

        PictureBox logo = new PictureBox();
        logo.Location = new Point(LOGO_X, LOGO_Y);
        logo.Size = new Size(LOGO_W, LOGO_H);
        logo.BackColor = Color.White;
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        logo.Image = Image.FromFile(logoPath);
        parent.Controls.Add(logo);
    }

    private void AddBarcode(Control parent)
    {
        barcodePanel.BackColor = Color.White;
        barcodePanel.Location = BarcodeLocation(parent, CODIGO_BARRAS_DIBUJO);
        barcodePanel.Size = CODIGO_BARRAS_DIBUJO.Size;
        barcodePanel.Paint += DrawBarcodePreview;
        parent.Controls.Add(barcodePanel);

        barcodeText.BackColor = Color.White;
        barcodeText.Font = new Font(FUENTE_APP, CODIGO_BARRAS_VALOR.FontSize, CODIGO_BARRAS_VALOR.FontStyle);
        barcodeText.TextAlign = ContentAlignment.MiddleCenter;
        barcodeText.Location = BarcodeLocation(parent, CODIGO_BARRAS_VALOR);
        barcodeText.Size = CODIGO_BARRAS_VALOR.Size;
        parent.Controls.Add(barcodeText);
    }

    private void AddQrPreview(Control parent)
    {
        qrPanel.BackColor = Color.White;
        qrPanel.BorderStyle = BorderStyle.FixedSingle;
        qrPanel.Location = new Point(QR_PREVIEW_X, QR_PREVIEW_Y);
        qrPanel.Size = new Size(QR_PREVIEW_W, QR_PREVIEW_H);
        qrPanel.Paint += DrawQrPreview;
        qrPanel.Visible = false;
        parent.Controls.Add(qrPanel);
    }

    private Point BarcodeLocation(Control parent, UiBox item)
    {
        if (!CENTRAR_CODIGO_BARRAS)
        {
            return item.Location;
        }

        int x = Math.Max(0, (parent.Width - item.Size.Width) / 2);
        return new Point(x, item.Location.Y);
    }

    private void AddActionControls()
    {
        Button generate = AddButton(BOTON_GENERAR_TEXTO, BOTON_GENERAR_X, BOTON_GENERAR_Y, BOTON_GENERAR_W, BOTON_GENERAR_H, BOTON_GENERAR_TAMANO_LETRA, BOTON_GENERAR_ESTILO);
        ApplyPrimaryButtonStyle(generate);
        initialFocusButton = generate;
        generate.Click += delegate { GeneratePdf(); };

        Label codesLabel = new Label();
        codesLabel.Text = CODIGOS_GUARDADOS_LABEL_TEXTO;
        codesLabel.Font = new Font(FUENTE_APP, CODIGOS_GUARDADOS_LABEL_TAMANO_LETRA, CODIGOS_GUARDADOS_LABEL_ESTILO);
        codesLabel.Location = new Point(CODIGOS_GUARDADOS_LABEL_X, CODIGOS_GUARDADOS_LABEL_Y);
        codesLabel.Size = new Size(CODIGOS_GUARDADOS_LABEL_W, CODIGOS_GUARDADOS_LABEL_H);
        contentPanel.Controls.Add(codesLabel);

        savedCodes.DropDownStyle = ComboBoxStyle.DropDownList;
        savedCodes.Font = new Font(FUENTE_APP, CODIGOS_GUARDADOS_COMBO_TAMANO_LETRA, CODIGOS_GUARDADOS_COMBO_ESTILO);
        savedCodes.Location = new Point(CODIGOS_GUARDADOS_COMBO_X, CODIGOS_GUARDADOS_COMBO_Y);
        savedCodes.Size = new Size(CODIGOS_GUARDADOS_COMBO_W, CODIGOS_GUARDADOS_COMBO_H);
        savedCodes.DropDownWidth = CODIGOS_GUARDADOS_COMBO_DESPLEGABLE_W;
        savedCodes.SelectedIndexChanged += delegate { LoadSelectedCode(); };
        contentPanel.Controls.Add(savedCodes);

        Button clear = AddButton(BOTON_LIMPIAR_TEXTO, BOTON_LIMPIAR_X, BOTON_LIMPIAR_Y, BOTON_LIMPIAR_W, BOTON_LIMPIAR_H, BOTON_LIMPIAR_TAMANO_LETRA, BOTON_LIMPIAR_ESTILO);
        clear.Click += delegate { LoadDefaults(); };

        Label providersLabel = new Label();
        providersLabel.Text = PROVEEDORES_GUARDADOS_LABEL_TEXTO;
        providersLabel.Font = new Font(FUENTE_APP, PROVEEDORES_GUARDADOS_LABEL_TAMANO_LETRA, PROVEEDORES_GUARDADOS_LABEL_ESTILO);
        providersLabel.Location = new Point(PROVEEDORES_GUARDADOS_LABEL_X, PROVEEDORES_GUARDADOS_LABEL_Y);
        providersLabel.Size = new Size(PROVEEDORES_GUARDADOS_LABEL_W, PROVEEDORES_GUARDADOS_LABEL_H);
        contentPanel.Controls.Add(providersLabel);

        savedProviders.DropDownStyle = ComboBoxStyle.DropDownList;
        savedProviders.Font = new Font(FUENTE_APP, PROVEEDORES_GUARDADOS_COMBO_TAMANO_LETRA, PROVEEDORES_GUARDADOS_COMBO_ESTILO);
        savedProviders.Location = new Point(PROVEEDORES_GUARDADOS_COMBO_X, PROVEEDORES_GUARDADOS_COMBO_Y);
        savedProviders.Size = new Size(PROVEEDORES_GUARDADOS_COMBO_W, PROVEEDORES_GUARDADOS_COMBO_H);
        savedProviders.DropDownWidth = PROVEEDORES_GUARDADOS_COMBO_DESPLEGABLE_W;
        savedProviders.SelectedIndexChanged += delegate { LoadSelectedProvider(); };
        contentPanel.Controls.Add(savedProviders);

        Label qrLabel = new Label();
        qrLabel.Text = QR_LABEL_TEXTO;
        qrLabel.Font = new Font(FUENTE_APP, QR_LABEL_TAMANO_LETRA, QR_LABEL_ESTILO);
        qrLabel.ForeColor = Color.Black;
        qrLabel.TextAlign = ContentAlignment.MiddleCenter;
        qrLabel.Location = new Point(QR_LABEL_X, QR_LABEL_Y);
        qrLabel.Size = new Size(QR_LABEL_W, QR_LABEL_H);
        contentPanel.Controls.Add(qrLabel);

        AddField(contentPanel, "qr_valor", QR_VALOR);

        Label cantidadEtiquetasLabel = new Label();
        cantidadEtiquetasLabel.Text = CANTIDAD_ETIQUETAS_LABEL_TEXTO;
        cantidadEtiquetasLabel.Font = new Font(FUENTE_APP, CANTIDAD_ETIQUETAS_LABEL_TAMANO_LETRA, FontStyle.Bold);
        cantidadEtiquetasLabel.TextAlign = ContentAlignment.MiddleCenter;
        cantidadEtiquetasLabel.Location = new Point(CANTIDAD_ETIQUETAS_LABEL_X, CANTIDAD_ETIQUETAS_LABEL_Y);
        cantidadEtiquetasLabel.Size = new Size(CANTIDAD_ETIQUETAS_LABEL_W, CANTIDAD_ETIQUETAS_LABEL_H);
        contentPanel.Controls.Add(cantidadEtiquetasLabel);

        Button cantidadEtiquetasMenos = AddButton(
            "-",
            CANTIDAD_ETIQUETAS_MENOS_X,
            CANTIDAD_ETIQUETAS_BOTON_Y,
            CANTIDAD_ETIQUETAS_BOTON_W,
            CANTIDAD_ETIQUETAS_BOTON_H,
            CANTIDAD_ETIQUETAS_BOTON_TAMANO_LETRA,
            FontStyle.Bold);
        cantidadEtiquetasMenos.Click += delegate { CambiarCantidadEtiquetas(-1); };

        AddField(contentPanel, "cantidad_etiquetas", CANTIDAD_ETIQUETAS_VALOR);

        Button cantidadEtiquetasMas = AddButton(
            "+",
            CANTIDAD_ETIQUETAS_MAS_X,
            CANTIDAD_ETIQUETAS_BOTON_Y,
            CANTIDAD_ETIQUETAS_BOTON_W,
            CANTIDAD_ETIQUETAS_BOTON_H,
            CANTIDAD_ETIQUETAS_BOTON_TAMANO_LETRA,
            FontStyle.Bold);
        cantidadEtiquetasMas.Click += delegate { CambiarCantidadEtiquetas(1); };

        Label cantidadEtiquetasInfo = new Label();
        cantidadEtiquetasInfo.Text = CANTIDAD_ETIQUETAS_INFO_TEXTO;
        cantidadEtiquetasInfo.Font = new Font(FUENTE_APP, CANTIDAD_ETIQUETAS_INFO_TAMANO_LETRA, FontStyle.Regular);
        cantidadEtiquetasInfo.TextAlign = ContentAlignment.MiddleCenter;
        cantidadEtiquetasInfo.Location = new Point(CANTIDAD_ETIQUETAS_INFO_X, CANTIDAD_ETIQUETAS_INFO_Y);
        cantidadEtiquetasInfo.Size = new Size(CANTIDAD_ETIQUETAS_INFO_W, CANTIDAD_ETIQUETAS_INFO_H);
        contentPanel.Controls.Add(cantidadEtiquetasInfo);
    }

    private void MoveInitialFocus()
    {
        if (initialFocusButton != null)
        {
            initialFocusButton.Focus();
        }

        foreach (TextBox field in fields.Values)
        {
            field.SelectionLength = 0;
        }
    }

    private void ApplyTabOrder()
    {
        for (int i = 0; i < tabOrder.Length; i++)
        {
            string name = tabOrder[i];
            if (!fields.ContainsKey(name))
            {
                continue;
            }

            fields[name].TabIndex = i;
            if (fieldFrames.ContainsKey(name))
            {
                fieldFrames[name].TabIndex = i;
                fieldFrames[name].TabStop = false;
            }
        }

        int nextIndex = tabOrder.Length;
        foreach (Control control in contentPanel.Controls)
        {
            Button button = control as Button;
            if (button != null)
            {
                button.TabIndex = nextIndex;
                nextIndex++;
            }
        }

        savedCodes.TabIndex = nextIndex;
        savedProviders.TabIndex = nextIndex + 1;
    }

    private Button AddButton(string text, int x, int y, int width, int height, int fontSize, FontStyle fontStyle)
    {
        Button button = new Button();
        button.Text = text;
        button.Font = new Font(FUENTE_APP, fontSize, fontStyle);
        button.Location = new Point(x, y);
        button.Size = new Size(width, height);
        contentPanel.Controls.Add(button);
        return button;
    }

    private void ApplyPrimaryButtonStyle(Button button)
    {
        button.UseVisualStyleBackColor = false;
        button.FlatStyle = FlatStyle.Flat;
        button.BackColor = Color.FromArgb(BOTON_GENERAR_FONDO_R, BOTON_GENERAR_FONDO_G, BOTON_GENERAR_FONDO_B);
        button.ForeColor = Color.FromArgb(BOTON_GENERAR_TEXTO_R, BOTON_GENERAR_TEXTO_G, BOTON_GENERAR_TEXTO_B);
        button.FlatAppearance.BorderColor = Color.FromArgb(BOTON_GENERAR_BORDE_R, BOTON_GENERAR_BORDE_G, BOTON_GENERAR_BORDE_B);
        button.FlatAppearance.BorderSize = BOTON_GENERAR_BORDE_GROSOR;
    }

    private void CenterContentPanel()
    {
        int x = Math.Max(0, (ClientSize.Width - contentPanel.Width) / 2);
        contentPanel.Location = new Point(x, 0);
    }

    private void AddLabel(Control parent, UiText item)
    {
        Label label = new Label();
        label.Text = item.Text;
        label.BackColor = Color.White;
        label.Font = new Font(FUENTE_APP, item.FontSize, item.FontStyle);
        label.Location = item.Location;
        label.AutoSize = true;
        parent.Controls.Add(label);
    }

    private void AddField(Control parent, string name, UiBox item)
    {
        Panel frame = new Panel();
        frame.BorderStyle = BorderStyle.FixedSingle;
        frame.BackColor = COLOR_CAMPO_EDITABLE;
        frame.Location = item.Location;
        frame.Size = item.Size;
        parent.Controls.Add(frame);
        fieldFrames[name] = frame;

        TextBox box = new TextBox();
        box.BorderStyle = BorderStyle.None;
        box.BackColor = COLOR_CAMPO_EDITABLE;
        box.ForeColor = Color.Black;
        box.Multiline = false;
        box.AutoSize = false;
        box.WordWrap = false;
        box.MinimumSize = new Size(Math.Max(1, item.Size.Width - 4), Math.Max(1, item.Size.Height - 4));
        box.Font = new Font(FUENTE_APP, item.FontSize, item.FontStyle);
        box.TextAlign = item.Align;
        box.Location = new Point(2, Math.Max(1, (item.Size.Height - box.PreferredHeight) / 2));
        box.Size = new Size(Math.Max(1, item.Size.Width - 4), Math.Max(1, box.PreferredHeight));
        frame.Click += delegate { box.Focus(); };
        int maxLength = FieldMaxLength(name);
        if (maxLength > 0)
        {
            box.MaxLength = maxLength;
        }
        box.KeyPress += delegate(object sender, KeyPressEventArgs e) { RestrictFieldKeyPress(name, e); };
        box.KeyDown += delegate(object sender, KeyEventArgs e) { MoveToNextFieldOnEnter(name, e); };
        box.TextChanged += delegate
        {
            FormatFieldWhileTyping(name);
            UpdateBarcode();
            UpdateQrPreview();
            if (name == "codigo_logistico")
            {
                LookupDenominacionFromCodigo();
            }
            else if (name == "proveedor")
            {
                ScheduleProveedorLookup();
            }
            UpdateFieldGuide(name);
        };
        frame.Controls.Add(box);
        fields[name] = box;

        box.Enter += delegate
        {
            frame.BackColor = COLOR_CAMPO_EDITABLE_ACTIVO;
            box.BackColor = COLOR_CAMPO_EDITABLE_ACTIVO;
            NormalizeFieldOnEnter(name);
            HideFieldGuide(name);
        };
        box.Leave += delegate
        {
            frame.BackColor = COLOR_CAMPO_EDITABLE;
            box.BackColor = COLOR_CAMPO_EDITABLE;
            NormalizeFieldOnLeave(name);
            ShowFieldGuideIfEmpty(name);
        };

        if (!string.IsNullOrWhiteSpace(FieldGuideText(name)))
        {
            AddFieldGuide(frame, name, box, item.Size);
        }
    }

    private void AddFieldGuide(Control parent, string name, TextBox box, Size frameSize)
    {
        Label guide = new Label();
        guide.Text = FieldGuideText(name);
        guide.BackColor = COLOR_CAMPO_EDITABLE;
        guide.ForeColor = COLOR_TEXTO_GUIA;
        guide.Font = new Font(FUENTE_APP, FieldGuideFontSize(name), FontStyle.Bold);
        guide.TextAlign = ALINEACION_FRASES_GUIA;
        guide.Location = new Point(1, 1);
        guide.Size = new Size(Math.Max(1, frameSize.Width - 2), Math.Max(1, frameSize.Height - 2));
        guide.Padding = new Padding(0);
        guide.Click += delegate
        {
            HideFieldGuide(name);
            box.Focus();
        };
        parent.Controls.Add(guide);
        guide.BringToFront();
        guideLabels[name] = guide;
    }

    private static Color MakeColor(int red, int green, int blue)
    {
        return Color.FromArgb(ClampColor(red), ClampColor(green), ClampColor(blue));
    }

    private static int ClampColor(int value)
    {
        if (value < 0)
        {
            return 0;
        }

        if (value > 255)
        {
            return 255;
        }

        return value;
    }

    private void AddLine(Control parent, bool visible, int x, int y, int width, int height)
    {
        if (!visible)
        {
            return;
        }

        Panel line = new Panel();
        line.BackColor = Color.Black;
        line.Location = new Point(x, y);
        line.Size = new Size(width, height);
        parent.Controls.Add(line);
    }

    private Dictionary<string, string> CurrentData()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        foreach (string field in fieldNames)
        {
            data[field] = fields[field].Text.Trim();
        }

        return data;
    }

    private void SetData(Dictionary<string, object> data)
    {
        foreach (string field in fieldNames)
        {
            if (data.ContainsKey(field) && data[field] != null)
            {
                fields[field].Text = data[field].ToString();
            }
        }
        NormalizeLoteDefault();
        NormalizeGrupoSerieDefault();
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
        UpdateQrPreview();
    }

    private string BarcodeValue()
    {
        Dictionary<string, string> data = CurrentData();

        string code =
            BarcodePart(data["codigo_logistico"], LIMITE_CODIGO_LOGISTICO) +
            BarcodePart(data["proveedor"], LIMITE_PROVEEDOR) +
            BarcodePart(data["pedido"], LIMITE_PEDIDO) +
            BarcodePart(data["cantidad_presente"], 6) +
            BarcodePart(data["lote"], LIMITE_LOTE_VERSION);

        return code;
    }

    private string BarcodePart(string value, int length)
    {
        string digits = OnlyDigits(value);
        if (digits.Length > length)
        {
            digits = digits.Substring(digits.Length - length);
        }

        return digits.PadLeft(length, '0');
    }

    private void UpdateBarcode()
    {
        string code = BarcodeValue();
        barcodeText.Text = code;
        barcodeText.Font = new Font(FUENTE_APP, CODIGO_BARRAS_VALOR.FontSize, CODIGO_BARRAS_VALOR.FontStyle);
        barcodePanel.Invalidate();
    }

    private void UpdateQrPreview()
    {
        if (!fields.ContainsKey("qr_valor"))
        {
            return;
        }

        qrPanel.Visible = !string.IsNullOrWhiteSpace(fields["qr_valor"].Text);
        qrPanel.Invalidate();
    }

    private void DrawQrPreview(object sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);
        if (!fields.ContainsKey("qr_valor"))
        {
            return;
        }

        string value = fields["qr_valor"].Text.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        int modules = 21;
        int quiet = 2;
        int usable = Math.Min(qrPanel.Width, qrPanel.Height) - 2;
        int cell = Math.Max(1, usable / (modules + quiet * 2));
        int qrSize = cell * (modules + quiet * 2);
        int offsetX = Math.Max(0, (qrPanel.Width - qrSize) / 2);
        int offsetY = Math.Max(0, (qrPanel.Height - qrSize) / 2);

        DrawQrFinder(e.Graphics, offsetX + quiet * cell, offsetY + quiet * cell, cell);
        DrawQrFinder(e.Graphics, offsetX + (quiet + modules - 7) * cell, offsetY + quiet * cell, cell);
        DrawQrFinder(e.Graphics, offsetX + quiet * cell, offsetY + (quiet + modules - 7) * cell, cell);

        int seed = Math.Abs(value.GetHashCode());
        for (int row = 0; row < modules; row++)
        {
            for (int col = 0; col < modules; col++)
            {
                if (IsQrFinderArea(row, col, modules))
                {
                    continue;
                }

                int mix = seed + row * 31 + col * 17 + value.Length * 13;
                if ((mix % 5 == 0) || ((row + col + seed) % 7 == 0))
                {
                    e.Graphics.FillRectangle(
                        Brushes.Black,
                        offsetX + (quiet + col) * cell,
                        offsetY + (quiet + row) * cell,
                        cell,
                        cell);
                }
            }
        }
    }

    private void DrawQrFinder(Graphics graphics, int x, int y, int cell)
    {
        graphics.FillRectangle(Brushes.Black, x, y, cell * 7, cell * 7);
        graphics.FillRectangle(Brushes.White, x + cell, y + cell, cell * 5, cell * 5);
        graphics.FillRectangle(Brushes.Black, x + cell * 2, y + cell * 2, cell * 3, cell * 3);
    }

    private bool IsQrFinderArea(int row, int col, int modules)
    {
        return (row < 7 && col < 7)
            || (row < 7 && col >= modules - 7)
            || (row >= modules - 7 && col < 7);
    }

    private void DrawBarcodePreview(object sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);
        string code = BarcodeValue();
        int totalWidth = BarcodePreviewWidth(code);
        int x = CENTRAR_BARRAS_DENTRO_DEL_CUADRO ? Math.Max(0, (barcodePanel.Width - totalWidth) / 2) : 0;

        for (int i = 0; i < code.Length && x < barcodePanel.Width; i++)
        {
            int value = (int)code[i];
            int pattern = (value * 7 + i * 13) % 9 + 1;
            int width = pattern % 3 == 0 ? 4 : 2;
            int space = pattern % 2 == 0 ? 1 : 3;
            e.Graphics.FillRectangle(Brushes.Black, x, 0, width, barcodePanel.Height);
            x += width + space;
        }
    }

    private int BarcodePreviewWidth(string code)
    {
        int total = 0;
        for (int i = 0; i < code.Length; i++)
        {
            int value = (int)code[i];
            int pattern = (value * 7 + i * 13) % 9 + 1;
            int width = pattern % 3 == 0 ? 4 : 2;
            int space = pattern % 2 == 0 ? 1 : 3;
            total += width + space;
        }

        return total;
    }

    private string RunEngine(string arguments)
    {
        if (!File.Exists(enginePath))
        {
            throw new Exception("No se encontro Etiquetas2x2_motor.exe.");
        }

        ProcessStartInfo info = new ProcessStartInfo();
        info.FileName = enginePath;
        info.Arguments = arguments;
        info.WorkingDirectory = baseDir;
        info.UseShellExecute = false;
        info.RedirectStandardOutput = true;
        info.RedirectStandardError = true;
        info.CreateNoWindow = true;

        using (Process process = Process.Start(info))
        {
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                throw new Exception(string.IsNullOrWhiteSpace(error) ? output : error);
            }

            return output.Trim();
        }
    }

    private void LoadDefaults()
    {
        try
        {
            ClearFieldsAndShowGuides();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Etiquetas2x2", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFieldsAndShowGuides()
    {
        foreach (string field in fieldNames)
        {
            fields[field].Text = "";
        }

        fields["lote"].Text = "0000";
        fields["grupo_serie"].Text = GRUPO_SERIE_VALOR_DEFECTO;
        fields["cantidad_etiquetas"].Text = CANTIDAD_ETIQUETAS_VALOR_DEFECTO;
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private void RefreshCodes()
    {
        try
        {
            string json = RunEngine("--codes");
            string selected = savedCodes.SelectedItem == null ? "" : savedCodes.SelectedItem.ToString();
            savedCodes.Items.Clear();

            foreach (object code in serializer.Deserialize<List<object>>(json))
            {
                savedCodes.Items.Add(code.ToString());
            }

            if (!string.IsNullOrWhiteSpace(selected) && savedCodes.Items.Contains(selected))
            {
                savedCodes.SelectedItem = selected;
            }
        }
        catch
        {
        }
    }

    private void RefreshProviders()
    {
        try
        {
            string json = RunEngine("--provider-codes");
            string selected = savedProviders.SelectedItem == null ? "" : savedProviders.SelectedItem.ToString();
            savedProviders.Items.Clear();
            proveedoresCache.Clear();

            foreach (object code in serializer.Deserialize<List<object>>(json))
            {
                string item = code.ToString();
                savedProviders.Items.Add(item);

                string proveedor = CodigoDesdeSeleccion(item);
                string fabricante = TextoDespuesDelSeparador(item);
                if (!string.IsNullOrWhiteSpace(proveedor))
                {
                    proveedoresCache[proveedor] = fabricante;
                }
            }

            if (!string.IsNullOrWhiteSpace(selected) && savedProviders.Items.Contains(selected))
            {
                savedProviders.SelectedItem = selected;
            }
        }
        catch
        {
        }
    }

    private string WriteTempJson()
    {
        NormalizeFieldsBeforeSubmit();
        ValidateAllFields();
        string path = Path.Combine(Path.GetTempPath(), "etiquetas2x2_" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, serializer.Serialize(CurrentData()), Encoding.UTF8);
        return path;
    }

    private void MoveToNextFieldOnEnter(string name, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        e.Handled = true;
        NormalizeFieldOnLeave(name);
        SelectNextControl(fields[name], true, true, true, true);
    }

    private void ScheduleProveedorLookup()
    {
        proveedorLookupTimer.Stop();
        proveedorLookupTimer.Start();
    }

    private void LookupDenominacionFromCodigo()
    {
        if (!fields.ContainsKey("codigo_logistico") || !fields.ContainsKey("nombre_equipo"))
        {
            return;
        }

        string code = fields["codigo_logistico"].Text.Trim();
        if (code.Length != LIMITE_CODIGO_LOGISTICO || !IsDigits(code))
        {
            lastCodigoLookup = "";
            ClearDenominacion();
            return;
        }

        if (code == lastCodigoLookup)
        {
            return;
        }

        lastCodigoLookup = code;

        try
        {
            string json = RunEngine("--load \"" + code + "\"");
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(json);
            if (data.ContainsKey("nombre_equipo") && data["nombre_equipo"] != null)
            {
                string denominacion = data["nombre_equipo"].ToString();
                if (!string.IsNullOrWhiteSpace(denominacion))
                {
                    fields["nombre_equipo"].Text = denominacion;
                    ShowFieldGuideIfEmpty("nombre_equipo");
                    return;
                }
            }

            ClearDenominacion();
        }
        catch
        {
        }
    }

    private void LookupFabricanteFromProveedor()
    {
        if (!fields.ContainsKey("proveedor") || !fields.ContainsKey("fabricante"))
        {
            return;
        }

        string proveedorEscrito = fields["proveedor"].Text.Trim();
        if (string.IsNullOrWhiteSpace(proveedorEscrito) || !IsDigits(proveedorEscrito))
        {
            lastProveedorLookup = "";
            ClearFabricante();
            return;
        }

        string proveedorParaBuscar = proveedorEscrito.PadLeft(LIMITE_PROVEEDOR, '0');

        if (proveedorParaBuscar == lastProveedorLookup)
        {
            return;
        }

        lastProveedorLookup = proveedorParaBuscar;

        string fabricanteCache;
        if (proveedoresCache.TryGetValue(proveedorParaBuscar, out fabricanteCache))
        {
            if (!string.IsNullOrWhiteSpace(fabricanteCache))
            {
                fields["fabricante"].Text = fabricanteCache;
                ShowFieldGuideIfEmpty("fabricante");
                return;
            }
        }

        ClearFabricante();
    }

    private void ClearFabricante()
    {
        fields["fabricante"].Text = "";
        ShowFieldGuideIfEmpty("fabricante");
    }

    private void ClearDenominacion()
    {
        fields["nombre_equipo"].Text = "";
        ShowFieldGuideIfEmpty("nombre_equipo");
    }

    private void ValidateAllFields()
    {
        RequireDigitsExact("codigo_logistico", "codigo logistico", LIMITE_CODIGO_LOGISTICO);
        RequireTextRequired("nombre_equipo", "denominacion");
        RequireMaxLength("nombre_equipo", "denominacion", LIMITE_NOMBRE_EQUIPO);
        RequireDigitsExact("proveedor", "proveedor", LIMITE_PROVEEDOR);
        RequireMaxLength("fabricante", "fabricante", LIMITE_FABRICANTE);
        RequireLote();
        RequireGrupoSerie();
        RequireDigitsMaxLength("pedido", "pedido", LIMITE_PEDIDO);
        RequireFechaExpedicion();
        RequireNumberRange("bultos", "bultos", 1, 999);
        RequireNumberRange("cantidad_estandar", "cantidad estandar", 1, 9999);
        RequireNumberRange("cantidad_presente", "cantidad presente", 1, 9999);
        RequirePesoAprox();
        RequireMaxLength("qr_valor", "valor del QR", LIMITE_QR_VALOR);
        RequireNumberRange("cantidad_etiquetas", "cantidad de etiquetas", CANTIDAD_ETIQUETAS_MINIMA, CANTIDAD_ETIQUETAS_MAXIMA);
    }

    private void NormalizeFieldsBeforeSubmit()
    {
        NormalizeProveedor();
        NormalizePedido();
        NormalizeLoteDefault();
        NormalizeGrupoSerieDefault();
        NormalizeFechaExpedicion();
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private void CambiarCantidadEtiquetas(int cambio)
    {
        int cantidad;
        if (!int.TryParse(fields["cantidad_etiquetas"].Text.Trim(), out cantidad))
        {
            cantidad = int.Parse(CANTIDAD_ETIQUETAS_VALOR_DEFECTO);
        }

        cantidad = Math.Max(
            CANTIDAD_ETIQUETAS_MINIMA,
            Math.Min(CANTIDAD_ETIQUETAS_MAXIMA, cantidad + cambio));

        fields["cantidad_etiquetas"].Text = cantidad.ToString();
        fields["cantidad_etiquetas"].Focus();
        fields["cantidad_etiquetas"].SelectAll();
    }

    private void NormalizeFieldOnEnter(string name)
    {
        return;
    }

    private void NormalizeFieldOnLeave(string name)
    {
        if (name == "fecha_expedicion")
        {
            NormalizeFechaExpedicion();
        }
        else if (name == "proveedor")
        {
            NormalizeProveedor();
        }
        else if (name == "pedido")
        {
            NormalizePedido();
        }
        else if (name == "lote")
        {
            NormalizeLoteDefault();
        }
        else if (name == "grupo_serie")
        {
            NormalizeGrupoSerieDefault();
        }
    }

    private void NormalizeLoteDefault()
    {
        if (string.IsNullOrWhiteSpace(fields["lote"].Text))
        {
            fields["lote"].Text = "0000";
        }
    }

    private void NormalizeGrupoSerieDefault()
    {
        if (string.IsNullOrWhiteSpace(fields["grupo_serie"].Text))
        {
            fields["grupo_serie"].Text = GRUPO_SERIE_VALOR_DEFECTO;
        }
    }

    private void NormalizeProveedor()
    {
        string value = fields["proveedor"].Text.Trim();
        if (string.IsNullOrWhiteSpace(value) || !IsDigits(value))
        {
            return;
        }

        fields["proveedor"].Text = value.PadLeft(LIMITE_PROVEEDOR, '0');
    }

    private void NormalizePedido()
    {
        string value = fields["pedido"].Text.Trim();
        if (string.IsNullOrWhiteSpace(value) || !IsDigits(value))
        {
            return;
        }

        fields["pedido"].Text = value.PadLeft(LIMITE_PEDIDO, '0');
    }

    private void NormalizeFechaExpedicion()
    {
        string value = fields["fecha_expedicion"].Text.Trim();
        string digits = OnlyDigits(value);

        if (digits.Length == 3)
        {
            fields["fecha_expedicion"].Text = digits.Substring(0, 2) + "/0" + digits.Substring(2, 1);
            return;
        }

        if (digits.Length == 4)
        {
            fields["fecha_expedicion"].Text = digits.Substring(0, 2) + "/" + digits.Substring(2, 2);
        }
    }

    private void FormatFieldWhileTyping(string name)
    {
        if (updatingFieldText || name != "fecha_expedicion" || !fields.ContainsKey(name))
        {
            return;
        }

        TextBox box = fields[name];
        string digits = OnlyDigits(box.Text);
        if (digits.Length > 4)
        {
            digits = digits.Substring(0, 4);
        }

        string formatted = digits;
        if (digits.Length > 2)
        {
            formatted = digits.Substring(0, 2) + "/" + digits.Substring(2);
        }

        if (box.Text != formatted)
        {
            updatingFieldText = true;
            box.Text = formatted;
            box.SelectionStart = box.Text.Length;
            updatingFieldText = false;
        }
    }

    private void RestrictFieldKeyPress(string name, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar))
        {
            return;
        }

        if (IsDigitsOnlyField(name))
        {
            e.Handled = !char.IsDigit(e.KeyChar);
            return;
        }

        if (name == "fecha_expedicion")
        {
            e.Handled = !char.IsDigit(e.KeyChar);
            return;
        }

        if (name == "peso_aproximado")
        {
            TextBox box = fields[name];
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            bool isDecimalSeparator = e.KeyChar == ',' || e.KeyChar == '.';
            e.Handled = !isDecimalSeparator || box.Text.Contains(",") || box.Text.Contains(".");
            return;
        }

        if (name == "grupo_serie")
        {
            e.Handled = !char.IsLetterOrDigit(e.KeyChar);
        }
    }

    private bool IsDigitsOnlyField(string name)
    {
        return name == "codigo_logistico"
            || name == "proveedor"
            || name == "lote"
            || name == "pedido"
            || name == "bultos"
            || name == "cantidad_estandar"
            || name == "cantidad_presente"
            || name == "cantidad_etiquetas";
    }

    private int FieldMaxLength(string name)
    {
        if (name == "codigo_logistico") return LIMITE_CODIGO_LOGISTICO;
        if (name == "nombre_equipo") return LIMITE_NOMBRE_EQUIPO;
        if (name == "proveedor") return LIMITE_PROVEEDOR;
        if (name == "fabricante") return LIMITE_FABRICANTE;
        if (name == "lote") return LIMITE_LOTE_VERSION;
        if (name == "grupo_serie") return LIMITE_GRUPO_SERIE;
        if (name == "pedido") return LIMITE_PEDIDO;
        if (name == "fecha_expedicion") return LIMITE_FECHA_EXPEDICION;
        if (name == "bultos") return LIMITE_BULTOS;
        if (name == "cantidad_estandar") return LIMITE_CANTIDAD_ESTANDAR;
        if (name == "cantidad_presente") return LIMITE_CANTIDAD_PRESENTE_VISIBLE;
        if (name == "peso_aproximado") return LIMITE_PESO_APROX;
        if (name == "qr_valor") return LIMITE_QR_VALOR;
        if (name == "cantidad_etiquetas") return LIMITE_CANTIDAD_ETIQUETAS;

        return 0;
    }

    private void RequireDigitsExact(string name, string label, int length)
    {
        string value = fields[name].Text.Trim();
        if (!IsDigits(value) || value.Length != length)
        {
            ThrowFieldError(name, label, "debe tener exactamente " + length + " numeros.");
        }
    }

    private void RequireDigitsMaxLength(string name, string label, int maxLength)
    {
        string value = fields[name].Text.Trim();
        if (!IsDigits(value) || value.Length < 1 || value.Length > maxLength)
        {
            ThrowFieldError(name, label, "debe ser numerico y tener maximo " + maxLength + " digitos.");
        }
    }

    private void RequireMaxLength(string name, string label, int maxLength)
    {
        string value = fields[name].Text.Trim();
        if (value.Length > maxLength)
        {
            ThrowFieldError(name, label, "no puede tener mas de " + maxLength + " caracteres.");
        }
    }

    private void RequireTextRequired(string name, string label)
    {
        string value = fields[name].Text.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            ThrowFieldError(name, label, "es obligatorio. Debes escribir un valor.");
        }
    }

    private void RequireLote()
    {
        string value = fields["lote"].Text.Trim();
        if (!IsDigits(value) || value.Length < 1 || value.Length > LIMITE_LOTE_VERSION)
        {
            ThrowFieldError("lote", "lote/version", "debe tener de 1 a 4 numeros. Si esta vacio se usa 0000.");
        }
    }

    private void RequireFechaExpedicion()
    {
        string value = fields["fecha_expedicion"].Text.Trim();
        if (value.Length != 5 || value[2] != '/')
        {
            ThrowFieldError("fecha_expedicion", "fecha de expedicion", "debe tener el formato 01/00 hasta 52/99, por ejemplo 23/02.");
        }

        string firstPart = value.Substring(0, 2);
        string secondPart = value.Substring(3, 2);
        if (!IsDigits(firstPart) || !IsDigits(secondPart))
        {
            ThrowFieldError("fecha_expedicion", "fecha de expedicion", "solo acepta numeros separados por /.");
        }

        int first = int.Parse(firstPart);
        int second = int.Parse(secondPart);
        if (first < 1 || first > 52 || second < 0 || second > 99)
        {
            ThrowFieldError("fecha_expedicion", "fecha de expedicion", "debe estar entre 01/00 y 52/99.");
        }
    }

    private void RequireGrupoSerie()
    {
        string value = fields["grupo_serie"].Text.Trim();
        if (value.Length != LIMITE_GRUPO_SERIE)
        {
            ThrowFieldError("grupo_serie", "grupo/serie", "debe tener exactamente " + LIMITE_GRUPO_SERIE + " caracteres alfanumericos.");
        }

        for (int i = 0; i < value.Length; i++)
        {
            if (!char.IsLetterOrDigit(value[i]))
            {
                ThrowFieldError("grupo_serie", "grupo/serie", "solo acepta letras y numeros.");
            }
        }
    }

    private void RequireNumberRange(string name, string label, int min, int max)
    {
        string value = fields[name].Text.Trim();
        int number = 0;
        if (!IsDigits(value) || !int.TryParse(value, out number) || number < min || number > max)
        {
            ThrowFieldError(name, label, "debe ser un numero entre " + min + " y " + max + ".");
        }
    }

    private void RequirePesoAprox()
    {
        string value = fields["peso_aproximado"].Text.Trim();
        if (string.IsNullOrWhiteSpace(value)
            || value.StartsWith(",")
            || value.StartsWith(".")
            || value.EndsWith(",")
            || value.EndsWith("."))
        {
            ThrowFieldError("peso_aproximado", "peso aproximado", "debe ser decimal, por ejemplo 31.0 o 31,0.");
        }

        bool separatorSeen = false;
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (c == ',' || c == '.')
            {
                if (separatorSeen)
                {
                    ThrowFieldError("peso_aproximado", "peso aproximado", "solo puede tener un separador decimal.");
                }

                separatorSeen = true;
            }
            else if (!char.IsDigit(c))
            {
                ThrowFieldError("peso_aproximado", "peso aproximado", "solo acepta numeros y separador decimal.");
            }
        }
    }

    private void ThrowFieldError(string name, string label, string detail)
    {
        FocusInvalidField(name);
        throw new Exception(
            "Revisa este campo:\n\n" +
            label.ToUpperInvariant() +
            "\n\nEl campo " + label + " " + detail);
    }

    private bool IsDigits(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        for (int i = 0; i < value.Length; i++)
        {
            if (!char.IsDigit(value[i]))
            {
                return false;
            }
        }

        return true;
    }

    private string OnlyDigits(string value)
    {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < value.Length; i++)
        {
            if (char.IsDigit(value[i]))
            {
                result.Append(value[i]);
            }
        }

        return result.ToString();
    }

    private void FocusInvalidField(string name)
    {
        HideFieldGuide(name);
        fields[name].Focus();
    }

    private void ShowAllFieldGuidesIfEmpty()
    {
        foreach (string field in fieldNames)
        {
            ShowFieldGuideIfEmpty(field);
        }
    }

    private void ShowFieldGuideIfEmpty(string name)
    {
        if (!fields.ContainsKey(name) || !guideLabels.ContainsKey(name))
        {
            return;
        }

        guideLabels[name].BackColor = fields[name].Focused ? COLOR_CAMPO_EDITABLE_ACTIVO : COLOR_CAMPO_EDITABLE;
        guideLabels[name].ForeColor = COLOR_TEXTO_GUIA;
        guideLabels[name].Visible = string.IsNullOrWhiteSpace(fields[name].Text);
    }

    private void HideFieldGuide(string name)
    {
        if (guideLabels.ContainsKey(name))
        {
            guideLabels[name].Visible = false;
        }
    }

    private void UpdateFieldGuide(string name)
    {
        if (!fields.ContainsKey(name) || !guideLabels.ContainsKey(name))
        {
            return;
        }

        guideLabels[name].BackColor = fields[name].Focused ? COLOR_CAMPO_EDITABLE_ACTIVO : COLOR_CAMPO_EDITABLE;
        guideLabels[name].Visible =
            !fields[name].Focused &&
            string.IsNullOrWhiteSpace(fields[name].Text);
    }

    private string FieldGuideText(string name)
    {
        if (name == "codigo_logistico") return GUIA_CODIGO_LOGISTICO;
        if (name == "nombre_equipo") return GUIA_NOMBRE_EQUIPO;
        if (name == "proveedor") return GUIA_PROVEEDOR;
        if (name == "fabricante") return GUIA_FABRICANTE;
        if (name == "lote") return GUIA_LOTE_VERSION;
        if (name == "grupo_serie") return GUIA_GRUPO_SERIE;
        if (name == "pedido") return GUIA_PEDIDO;
        if (name == "fecha_expedicion") return GUIA_FECHA_EXPEDICION;
        if (name == "bultos") return GUIA_BULTOS;
        if (name == "cantidad_estandar") return GUIA_CANTIDAD_ESTANDAR;
        if (name == "cantidad_presente") return GUIA_CANTIDAD_PRESENTE;
        if (name == "peso_aproximado") return GUIA_PESO_APROX;
        if (name == "qr_valor") return GUIA_QR_VALOR;
        if (name == "cantidad_etiquetas") return GUIA_CANTIDAD_ETIQUETAS;

        return "";
    }

    private int FieldGuideFontSize(string name)
    {
        if (name == "codigo_logistico") return CODIGO_LOGISTICO_GUIA_TAMANO_LETRA;
        if (name == "nombre_equipo") return NOMBRE_EQUIPO_GUIA_TAMANO_LETRA;
        if (name == "proveedor") return PROVEEDOR_GUIA_TAMANO_LETRA;
        if (name == "fabricante") return FABRICANTE_GUIA_TAMANO_LETRA;
        if (name == "lote") return LOTE_VERSION_GUIA_TAMANO_LETRA;
        if (name == "grupo_serie") return GRUPO_SERIE_GUIA_TAMANO_LETRA;
        if (name == "pedido") return PEDIDO_GUIA_TAMANO_LETRA;
        if (name == "fecha_expedicion") return FECHA_EXPEDICION_GUIA_TAMANO_LETRA;
        if (name == "bultos") return BULTOS_GUIA_TAMANO_LETRA;
        if (name == "cantidad_estandar") return CANTIDAD_ESTANDAR_GUIA_TAMANO_LETRA;
        if (name == "cantidad_presente") return CANTIDAD_PRESENTE_GUIA_TAMANO_LETRA;
        if (name == "peso_aproximado") return PESO_APROX_GUIA_TAMANO_LETRA;
        if (name == "qr_valor") return QR_VALOR_GUIA_TAMANO_LETRA;
        if (name == "cantidad_etiquetas") return CANTIDAD_ETIQUETAS_GUIA_TAMANO_LETRA;

        return 10;
    }

    private void GeneratePdf()
    {
        string tempJson = "";
        try
        {
            tempJson = WriteTempJson();
            string json = RunEngine("--generate \"" + tempJson + "\" --no-open");
            Dictionary<string, object> result = serializer.Deserialize<Dictionary<string, object>>(json);
            if (result.ContainsKey("pdf") && result["pdf"] != null)
            {
                OpenPdf(result["pdf"].ToString());
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Etiquetas2x2", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(tempJson) && File.Exists(tempJson))
            {
                File.Delete(tempJson);
            }
        }
    }

    private void OpenPdf(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return;
        }

        ProcessStartInfo info = new ProcessStartInfo();
        info.FileName = path;
        info.UseShellExecute = true;
        Process.Start(info);
    }

    private string CodigoDesdeSeleccion(string seleccion)
    {
        if (string.IsNullOrWhiteSpace(seleccion))
        {
            return "";
        }

        int separador = seleccion.IndexOf(" - ");
        if (separador >= 0)
        {
            return seleccion.Substring(0, separador).Trim();
        }

        return seleccion.Trim();
    }

    private string TextoDespuesDelSeparador(string seleccion)
    {
        if (string.IsNullOrWhiteSpace(seleccion))
        {
            return "";
        }

        int separador = seleccion.IndexOf(" - ");
        if (separador >= 0 && separador + 3 < seleccion.Length)
        {
            return seleccion.Substring(separador + 3).Trim();
        }

        return "";
    }

    private void LoadSelectedCode()
    {
        if (savedCodes.SelectedItem == null)
        {
            return;
        }

        try
        {
            string code = CodigoDesdeSeleccion(savedCodes.SelectedItem.ToString());
            string json = RunEngine("--load \"" + code + "\"");
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(json);

            if (data.Count == 0)
            {
                MessageBox.Show("Ese codigo no esta guardado.", "Etiquetas2x2", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshCodes();
                return;
            }

            SetData(data);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Etiquetas2x2", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSelectedProvider()
    {
        if (savedProviders.SelectedItem == null)
        {
            return;
        }

        try
        {
            string proveedor = CodigoDesdeSeleccion(savedProviders.SelectedItem.ToString());
            string json = RunEngine("--load-provider \"" + proveedor + "\"");
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(json);

            if (data.Count == 0)
            {
                MessageBox.Show("Ese proveedor no esta guardado.", "Etiquetas2x2", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshProviders();
                return;
            }

            if (data.ContainsKey("proveedor") && data["proveedor"] != null)
            {
                fields["proveedor"].Text = data["proveedor"].ToString();
            }

            if (data.ContainsKey("fabricante") && data["fabricante"] != null)
            {
                fields["fabricante"].Text = data["fabricante"].ToString();
            }

            ShowFieldGuideIfEmpty("proveedor");
            ShowFieldGuideIfEmpty("fabricante");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Etiquetas2x2", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private class UiBox
    {
        public readonly Point Location;
        public readonly Size Size;
        public readonly int FontSize;
        public readonly FontStyle FontStyle;
        public readonly HorizontalAlignment Align;

        public UiBox(int x, int y, int width, int height, int fontSize, FontStyle fontStyle)
            : this(x, y, width, height, fontSize, fontStyle, HorizontalAlignment.Left)
        {
        }

        public UiBox(int x, int y, int width, int height, int fontSize, FontStyle fontStyle, HorizontalAlignment align)
        {
            Location = new Point(x, y);
            Size = new Size(width, height);
            FontSize = fontSize;
            FontStyle = fontStyle;
            Align = align;
        }
    }

    private class UiText
    {
        public readonly string Text;
        public readonly Point Location;
        public readonly int FontSize;
        public readonly FontStyle FontStyle;

        public UiText(string text, int x, int y, int fontSize, FontStyle fontStyle)
        {
            Text = text;
            Location = new Point(x, y);
            FontSize = fontSize;
            FontStyle = fontStyle;
        }
    }
}
