using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

public class EtiquetasApp : Form
{
    private const int EM_SETRECT = 0xB3;
    private const string VALOR_CEROS_DEFECTO = "00000000000000000000";
    private const string MENSAJE_CAMPO_EXCEL = "Campo relleno a partir del Excel.";

    [DllImport("user32.dll")]
    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref NativeRect lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    // =====================================================
    // CONTROLES DE DISENO DE LA VENTANA
    // =====================================================
    // Cambia estos valores para mover o redimensionar la
    // interfaz. X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto.

    // VENTANA = tamano de la ventana de Windows.
    private const int VENTANA_W = 980;
    private const int VENTANA_H = 720;
    private const int VENTANA_MIN_W = VENTANA_W;
    private const int VENTANA_MIN_H = VENTANA_H;

    // CONTENEDOR GRIS PRINCIPAL = panel gris que contiene todo.
    // Cambia estos dos valores para controlar el tamano del area gris.
    private const int CONTENEDOR_GRIS_W = 940;
    private const int CONTENEDOR_GRIS_H = 700;

    private const int CONTENIDO_W = CONTENEDOR_GRIS_W;
    private const int CONTENIDO_H = CONTENEDOR_GRIS_H;

    // =====================================================
    // CONTROLES DEL TITULO E ICONO DE LA VENTANA
    // =====================================================
    // Esto controla la parte superior izquierda de la ventana
    // de Windows, donde aparece el icono pequeno y el nombre.
    //
    // TITULO_BARRA_VENTANA cambia la frase de arriba.
    // ICONO_BARRA_VENTANA es el archivo .ico que debe estar
    // junto al .exe en la carpeta ejecutables.
    // MOSTRAR_ICONO_BARRA_VENTANA permite mostrar u ocultar
    // ese icono pequeno.

    private const string TITULO_BARRA_VENTANA = "";
    private const string ICONO_BARRA_VENTANA = "bgadirect.ico";
    private static readonly bool MOSTRAR_ICONO_BARRA_VENTANA = false;

    private const string TITULO_TEXTO = "Generador de Etiquetas 2x6 (LORCET)";
    private const int TITULO_X = 0;
    private const int TITULO_Y = 18;
    private const int TITULO_W = CONTENIDO_W;
    private const int TITULO_H = 28;

    // =====================================================
    // CONTROLES DE LA PARTE BLANCA DE LA ETIQUETA
    // =====================================================
    // Cambia estos valores para controlar el cuadro blanco que contiene la etiqueta.
    // Si quieres hacerlo mas alto o mas bajo, cambia ETIQUETA_H.
    // Si el cuadro no cabe completo, sube tambien VENTANA_H y VENTANA_MIN_H.
    // W es ancho. H es alto.

    private const int ETIQUETA_X = 20;
    private const int ETIQUETA_Y = 58;
    private const int ETIQUETA_W = 900;
    private const int ETIQUETA_H = 450;

    // =====================================================
    // LINEAS NEGRAS DENTRO DEL TICKET
    // =====================================================
    // Cada linea se controla por separado.
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es el largo horizontal. H es el grosor.

    // =====================================================
    // CONTROLES PARA MOSTRAR U OCULTAR LINEAS NEGRAS
    // =====================================================
    // Cambia true por false para ocultar una linea.
    // Cambia false por true para volver a mostrarla.

    private const bool MOSTRAR_MARCO_EXTERIOR_VENTANA = true;
    private const bool MOSTRAR_LINEA_SUPERIOR_CANTIDADES_VENTANA = true;
    private const bool MOSTRAR_LINEA_SUPERIOR_CODIGO_BARRAS_VENTANA = true;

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
    // Color de los cuadros que se rellenan desde el Excel.
    // Usa un color diferente para que se note que no se escriben a mano.
    private const int COLOR_CAMPO_EXCEL_R = 218;
    private const int COLOR_CAMPO_EXCEL_G = 232;
    private const int COLOR_CAMPO_EXCEL_B = 250;

    private static readonly Color COLOR_CAMPO_EDITABLE = MakeColor(COLOR_CAMPO_R, COLOR_CAMPO_G, COLOR_CAMPO_B);
    private static readonly Color COLOR_CAMPO_EDITABLE_ACTIVO = MakeColor(COLOR_CAMPO_ACTIVO_R, COLOR_CAMPO_ACTIVO_G, COLOR_CAMPO_ACTIVO_B);
    private static readonly Color COLOR_CAMPO_BLOQUEADO = MakeColor(COLOR_CAMPO_EXCEL_R, COLOR_CAMPO_EXCEL_G, COLOR_CAMPO_EXCEL_B);
    private static readonly Color COLOR_TEXTO_NORMAL = Color.Black;

    // Ajuste fino del texto dentro de TODOS los cuadros editables.
    // Numero mayor = baja el texto. Numero menor = sube el texto.
    // Si una letra es muy grande para el alto del cuadro, aumenta el H del campo
    // o reduce su TAM para que el centrado tenga espacio.
    private const int AJUSTE_VERTICAL_TEXTO_CUADROS = 5;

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
    // La referencia acepta letras y numeros hasta el limite configurado.
    // El texto guia aparece solo cuando el campo esta vacio.

    private const int LIMITE_VERSION = 20;
    private const int LIMITE_NUM_SERIE = 20;

    // =====================================================
    // TEXTO QUE APARECE DENTRO DE LOS CUADROS VACIOS
    // =====================================================
    // Esto NO es el nombre del label. Es la frase guia que ves
    // dentro del cuadro cuando todavia no has escrito nada.
    // Si no quieres frase guia en un campo, deja el texto vacio: "".

    private const string GUIA_VERSION = "Version";
    private const string GUIA_NUM_SERIE = "Num. Serie";
    private static readonly ContentAlignment ALINEACION_FRASES_GUIA = ContentAlignment.MiddleCenter;

    // =====================================================
    // TAMANOS DE LETRA
    // =====================================================
    // Cambia estos valores para controlar cada texto.
    //
    // LABEL = texto fijo/descriptivo, por ejemplo "Proveedor".
    // VALOR = dato editable, por ejemplo "0800263584".

    // TAM_ESTANDAR_1 se usa para labels normales.
    // TAM_ESTANDAR_2 se usa para valores normales dentro de cuadros.
    private const int TAM_ESTANDAR_1 = 15;
    private const int TAM_ESTANDAR_2 = 20;


    private const int TAM_TITULO = 16;

    // Version: label, valor escrito debajo de su codigo de barras y frase guia.
    private const int TAM_LABEL_VERSION = TAM_ESTANDAR_1;
    private const int TAM_VALOR_VERSION = 8;
    private const int TAM_GUIA_VERSION = 8;

    // Numero de serie: label, valor escrito debajo de su codigo de barras y frase guia.
    private const int TAM_LABEL_NUM_SERIE = TAM_ESTANDAR_1;
    private const int TAM_VALOR_NUM_SERIE = 8;
    private const int TAM_GUIA_NUM_SERIE = 8;

    private const int TAM_LABEL_REFER = TAM_ESTANDAR_1;

    // =====================================================
    // TAMANOS DE LOS CUADROS EDITABLES
    // =====================================================
    // Cambia estos valores para controlar el tamano de los
    // cuadros amarillos donde escribes los datos.
    //
    // W = ancho del cuadro.
    // H = alto del cuadro.

    private const int ALTURA_DE_CUADRO_STANDAR_Y = 30;


    // Cuadro editable de Version, debajo de su codigo de barras.
    private const int W_VERSION_VALOR = 260;
    private const int H_VERSION_VALOR = 18;

    // Cuadro editable de Numero de Serie, debajo de su codigo de barras.
    private const int W_NUM_SERIE_VALOR = 260;
    private const int H_NUM_SERIE_VALOR = 18;

    // =====================================================
    // CAMPOS DE LA VENTANA: TEXTO, POSICION Y TAMANO
    // =====================================================
    // Esta es la parte principal que debes tocar para mover
    // o cambiar lo que ves en la ventana.
    //
    // UiText("TEXTO DEL LABEL", X, Y, TAMANO_LETRA, ESTILO)
    // - TEXTO DEL LABEL: lo que aparece escrito al lado del cuadro.
    // - X: posicion horizontal. Numero mayor = mas a la derecha.
    // - Y: posicion vertical. Numero mayor = mas abajo.
    // - TAMANO_LETRA: tamano del texto del label.
    // - ESTILO: FontStyle.Regular o FontStyle.Bold.
    //
    // UiBox(X, Y, W, H, TAMANO_LETRA, ESTILO, ALINEACION)
    // - X/Y: posicion del cuadro editable.
    // - W: ancho del cuadro.
    // - H: alto del cuadro.
    // - TAMANO_LETRA: tamano de lo que escribes dentro.
    // - ESTILO: FontStyle.Regular o FontStyle.Bold.
    // - ALINEACION: HorizontalAlignment.Left, Center o Right.
    //
    // Los campos con Y menor estan mas arriba. Los campos con Y mayor
    // estan mas abajo. El ticket blanco empieza en ETIQUETA_X/ETIQUETA_Y.








    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // REFERENCIA
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************


    // Aqui esta TODO lo de Referencia para que lo controles desde un sitio.
    //
    // LABEL = texto fijo que ves a la izquierda.
    // BARRAS = codigo de barras que se dibuja arriba.
    // VALOR = cuadro donde introduces la referencia, debajo del codigo.
    //
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto. TAM es tamano de letra.
    // ESTILO puede ser FontStyle.Regular o FontStyle.Bold.

    private const int REFERENCIA_BARRA_VALORBARRA_Y = 10;

    // Texto del label "Referencia".
    private const string REFERENCIA_LABEL_TEXTO = "Referencia";
    private const int REFERENCIA_LABEL_X = 50;
    private const int REFERENCIA_LABEL_Y = REFERENCIA_BARRA_VALORBARRA_Y;
    private const int REFERENCIA_LABEL_TAM = TAM_ESTANDAR_1;
    private static readonly FontStyle REFERENCIA_LABEL_ESTILO = FontStyle.Regular;

    // Codigo de barras de Referencia.
    private const int REFERENCIA_BARRAS_X = 270;
    private const int REFERENCIA_BARRAS_Y = REFERENCIA_BARRA_VALORBARRA_Y-8;
    private const int REFERENCIA_BARRAS_W = 250;
    private const int REFERENCIA_BARRAS_H = 28;

