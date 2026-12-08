using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

public class EtiquetasApp : Form
{
    // =====================================================
    // CONTROLES DE DISENO DE LA VENTANA
    // =====================================================
    // Cambia estos valores para mover o redimensionar la
    // interfaz. X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto.

    private const int VENTANA_W = 940;
    private const int VENTANA_H = 625;
    private const int VENTANA_MIN_W = 940;
    private const int VENTANA_MIN_H = 625;
    private const int CONTENIDO_W = 940;
    private const int CONTENIDO_H = 625;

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

    private const string TITULO_TEXTO = "Generador de Etiquetas 2 x 6";
    private const int TITULO_X = 0;
    private const int TITULO_Y = 18;
    private const int TITULO_W = CONTENIDO_W;
    private const int TITULO_H = 28;

    private const int ETIQUETA_X = 20;
    private const int ETIQUETA_Y = 58;
    private const int ETIQUETA_W = 900;
    private const int ETIQUETA_H = 355;

    private const int LINEA_X = 20;
    private const int LINEA_W = 850;
    private const int LINEA_1_Y = 190;
    private const int LINEA_2_Y = 262;

    private const int BOTONES_Y = 438;
    private const int ESTADO_X = 20;
    private const int ESTADO_Y = 535;

    // =====================================================
    // CONTROLES DE POSICION DE BOTONES INFERIORES
    // =====================================================
    // Cambia estos valores X para mover cada boton/control.
    // X menor mueve a la izquierda, X mayor mueve a la derecha.

    private const int BOTON_GENERAR_X = 790;
    private const int BOTON_GENERAR_Y = BOTONES_Y;
    private const int BOTON_LIMPIAR_X = BOTON_GENERAR_X;
    private const int BOTON_LIMPIAR_Y = BOTONES_Y + 40;

    // Desplegables inferiores.
    // W controla el ancho visible; DROPDOWN_W controla el ancho
    // al abrir la lista para poder leer codigo y descripcion.
    private const int CODIGOS_LOGISTICOS_LABEL_X = 55;
    private const int CODIGOS_LOGISTICOS_COMBO_X = 215;
    private const int CODIGOS_LOGISTICOS_Y = BOTONES_Y;
    private const int CODIGOS_LOGISTICOS_COMBO_W = 510;
    private const int CODIGOS_LOGISTICOS_DROPDOWN_W = 620;

    private const int PROVEEDORES_LABEL_X = CODIGOS_LOGISTICOS_LABEL_X;
    private const int PROVEEDORES_COMBO_X = CODIGOS_LOGISTICOS_COMBO_X;
    private const int PROVEEDORES_Y = BOTONES_Y + 34;
    private const int PROVEEDORES_COMBO_W = CODIGOS_LOGISTICOS_COMBO_W;
    private const int PROVEEDORES_DROPDOWN_W = 620;

    // Cantidad total de copias que se repartiran en hojas de 12 etiquetas.
    private const int CANTIDAD_ETIQUETAS_X = 420;
    private const int CANTIDAD_ETIQUETAS_Y = 541;
    private const int CANTIDAD_ETIQUETAS_W = 100;
    private const int CANTIDAD_ETIQUETAS_H = 30;
    private const int CANTIDAD_ETIQUETAS_TAMANO_LETRA = 12;
    private const int CANTIDAD_ETIQUETAS_GUIA_TAMANO_LETRA = 10;

    private const int CANTIDAD_ETIQUETAS_MENOS_X = 384;
    private const int CANTIDAD_ETIQUETAS_MAS_X = 526;
    private const int CANTIDAD_ETIQUETAS_BOTON_Y = CANTIDAD_ETIQUETAS_Y;
    private const int CANTIDAD_ETIQUETAS_BOTON_W = 30;
    private const int CANTIDAD_ETIQUETAS_BOTON_H = CANTIDAD_ETIQUETAS_H;
    private const int CANTIDAD_ETIQUETAS_BOTON_TAMANO_LETRA = 12;

    private const string CANTIDAD_ETIQUETAS_INFO_TEXTO = "Mínimo: 1     Máximo: 400";
    private const int CANTIDAD_ETIQUETAS_INFO_X = 360;
    private const int CANTIDAD_ETIQUETAS_INFO_Y = 580;
    private const int CANTIDAD_ETIQUETAS_INFO_W = 210;
    private const int CANTIDAD_ETIQUETAS_INFO_H = 20;
    private const int CANTIDAD_ETIQUETAS_INFO_TAMANO_LETRA = 9;

    // Resumen visual de lo que realmente se generara en el PDF.
    private const int COPIAS_POR_ETIQUETA = 2;
    private const int ETIQUETAS_POR_HOJA = 12;
    private const int ETIQUETAS_HOJA_ADICIONAL = 12;
    private const int RESUMEN_IMPRESION_X = 575;
    private const int RESUMEN_IMPRESION_Y = 520;
    private const int RESUMEN_IMPRESION_W = 345;
    private const int RESUMEN_IMPRESION_H = 76;
    private static readonly Color RESUMEN_FONDO = Color.FromArgb(228, 240, 250);
    private static readonly Color RESUMEN_BORDE = Color.FromArgb(0, 119, 204);
    private static readonly Color RESUMEN_TITULO_COLOR = Color.FromArgb(0, 82, 153);
    private static readonly Color RESUMEN_PROCESO_FONDO = Color.FromArgb(255, 247, 222);
    private static readonly Color RESUMEN_PROCESO_BORDE = Color.FromArgb(205, 135, 0);
    private static readonly Color RESUMEN_PROCESO_COLOR = Color.FromArgb(145, 89, 0);
    private static readonly Color RESUMEN_EXITO_FONDO = Color.FromArgb(226, 244, 231);
    private static readonly Color RESUMEN_EXITO_BORDE = Color.FromArgb(38, 142, 71);
    private static readonly Color RESUMEN_EXITO_COLOR = Color.FromArgb(24, 105, 52);
    private static readonly Color RESUMEN_ERROR_FONDO = Color.FromArgb(252, 232, 232);
    private static readonly Color RESUMEN_ERROR_BORDE = Color.FromArgb(190, 45, 45);
    private static readonly Color RESUMEN_ERROR_COLOR = Color.FromArgb(155, 25, 25);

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
    private const int LIMITE_DENOMINACION = 100;
    private const int LIMITE_PROVEEDOR = 10;
    private const int LIMITE_LOTE_VERSION = 4;
    private const int LIMITE_PEDIDO = 10;
    private const int LIMITE_FECHA_EXPEDICION = 5;
    private const int LIMITE_BULTOS = 2;
    private const int LIMITE_CANTIDAD_ESTANDAR = 2;
    private const int LIMITE_CANTIDAD_PRESENTE_VISIBLE = 2;
    private const int LIMITE_PESO_APROX = 10;
    private const int LIMITE_CANTIDAD_ETIQUETAS = 3;
    private const int CANTIDAD_ETIQUETAS_MINIMA = 1;
    private const int CANTIDAD_ETIQUETAS_MAXIMA = 400;
    private const string CANTIDAD_ETIQUETAS_VALOR_DEFECTO = "1";

