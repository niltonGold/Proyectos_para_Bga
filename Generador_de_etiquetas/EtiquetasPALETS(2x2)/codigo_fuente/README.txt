CARPETA DE CODIGO FUENTE
========================

Esta carpeta existe para poder modificar la aplicacion cuando haga falta.

Archivos:

- Etiquetas2x2_pdf.py
  Motor que genera el PDF, guarda/carga datos y define las posiciones de la etiqueta.
  La cantidad elegida en la ventana puede ser de 1 a 400 etiquetas y se reparte
  automaticamente en hojas de 4 etiquetas como maximo.

- Etiquetas2x2_app.cs
  Interfaz grafica nativa de Windows.

- logo.png
  Logo usado al recompilar el motor.

- etiqueta.ico
  Icono conservado del proyecto anterior para futuras compilaciones o accesos directos.

- recompilar.bat
  Doble clic para volver a generar los ejecutables finales:
  ../ejecutables/Etiquetas2x2.exe
  ../ejecutables/Etiquetas2x2_motor.exe

Carpetas principales:

- ../codigo_fuente
  Aqui se modifica el codigo.

- ../ejecutables
  Aqui queda el programa que se usa:
  Etiquetas2x2.exe
  Etiquetas2x2_motor.exe
  logo.png
  etiquetas_db_codigos_logisticos.db
  etiquetas_db_proveedores.db

- ../pdf para imprimir
  Aqui queda el PDF listo para imprimir:
  Etiquetas2x2.pdf

Uso cuando se quiera modificar:

1. Modifica Etiquetas2x2_pdf.py o Etiquetas2x2_app.cs.
2. Ejecuta recompilar.bat.
3. Abre ../ejecutables/Etiquetas2x2.exe para probar.

Nota:

No borres las bases de datos de ../ejecutables si quieres conservar los codigos guardados.