    // Cuadro donde introduces el valor de Referencia.
    private const int REFERENCIA_VALOR_X = 270;
    private const int REFERENCIA_VALOR_Y = REFERENCIA_BARRA_VALORBARRA_Y + 25;
    private const int REFERENCIA_VALOR_W = 260;
    private const int REFERENCIA_VALOR_H = 27;
    private const int REFERENCIA_VALOR_TAM = 15;
    private static readonly FontStyle REFERENCIA_VALOR_ESTILO = FontStyle.Regular;
    private static readonly HorizontalAlignment REFERENCIA_VALOR_ALINEACION = HorizontalAlignment.Center;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string REFERENCIA_GUIA_TEXTO = "Codigo de Referencia";
    private const int REFERENCIA_GUIA_TAM = 8;

    // Cantidad maxima de caracteres permitidos.
    private const int REFERENCIA_LIMITE_CARACTERES = 70;

    private static readonly UiText REFERENCIA_TEXTO = new UiText(
        REFERENCIA_LABEL_TEXTO,
        REFERENCIA_LABEL_X,
        REFERENCIA_LABEL_Y,
        REFERENCIA_LABEL_TAM,
        REFERENCIA_LABEL_ESTILO
    );

    private static readonly UiBox REFERENCIA_VALOR = new UiBox(
        REFERENCIA_VALOR_X,
        REFERENCIA_VALOR_Y,
        REFERENCIA_VALOR_W,
        REFERENCIA_VALOR_H,
        REFERENCIA_VALOR_TAM,
        REFERENCIA_VALOR_ESTILO,
        REFERENCIA_VALOR_ALINEACION
    );

    private static readonly UiBox BARRAS_REFERENCIA_DIBUJO = new UiBox(
        REFERENCIA_BARRAS_X,
        REFERENCIA_BARRAS_Y,
        REFERENCIA_BARRAS_W,
        REFERENCIA_BARRAS_H,
        1,
        FontStyle.Regular
    );

    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // VERSION
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui esta TODO lo de Version para que lo controles desde un sitio.
    //
    // LABEL = texto fijo que ves a la izquierda.
    // BARRAS = codigo de barras que se dibuja arriba.
    // VALOR = cuadro donde introduces la version, debajo del codigo.
    //
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto. TAM es tamano de letra.
    // ESTILO puede ser FontStyle.Regular o FontStyle.Bold.

    private const int VERSION_BARRA_VALORBARRA_Y = 75;

    // Texto del label "Version".
    private const string VERSION_LABEL_TEXTO = "Version";
    private const int VERSION_LABEL_X = 50;
    private const int VERSION_LABEL_Y = VERSION_BARRA_VALORBARRA_Y;
    private const int VERSION_LABEL_TAM = TAM_ESTANDAR_1;
    private static readonly FontStyle VERSION_LABEL_ESTILO = FontStyle.Regular;

    // Codigo de barras de Version.
    private const int VERSION_BARRAS_X = 270;
    private const int VERSION_BARRAS_Y = VERSION_BARRA_VALORBARRA_Y-7;
    private const int VERSION_BARRAS_W = 250;
    private const int VERSION_BARRAS_H = 28;

    // Cuadro donde introduces el valor de Version.
    private const int VERSION_VALOR_X = 270;
    private const int VERSION_VALOR_Y = VERSION_BARRA_VALORBARRA_Y+26;
    private const int VERSION_VALOR_W = 260;
    private const int VERSION_VALOR_H = 27;
    private const int VERSION_VALOR_TAM = 15;
    private static readonly FontStyle VERSION_VALOR_ESTILO = FontStyle.Regular;
    private static readonly HorizontalAlignment VERSION_VALOR_ALINEACION = HorizontalAlignment.Center;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string VERSION_GUIA_TEXTO = "Version";
    private const int VERSION_GUIA_TAM = 8;

    // Cantidad maxima de caracteres permitidos.
    private const int VERSION_LIMITE_CARACTERES = 20;

    private static readonly UiText VERSION_TEXTO = new UiText(
        VERSION_LABEL_TEXTO,
        VERSION_LABEL_X,
        VERSION_LABEL_Y,
        VERSION_LABEL_TAM,
        VERSION_LABEL_ESTILO
    );

    private static readonly UiBox VERSION_VALOR = new UiBox(
        VERSION_VALOR_X,
        VERSION_VALOR_Y,
        VERSION_VALOR_W,
        VERSION_VALOR_H,
        VERSION_VALOR_TAM,
        VERSION_VALOR_ESTILO,
        VERSION_VALOR_ALINEACION
    );

    private static readonly UiBox BARRAS_VERSION_DIBUJO = new UiBox(
        VERSION_BARRAS_X,
        VERSION_BARRAS_Y,
        VERSION_BARRAS_W,
        VERSION_BARRAS_H,
        1,
        FontStyle.Regular
    );

    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // NUM. SERIE
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui esta TODO lo de Num. Serie para que lo controles desde un sitio.
    //
    // LABEL = texto fijo que ves a la izquierda.
    // BARRAS = codigo de barras que se dibuja arriba.
    // VALOR = cuadro donde introduces el numero de serie, debajo del codigo.
    //
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto. TAM es tamano de letra.
    // ESTILO puede ser FontStyle.Regular o FontStyle.Bold.

    private const int NUMSERIE_BARRA_VALORBARRA_Y = 144;

    // Texto del label "Num. Serie".
    private const string NUM_SERIE_LABEL_TEXTO = "Num. Serie";
    private const int NUM_SERIE_LABEL_X = 50;
    private const int NUM_SERIE_LABEL_Y = NUMSERIE_BARRA_VALORBARRA_Y;
    private const int NUM_SERIE_LABEL_TAM = TAM_ESTANDAR_1;
    private static readonly FontStyle NUM_SERIE_LABEL_ESTILO = FontStyle.Regular;

    // Codigo de barras de Num. Serie.
    private const int NUM_SERIE_BARRAS_X = 330;
    private const int NUM_SERIE_BARRAS_Y = NUMSERIE_BARRA_VALORBARRA_Y-6;
    private const int NUM_SERIE_BARRAS_W = 130;
    private const int NUM_SERIE_BARRAS_H = 28;

    // Cuadro donde introduces el valor de Num. Serie.
    private const int NUM_SERIE_VALOR_X = 270;
    private const int NUM_SERIE_VALOR_Y = NUMSERIE_BARRA_VALORBARRA_Y+24;
    private const int NUM_SERIE_VALOR_W = 260;
    private const int NUM_SERIE_VALOR_H = 27;
    private const int NUM_SERIE_VALOR_TAM = 15;
    private static readonly FontStyle NUM_SERIE_VALOR_ESTILO = FontStyle.Regular;
    private static readonly HorizontalAlignment NUM_SERIE_VALOR_ALINEACION = HorizontalAlignment.Center;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string NUM_SERIE_GUIA_TEXTO = "Num. Serie";
    private const int NUM_SERIE_GUIA_TAM = 8;

    // Cantidad maxima de caracteres permitidos.
    private const int NUM_SERIE_LIMITE_CARACTERES = 20;

    private static readonly UiText NUM_SERIE_TEXTO = new UiText(
        NUM_SERIE_LABEL_TEXTO,
        NUM_SERIE_LABEL_X,
        NUM_SERIE_LABEL_Y,
        NUM_SERIE_LABEL_TAM,
        NUM_SERIE_LABEL_ESTILO
    );

    private static readonly UiBox NUM_SERIE_VALOR = new UiBox(
        NUM_SERIE_VALOR_X,
        NUM_SERIE_VALOR_Y,
        NUM_SERIE_VALOR_W,
        NUM_SERIE_VALOR_H,
        NUM_SERIE_VALOR_TAM,
        NUM_SERIE_VALOR_ESTILO,
        NUM_SERIE_VALOR_ALINEACION
    );

    private static readonly UiBox BARRAS_NUM_SERIE_DIBUJO = new UiBox(
        NUM_SERIE_BARRAS_X,
        NUM_SERIE_BARRAS_Y,
        NUM_SERIE_BARRAS_W,
        NUM_SERIE_BARRAS_H,
        1,
        FontStyle.Regular
    );




    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // LINEA NEGRA 1
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui controlas la primera linea negra horizontal.
    //
    // X mueve izquierda/derecha.
    // Y controla la altura: numero mayor = mas abajo, numero menor = mas arriba.
    // W controla el largo de la linea.
    // H controla el grosor de la linea.

    private const int LINEA_1_X = 20;
    private const int LINEA_1_Y = 210;
    private const int LINEA_1_W = 850;
    private const int LINEA_1_H = 1;





    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // CODIGO LOGISTICO , DENOMINACION y LOGO
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui esta TODO lo de Codigo Lorcet, Denominacion y Logo para controlarlo desde un sitio.
    //
    // LABEL = texto fijo que ves a la izquierda. Esta vacio porque ahora no se imprime.
    // VALOR = cuadro donde introduces el dato.
    //
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto. TAM es tamano de letra.
    // ESTILO puede ser FontStyle.Regular o FontStyle.Bold.

    private const int CODIGO_LOGISTICO_DENOMINACION_LOGO_Y = 230;

    // Texto del label de Codigo Lorcet.
    private const string CODIGO_LOGISTICO_LABEL_TEXTO = "";
    private const int CODIGO_LOGISTICO_LABEL_X = 28;
    private const int CODIGO_LOGISTICO_LABEL_Y = 158;
    private const int CODIGO_LOGISTICO_LABEL_TAM = TAM_LABEL_REFER;
    private static readonly FontStyle CODIGO_LOGISTICO_LABEL_ESTILO = FontStyle.Regular;

    // Cuadro donde introduces el Codigo Lorcet.
    private const int CODIGO_LOGISTICO_VALOR_X = 50;
    private const int CODIGO_LOGISTICO_VALOR_Y = CODIGO_LOGISTICO_DENOMINACION_LOGO_Y;
    private const int CODIGO_LOGISTICO_VALOR_W = 160;
    private const int CODIGO_LOGISTICO_VALOR_H = 35;
    private const int CODIGO_LOGISTICO_VALOR_TAM = 20;
    private static readonly FontStyle CODIGO_LOGISTICO_VALOR_ESTILO = FontStyle.Bold;
    private static readonly HorizontalAlignment CODIGO_LOGISTICO_VALOR_ALINEACION = HorizontalAlignment.Left;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string CODIGO_LOGISTICO_GUIA_TEXTO = "Codigo Lorcet";
    private const int CODIGO_LOGISTICO_GUIA_TAM = 11;

    // Cantidad maxima de caracteres permitidos.
    private const int CODIGO_LOGISTICO_LIMITE_CARACTERES = 8;