    // =====================================================
    // FRASES GUIA DE LOS CUADROS EDITABLES
    // =====================================================
    // Estas frases aparecen cuando el campo esta vacio.
    // Si no quieres frase guia en un campo, deja el texto vacio: "".

    private const string GUIA_CODIGO_LOGISTICO = "Codigo Logistico";
    private const string GUIA_DENOMINACION = "Denominacion";
    private const string GUIA_PROVEEDOR = "Proveedor";
    private const string GUIA_LOTE_VERSION = "";
    private const string GUIA_PEDIDO = "Pedido";
    private const string GUIA_FECHA_EXPEDICION = "__ / __";
    private const string GUIA_BULTOS = "Bultos";
    private const string GUIA_CANTIDAD_ESTANDAR = "Cant.";
    private const string GUIA_CANTIDAD_PRESENTE = "Cant.";
    private const string GUIA_PESO_APROX = "Peso";
    private const string GUIA_CANTIDAD_ETIQUETAS = "";
    private static readonly ContentAlignment ALINEACION_FRASES_GUIA = ContentAlignment.MiddleCenter;

    // =====================================================
    // TAMANOS DE LETRA
    // =====================================================
    // Cambia estos valores para controlar cada texto.
    //
    // LABEL = texto fijo/descriptivo, por ejemplo "Proveedor".
    // VALOR = dato editable, por ejemplo "0800263584".

    private const int TAM_ESTANDAR_1 = 10;
    private const int TAM_ESTANDAR_2 = 15;


    private const int TAM_TITULO = 16;
    private const int TAM_LOGO_TEXTO = 22;

    // =====================================================
    // CONTROLES DEL LOGO EN LA VENTANA
    // =====================================================
    // El logo se carga desde logo.png, ubicado junto al .exe.
    // X mueve izquierda/derecha. Y mueve arriba/abajo.
    // W es ancho. H es alto.

    private const int LOGO_X = 665;
    private const int LOGO_Y = 5;
    private const int LOGO_W = 200;
    private const int LOGO_H = 80;

    private const int TAM_VALOR_CODIGO_LOGISTICO = 26;
    private const int TAM_GUIA_CODIGO_LOGISTICO = 14;
    private const int TAM_VALOR_DENOMINACION = 13;
    private const int TAM_GUIA_DENOMINACION = 11;

    private const int TAM_LABEL_PROVEEDOR = TAM_ESTANDAR_1;
    private const int TAM_VALOR_PROVEEDOR = TAM_ESTANDAR_2;
    private const int TAM_GUIA_PROVEEDOR = 11;
    private const int TAM_LABEL_REFER = TAM_ESTANDAR_1;

    private const int TAM_LABEL_LOTE_VERSION = TAM_ESTANDAR_1;
    private const int TAM_VALOR_LOTE_VERSION = TAM_ESTANDAR_2;
    private const int TAM_GUIA_LOTE_VERSION = 11;
    private const int TAM_LABEL_PCI = TAM_ESTANDAR_1;
    private const int TAM_LABEL_PEDIDO = TAM_ESTANDAR_1;
    private const int TAM_VALOR_PEDIDO = TAM_ESTANDAR_2;
    private const int TAM_GUIA_PEDIDO = 11;
    private const int TAM_LABEL_FECHA_EXPEDICION = TAM_ESTANDAR_1;
    private const int TAM_VALOR_FECHA_EXPEDICION = TAM_ESTANDAR_2;
    private const int TAM_GUIA_FECHA_EXPEDICION = 11;
    private const int TAM_LABEL_BULTOS = TAM_ESTANDAR_1;
    private const int TAM_VALOR_BULTOS = TAM_ESTANDAR_2;
    private const int TAM_GUIA_BULTOS = 11;

    private const int TAM_LABEL_CANTIDAD_ESTANDAR = TAM_ESTANDAR_1;
    private const int TAM_VALOR_CANTIDAD_ESTANDAR = TAM_ESTANDAR_2;
    private const int TAM_GUIA_CANTIDAD_ESTANDAR = 10;
    private const int TAM_LABEL_CANTIDAD_PRESENTE = TAM_ESTANDAR_1;
    private const int TAM_VALOR_CANTIDAD_PRESENTE = TAM_ESTANDAR_2;
    private const int TAM_GUIA_CANTIDAD_PRESENTE = 10;
    private const int TAM_LABEL_PESO_APROX = TAM_ESTANDAR_1;
    private const int TAM_VALOR_PESO_APROX = TAM_ESTANDAR_2;
    private const int TAM_GUIA_PESO_APROX = 10;

    private const int TAM_VALOR_CODIGO_BARRAS = 15;

    // =====================================================
    // TAMANOS DE LOS CUADROS EDITABLES
    // =====================================================
    // Cambia estos valores para controlar el tamano de los
    // cuadros amarillos donde escribes los datos.
    //
    // W = ancho del cuadro.
    // H = alto del cuadro.

    private const int ALTURA_DE_CUADRO_STANDAR_Y = 30;



    private const int W_CODIGO_LOGISTICO_VALOR = 180;
    private const int H_CODIGO_LOGISTICO_VALOR = 45;

    private const int W_DENOMINACION_VALOR = 560;
    private const int H_DENOMINACION_VALOR = 24;

    private const int W_PROVEEDOR_VALOR = 130;
    private const int H_PROVEEDOR_VALOR = ALTURA_DE_CUADRO_STANDAR_Y;

    private const int W_LOTE_VERSION_VALOR = 60;
    private const int H_LOTE_VERSION_VALOR = ALTURA_DE_CUADRO_STANDAR_Y;

    private const int W_PEDIDO_VALOR = 130;
    private const int H_PEDIDO_VALOR = ALTURA_DE_CUADRO_STANDAR_Y;

    private const int W_FECHA_EXPEDICION_VALOR = 70;
    private const int H_FECHA_EXPEDICION_VALOR = ALTURA_DE_CUADRO_STANDAR_Y;

    private const int W_BULTOS_VALOR = 60;
    private const int H_BULTOS_VALOR = ALTURA_DE_CUADRO_STANDAR_Y;

    private const int W_CANTIDAD_ESTANDAR_VALOR = 75;
    private const int H_CANTIDAD_ESTANDAR_VALOR = ALTURA_DE_CUADRO_STANDAR_Y;

    private const int W_CANTIDAD_PRESENTE_VALOR = 95;
    private const int H_CANTIDAD_PRESENTE_VALOR = ALTURA_DE_CUADRO_STANDAR_Y;

    private const int W_PESO_APROX_VALOR = 85;
    private const int H_PESO_APROX_VALOR = ALTURA_DE_CUADRO_STANDAR_Y;


