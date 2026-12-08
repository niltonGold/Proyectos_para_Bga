CARPETA DE CODIGO FUENTE
========================

Esta carpeta contiene lo necesario para modificar y recompilar la aplicacion.

Archivos principales:

- Etiquetas2x6_pdf.py
  Motor que lee el Excel de equipos Lorcet, genera el PDF y controla las posiciones de impresion.

- Etiquetas2x6_app.cs
  Ventana interactiva de Windows.

- logo.png
  Logo usado en la etiqueta.

- recompilar.bat
  Recompila y copia los ejecutables finales a ../ejecutables.

Carpeta de uso:

- ../ejecutables
  Aqui queda el programa final:
  Etiquetas2x6(Lorcet).exe
  Etiquetas2x6_motor.exe
  etiquetas_db_proveedores.db
  logo.png

La unica base de datos usada por esta version es etiquetas_db_proveedores.db.
Debe estar solo en ../ejecutables.

Flujo actual:

1. Abre ../ejecutables/Etiquetas2x6(Lorcet).exe.
2. Selecciona el Excel de equipos Lorcet desde la ventana.
3. Comprueba el resumen con los equipos encontrados y el total de etiquetas.
4. Elige el Proveedor en el desplegable.
5. Completa los campos comunes como Exp. y Cantidad.
6. Genera el PDF.

Cada equipo se imprime siempre dos veces: original + 1 copia.
Las dos etiquetas de cada equipo se generan de forma consecutiva.

El Excel de equipos debe tener exactamente estas columnas:

numero_de_serie
codigo_lorcet
denominacion_lorcet
numero_de_pedido