    // Cuadro donde introduces la Denominacion.
    private const int DENOMINACION_VALOR_X = 225;
    private const int DENOMINACION_VALOR_Y = CODIGO_LOGISTICO_DENOMINACION_LOGO_Y + 5;
    private const int DENOMINACION_VALOR_W = 430;
    private const int DENOMINACION_VALOR_H = 24;
    private const int DENOMINACION_VALOR_TAM = 12;
    private static readonly FontStyle DENOMINACION_VALOR_ESTILO = FontStyle.Regular;
    private static readonly HorizontalAlignment DENOMINACION_VALOR_ALINEACION = HorizontalAlignment.Left;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string DENOMINACION_GUIA_TEXTO = "Denominacion";
    private const int DENOMINACION_GUIA_TAM = 11;

    // Cantidad maxima de caracteres permitidos.
    private const int DENOMINACION_LIMITE_CARACTERES = 70;

    // Logo dentro del ticket.
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W controla el ancho. H controla el alto.
    private static readonly bool LOGO_MOSTRAR = true;
    private const string LOGO_ARCHIVO = "logo.png";
    private const int LOGO_X = 680;
    private const int LOGO_Y = CODIGO_LOGISTICO_DENOMINACION_LOGO_Y-5;
    private const int LOGO_W = 170;
    private const int LOGO_H = 50;

    private static readonly UiText CODIGO_LOGISTICO_TEXTO = new UiText(
        CODIGO_LOGISTICO_LABEL_TEXTO,
        CODIGO_LOGISTICO_LABEL_X,
        CODIGO_LOGISTICO_LABEL_Y,
        CODIGO_LOGISTICO_LABEL_TAM,
        CODIGO_LOGISTICO_LABEL_ESTILO
    );

    private static readonly UiBox CODIGO_LOGISTICO_VALOR = new UiBox(
        CODIGO_LOGISTICO_VALOR_X,
        CODIGO_LOGISTICO_VALOR_Y,
        CODIGO_LOGISTICO_VALOR_W,
        CODIGO_LOGISTICO_VALOR_H,
        CODIGO_LOGISTICO_VALOR_TAM,
        CODIGO_LOGISTICO_VALOR_ESTILO,
        CODIGO_LOGISTICO_VALOR_ALINEACION
    );

    private static readonly UiBox DESCRIPCION_VALOR = new UiBox(
        DENOMINACION_VALOR_X,
        DENOMINACION_VALOR_Y,
        DENOMINACION_VALOR_W,
        DENOMINACION_VALOR_H,
        DENOMINACION_VALOR_TAM,
        DENOMINACION_VALOR_ESTILO,
        DENOMINACION_VALOR_ALINEACION
    );

    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // PROVEEDOR, PEDIDO, EXP
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui esta TODO lo de Proveedor, Pedido y Exp para controlarlo desde un sitio.
    //
    // LABEL = texto fijo que ves a la izquierda del cuadro.
    // VALOR = cuadro donde introduces el dato.
    //
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto. TAM es tamano de letra.
    // ESTILO puede ser FontStyle.Regular o FontStyle.Bold.

    private const int PROVEEDOR_PEDIDO_EXPEDICION_Y = 290;

    // Texto del label "Proveed.".
    private const string PROVEEDOR_LABEL_TEXTO = "Proveed.";
    private const int PROVEEDOR_LABEL_X = 50;
    private const int PROVEEDOR_LABEL_Y = PROVEEDOR_PEDIDO_EXPEDICION_Y;
    private const int PROVEEDOR_LABEL_TAM = TAM_ESTANDAR_1;
    private static readonly FontStyle PROVEEDOR_LABEL_ESTILO = FontStyle.Regular;

    // Cuadro donde introduces Proveedor.
    private const int PROVEEDOR_VALOR_X = 145;
    private const int PROVEEDOR_VALOR_Y = PROVEEDOR_PEDIDO_EXPEDICION_Y-6;
    private const int PROVEEDOR_VALOR_W = 140;
    private const int PROVEEDOR_VALOR_H = ALTURA_DE_CUADRO_STANDAR_Y;
    private const int PROVEEDOR_VALOR_TAM = 15;
    private static readonly FontStyle PROVEEDOR_VALOR_ESTILO = FontStyle.Bold;
    private static readonly HorizontalAlignment PROVEEDOR_VALOR_ALINEACION = HorizontalAlignment.Left;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string PROVEEDOR_GUIA_TEXTO = "Proveedor";
    private const int PROVEEDOR_GUIA_TAM = 11;

    // Cantidad exacta de numeros permitidos.
    private const int PROVEEDOR_LIMITE_CARACTERES = 10;

    // Texto del label "Ped.".
    private const string PEDIDO_LABEL_TEXTO = "Ped.";
    private const int PEDIDO_LABEL_X = 360;
    private const int PEDIDO_LABEL_Y = PROVEEDOR_PEDIDO_EXPEDICION_Y;
    private const int PEDIDO_LABEL_TAM = TAM_ESTANDAR_1;
    private static readonly FontStyle PEDIDO_LABEL_ESTILO = FontStyle.Regular;

    // Cuadro donde introduces Pedido.
    private const int PEDIDO_VALOR_X = 420;
    private const int PEDIDO_VALOR_Y = PROVEEDOR_PEDIDO_EXPEDICION_Y-6;
    private const int PEDIDO_VALOR_W = 140;
    private const int PEDIDO_VALOR_H = ALTURA_DE_CUADRO_STANDAR_Y;
    private const int PEDIDO_VALOR_TAM = 15;
    private static readonly FontStyle PEDIDO_VALOR_ESTILO = FontStyle.Bold;
    private static readonly HorizontalAlignment PEDIDO_VALOR_ALINEACION = HorizontalAlignment.Left;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string PEDIDO_GUIA_TEXTO = "Pedido";
    private const int PEDIDO_GUIA_TAM = 11;

    // Cantidad exacta de numeros permitidos.
    private const int PEDIDO_LIMITE_CARACTERES = 10;

    // Texto del label "Exp.".
    private const string EXP_LABEL_TEXTO = "Exp.";
    private const int EXP_LABEL_X = 710;
    private const int EXP_LABEL_Y = PROVEEDOR_PEDIDO_EXPEDICION_Y;
    private const int EXP_LABEL_TAM = TAM_ESTANDAR_1;
    private static readonly FontStyle EXP_LABEL_ESTILO = FontStyle.Regular;

    // Cuadro donde introduces Exp.
    private const int EXP_VALOR_X = 765;
    private const int EXP_VALOR_Y = PROVEEDOR_PEDIDO_EXPEDICION_Y-6;
    private const int EXP_VALOR_W = 70;
    private const int EXP_VALOR_H = ALTURA_DE_CUADRO_STANDAR_Y;
    private const int EXP_VALOR_TAM = 15;
    private static readonly FontStyle EXP_VALOR_ESTILO = FontStyle.Bold;
    private static readonly HorizontalAlignment EXP_VALOR_ALINEACION = HorizontalAlignment.Left;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string EXP_GUIA_TEXTO = "__ / __";
    private const int EXP_GUIA_TAM = 11;

    // Cantidad exacta de numeros permitidos.
    private const int EXP_LIMITE_CARACTERES = 4;



    private static readonly UiText PROVEEDOR_TEXTO = new UiText(
        PROVEEDOR_LABEL_TEXTO,
        PROVEEDOR_LABEL_X,
        PROVEEDOR_LABEL_Y,
        PROVEEDOR_LABEL_TAM,
        PROVEEDOR_LABEL_ESTILO
    );

    private static readonly UiBox PROVEEDOR_VALOR = new UiBox(
        PROVEEDOR_VALOR_X,
        PROVEEDOR_VALOR_Y,
        PROVEEDOR_VALOR_W,
        PROVEEDOR_VALOR_H,
        PROVEEDOR_VALOR_TAM,
        PROVEEDOR_VALOR_ESTILO,
        PROVEEDOR_VALOR_ALINEACION
    );

    private static readonly UiText PEDIDO_TEXTO = new UiText(
        PEDIDO_LABEL_TEXTO,
        PEDIDO_LABEL_X,
        PEDIDO_LABEL_Y,
        PEDIDO_LABEL_TAM,
        PEDIDO_LABEL_ESTILO
    );

    private static readonly UiBox PEDIDO_VALOR = new UiBox(
        PEDIDO_VALOR_X,
        PEDIDO_VALOR_Y,
        PEDIDO_VALOR_W,
        PEDIDO_VALOR_H,
        PEDIDO_VALOR_TAM,
        PEDIDO_VALOR_ESTILO,
        PEDIDO_VALOR_ALINEACION
    );

    private static readonly UiText EXPEDICION_TEXTO = new UiText(
        EXP_LABEL_TEXTO,
        EXP_LABEL_X,
        EXP_LABEL_Y,
        EXP_LABEL_TAM,
        EXP_LABEL_ESTILO
    );

    private static readonly UiBox EXPEDICION_VALOR = new UiBox(
        EXP_VALOR_X,
        EXP_VALOR_Y,
        EXP_VALOR_W,
        EXP_VALOR_H,
        EXP_VALOR_TAM,
        EXP_VALOR_ESTILO,
        EXP_VALOR_ALINEACION
    );





    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // LINEA NEGRA 2
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui controlas la segunda linea negra horizontal.
    // Esta es la linea que queda debajo de Proveedor, Pedido y Exp.
    //
    // X mueve izquierda/derecha.
    // Y controla la altura: numero mayor = mas abajo, numero menor = mas arriba.
    // W controla el largo de la linea.
    // H controla el grosor de la linea.

    private const int LINEA_2_X = 20;
    private const int LINEA_2_Y = 335;
    private const int LINEA_2_W = 850;
    private const int LINEA_2_H = 1;



    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // CODIGO DE BARRAS PRINCIPAL Y VALOR NUMERICO
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    private const int CODIGO_BARRAS_VALOR_Y = 355;

    // Aqui controlas el codigo de barras inferior y el numero que aparece debajo.
    //
    // BARRAS = dibujo de barras.
    // VALOR = numero completo que se imprime debajo.
    //
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W controla el ancho del espacio. H controla el alto del espacio.
    // TAM es el tamano de letra del valor numerico.

    // true = centra el bloque completo dentro de la etiqueta usando su W.
    // false = usa exactamente la X que pongas aqui abajo.
    private static readonly bool CODIGO_BARRAS_PRINCIPAL_CENTRAR_BLOQUE = true;

    // true = centra las barras dentro de su propio espacio W.
    // false = dibuja las barras desde el borde izquierdo del espacio.
    private static readonly bool CODIGO_BARRAS_PRINCIPAL_CENTRAR_BARRAS = true;

    // Espacio donde se dibuja el codigo de barras.
    private const int CODIGO_BARRAS_PRINCIPAL_BARRAS_X = 28;
    private const int CODIGO_BARRAS_PRINCIPAL_BARRAS_Y = CODIGO_BARRAS_VALOR_Y;
    private const int CODIGO_BARRAS_PRINCIPAL_BARRAS_W = 800;
    private const int CODIGO_BARRAS_PRINCIPAL_BARRAS_H = 42;