    // Estos dos no son campos editables, pero tambien tienen
    // un espacio visual dentro de la etiqueta.
    private static readonly bool CENTRAR_CODIGO_BARRAS = true;
    private static readonly bool CENTRAR_BARRAS_DENTRO_DEL_CUADRO = true;
    private const int X_CODIGO_BARRAS_DIBUJO = 28;
    private const int Y_CODIGO_BARRAS_DIBUJO = 272;
    private const int W_CODIGO_BARRAS_DIBUJO = 850;
    private const int H_CODIGO_BARRAS_DIBUJO = 36;
    private const int X_CODIGO_BARRAS_VALOR = 28;
    private const int Y_CODIGO_BARRAS_VALOR = 310;
    private const int W_CODIGO_BARRAS_VALOR = 850;
    private const int H_CODIGO_BARRAS_VALOR = 32;

    // =====================================================
    // POSICIONES DE LOS CAMPOS DENTRO DE LA ETIQUETA
    // =====================================================
    // UiBox:  X, Y, W, H, TAMANO_LETRA, ESTILO
    // UiText: TEXTO, X, Y, TAMANO_LETRA, ESTILO

    // Altura de Lote/Version, P.C.I., Pedido, Fecha Expedicion, Bultos
    private const int ALTURA_STANDAR_1_Y = 126;

    // Altura de los valores de Lote/Version, P.C.I., Pedido, Fecha Expedicion, Bultos
    private const int ALTURA_STANDAR_2_Y = 148;
    

    // Altura de Cantidad ESTANDAR, Cantaidad PRESENTE, Pesos Aprox.
    private const int ALTURA_STANDAR_3_Y = 205;
    

    // Altura de los valores de Cantidad ESTANDAR, Cantaidad PRESENTE, Pesos Aprox.
    private const int ALTURA_STANDAR_4_Y = 226;
    

    // Linea superior: codigo logistico, denominacion y logo.
    private static readonly UiBox CODIGO_LOGISTICO_VALOR = new UiBox(24, 12, W_CODIGO_LOGISTICO_VALOR, H_CODIGO_LOGISTICO_VALOR, TAM_VALOR_CODIGO_LOGISTICO, FontStyle.Bold);
    private static readonly UiBox DENOMINACION_VALOR = new UiBox(24, 58, W_DENOMINACION_VALOR, H_DENOMINACION_VALOR, TAM_VALOR_DENOMINACION, FontStyle.Regular);
    private static readonly UiText LOGO_TEXTO = new UiText("movistar", LOGO_X, LOGO_Y, TAM_LOGO_TEXTO, FontStyle.Bold);

    // Proveedor y referencia.
    private static readonly UiText PROVEEDOR_TEXTO = new UiText("Proveedor", 28, 96, TAM_LABEL_PROVEEDOR, FontStyle.Regular);
    private static readonly UiBox PROVEEDOR_VALOR = new UiBox(130, 90, W_PROVEEDOR_VALOR, H_PROVEEDOR_VALOR, TAM_VALOR_PROVEEDOR, FontStyle.Bold);
    private static readonly UiText REFER_TEXTO = new UiText("Refer.", 730, 96, TAM_LABEL_REFER, FontStyle.Regular);

    // Lote/version, P.C.I, pedido, fecha expedicion y bultos.
    private static readonly UiText LOTE_VERSION_TEXTO = new UiText("Lote/Version", 28, ALTURA_STANDAR_1_Y, TAM_LABEL_LOTE_VERSION, FontStyle.Regular);
    private static readonly UiBox LOTE_VERSION_VALOR = new UiBox(28, ALTURA_STANDAR_2_Y, W_LOTE_VERSION_VALOR, H_LOTE_VERSION_VALOR, TAM_VALOR_LOTE_VERSION, FontStyle.Bold);
    private static readonly UiText PCI_TEXTO = new UiText("P.C.I", 190, ALTURA_STANDAR_1_Y, TAM_LABEL_PCI, FontStyle.Regular);
    private static readonly UiText PEDIDO_TEXTO = new UiText("Pedido", 320, ALTURA_STANDAR_1_Y, TAM_LABEL_PEDIDO, FontStyle.Regular);
    private static readonly UiBox PEDIDO_VALOR = new UiBox(320, ALTURA_STANDAR_2_Y, W_PEDIDO_VALOR, H_PEDIDO_VALOR, TAM_VALOR_PEDIDO, FontStyle.Bold);
    private static readonly UiText FECHA_EXPEDICION_TEXTO = new UiText("Fecha Expedicion:", 592, ALTURA_STANDAR_1_Y, TAM_LABEL_FECHA_EXPEDICION, FontStyle.Regular);
    private static readonly UiBox FECHA_EXPEDICION_VALOR = new UiBox(625, ALTURA_STANDAR_2_Y, W_FECHA_EXPEDICION_VALOR, H_FECHA_EXPEDICION_VALOR, TAM_VALOR_FECHA_EXPEDICION, FontStyle.Bold);
    private static readonly UiText BULTOS_TEXTO = new UiText("Bultos", 835, ALTURA_STANDAR_1_Y, TAM_LABEL_BULTOS, FontStyle.Regular);
    private static readonly UiBox BULTOS_VALOR = new UiBox(822, ALTURA_STANDAR_2_Y, W_BULTOS_VALOR, H_BULTOS_VALOR, TAM_VALOR_BULTOS, FontStyle.Bold, HorizontalAlignment.Center);

    // Cantidades y peso.
    private static readonly UiText CANTIDAD_ESTANDAR_TEXTO = new UiText("Cantidad ESTANDAR", 28, ALTURA_STANDAR_3_Y, TAM_LABEL_CANTIDAD_ESTANDAR, FontStyle.Regular);
    private static readonly UiBox CANTIDAD_ESTANDAR_VALOR = new UiBox(78, ALTURA_STANDAR_4_Y, W_CANTIDAD_ESTANDAR_VALOR, H_CANTIDAD_ESTANDAR_VALOR, TAM_VALOR_CANTIDAD_ESTANDAR, FontStyle.Bold, HorizontalAlignment.Center);
    private static readonly UiText CANTIDAD_PRESENTE_TEXTO = new UiText("Cantidad PRESENTE", 410, ALTURA_STANDAR_3_Y, TAM_LABEL_CANTIDAD_PRESENTE, FontStyle.Regular);
    private static readonly UiBox CANTIDAD_PRESENTE_VALOR = new UiBox(438, ALTURA_STANDAR_4_Y, W_CANTIDAD_PRESENTE_VALOR, H_CANTIDAD_PRESENTE_VALOR, TAM_VALOR_CANTIDAD_PRESENTE, FontStyle.Bold, HorizontalAlignment.Center);
    private static readonly UiText PESO_APROX_TEXTO = new UiText("Peso Aprox.", 780, ALTURA_STANDAR_3_Y, TAM_LABEL_PESO_APROX, FontStyle.Regular);
    private static readonly UiBox PESO_APROX_VALOR = new UiBox(778, ALTURA_STANDAR_4_Y, W_PESO_APROX_VALOR, H_PESO_APROX_VALOR, TAM_VALOR_PESO_APROX, FontStyle.Bold, HorizontalAlignment.Center);

    // Codigo de barras visual y numero inferior.
    private static readonly UiBox CODIGO_BARRAS_DIBUJO = new UiBox(X_CODIGO_BARRAS_DIBUJO, Y_CODIGO_BARRAS_DIBUJO, W_CODIGO_BARRAS_DIBUJO, H_CODIGO_BARRAS_DIBUJO, 1, FontStyle.Regular);
    private static readonly UiBox CODIGO_BARRAS_VALOR = new UiBox(X_CODIGO_BARRAS_VALOR, Y_CODIGO_BARRAS_VALOR, W_CODIGO_BARRAS_VALOR, H_CODIGO_BARRAS_VALOR, TAM_VALOR_CODIGO_BARRAS, FontStyle.Bold, HorizontalAlignment.Center);
    private static readonly UiBox CANTIDAD_ETIQUETAS_VALOR = new UiBox(CANTIDAD_ETIQUETAS_X, CANTIDAD_ETIQUETAS_Y, CANTIDAD_ETIQUETAS_W, CANTIDAD_ETIQUETAS_H, CANTIDAD_ETIQUETAS_TAMANO_LETRA, FontStyle.Bold, HorizontalAlignment.Center);

    // =====================================================
    // CODIGO INTERNO
    // =====================================================

    private readonly string baseDir;
    private readonly string enginePath;
    private readonly Dictionary<string, TextBox> fields = new Dictionary<string, TextBox>();
    private readonly Dictionary<string, Label> guideLabels = new Dictionary<string, Label>();
    private readonly ComboBox savedLogisticCodes = new ComboBox();
    private readonly ComboBox savedProviders = new ComboBox();
    private readonly Panel barcodePanel = new Panel();
    private readonly Panel contentPanel = new Panel();
    private readonly Label barcodeText = new Label();
    private readonly Label status = new Label();
    private readonly Panel printSummaryPanel = new Panel();
    private readonly Label printSummaryTitle = new Label();
    private readonly Label printSummaryDetail = new Label();
    private Color printSummaryBorderColor = RESUMEN_BORDE;
    private Button generateButton;
    private Button initialFocusButton;
    private bool updatingFieldText;
    private bool settingData;
    private string lastAutoLoadedCode = "";
    private readonly JavaScriptSerializer serializer = new JavaScriptSerializer();

    private readonly string[] fieldNames = new string[] {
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
        enginePath = Path.Combine(baseDir, "Etiquetas2x6_motor.exe");

        Text = TITULO_BARRA_VENTANA;
        ShowIcon = MOSTRAR_ICONO_BARRA_VENTANA;
        LoadWindowIcon();
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(VENTANA_W, VENTANA_H);
        MinimumSize = new Size(VENTANA_MIN_W, VENTANA_MIN_H);
        BackColor = Color.FromArgb(242, 242, 242);

        Resize += delegate { CenterContentPanel(); };
        BuildUi();
        LoadDefaults();
        RefreshLogisticCodes();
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
        label.BorderStyle = MOSTRAR_MARCO_EXTERIOR_VENTANA ? BorderStyle.FixedSingle : BorderStyle.None;
        label.Location = new Point(ETIQUETA_X, ETIQUETA_Y);
        label.Size = new Size(ETIQUETA_W, ETIQUETA_H);
        contentPanel.Controls.Add(label);

        AddField(label, "codigo_logistico", CODIGO_LOGISTICO_VALOR);
        AddField(label, "denominacion", DENOMINACION_VALOR);
        AddLogo(label);

        AddLabel(label, PROVEEDOR_TEXTO);
        AddField(label, "proveedor", PROVEEDOR_VALOR);
        AddLabel(label, REFER_TEXTO);

        AddLabel(label, LOTE_VERSION_TEXTO);
        AddField(label, "lote", LOTE_VERSION_VALOR);
        AddLabel(label, PCI_TEXTO);
        AddLabel(label, PEDIDO_TEXTO);
        AddField(label, "pedido", PEDIDO_VALOR);
        AddLabel(label, FECHA_EXPEDICION_TEXTO);
        AddField(label, "fecha_expedicion", FECHA_EXPEDICION_VALOR);
        AddLabel(label, BULTOS_TEXTO);
        AddField(label, "bultos", BULTOS_VALOR);

        AddLine(label, LINEA_X, LINEA_1_Y, LINEA_W, MOSTRAR_LINEA_SUPERIOR_CANTIDADES_VENTANA);

        AddLabel(label, CANTIDAD_ESTANDAR_TEXTO);
        AddField(label, "cantidad_estandar", CANTIDAD_ESTANDAR_VALOR);
        AddLabel(label, CANTIDAD_PRESENTE_TEXTO);
        AddField(label, "cantidad_presente", CANTIDAD_PRESENTE_VALOR);
        AddLabel(label, PESO_APROX_TEXTO);
        AddField(label, "peso_aproximado", PESO_APROX_VALOR);

        AddLine(label, LINEA_X, LINEA_2_Y, LINEA_W, MOSTRAR_LINEA_SUPERIOR_CODIGO_BARRAS_VENTANA);
        AddBarcode(label);
        AddActionControls();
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
        barcodeText.Font = new Font("Arial", CODIGO_BARRAS_VALOR.FontSize, CODIGO_BARRAS_VALOR.FontStyle);
        barcodeText.TextAlign = ContentAlignment.MiddleCenter;
        barcodeText.Location = BarcodeLocation(parent, CODIGO_BARRAS_VALOR);
        barcodeText.Size = CODIGO_BARRAS_VALOR.Size;
        parent.Controls.Add(barcodeText);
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
        generateButton = AddButton("Generar PDF", BOTON_GENERAR_X, BOTON_GENERAR_Y, 115);
        generateButton.BackColor = Color.FromArgb(0, 120, 215);
        generateButton.ForeColor = Color.White;
        generateButton.FlatStyle = FlatStyle.Flat;
        generateButton.FlatAppearance.BorderColor = Color.FromArgb(0, 84, 153);
        initialFocusButton = generateButton;
        generateButton.Click += delegate { GeneratePdf(); };

        Label logisticCodesLabel = new Label();
        logisticCodesLabel.Text = "Codigos logisticos:";
        logisticCodesLabel.Location = new Point(CODIGOS_LOGISTICOS_LABEL_X, CODIGOS_LOGISTICOS_Y + 8);
        logisticCodesLabel.Size = new Size(150, 20);
        contentPanel.Controls.Add(logisticCodesLabel);

        savedLogisticCodes.DropDownStyle = ComboBoxStyle.DropDownList;
        savedLogisticCodes.Location = new Point(CODIGOS_LOGISTICOS_COMBO_X, CODIGOS_LOGISTICOS_Y + 4);
        savedLogisticCodes.Size = new Size(CODIGOS_LOGISTICOS_COMBO_W, 24);
        savedLogisticCodes.DropDownWidth = CODIGOS_LOGISTICOS_DROPDOWN_W;
        savedLogisticCodes.SelectedIndexChanged += delegate { LoadSelectedLogisticCode(); };
        contentPanel.Controls.Add(savedLogisticCodes);

        Label providersLabel = new Label();
        providersLabel.Text = "Proveedores guardados:";
        providersLabel.Location = new Point(PROVEEDORES_LABEL_X, PROVEEDORES_Y + 8);
        providersLabel.Size = new Size(150, 20);
        contentPanel.Controls.Add(providersLabel);

        savedProviders.DropDownStyle = ComboBoxStyle.DropDownList;
        savedProviders.Location = new Point(PROVEEDORES_COMBO_X, PROVEEDORES_Y + 4);
        savedProviders.Size = new Size(PROVEEDORES_COMBO_W, 24);
        savedProviders.DropDownWidth = PROVEEDORES_DROPDOWN_W;
        savedProviders.SelectedIndexChanged += delegate { LoadSelectedProvider(); };
        contentPanel.Controls.Add(savedProviders);

        Button clear = AddButton("Limpiar", BOTON_LIMPIAR_X, BOTON_LIMPIAR_Y, 115);
        clear.Click += delegate { LoadDefaults(); };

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

        AddPrintSummary();
        fields["cantidad_etiquetas"].TextChanged += delegate { UpdatePrintSummary(); };
        UpdatePrintSummary();

        Label cantidadEtiquetasInfo = new Label();
        cantidadEtiquetasInfo.Text = CANTIDAD_ETIQUETAS_INFO_TEXTO;
        cantidadEtiquetasInfo.Font = new Font("Arial", CANTIDAD_ETIQUETAS_INFO_TAMANO_LETRA, FontStyle.Regular);
        cantidadEtiquetasInfo.TextAlign = ContentAlignment.MiddleCenter;
        cantidadEtiquetasInfo.Location = new Point(CANTIDAD_ETIQUETAS_INFO_X, CANTIDAD_ETIQUETAS_INFO_Y);
        cantidadEtiquetasInfo.Size = new Size(CANTIDAD_ETIQUETAS_INFO_W, CANTIDAD_ETIQUETAS_INFO_H);
        contentPanel.Controls.Add(cantidadEtiquetasInfo);

        // El estado se mantiene solo para uso interno.
        // No se muestra texto en la parte inferior de la ventana.
        status.Visible = false;
    }