    // Texto numerico debajo del codigo de barras.
    private const int CODIGO_BARRAS_PRINCIPAL_VALOR_X = 28;
    private const int CODIGO_BARRAS_PRINCIPAL_VALOR_Y = CODIGO_BARRAS_VALOR_Y+45;
    private const int CODIGO_BARRAS_PRINCIPAL_VALOR_W = 850;
    private const int CODIGO_BARRAS_PRINCIPAL_VALOR_H = 32;
    private const int CODIGO_BARRAS_PRINCIPAL_VALOR_TAM = 18;
    private const string CODIGO_BARRAS_PRINCIPAL_VALOR_DEFECTO = "0";
    private static readonly FontStyle CODIGO_BARRAS_PRINCIPAL_VALOR_ESTILO = FontStyle.Bold;
    private static readonly HorizontalAlignment CODIGO_BARRAS_PRINCIPAL_VALOR_ALINEACION = HorizontalAlignment.Center;

    private static readonly UiBox CODIGO_BARRAS_DIBUJO = new UiBox(
        CODIGO_BARRAS_PRINCIPAL_BARRAS_X,
        CODIGO_BARRAS_PRINCIPAL_BARRAS_Y,
        CODIGO_BARRAS_PRINCIPAL_BARRAS_W,
        CODIGO_BARRAS_PRINCIPAL_BARRAS_H,
        1,
        FontStyle.Regular
    );

    private static readonly UiBox CODIGO_BARRAS_VALOR = new UiBox(
        CODIGO_BARRAS_PRINCIPAL_VALOR_X,
        CODIGO_BARRAS_PRINCIPAL_VALOR_Y,
        CODIGO_BARRAS_PRINCIPAL_VALOR_W,
        CODIGO_BARRAS_PRINCIPAL_VALOR_H,
        CODIGO_BARRAS_PRINCIPAL_VALOR_TAM,
        CODIGO_BARRAS_PRINCIPAL_VALOR_ESTILO,
        CODIGO_BARRAS_PRINCIPAL_VALOR_ALINEACION
    );





    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // CANTIDAD
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui controlas TODO lo referente a Cantidad.
    //
    // LABEL = texto fijo "Cantidad".
    // VALOR = cuadro donde se escribe la cantidad.
    // GUIA = frase que aparece dentro del cuadro cuando esta vacio.
    //
    // X mueve izquierda/derecha.
    // Y mueve arriba/abajo.
    // W controla el ancho del cuadro.
    // H controla el alto del cuadro.
    // TAM controla el tamano de letra.
    private const int CANTIDAD_LABEL_VALOR_X = 20;
    private const int CANTIDAD_LABEL_VALOR_Y = 520;



    private const string CANTIDAD_DEFECTO = "000001";

    // Texto del label "Cantidad".
    private const string CANTIDAD_LABEL_TEXTO = "Cantidad";
    private const int CANTIDAD_LABEL_X = CANTIDAD_LABEL_VALOR_X;
    private const int CANTIDAD_LABEL_Y = CANTIDAD_LABEL_VALOR_Y-3;
    private const int CANTIDAD_LABEL_TAM = TAM_ESTANDAR_1;
    private static readonly FontStyle CANTIDAD_LABEL_ESTILO = FontStyle.Regular;

    // Cuadro donde introduces Cantidad.
    private const int CANTIDAD_VALOR_X = CANTIDAD_LABEL_VALOR_X +90;
    private const int CANTIDAD_VALOR_Y = CANTIDAD_LABEL_VALOR_Y-6;
    private const int CANTIDAD_VALOR_W = 110;
    private const int CANTIDAD_VALOR_H = ALTURA_DE_CUADRO_STANDAR_Y;
    private const int CANTIDAD_VALOR_TAM = TAM_ESTANDAR_2;
    private static readonly FontStyle CANTIDAD_VALOR_ESTILO = FontStyle.Bold;
    private static readonly HorizontalAlignment CANTIDAD_VALOR_ALINEACION = HorizontalAlignment.Left;

    // Texto guia dentro del cuadro cuando esta vacio.
    private const string CANTIDAD_GUIA_TEXTO = "Cantidad";
    private const int CANTIDAD_GUIA_TAM = 11;

    // Cantidad exacta de numeros permitidos.
    private const int CANTIDAD_LIMITE_CARACTERES = 6;

    private static readonly UiText CANTIDAD_TEXTO = new UiText(
        CANTIDAD_LABEL_TEXTO,
        CANTIDAD_LABEL_X,
        CANTIDAD_LABEL_Y,
        CANTIDAD_LABEL_TAM,
        CANTIDAD_LABEL_ESTILO
    );

    private static readonly UiBox CANTIDAD_VALOR = new UiBox(
        CANTIDAD_VALOR_X,
        CANTIDAD_VALOR_Y,
        CANTIDAD_VALOR_W,
        CANTIDAD_VALOR_H,
        CANTIDAD_VALOR_TAM,
        CANTIDAD_VALOR_ESTILO,
        CANTIDAD_VALOR_ALINEACION
    );



    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // Boton y lista Proveedor
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui controlas el label "Proveedor:" y la lista desplegable
    // donde eliges el proveedor.
    //
    // X mueve izquierda/derecha.
    // Y_AJUSTE mueve arriba/abajo tomando como base BOTONES_Y.
    // W es ancho. H es alto.
    // DROPDOWN_W controla el ancho de la lista cuando se despliega.
    private const int ELEGIR_PROVEEDOR_LABEL_VALOR_X = 250;
    private const int ELEGIR_PROVEEDOR_LABEL_VALOR_Y = 70;




    private const string PROVEEDOR_LISTA_LABEL_TEXTO = "Elegir Proveedor:";
    private const int PROVEEDOR_LISTA_LABEL_X = ELEGIR_PROVEEDOR_LABEL_VALOR_X;
    private const int PROVEEDOR_LISTA_LABEL_Y_AJUSTE = (-ELEGIR_PROVEEDOR_LABEL_VALOR_Y);
    private const int PROVEEDOR_LISTA_LABEL_W = 90;
    private const int PROVEEDOR_LISTA_LABEL_H = 20;

    private const int PROVEEDOR_LISTA_X = ELEGIR_PROVEEDOR_LABEL_VALOR_X+95;
    private const int PROVEEDOR_LISTA_Y_AJUSTE = (-ELEGIR_PROVEEDOR_LABEL_VALOR_Y) -4;
    private const int PROVEEDOR_LISTA_W = 360;
    private const int PROVEEDOR_LISTA_H = 24;
    private const int PROVEEDOR_LISTA_DROPDOWN_W = PROVEEDOR_LISTA_W;




    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // Generar PDF
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui controlas el boton "Generar PDF".

    private const string BOTON_GENERAR_TEXTO = "Generar PDF";
    private const int BOTON_GENERAR_X = 800;
    private const int BOTON_GENERAR_Y = 515;
    private const int BOTON_GENERAR_W = 115;
    private const int BOTON_GENERAR_H = 34;
    private const int BOTON_GENERAR_TAM = 9;
    private static readonly FontStyle BOTON_GENERAR_ESTILO = FontStyle.Bold;
    private static readonly Color BOTON_GENERAR_FONDO = Color.FromArgb(0, 119, 204);
    private static readonly Color BOTON_GENERAR_FONDO_PULSADO = Color.FromArgb(0, 90, 170);
    private static readonly Color BOTON_GENERAR_BORDE = Color.FromArgb(0, 82, 153);
    private static readonly Color BOTON_GENERAR_TEXTO_COLOR = Color.White;
    private const int BOTON_GENERAR_BORDE_GROSOR = 3;



    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // Limpiar
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui controlas el boton "Limpiar".

    private const string BOTON_LIMPIAR_TEXTO = "Limpiar";
    private const int BOTON_LIMPIAR_X = 800;
    private const int BOTON_LIMPIAR_Y = BOTON_GENERAR_Y + BOTON_GENERAR_H + 8;
    private const int BOTON_LIMPIAR_W = 80;
    private const int BOTON_LIMPIAR_H = 34;




    // *********************************************************************
    // *********************************************************************
    // *********************************************************************
    // Seleccionar Excel
    // *********************************************************************
    // *********************************************************************
    // *********************************************************************

    // Aqui controlas el boton "Seleccionar Excel" y el cuadro
    // que muestra el nombre del archivo seleccionado.
    private const int BOTON_EXCEL_LABEL_X = 70;
    private const int BOTON_EXCEL_LABEL_Y = 570;


    private const string BOTON_EXCEL_TEXTO = "Seleccionar Excel";
    private const int BOTON_EXCEL_X = BOTON_EXCEL_LABEL_X;
    private const int BOTON_EXCEL_Y = BOTON_EXCEL_LABEL_Y;
    private const int BOTON_EXCEL_W = 145;
    private const int BOTON_EXCEL_H = 34;

    private const int EXCEL_ARCHIVO_X = BOTON_EXCEL_LABEL_X +160;
    private const int EXCEL_ARCHIVO_Y = BOTON_EXCEL_LABEL_Y+7;
    private const int EXCEL_ARCHIVO_W = 400;
    private const int EXCEL_ARCHIVO_H = PROVEEDOR_LISTA_H;

    // Resumen que aparece despues de validar el Excel seleccionado.
    // Cada equipo se imprime siempre dos veces: original + una copia.
    private const int COPIAS_POR_EQUIPO = 2;
    private const int RESUMEN_IMPRESION_X = 70;
    private const int RESUMEN_IMPRESION_Y = 615;
    private const int RESUMEN_IMPRESION_W = 700;
    private const int RESUMEN_IMPRESION_H = 64;
    private const int RESUMEN_TITULO_X = 12;
    private const int RESUMEN_TITULO_Y = 5;
    private const int RESUMEN_TITULO_W = 674;
    private const int RESUMEN_TITULO_H = 27;
    private const int RESUMEN_DETALLE_X = 12;
    private const int RESUMEN_DETALLE_Y = 33;
    private const int RESUMEN_DETALLE_W = 674;
    private const int RESUMEN_DETALLE_H = 22;
    private static readonly Color RESUMEN_FONDO = Color.FromArgb(228, 240, 250);
    private static readonly Color RESUMEN_BORDE = Color.FromArgb(0, 119, 204);
    private static readonly Color RESUMEN_TITULO_COLOR = Color.FromArgb(0, 82, 153);
    private static readonly Color RESUMEN_DETALLE_COLOR = Color.FromArgb(40, 40, 40);















    // Aqui controlas todos los botones y controles de abajo.
    //
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto.

    private const int BOTONES_Y = 590;
    private const int BOTONES_H = 34;

    private const int ESTADO_X = 20;
    private const int ESTADO_Y = 707;
    private const int ESTADO_W = 800;
    private const int ESTADO_H = 26;
















    // -----------------------------------------------------
    // CODIGOS DE BARRAS SUPERIORES - dentro del ticket.
    // DIBUJO controla las barras. VALOR indica donde queda el
    // cuadro editable relacionado, debajo de esas barras.
    // -----------------------------------------------------
    // =====================================================
    // CODIGO INTERNO
    // =====================================================

    private readonly string baseDir;
    private readonly string enginePath;
    private readonly Dictionary<string, TextBox> fields = new Dictionary<string, TextBox>();
    private readonly Dictionary<string, Label> guideLabels = new Dictionary<string, Label>();
    private readonly Panel barcodePanel = new Panel();
    private readonly Dictionary<string, Panel> topBarcodePanels = new Dictionary<string, Panel>();
    private readonly Dictionary<string, Label> topBarcodeTexts = new Dictionary<string, Label>();
    private readonly Panel contentPanel = new Panel();
    private readonly Label barcodeText = new Label();
    private readonly Label status = new Label();
    private readonly ComboBox providerCombo = new ComboBox();
    private readonly Label equiposExcelBox = new Label();
    private readonly Panel printSummaryPanel = new Panel();
    private readonly Label printSummaryTitle = new Label();
    private readonly Label printSummaryDetail = new Label();
    private readonly ToolTip toolTip = new ToolTip();
    private Label versionLabelControl;
    private Image logoImage;
    private Button initialFocusButton;
    private string equiposExcelPath = "";
    private int copiesPerLabel = COPIAS_POR_EQUIPO;
    private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

    private class ProviderItem
    {
        public string Name;
        public string Code;

        public override string ToString()
        {
            return Code + "  |  " + Name;
        }
    }

    private readonly string[] fieldNames = new string[] {
        "referencia",
        "codigo_logistico",
        "version",
        "num_serie",
        "descripcion",
        "proveedor",
        "pedido",
        "cantidad",
        "expedicion"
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
        baseDir = Path.GetDirectoryName(Application.ExecutablePath);
        if (string.IsNullOrWhiteSpace(baseDir))
        {
            baseDir = AppDomain.CurrentDomain.BaseDirectory;
        }
        enginePath = ResolveEnginePath(baseDir);

        Text = TITULO_BARRA_VENTANA;
        ShowIcon = MOSTRAR_ICONO_BARRA_VENTANA;
        LoadWindowIcon();
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(VENTANA_W, VENTANA_H);
        MinimumSize = new Size(VENTANA_MIN_W, VENTANA_MIN_H);
        AutoScroll = false;
        BackColor = Color.FromArgb(242, 242, 242);

        Resize += delegate { CenterContentPanel(); };
        BuildUi();
        LoadDefaultsFromEngine();
        LoadProvidersFromEngine();
        Shown += delegate { MoveInitialFocus(); };
    }