    private void AddPrintSummary()
    {
        printSummaryPanel.Location = new Point(RESUMEN_IMPRESION_X, RESUMEN_IMPRESION_Y);
        printSummaryPanel.Size = new Size(RESUMEN_IMPRESION_W, RESUMEN_IMPRESION_H);
        printSummaryPanel.Padding = new Padding(1);
        printSummaryPanel.Paint += delegate(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(
                e.Graphics,
                printSummaryPanel.ClientRectangle,
                printSummaryBorderColor,
                ButtonBorderStyle.Solid);
        };

        printSummaryTitle.Location = new Point(10, 5);
        printSummaryTitle.Size = new Size(RESUMEN_IMPRESION_W - 20, 25);
        printSummaryTitle.Font = new Font("Arial", 12, FontStyle.Bold);
        printSummaryTitle.TextAlign = ContentAlignment.MiddleLeft;

        printSummaryDetail.Location = new Point(10, 30);
        printSummaryDetail.Size = new Size(RESUMEN_IMPRESION_W - 20, 40);
        printSummaryDetail.Font = new Font("Arial", 9, FontStyle.Regular);
        printSummaryDetail.ForeColor = Color.FromArgb(40, 40, 40);
        printSummaryDetail.TextAlign = ContentAlignment.MiddleLeft;

        printSummaryPanel.Controls.Add(printSummaryTitle);
        printSummaryPanel.Controls.Add(printSummaryDetail);
        contentPanel.Controls.Add(printSummaryPanel);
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
        Button button = new Button();
        button.Text = text;
        button.Location = new Point(x, y);
        button.Size = new Size(width, 34);
        contentPanel.Controls.Add(button);
        return button;
    }

    private Button AddButton(string text, int x, int y, int width, int height, int fontSize, FontStyle fontStyle)
    {
        Button button = new Button();
        button.Text = text;
        button.Font = new Font("Arial", fontSize, fontStyle);
        button.Location = new Point(x, y);
        button.Size = new Size(width, height);
        contentPanel.Controls.Add(button);
        return button;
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
        label.Font = new Font("Arial", item.FontSize, item.FontStyle);
        label.Location = item.Location;
        label.AutoSize = true;
        parent.Controls.Add(label);
    }

    private void AddField(Control parent, string name, UiBox item)
    {
        TextBox box = new TextBox();
        box.BorderStyle = BorderStyle.FixedSingle;
        box.BackColor = COLOR_CAMPO_EDITABLE;
        box.ForeColor = Color.Black;
        box.Multiline = true;
        box.AutoSize = false;
        box.WordWrap = false;
        box.MinimumSize = item.Size;
        box.Font = new Font("Arial", item.FontSize, item.FontStyle);
        box.TextAlign = item.Align;
        box.Location = item.Location;
        box.Size = item.Size;
        int maxLength = FieldMaxLength(name);
        if (maxLength > 0)
        {
            box.MaxLength = maxLength;
        }
        box.KeyPress += delegate(object sender, KeyPressEventArgs e) { RestrictFieldKeyPress(name, e); };
        box.KeyDown += delegate(object sender, KeyEventArgs e) { MoveNextFieldWithEnter(e); };
        box.TextChanged += delegate
        {
            FormatFieldWhileTyping(name);
            UpdateBarcode();
            UpdateFieldGuide(name);
            if (name == "codigo_logistico")
            {
                AutoLoadByCodigoLogistico();
            }
        };
        parent.Controls.Add(box);
        fields[name] = box;

        box.Enter += delegate
        {
            box.BackColor = COLOR_CAMPO_EDITABLE_ACTIVO;
            NormalizeFieldOnEnter(name);
            HideFieldGuide(name);
        };
        box.Leave += delegate
        {
            box.BackColor = COLOR_CAMPO_EDITABLE;
            NormalizeFieldOnLeave(name);
            ShowFieldGuideIfEmpty(name);
        };

        if (!string.IsNullOrWhiteSpace(FieldGuideText(name)))
        {
            AddFieldGuide(parent, name, box);
        }
    }