    private string ResolveEnginePath(string appDir)
    {
        string[] candidates = new string[] {
            Path.Combine(appDir, "Etiquetas2x6_motor.exe"),
            Path.Combine(Directory.GetCurrentDirectory(), "Etiquetas2x6_motor.exe"),
            Path.Combine(Directory.GetParent(appDir) != null ? Directory.GetParent(appDir).FullName : appDir, "ejecutables", "Etiquetas2x6_motor.exe")
        };

        foreach (string candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return candidates[0];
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
        label.BorderStyle = MOSTRAR_MARCO_EXTERIOR_VENTANA ? BorderStyle.FixedSingle : BorderStyle.None;
        label.Location = new Point(ETIQUETA_X, ETIQUETA_Y);
        label.Size = new Size(ETIQUETA_W, ETIQUETA_H);
        contentPanel.Controls.Add(label);

        AddLabel(label, REFERENCIA_TEXTO);
        AddField(label, "referencia", REFERENCIA_VALOR);
        versionLabelControl = AddLabel(label, VERSION_TEXTO);
        AddField(label, "version", VERSION_VALOR);
        AddLabel(label, NUM_SERIE_TEXTO);
        AddField(label, "num_serie", NUM_SERIE_VALOR);
        AddTopBarcode(label, "referencia", BARRAS_REFERENCIA_DIBUJO, REFERENCIA_VALOR);
        AddTopBarcode(label, "version", BARRAS_VERSION_DIBUJO, VERSION_VALOR);
        AddTopBarcode(label, "num_serie", BARRAS_NUM_SERIE_DIBUJO, NUM_SERIE_VALOR);

        AddLabel(label, CODIGO_LOGISTICO_TEXTO);
        AddField(label, "codigo_logistico", CODIGO_LOGISTICO_VALOR);
        AddField(label, "descripcion", DESCRIPCION_VALOR);
        AddLabel(label, PROVEEDOR_TEXTO);
        AddField(label, "proveedor", PROVEEDOR_VALOR);
        AddLabel(label, PEDIDO_TEXTO);
        AddField(label, "pedido", PEDIDO_VALOR);
        AddLabel(label, EXPEDICION_TEXTO);
        AddField(label, "expedicion", EXPEDICION_VALOR);
        AddLogo(label);

        AddLine(label, LINEA_1_X, LINEA_1_Y, LINEA_1_W, LINEA_1_H, MOSTRAR_LINEA_SUPERIOR_CANTIDADES_VENTANA);
        AddLine(label, LINEA_2_X, LINEA_2_Y, LINEA_2_W, LINEA_2_H, MOSTRAR_LINEA_SUPERIOR_CODIGO_BARRAS_VENTANA);
        AddBarcode(label);

        AddLabel(contentPanel, CANTIDAD_TEXTO, contentPanel.BackColor);
        AddField(contentPanel, "cantidad", CANTIDAD_VALOR);
        AddActionControls();
        SetDefaultZeroFields();
    }

    private void LoadWindowIcon()
    {
        string iconPath = Path.Combine(baseDir, ICONO_BARRA_VENTANA);
        if (MOSTRAR_ICONO_BARRA_VENTANA && File.Exists(iconPath))
        {
            try
            {
                Icon = new Icon(iconPath);
            }
            catch
            {
                ShowIcon = false;
            }
        }
    }

    private void AddMainTitle()
    {
        Label title = new Label();
        title.Text = TITULO_TEXTO;
        title.Font = new Font("Arial", TAM_TITULO, FontStyle.Bold);
        title.Location = new Point(TITULO_X, TITULO_Y);
        title.Size = new Size(TITULO_W, TITULO_H);
        title.TextAlign = ContentAlignment.MiddleCenter;
        contentPanel.Controls.Add(title);
    }

    private void AddLogo(Control parent)
    {
        if (!LOGO_MOSTRAR)
        {
            return;
        }

        string logoPath = Path.Combine(baseDir, LOGO_ARCHIVO);
        if (!File.Exists(logoPath))
        {
            return;
        }

        try
        {
            using (FileStream stream = new FileStream(logoPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (Image loaded = Image.FromStream(stream))
                {
                    logoImage = new Bitmap(loaded);
                }
            }
            parent.Paint += DrawLogo;
            parent.Invalidate();
        }
        catch
        {
        }
    }

    private void DrawLogo(object sender, PaintEventArgs e)
    {
        if (logoImage == null)
        {
            return;
        }

        e.Graphics.DrawImage(logoImage, new Rectangle(LOGO_X, LOGO_Y, LOGO_W, LOGO_H));
    }

    private void AddBarcode(Control parent)
    {
        barcodePanel.BackColor = Color.White;
        barcodePanel.Location = BarcodeLocation(parent, CODIGO_BARRAS_DIBUJO);
        barcodePanel.Size = CODIGO_BARRAS_DIBUJO.Size;
        barcodePanel.Paint += DrawBarcodePreview;
        parent.Controls.Add(barcodePanel);

        barcodeText.BackColor = Color.White;
        barcodeText.Font = new Font("Arial", CODIGO_BARRAS_VALOR.FontSize, CODIGO_BARRAS_VALOR.FontStyle);
        barcodeText.TextAlign = ContentAlignment.MiddleCenter;
        barcodeText.Location = BarcodeLocation(parent, CODIGO_BARRAS_VALOR);
        barcodeText.Size = CODIGO_BARRAS_VALOR.Size;
        parent.Controls.Add(barcodeText);
    }

    private void AddTopBarcode(Control parent, string fieldName, UiBox bars, UiBox text)
    {
        Panel panel = new Panel();
        panel.BackColor = Color.White;
        panel.Location = bars.Location;
        panel.Size = bars.Size;
        panel.Tag = fieldName;
        panel.Paint += DrawTopBarcodePreview;
        parent.Controls.Add(panel);
        topBarcodePanels[fieldName] = panel;

        // El valor de referencia/version/numero de serie se escribe en su TextBox.
        // Por eso no se dibuja aqui una etiqueta fija debajo del codigo de barras.
    }

    private Point BarcodeLocation(Control parent, UiBox item)
    {
        if (!CODIGO_BARRAS_PRINCIPAL_CENTRAR_BLOQUE)
        {
            return item.Location;
        }

        int x = Math.Max(0, (parent.Width - item.Size.Width) / 2);
        return new Point(x, item.Location.Y);
    }

    private void AddActionControls()
    {
        Button generate = AddButton(BOTON_GENERAR_TEXTO, BOTON_GENERAR_X, BOTON_GENERAR_Y, BOTON_GENERAR_W, BOTON_GENERAR_H);
        StyleGenerateButton(generate);
        initialFocusButton = generate;
        generate.Click += delegate { GeneratePdf(); };

        Button excel = AddButton(BOTON_EXCEL_TEXTO, BOTON_EXCEL_X, BOTON_EXCEL_Y, BOTON_EXCEL_W, BOTON_EXCEL_H);
        excel.Click += delegate { SelectEquiposExcel(); };

        Label providerLabel = new Label();
        providerLabel.Text = PROVEEDOR_LISTA_LABEL_TEXTO;
        providerLabel.Location = new Point(PROVEEDOR_LISTA_LABEL_X, BOTONES_Y + PROVEEDOR_LISTA_LABEL_Y_AJUSTE);
        providerLabel.Size = new Size(PROVEEDOR_LISTA_LABEL_W, PROVEEDOR_LISTA_LABEL_H);
        contentPanel.Controls.Add(providerLabel);

        providerCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        providerCombo.Location = new Point(PROVEEDOR_LISTA_X, BOTONES_Y + PROVEEDOR_LISTA_Y_AJUSTE);
        providerCombo.Size = new Size(PROVEEDOR_LISTA_W, PROVEEDOR_LISTA_H);
        providerCombo.DropDownWidth = PROVEEDOR_LISTA_DROPDOWN_W;
        providerCombo.SelectedIndexChanged += delegate { ApplySelectedProvider(); };
        contentPanel.Controls.Add(providerCombo);

        equiposExcelBox.AutoEllipsis = true;
        equiposExcelBox.BorderStyle = BorderStyle.Fixed3D;
        equiposExcelBox.BackColor = SystemColors.Control;
        equiposExcelBox.Cursor = Cursors.Default;
        equiposExcelBox.TextAlign = ContentAlignment.MiddleLeft;
        equiposExcelBox.Location = new Point(EXCEL_ARCHIVO_X, EXCEL_ARCHIVO_Y);
        equiposExcelBox.Size = new Size(EXCEL_ARCHIVO_W, EXCEL_ARCHIVO_H);
        equiposExcelBox.TextChanged += delegate
        {
            if (string.IsNullOrWhiteSpace(equiposExcelBox.Text))
            {
                HidePrintSummary();
            }
        };
        contentPanel.Controls.Add(equiposExcelBox);

        AddPrintSummary();

        Button clear = AddButton(BOTON_LIMPIAR_TEXTO, BOTON_LIMPIAR_X, BOTON_LIMPIAR_Y, BOTON_LIMPIAR_W, BOTON_LIMPIAR_H);
        clear.Click += delegate
        {
            ClearFieldsAndShowGuides();
            status.Text = "Campos limpios";
        };

        status.Text = "Listo";
        status.Location = new Point(ESTADO_X, ESTADO_Y);
        status.Size = new Size(ESTADO_W, ESTADO_H);
        contentPanel.Controls.Add(status);
    }

    private void AddPrintSummary()
    {
        printSummaryPanel.Location = new Point(RESUMEN_IMPRESION_X, RESUMEN_IMPRESION_Y);
        printSummaryPanel.Size = new Size(RESUMEN_IMPRESION_W, RESUMEN_IMPRESION_H);
        printSummaryPanel.BackColor = RESUMEN_FONDO;
        printSummaryPanel.BorderStyle = BorderStyle.FixedSingle;
        printSummaryPanel.Visible = false;

        printSummaryTitle.Location = new Point(RESUMEN_TITULO_X, RESUMEN_TITULO_Y);
        printSummaryTitle.Size = new Size(RESUMEN_TITULO_W, RESUMEN_TITULO_H);
        printSummaryTitle.BackColor = Color.Transparent;
        printSummaryTitle.ForeColor = RESUMEN_TITULO_COLOR;
        printSummaryTitle.Font = new Font("Arial", 14, FontStyle.Bold);
        printSummaryTitle.TextAlign = ContentAlignment.MiddleLeft;

        printSummaryDetail.Location = new Point(RESUMEN_DETALLE_X, RESUMEN_DETALLE_Y);
        printSummaryDetail.Size = new Size(RESUMEN_DETALLE_W, RESUMEN_DETALLE_H);
        printSummaryDetail.BackColor = Color.Transparent;
        printSummaryDetail.ForeColor = RESUMEN_DETALLE_COLOR;
        printSummaryDetail.Font = new Font("Arial", 10, FontStyle.Regular);
        printSummaryDetail.TextAlign = ContentAlignment.MiddleLeft;

        printSummaryPanel.Controls.Add(printSummaryTitle);
        printSummaryPanel.Controls.Add(printSummaryDetail);
        contentPanel.Controls.Add(printSummaryPanel);
    }

    private void SetCopiesPerLabel(int value)
    {
        copiesPerLabel = COPIAS_POR_EQUIPO;
    }

    private void ShowPrintSummary(int equipmentCount)
    {
        int totalLabels = equipmentCount * COPIAS_POR_EQUIPO;
        string equipmentText = equipmentCount == 1 ? "equipo encontrado" : "equipos encontrados";
        string labelText = totalLabels == 1 ? "ETIQUETA" : "ETIQUETAS";

        printSummaryTitle.Text = "SE IMPRIMIRÁN " + totalLabels + " " + labelText;
        printSummaryDetail.Text = equipmentCount + " " + equipmentText
            + " | Cada equipo se imprimirá 2 veces (original + 1 copia)";
        printSummaryPanel.Visible = true;
        printSummaryPanel.BringToFront();
    }

    private void HidePrintSummary()
    {
        printSummaryTitle.Text = "";
        printSummaryDetail.Text = "";
        printSummaryPanel.Visible = false;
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

    private Button AddButton(string text, int x, int y, int width)
    {
        return AddButton(text, x, y, width, BOTONES_H);
    }

    private Button AddButton(string text, int x, int y, int width, int height)
    {
        Button button = new Button();
        button.Text = text;
        button.Location = new Point(x, y);
        button.Size = new Size(width, height);
        contentPanel.Controls.Add(button);
        return button;
    }

    private void StyleGenerateButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.UseVisualStyleBackColor = false;
        button.BackColor = BOTON_GENERAR_FONDO;
        button.ForeColor = BOTON_GENERAR_TEXTO_COLOR;
        button.Font = new Font("Arial", BOTON_GENERAR_TAM, BOTON_GENERAR_ESTILO);
        button.FlatAppearance.BorderColor = BOTON_GENERAR_BORDE;
        button.FlatAppearance.BorderSize = BOTON_GENERAR_BORDE_GROSOR;
        button.FlatAppearance.MouseDownBackColor = BOTON_GENERAR_FONDO_PULSADO;
        button.FlatAppearance.MouseOverBackColor = BOTON_GENERAR_FONDO;
    }

    private void CenterContentPanel()
    {
        int x = Math.Max(0, (ClientSize.Width - contentPanel.Width) / 2);
        contentPanel.Location = new Point(x, 0);
    }

    private Label AddLabel(Control parent, UiText item)
    {
        return AddLabel(parent, item, Color.White);
    }

    private Label AddLabel(Control parent, UiText item, Color backColor)
    {
        Label label = new Label();
        label.Text = item.Text;
        label.BackColor = backColor;
        label.Font = new Font("Arial", item.FontSize, item.FontStyle);
        label.Location = item.Location;
        label.AutoSize = true;
        parent.Controls.Add(label);
        return label;
    }

    private void AddField(Control parent, string name, UiBox item)
    {
        Panel frame = new Panel();
        frame.BackColor = Color.Black;
        frame.Location = item.Location;
        frame.Size = item.Size;
        parent.Controls.Add(frame);

        TextBox box = new TextBox();
        box.BorderStyle = BorderStyle.None;
        box.BackColor = COLOR_CAMPO_EDITABLE;
        box.ForeColor = Color.Black;
        box.Multiline = false;
        box.AutoSize = false;
        box.WordWrap = false;
        box.Font = new Font("Arial", item.FontSize, item.FontStyle);
        box.TextAlign = item.Align;
        box.Location = new Point(1, 1);
        box.Size = new Size(Math.Max(1, item.Size.Width - 2), Math.Max(1, item.Size.Height - 2));
        if (IsExcelField(name))
        {
            box.ReadOnly = true;
            box.TabStop = false;
            box.BackColor = COLOR_CAMPO_BLOQUEADO;
            box.ShortcutsEnabled = false;
            box.Cursor = Cursors.Default;
            toolTip.SetToolTip(box, MENSAJE_CAMPO_EXCEL);
            toolTip.SetToolTip(frame, MENSAJE_CAMPO_EXCEL);
            box.MouseDown += delegate
            {
                box.SelectionLength = 0;
                BeginInvoke(new Action(delegate
                {
                    box.SelectionLength = 0;
                    if (initialFocusButton != null)
                    {
                        initialFocusButton.Focus();
                    }
                }));
            };
        }
        box.HandleCreated += delegate { CenterTextVertically(box); };
        int maxLength = FieldMaxLength(name);
        if (maxLength > 0)
        {
            box.MaxLength = maxLength;
        }
        box.KeyPress += delegate(object sender, KeyPressEventArgs e) { RestrictFieldKeyPress(name, e); };
        box.KeyDown += delegate(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SelectNextControl(box, true, true, true, true);
            }
        };
        box.TextChanged += delegate
        {
            FormatFieldWhileTyping(name);
            UpdateBarcode();
            UpdateFieldGuide(name);
            CenterTextVertically(box);
        };
        frame.Controls.Add(box);
        CenterTextVertically(box);
        fields[name] = box;

        box.Enter += delegate
        {
            box.BackColor = IsExcelField(name) ? COLOR_CAMPO_BLOQUEADO : COLOR_CAMPO_EDITABLE_ACTIVO;
            if (IsExcelField(name))
            {
                box.SelectionLength = 0;
                if (initialFocusButton != null)
                {
                    initialFocusButton.Focus();
                }
                ShowFieldGuideIfEmpty(name);
                return;
            }
            NormalizeFieldOnEnter(name);
            HideFieldGuide(name);
            CenterTextVertically(box);
        };
        box.Leave += delegate
        {
            box.BackColor = IsExcelField(name) ? COLOR_CAMPO_BLOQUEADO : COLOR_CAMPO_EDITABLE;
            NormalizeFieldOnLeave(name);
            ShowFieldGuideIfEmpty(name);
            CenterTextVertically(box);
        };

        if (!string.IsNullOrWhiteSpace(FieldGuideText(name)))
        {
            AddFieldGuide(parent, name, box, item.Location, item.Size);
        }
    }

    private void CenterTextVertically(TextBox box)
    {
        if (!box.IsHandleCreated)
        {
            return;
        }

        int top = Math.Max(0, (box.ClientSize.Height - box.Font.Height) / 2 + AJUSTE_VERTICAL_TEXTO_CUADROS);
        NativeRect rect = new NativeRect();
        rect.Left = 2;
        rect.Top = top;
        rect.Right = Math.Max(2, box.ClientSize.Width - 2);
        rect.Bottom = box.ClientSize.Height;
        SendMessage(box.Handle, EM_SETRECT, IntPtr.Zero, ref rect);
    }

    private void AddFieldGuide(Control parent, string name, TextBox box, Point fieldLocation, Size fieldSize)
    {
        Label guide = new Label();
        guide.Text = FieldGuideText(name);
        guide.BackColor = IsExcelField(name) ? COLOR_CAMPO_BLOQUEADO : COLOR_CAMPO_EDITABLE;
        guide.ForeColor = COLOR_TEXTO_GUIA;
        guide.Font = new Font("Arial", FieldGuideFontSize(name), FontStyle.Bold);
        guide.TextAlign = ALINEACION_FRASES_GUIA;
        guide.Location = new Point(fieldLocation.X + 1, fieldLocation.Y + 1);
        guide.Size = new Size(Math.Max(1, fieldSize.Width - 2), Math.Max(1, fieldSize.Height - 2));
        guide.Padding = new Padding(0);
        if (IsExcelField(name))
        {
            guide.Cursor = Cursors.Default;
            toolTip.SetToolTip(guide, MENSAJE_CAMPO_EXCEL);
        }
        guide.Click += delegate
        {
            if (IsExcelField(name))
            {
                ShowFieldGuideIfEmpty(name);
                if (initialFocusButton != null)
                {
                    initialFocusButton.Focus();
                }
                return;
            }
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

    private void AddLine(Control parent, int x, int y, int width, int height, bool visible)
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
            data[field] = field == "expedicion" ? OnlyDigits(fields[field].Text) : fields[field].Text.Trim();
        }
        data["equipos_excel"] = equiposExcelPath;
        data["copias_por_etiqueta"] = copiesPerLabel.ToString();

        return data;
    }

    private void SetData(Dictionary<string, object> data)
    {
        if (!data.ContainsKey("referencia") && data.ContainsKey("codigo_logistico"))
        {
            data["referencia"] = data["codigo_logistico"];
        }
        if (!data.ContainsKey("codigo_logistico") && data.ContainsKey("referencia"))
        {
            data["codigo_logistico"] = data["referencia"];
        }
        if (data.ContainsKey("denominacion") && !data.ContainsKey("descripcion"))
        {
            data["descripcion"] = data["denominacion"];
        }
        if (data.ContainsKey("lote") && !data.ContainsKey("expedicion"))
        {
            data["expedicion"] = data["lote"];
        }

        foreach (string field in fieldNames)
        {
            if (data.ContainsKey(field))
            {
                string value = data[field] != null ? data[field].ToString() : "";
                fields[field].Text = field == "expedicion" ? FormatExpedicionText(OnlyDigits(value)) : value;
            }
        }
        if (data.ContainsKey("copias_por_etiqueta") && data["copias_por_etiqueta"] != null)
        {
            int copies;
            if (int.TryParse(data["copias_por_etiqueta"].ToString(), out copies))
            {
                SetCopiesPerLabel(copies);
            }
        }
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private string BarcodeValue()
    {
        Dictionary<string, string> data = CurrentData();
        if (string.IsNullOrWhiteSpace(data["codigo_logistico"])
            || string.IsNullOrWhiteSpace(data["proveedor"])
            || string.IsNullOrWhiteSpace(data["pedido"])
            || string.IsNullOrWhiteSpace(data["cantidad"])
            || string.IsNullOrWhiteSpace(data["expedicion"]))
        {
            return "";
        }

        return data["codigo_logistico"] + data["proveedor"] + data["pedido"] + data["cantidad"] + data["expedicion"];
    }

    private void UpdateBarcode()
    {
        barcodeText.Text = BarcodePreviewValue();
        barcodePanel.Invalidate();
        UpdateTopBarcode("referencia");
        UpdateTopBarcode("version");
        UpdateTopBarcode("num_serie");
    }

    private string BarcodePreviewValue()
    {
        Dictionary<string, string> data = CurrentData();
        string code = data["codigo_logistico"]
            + data["proveedor"]
            + data["pedido"]
            + data["cantidad"]
            + data["expedicion"];

        return string.IsNullOrWhiteSpace(code) ? CODIGO_BARRAS_PRINCIPAL_VALOR_DEFECTO : code;
    }

    private void SetDefaultZeroFields()
    {
        SetZeroIfEmpty("referencia");
        SetZeroIfEmpty("version");
        SetZeroIfEmpty("num_serie");
        SetQuantityDefaultIfEmpty();
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private void SetZeroIfEmpty(string name)
    {
        if (fields.ContainsKey(name) && string.IsNullOrWhiteSpace(fields[name].Text))
        {
            fields[name].Text = VALOR_CEROS_DEFECTO;
        }
    }

    private void SetQuantityDefaultIfEmpty()
    {
        if (fields.ContainsKey("cantidad") && string.IsNullOrWhiteSpace(fields["cantidad"].Text))
        {
            fields["cantidad"].Text = CANTIDAD_DEFECTO;
        }
    }

    private bool IsExcelField(string name)
    {
        return name == "referencia"
            || name == "num_serie"
            || name == "codigo_logistico"
            || name == "descripcion"
            || name == "pedido";
    }

    private void DrawBarcodePreview(object sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);
        string code = BarcodePreviewValue();

        int totalWidth = BarcodePreviewWidth(code);
        int x = CODIGO_BARRAS_PRINCIPAL_CENTRAR_BARRAS ? Math.Max(0, (barcodePanel.Width - totalWidth) / 2) : 0;
        DrawBarcodePattern(e.Graphics, code, x, 0, barcodePanel.Height, barcodePanel.Width);
    }

    private void DrawTopBarcodePreview(object sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White);
        Panel panel = sender as Panel;
        if (panel == null || panel.Tag == null)
        {
            return;
        }

        string fieldName = panel.Tag.ToString();
        string code = fields.ContainsKey(fieldName) ? fields[fieldName].Text.Trim() : "";
        if (string.IsNullOrWhiteSpace(code))
        {
            return;
        }

        int totalWidth = BarcodePreviewWidth(code);
        int x = Math.Max(0, (panel.Width - totalWidth) / 2);
        DrawBarcodePattern(e.Graphics, code, x, 0, panel.Height, panel.Width);
    }

    private void DrawBarcodePattern(Graphics graphics, string code, int x, int y, int height, int maxWidth)
    {
        for (int i = 0; i < code.Length && x < maxWidth; i++)
        {
            int value = (int)code[i];
            int pattern = (value * 7 + i * 13) % 9 + 1;
            int width = pattern % 3 == 0 ? 4 : 2;
            int space = pattern % 2 == 0 ? 1 : 3;
            if (x < maxWidth)
            {
                graphics.FillRectangle(Brushes.Black, x, y, width, height);
            }
            x += width + space;
        }
    }

    private void UpdateTopBarcode(string fieldName)
    {
        string value = fields.ContainsKey(fieldName) ? fields[fieldName].Text.Trim() : "";
        if (topBarcodeTexts.ContainsKey(fieldName))
        {
            topBarcodeTexts[fieldName].Text = value;
        }

        if (topBarcodePanels.ContainsKey(fieldName))
        {
            topBarcodePanels[fieldName].Invalidate();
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
            throw new Exception("No se encontro Etiquetas2x6_motor.exe en la carpeta del programa.");
        }

        ProcessStartInfo info = new ProcessStartInfo();
        info.FileName = enginePath;
        info.Arguments = arguments;
        info.WorkingDirectory = Path.GetDirectoryName(enginePath);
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

    private void LoadDefaultsFromEngine()
    {
        try
        {
            string json = RunEngine("--defaults");
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(json);
            SetData(data);
            status.Text = "";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Etiquetas2x6", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearFieldsAndShowGuides()
    {
        foreach (string field in fieldNames)
        {
            fields[field].Text = "";
        }

        SetDefaultZeroFields();
        equiposExcelPath = "";
        equiposExcelBox.Text = "";
        providerCombo.SelectedIndex = -1;
        SetCopiesPerLabel(1);
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private void SelectEquiposExcel()
    {
        using (OpenFileDialog dialog = new OpenFileDialog())
        {
            dialog.Title = "Seleccionar Excel de equipos Lorcet";
            dialog.Filter = "Excel (*.xlsx)|*.xlsx|Todos los archivos (*.*)|*.*";
            dialog.CheckFileExists = true;

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            try
            {
                string json = RunEngine("--count-equipment \"" + dialog.FileName + "\"");
                Dictionary<string, object> countData = serializer.Deserialize<Dictionary<string, object>>(json);
                if (!countData.ContainsKey("equipos") || countData["equipos"] == null)
                {
                    throw new Exception("No se pudo determinar cuantos equipos contiene el Excel.");
                }

                int equipmentCount = Convert.ToInt32(countData["equipos"]);
                if (equipmentCount < 1)
                {
                    throw new Exception("El Excel no contiene equipos para imprimir.");
                }

                equiposExcelPath = dialog.FileName;
                equiposExcelBox.Text = Path.GetFileName(equiposExcelPath);
                ShowPrintSummary(equipmentCount);
                status.Text = "Excel de equipos seleccionado: " + Path.GetFileName(equiposExcelPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Etiquetas2x6", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void LoadProvidersFromEngine()
    {
        try
        {
            string json = RunEngine("--providers");
            List<Dictionary<string, object>> providers = serializer.Deserialize<List<Dictionary<string, object>>>(json);
            providerCombo.Items.Clear();

            foreach (Dictionary<string, object> provider in providers)
            {
                string name = provider.ContainsKey("proveedor") && provider["proveedor"] != null ? provider["proveedor"].ToString() : "";
                string code = provider.ContainsKey("codigo") && provider["codigo"] != null ? provider["codigo"].ToString() : "";
                if (!string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(code))
                {
                    providerCombo.Items.Add(new ProviderItem { Name = name, Code = code });
                }
            }
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }

    private void ApplySelectedProvider()
    {
        ProviderItem provider = providerCombo.SelectedItem as ProviderItem;
        if (provider == null)
        {
            return;
        }

        fields["proveedor"].Text = provider.Code.PadLeft(PROVEEDOR_LIMITE_CARACTERES, '0');
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private string WriteTempJson()
    {
        NormalizeFieldsBeforeSubmit();
        ValidateAllFields();
        string path = Path.Combine(Path.GetTempPath(), "etiquetas2x6_" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, serializer.Serialize(CurrentData()), Encoding.UTF8);
        return path;
    }

    private void ValidateAllFields()
    {
        RequireSelectedEquiposExcel();
        RequireRequiredBatchFields();
        if (!string.IsNullOrWhiteSpace(fields["referencia"].Text))
        {
            RequireAsciiMax("referencia", "referencia", REFERENCIA_LIMITE_CARACTERES);
        }
        if (!string.IsNullOrWhiteSpace(fields["version"].Text))
        {
            RequireAlphanumericMax("version", "version", VERSION_LIMITE_CARACTERES);
        }
        RequireDigitsExact("proveedor", "proveedor", PROVEEDOR_LIMITE_CARACTERES);
        RequireDigitsExact("cantidad", "cantidad", CANTIDAD_LIMITE_CARACTERES);
        RequireExpedicionValida();
    }

    private void NormalizeFieldsBeforeSubmit()
    {
        PadNumericFields();
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private void NormalizeFieldOnEnter(string name)
    {
    }

    private void NormalizeFieldOnLeave(string name)
    {
        PadNumericField(name);
    }

    private void FormatFieldWhileTyping(string name)
    {
        if (!fields.ContainsKey(name))
        {
            return;
        }

        if (name == "expedicion")
        {
            FormatExpedicionWhileTyping();
        }
    }

    private void FormatExpedicionWhileTyping()
    {
        TextBox box = fields["expedicion"];
        string digits = OnlyDigits(box.Text);
        if (digits.Length > EXP_LIMITE_CARACTERES)
        {
            digits = digits.Substring(0, EXP_LIMITE_CARACTERES);
        }

        string formatted = FormatExpedicionText(digits);
        if (box.Text == formatted)
        {
            return;
        }

        box.Text = formatted;
        box.SelectionStart = box.Text.Length;
    }

    private string FormatExpedicionText(string digits)
    {
        if (digits.Length <= 2)
        {
            return digits;
        }

        return digits.Substring(0, 2) + " / " + digits.Substring(2);
    }

    private void PadNumericFields()
    {
        PadNumericField("proveedor");
        PadNumericField("pedido");
        PadNumericField("cantidad");
    }

    private void PadNumericField(string name)
    {
        if (!fields.ContainsKey(name))
        {
            return;
        }

        int length = 0;
        if (name == "proveedor") length = PROVEEDOR_LIMITE_CARACTERES;
        if (name == "pedido") length = PEDIDO_LIMITE_CARACTERES;
        if (name == "cantidad") length = CANTIDAD_LIMITE_CARACTERES;
        if (length == 0)
        {
            return;
        }

        string value = fields[name].Text.Trim();
        if (value.Length == 0 || !IsDigits(value) || value.Length >= length)
        {
            return;
        }

        fields[name].Text = value.PadLeft(length, '0');
        fields[name].SelectionStart = fields[name].Text.Length;
    }

    private void RestrictFieldKeyPress(string name, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar))
        {
            return;
        }

        if (IsAlphanumericOnlyField(name))
        {
            e.Handled = !IsAsciiLetterOrDigit(e.KeyChar);
            return;
        }

        if (IsDigitsOnlyField(name))
        {
            e.Handled = !char.IsDigit(e.KeyChar);
            return;
        }

    }

    private bool IsAlphanumericOnlyField(string name)
    {
        return name == "version" || name == "num_serie";
    }

    private bool IsDigitsOnlyField(string name)
    {
        return name == "proveedor"
            || name == "pedido"
            || name == "cantidad"
            || name == "codigo_logistico"
            || name == "expedicion";
    }

    private int FieldMaxLength(string name)
    {
        if (name == "referencia") return REFERENCIA_LIMITE_CARACTERES;
        if (name == "codigo_logistico") return CODIGO_LOGISTICO_LIMITE_CARACTERES;
        if (name == "descripcion") return DENOMINACION_LIMITE_CARACTERES;
        if (name == "version") return VERSION_LIMITE_CARACTERES;
        if (name == "num_serie") return NUM_SERIE_LIMITE_CARACTERES;
        if (name == "proveedor") return PROVEEDOR_LIMITE_CARACTERES;
        if (name == "pedido") return PEDIDO_LIMITE_CARACTERES;
        if (name == "cantidad") return CANTIDAD_LIMITE_CARACTERES;
        if (name == "expedicion") return 7;
        return 0;
    }

    private void RequireDigitsExact(string name, string label, int length)
    {
        string value = fields[name].Text.Trim();
        if (!IsDigits(value) || value.Length != length)
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " debe tener exactamente " + length + " numeros.");
        }
    }

    private void RequireExpedicionValida()
    {
        string value = OnlyDigits(fields["expedicion"].Text);
        if (!IsDigits(value) || value.Length != EXP_LIMITE_CARACTERES)
        {
            FocusInvalidField("expedicion");
            throw new Exception("El campo exp debe tener exactamente " + EXP_LIMITE_CARACTERES + " numeros.");
        }

        int semana = int.Parse(value.Substring(0, 2));
        int anio = int.Parse(value.Substring(2, 2));

        if (semana < 1 || semana > 52 || anio < 20 || anio > 99)
        {
            FocusInvalidField("expedicion");
            throw new Exception("El campo exp debe tener los dos primeros numeros entre 01 y 52, y los dos ultimos entre 20 y 99.");
        }
    }

    private void RequireDigitsMax(string name, string label, int maxLength)
    {
        string value = fields[name].Text.Trim();
        if (!IsDigits(value))
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " solo acepta numeros.");
        }

        if (value.Length > maxLength)
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " no puede tener mas de " + maxLength + " numeros.");
        }
    }

    private void RequireRequiredFields()
    {
        List<string> missing = new List<string>();
        string first = "";

        AddMissingField(missing, ref first, "referencia", "referencia");
        AddMissingField(missing, ref first, "codigo_logistico", "codigo lorcet");
        AddMissingField(missing, ref first, "num_serie", "num. serie");
        AddMissingField(missing, ref first, "descripcion", "denominacion");
        AddMissingField(missing, ref first, "proveedor", "proveedor");
        AddMissingField(missing, ref first, "pedido", "pedido");
        AddMissingField(missing, ref first, "cantidad", "cantidad");
        AddMissingField(missing, ref first, "expedicion", "exp");

        ThrowMissingFieldsIfAny(missing, first);
    }

    private void RequireSelectedEquiposExcel()
    {
        if (string.IsNullOrWhiteSpace(equiposExcelPath) || !File.Exists(equiposExcelPath))
        {
            throw new Exception("Falta seleccionar el Excel de equipos Lorcet.");
        }
    }

    private void RequireRequiredBatchFields()
    {
        List<string> missing = new List<string>();
        string first = "";

        AddMissingField(missing, ref first, "proveedor", "proveedor");
        AddMissingField(missing, ref first, "cantidad", "cantidad");
        AddMissingField(missing, ref first, "expedicion", "exp");

        ThrowMissingFieldsIfAny(missing, first);
    }

    private void AddMissingField(List<string> missing, ref string first, string name, string label)
    {
        string value = "";
        if (fields.ContainsKey(name))
        {
            value = name == "expedicion" ? OnlyDigits(fields[name].Text) : fields[name].Text;
        }

        if (!fields.ContainsKey(name) || string.IsNullOrWhiteSpace(value))
        {
            missing.Add(label);
            if (string.IsNullOrWhiteSpace(first))
            {
                first = name;
            }
        }
    }

    private void ThrowMissingFieldsIfAny(List<string> missing, string first)
    {
        if (missing.Count == 0)
        {
            return;
        }

        if (!string.IsNullOrWhiteSpace(first) && fields.ContainsKey(first))
        {
            FocusInvalidField(first);
        }

        throw new Exception("Faltan campos obligatorios: " + string.Join(", ", missing.ToArray()) + ".");
    }

    private void RequireAlphanumericMax(string name, string label, int maxLength)
    {
        string value = fields[name].Text.Trim();
        if (!IsAlphanumeric(value))
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " solo acepta letras y numeros.");
        }

        if (value.Length > maxLength)
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " no puede tener mas de " + maxLength + " caracteres.");
        }
    }