    private void AddFieldGuide(Control parent, string name, TextBox box)
    {
        Label guide = new Label();
        guide.Text = FieldGuideText(name);
        guide.BackColor = COLOR_CAMPO_EDITABLE;
        guide.ForeColor = COLOR_TEXTO_GUIA;
        guide.Font = new Font("Arial", FieldGuideFontSize(name), FontStyle.Bold);
        guide.TextAlign = ALINEACION_FRASES_GUIA;
        guide.Location = new Point(box.Location.X + 1, box.Location.Y + 1);
        guide.Size = new Size(Math.Max(1, box.Width - 2), Math.Max(1, box.Height - 2));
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

    private void AddLine(Control parent, int x, int y, int width, bool visible)
    {
        if (!visible)
        {
            return;
        }

        Panel line = new Panel();
        line.BackColor = Color.Black;
        line.Location = new Point(x, y);
        line.Size = new Size(width, 1);
        parent.Controls.Add(line);
    }

    private Dictionary<string, string> CurrentData()
    {
        Dictionary<string, string> data = new Dictionary<string, string>();
        foreach (string field in fieldNames)
        {
            data[field] = fields[field].Text.Trim();
        }

        data["cantidad_presente"] = CantidadPresenteInterna();

        return data;
    }

    private void SetData(Dictionary<string, object> data)
    {
        settingData = true;
        if (data.ContainsKey("nombre_equipo") && !data.ContainsKey("denominacion"))
        {
            data["denominacion"] = data["nombre_equipo"];
        }

        foreach (string field in fieldNames)
        {
            if (data.ContainsKey(field))
            {
                string value = data[field] != null ? data[field].ToString() : "";
                if (field == "cantidad_presente")
                {
                    value = CantidadPresenteVisible(value);
                }

                fields[field].Text = value;
            }
        }
        settingData = false;
        NormalizeLoteDefault();
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private string BarcodeValue()
    {
        Dictionary<string, string> data = CurrentData();
        return data["codigo_logistico"] + data["proveedor"] + data["pedido"] + data["cantidad_presente"] + data["lote"];
    }

    private void UpdateBarcode()
    {
        barcodeText.Text = BarcodeValue();
        barcodePanel.Invalidate();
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
            throw new Exception("No se encontro Etiquetas2x6_motor.exe.");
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

        fields["lote"].Text = "0000";
        fields["cantidad_etiquetas"].Text = CANTIDAD_ETIQUETAS_VALOR_DEFECTO;
        lastAutoLoadedCode = "";
        ShowAllFieldGuidesIfEmpty();
        UpdateBarcode();
    }

    private void RefreshProviders()
    {
        try
        {
            string json = RunEngine("--provider-codes");
            string selected = savedProviders.SelectedItem == null ? "" : savedProviders.SelectedItem.ToString();
            savedProviders.Items.Clear();

            foreach (object provider in serializer.Deserialize<List<object>>(json))
            {
                savedProviders.Items.Add(provider.ToString());
            }

            if (!string.IsNullOrWhiteSpace(selected) && savedProviders.Items.Contains(selected))
            {
                savedProviders.SelectedItem = selected;
            }
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }

    private void RefreshLogisticCodes()
    {
        try
        {
            string json = RunEngine("--logistic-codes");
            string selected = savedLogisticCodes.SelectedItem == null ? "" : savedLogisticCodes.SelectedItem.ToString();
            savedLogisticCodes.Items.Clear();

            foreach (object code in serializer.Deserialize<List<object>>(json))
            {
                savedLogisticCodes.Items.Add(code.ToString());
            }

            if (!string.IsNullOrWhiteSpace(selected) && savedLogisticCodes.Items.Contains(selected))
            {
                savedLogisticCodes.SelectedItem = selected;
            }
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
        }
    }

    private string SelectedCodeFromCombo(ComboBox combo)
    {
        if (combo.SelectedItem == null)
        {
            return "";
        }

        string text = combo.SelectedItem.ToString().Trim();
        int separator = text.IndexOf(" - ");
        if (separator >= 0)
        {
            return text.Substring(0, separator).Trim();
        }

        return text;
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
        RequireDigitsExact("codigo_logistico", "codigo logistico", LIMITE_CODIGO_LOGISTICO);
        RequireNotEmpty("denominacion", "denominacion");
        RequireMaxLength("denominacion", "denominacion", LIMITE_DENOMINACION);
        RequireDigitsExact("proveedor", "proveedor", LIMITE_PROVEEDOR);
        RequireLote();
        RequireDigitsExact("pedido", "pedido", LIMITE_PEDIDO);
        RequireFechaExpedicion();
        RequireNumberRange("bultos", "bultos", 1, 99);
        RequireNumberRange("cantidad_estandar", "cantidad estandar", 1, 99);
        RequireCantidadPresente();
        RequirePesoAprox();
        RequireNumberRange("cantidad_etiquetas", "cantidad de etiquetas", CANTIDAD_ETIQUETAS_MINIMA, CANTIDAD_ETIQUETAS_MAXIMA);
    }

    private void NormalizeFieldsBeforeSubmit()
    {
        NormalizeProveedor();
        NormalizePedido();
        NormalizeLoteDefault();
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

    private bool TryGetPrintPlan(
        out int cantidadIndicada,
        out int etiquetasConCopia,
        out int totalEtiquetas,
        out int totalHojas)
    {
        cantidadIndicada = 0;
        etiquetasConCopia = 0;
        totalEtiquetas = 0;
        totalHojas = 0;

        if (!int.TryParse(fields["cantidad_etiquetas"].Text.Trim(), out cantidadIndicada)
            || cantidadIndicada < CANTIDAD_ETIQUETAS_MINIMA
            || cantidadIndicada > CANTIDAD_ETIQUETAS_MAXIMA)
        {
            return false;
        }

        etiquetasConCopia = cantidadIndicada * COPIAS_POR_ETIQUETA;
        totalEtiquetas = etiquetasConCopia + ETIQUETAS_HOJA_ADICIONAL;

        // El motor pagina primero las etiquetas solicitadas y despues crea
        // una hoja independiente con las 12 etiquetas adicionales.
        totalHojas = ((etiquetasConCopia + ETIQUETAS_POR_HOJA - 1) / ETIQUETAS_POR_HOJA) + 1;
        return true;
    }

    private string PrintSummaryDetail(int cantidadIndicada, int etiquetasConCopia, int totalHojas)
    {
        string indicada = cantidadIndicada == 1 ? "indicada" : "indicadas";
        string hojas = totalHojas == 1 ? "hoja A4" : "hojas A4";

        return cantidadIndicada + " " + indicada + " × 2 = " + etiquetasConCopia
            + " (original + 1 copia)\n+ 12 etiquetas en hoja adicional | "
            + totalHojas + " " + hojas;
    }

    private void SetPrintSummaryStyle(Color background, Color border, Color titleColor)
    {
        printSummaryBorderColor = border;
        printSummaryPanel.BackColor = background;
        printSummaryTitle.BackColor = background;
        printSummaryDetail.BackColor = background;
        printSummaryTitle.ForeColor = titleColor;
        printSummaryPanel.Invalidate();
    }

    private void UpdatePrintSummary()
    {
        int cantidadIndicada;
        int etiquetasConCopia;
        int totalEtiquetas;
        int totalHojas;

        if (TryGetPrintPlan(out cantidadIndicada, out etiquetasConCopia, out totalEtiquetas, out totalHojas))
        {
            SetPrintSummaryStyle(RESUMEN_FONDO, RESUMEN_BORDE, RESUMEN_TITULO_COLOR);
            printSummaryTitle.Text = "SE IMPRIMIRÁN " + totalEtiquetas + " ETIQUETAS";
            printSummaryDetail.Text = PrintSummaryDetail(cantidadIndicada, etiquetasConCopia, totalHojas);
        }
        else
        {
            SetPrintSummaryStyle(RESUMEN_ERROR_FONDO, RESUMEN_ERROR_BORDE, RESUMEN_ERROR_COLOR);
            printSummaryTitle.Text = "CANTIDAD NO VÁLIDA";
            printSummaryDetail.Text = "Introduce un número entero entre 1 y 400.";
        }
    }

    private void ShowPrintProgress()
    {
        int cantidadIndicada;
        int etiquetasConCopia;
        int totalEtiquetas;
        int totalHojas;

        if (!TryGetPrintPlan(out cantidadIndicada, out etiquetasConCopia, out totalEtiquetas, out totalHojas))
        {
            UpdatePrintSummary();
            return;
        }

        SetPrintSummaryStyle(RESUMEN_PROCESO_FONDO, RESUMEN_PROCESO_BORDE, RESUMEN_PROCESO_COLOR);
        printSummaryTitle.Text = "GENERANDO " + totalEtiquetas + " ETIQUETAS...";
        printSummaryDetail.Text = "Preparando " + totalHojas + " hojas A4. Espera un momento.";
        printSummaryPanel.Refresh();
    }

    private void ShowPrintSuccess()
    {
        int cantidadIndicada;
        int etiquetasConCopia;
        int totalEtiquetas;
        int totalHojas;

        if (!TryGetPrintPlan(out cantidadIndicada, out etiquetasConCopia, out totalEtiquetas, out totalHojas))
        {
            UpdatePrintSummary();
            return;
        }

        SetPrintSummaryStyle(RESUMEN_EXITO_FONDO, RESUMEN_EXITO_BORDE, RESUMEN_EXITO_COLOR);
        printSummaryTitle.Text = "PDF LISTO: " + totalEtiquetas + " ETIQUETAS";
        printSummaryDetail.Text = PrintSummaryDetail(cantidadIndicada, etiquetasConCopia, totalHojas);
    }

    private void ShowPrintError()
    {
        SetPrintSummaryStyle(RESUMEN_ERROR_FONDO, RESUMEN_ERROR_BORDE, RESUMEN_ERROR_COLOR);
        printSummaryTitle.Text = "NO SE PUDO GENERAR EL PDF";
        printSummaryDetail.Text = "Revisa el mensaje de error y vuelve a intentarlo.";
    }

    private void NormalizeFieldOnEnter(string name)
    {
    }

    private void NormalizeFieldOnLeave(string name)
    {
        if (name == "cantidad_presente")
        {
            fields[name].Text = CantidadPresenteVisible(fields[name].Text);
        }
        else if (name == "fecha_expedicion")
        {
            NormalizeFechaExpedicion();
        }
        else if (name == "lote")
        {
            NormalizeLoteDefault();
        }
        else if (name == "proveedor")
        {
            NormalizeProveedor();
        }
        else if (name == "pedido")
        {
            NormalizePedido();
        }
    }

    private void NormalizeProveedor()
    {
        string value = fields["proveedor"].Text.Trim();
        if (string.IsNullOrWhiteSpace(value) || !IsDigits(value))
        {
            return;
        }

        if (value.Length < LIMITE_PROVEEDOR)
        {
            fields["proveedor"].Text = value.PadLeft(LIMITE_PROVEEDOR, '0');
        }
    }

    private void NormalizePedido()
    {
        string value = fields["pedido"].Text.Trim();
        if (string.IsNullOrWhiteSpace(value) || !IsDigits(value))
        {
            return;
        }

        if (value.Length < LIMITE_PEDIDO)
        {
            fields["pedido"].Text = value.PadLeft(LIMITE_PEDIDO, '0');
        }
    }

    private void NormalizeLoteDefault()
    {
        if (string.IsNullOrWhiteSpace(fields["lote"].Text))
        {
            fields["lote"].Text = "0000";
        }
    }

    private string CantidadPresenteVisible(string value)
    {
        value = OnlyDigits(value);
        if (string.IsNullOrWhiteSpace(value))
        {
            return "";
        }

        int number;
        if (int.TryParse(value, out number) && number >= 1 && number <= 99)
        {
            return number.ToString();
        }

        return value;
    }

    private string CantidadPresenteInterna()
    {
        string value = fields["cantidad_presente"].Text.Trim();
        int number;
        if (IsDigits(value) && int.TryParse(value, out number) && number >= 1 && number <= 99)
        {
            return number.ToString("D6");
        }

        return value;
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

            e.Handled = e.KeyChar != ',' || box.Text.Contains(",");
        }
    }

    private void MoveNextFieldWithEnter(KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        SelectNextControl(ActiveControl, true, true, true, true);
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
        if (name == "denominacion") return LIMITE_DENOMINACION;
        if (name == "proveedor") return LIMITE_PROVEEDOR;
        if (name == "lote") return LIMITE_LOTE_VERSION;
        if (name == "pedido") return LIMITE_PEDIDO;
        if (name == "fecha_expedicion") return LIMITE_FECHA_EXPEDICION;
        if (name == "bultos") return LIMITE_BULTOS;
        if (name == "cantidad_estandar") return LIMITE_CANTIDAD_ESTANDAR;
        if (name == "cantidad_presente") return LIMITE_CANTIDAD_PRESENTE_VISIBLE;
        if (name == "peso_aproximado") return LIMITE_PESO_APROX;
        if (name == "cantidad_etiquetas") return LIMITE_CANTIDAD_ETIQUETAS;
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

    private void RequireLote()
    {
        string value = fields["lote"].Text.Trim();
        if (!IsDigits(value) || value.Length < 1 || value.Length > LIMITE_LOTE_VERSION)
        {
            FocusInvalidField("lote");
            throw new Exception("El campo lote/version debe tener de 1 a 4 numeros. Si esta vacio se usa 0000.");
        }
    }

    private void RequireFechaExpedicion()
    {
        string value = fields["fecha_expedicion"].Text.Trim();
        if (value.Length != 5 || value[2] != '/')
        {
            FocusInvalidField("fecha_expedicion");
            throw new Exception("La fecha de expedicion debe tener el formato 01/00 hasta 54/99, por ejemplo 23/02.");
        }

        string firstPart = value.Substring(0, 2);
        string secondPart = value.Substring(3, 2);
        if (!IsDigits(firstPart) || !IsDigits(secondPart))
        {
            FocusInvalidField("fecha_expedicion");
            throw new Exception("La fecha de expedicion solo acepta numeros separados por /.");
        }

        int first = int.Parse(firstPart);
        int second = int.Parse(secondPart);
        if (first < 1 || first > 54 || second < 0 || second > 99)
        {
            FocusInvalidField("fecha_expedicion");
            throw new Exception("La fecha de expedicion debe estar entre 01/00 y 54/99.");
        }
    }

    private void RequireNumberRange(string name, string label, int min, int max)
    {
        string value = fields[name].Text.Trim();
        int number;
        if (!IsDigits(value) || !int.TryParse(value, out number) || number < min || number > max)
        {
            FocusInvalidField(name);
            throw new Exception("El campo " + label + " debe ser un numero entre " + min + " y " + max + ".");
        }
    }

    private void RequireCantidadPresente()
    {
        string value = fields["cantidad_presente"].Text.Trim();
        int number;
        if (!IsDigits(value) || !int.TryParse(value, out number) || number < 1 || number > 99)
        {
            FocusInvalidField("cantidad_presente");
            throw new Exception("Cantidad presente debe ser un numero entre 1 y 99. Se guardara con 6 digitos, por ejemplo 000001.");
        }
    }

    private void RequirePesoAprox()
    {
        string value = fields["peso_aproximado"].Text.Trim();
        if (string.IsNullOrWhiteSpace(value) || value.StartsWith(",") || value.EndsWith(","))
        {
            FocusInvalidField("peso_aproximado");
            throw new Exception("Peso aproximado debe ser decimal con coma, por ejemplo 0,110.");
        }

        bool commaSeen = false;
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (c == ',')
            {
                if (commaSeen)
                {
                    FocusInvalidField("peso_aproximado");
                    throw new Exception("Peso aproximado solo puede tener una coma decimal.");
                }

                commaSeen = true;
            }
            else if (!char.IsDigit(c))
            {
                FocusInvalidField("peso_aproximado");
                throw new Exception("Peso aproximado solo acepta numeros y coma decimal.");
            }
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

        guideLabels[name].BackColor = COLOR_CAMPO_EDITABLE;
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

        guideLabels[name].Visible =
            !fields[name].Focused &&
            string.IsNullOrWhiteSpace(fields[name].Text);
    }

    private string FieldGuideText(string name)
    {
        if (name == "codigo_logistico") return GUIA_CODIGO_LOGISTICO;
        if (name == "denominacion") return GUIA_DENOMINACION;
        if (name == "proveedor") return GUIA_PROVEEDOR;
        if (name == "lote") return GUIA_LOTE_VERSION;
        if (name == "pedido") return GUIA_PEDIDO;
        if (name == "fecha_expedicion") return GUIA_FECHA_EXPEDICION;
        if (name == "bultos") return GUIA_BULTOS;
        if (name == "cantidad_estandar") return GUIA_CANTIDAD_ESTANDAR;
        if (name == "cantidad_presente") return GUIA_CANTIDAD_PRESENTE;
        if (name == "peso_aproximado") return GUIA_PESO_APROX;
        if (name == "cantidad_etiquetas") return GUIA_CANTIDAD_ETIQUETAS;

        return "";
    }

    private int FieldGuideFontSize(string name)
    {
        if (name == "codigo_logistico") return TAM_GUIA_CODIGO_LOGISTICO;
        if (name == "denominacion") return TAM_GUIA_DENOMINACION;
        if (name == "proveedor") return TAM_GUIA_PROVEEDOR;
        if (name == "lote") return TAM_GUIA_LOTE_VERSION;
        if (name == "pedido") return TAM_GUIA_PEDIDO;
        if (name == "fecha_expedicion") return TAM_GUIA_FECHA_EXPEDICION;
        if (name == "bultos") return TAM_GUIA_BULTOS;
        if (name == "cantidad_estandar") return TAM_GUIA_CANTIDAD_ESTANDAR;
        if (name == "cantidad_presente") return TAM_GUIA_CANTIDAD_PRESENTE;
        if (name == "peso_aproximado") return TAM_GUIA_PESO_APROX;
        if (name == "cantidad_etiquetas") return CANTIDAD_ETIQUETAS_GUIA_TAMANO_LETRA;

        return 10;
    }

    private async void GeneratePdf()
    {
        string tempJson = "";
        try
        {
            tempJson = WriteTempJson();
            status.Text = "Generando PDF...";
            status.Refresh();
            ShowPrintProgress();
            if (generateButton != null)
            {
                generateButton.Enabled = false;
            }
            Cursor = Cursors.WaitCursor;

            string jsonPath = tempJson;
            await Task.Run(delegate
            {
                RunEngine("--generate \"" + jsonPath + "\"");
            });

            status.Text = "PDF generado correctamente";
            ShowPrintSuccess();
        }
        catch (Exception ex)
        {
            ShowPrintError();
            MessageBox.Show(ex.Message, "Etiquetas2x6", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!string.IsNullOrWhiteSpace(tempJson) && File.Exists(tempJson))
            {
                File.Delete(tempJson);
            }

            Cursor = Cursors.Default;
            if (generateButton != null)
            {
                generateButton.Enabled = true;
            }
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
            string provider = SelectedCodeFromCombo(savedProviders);
            string json = RunEngine("--load-provider \"" + provider + "\"");
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(json);

            if (data == null || data.Count == 0 || !data.ContainsKey("proveedor"))
            {
                MessageBox.Show("Ese proveedor no esta guardado.", "Etiquetas2x6", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshProviders();
                return;
            }

            fields["proveedor"].Text = data["proveedor"] != null ? data["proveedor"].ToString() : "";
            NormalizeProveedor();
            ShowFieldGuideIfEmpty("proveedor");
            UpdateBarcode();
            status.Text = data.ContainsKey("fabricante")
                ? "Proveedor cargado: " + fields["proveedor"].Text.Trim() + " - " + data["fabricante"]
                : "Proveedor cargado: " + fields["proveedor"].Text.Trim();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Etiquetas2x6", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSelectedLogisticCode()
    {
        if (savedLogisticCodes.SelectedItem == null)
        {
            return;
        }

        try
        {
            string code = SelectedCodeFromCombo(savedLogisticCodes);
            string json = RunEngine("--load \"" + code + "\"");
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(json);

            if (data == null || data.Count == 0)
            {
                MessageBox.Show("Ese codigo logistico no esta en la base.", "Etiquetas2x6", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshLogisticCodes();
                return;
            }

            SetData(data);
            lastAutoLoadedCode = code;
            status.Text = "Codigo logistico cargado: " + code;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Etiquetas2x6", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AutoLoadByCodigoLogistico()
    {
        if (settingData || !fields.ContainsKey("codigo_logistico"))
        {
            return;
        }

        string code = fields["codigo_logistico"].Text.Trim();
        if (code.Length != LIMITE_CODIGO_LOGISTICO || !IsDigits(code))
        {
            return;
        }

        if (code == lastAutoLoadedCode)
        {
            return;
        }

        try
        {
            string json = RunEngine("--load \"" + code + "\"");
            Dictionary<string, object> data = serializer.Deserialize<Dictionary<string, object>>(json);
            if (data == null || data.Count == 0)
            {
                lastAutoLoadedCode = code;
                status.Text = "Codigo no encontrado en la base: " + code;
                return;
            }

            SetData(data);
            lastAutoLoadedCode = code;
            status.Text = "Denominacion cargada: " + code;
        }
        catch (Exception ex)
        {
            status.Text = ex.Message;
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