    private void RequireAsciiMax(string name, string label, int maxLength)
    {
        string value = fields[name].Text.Trim();
        if (!IsAscii(value))
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " solo acepta caracteres ASCII.");
        }

        if (value.Length > maxLength)
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " no puede tener mas de " + maxLength + " caracteres.");
        }
    }

    private void RequireMaxLength(string name, string label, int maxLength)
    {
        string value = fields[name].Text.Trim();
        if (value.Length > maxLength)
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " no puede tener mas de " + maxLength + " caracteres.");
        }
    }

    private void RequireNotEmpty(string name, string label)
    {
        string value = fields[name].Text.Trim();
        if (string.IsNullOrWhiteSpace(value))
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " no puede estar vacio.");
        }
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

    private bool IsAlphanumeric(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        for (int i = 0; i < value.Length; i++)
        {
            if (!IsAsciiLetterOrDigit(value[i]))
            {
                return false;
            }
        }

        return true;
    }

    private bool IsAscii(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        for (int i = 0; i < value.Length; i++)
        {
            if (value[i] > 127)
            {
                return false;
            }
        }

        return true;
    }

    private bool IsAsciiLetterOrDigit(char value)
    {
        return (value >= '0' && value <= '9')
            || (value >= 'A' && value <= 'Z')
            || (value >= 'a' && value <= 'z');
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

        guideLabels[name].BackColor = IsExcelField(name) ? COLOR_CAMPO_BLOQUEADO : COLOR_CAMPO_EDITABLE;
        guideLabels[name].ForeColor = COLOR_TEXTO_GUIA;
        guideLabels[name].Visible = string.IsNullOrWhiteSpace(fields[name].Text);
    }

    private void HideFieldGuide(string name)
    {
        if (IsExcelField(name))
        {
            ShowFieldGuideIfEmpty(name);
            return;
        }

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

        guideLabels[name].BackColor = IsExcelField(name) ? COLOR_CAMPO_BLOQUEADO : COLOR_CAMPO_EDITABLE;
        guideLabels[name].Visible =
            (IsExcelField(name) || !fields[name].Focused) &&
            string.IsNullOrWhiteSpace(fields[name].Text);
    }

    private string FieldGuideText(string name)
    {
        if (name == "referencia") return REFERENCIA_GUIA_TEXTO;
        if (name == "codigo_logistico") return CODIGO_LOGISTICO_GUIA_TEXTO;
        if (name == "descripcion") return DENOMINACION_GUIA_TEXTO;
        if (name == "version") return VERSION_GUIA_TEXTO;
        if (name == "num_serie") return NUM_SERIE_GUIA_TEXTO;
        if (name == "proveedor") return PROVEEDOR_GUIA_TEXTO;
        if (name == "pedido") return PEDIDO_GUIA_TEXTO;
        if (name == "cantidad") return CANTIDAD_GUIA_TEXTO;
        if (name == "expedicion") return EXP_GUIA_TEXTO;

        return "";
    }

    private int FieldGuideFontSize(string name)
    {
        if (name == "referencia") return REFERENCIA_GUIA_TAM;
        if (name == "codigo_logistico") return CODIGO_LOGISTICO_GUIA_TAM;
        if (name == "descripcion") return DENOMINACION_GUIA_TAM;
        if (name == "version") return VERSION_GUIA_TAM;
        if (name == "num_serie") return NUM_SERIE_GUIA_TAM;
        if (name == "proveedor") return PROVEEDOR_GUIA_TAM;
        if (name == "pedido") return PEDIDO_GUIA_TAM;
        if (name == "cantidad") return CANTIDAD_GUIA_TAM;
        if (name == "expedicion") return EXP_GUIA_TAM;

        return 10;
    }

    private void GeneratePdf()
    {
        string tempJson = "";
        try
        {
            tempJson = WriteTempJson();
            RunEngine("--generate \"" + tempJson + "\"");
            status.Text = "PDF generado correctamente";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Etiquetas2x6", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(tempJson) && File.Exists(tempJson))
            {
                File.Delete(tempJson);
            }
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
