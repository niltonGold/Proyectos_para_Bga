CARPETA DE CODIGO FUENTE
========================

Esta carpeta existe para poder modificar la aplicacion cuando haga falta.

Archivos:

- Etiquetas2x6_pdf.py
  Motor que genera el PDF, carga datos y define las posiciones de la etiqueta.
  La cantidad elegida en la ventana puede ser de 1 a 400. Se imprime el doble
  de esa cantidad y siempre una hoja adicional con 12 etiquetas. El total real
  es cantidad x 2 + 12. Cada hoja admite 12 posiciones como maximo.

- Etiquetas2x6_app.cs
  Interfaz grafica nativa de Windows.
  Muestra un resumen de impresion con las etiquetas indicadas, las copias,
  las 12 etiquetas adicionales, el total real y el numero de hojas A4.
  El resumen tambien informa si el PDF se esta generando, si termino bien
  o si se produjo un error.

- logo.png
  Logo usado al recompilar el motor.

- recompilar.bat
  Doble clic para volver a generar los ejecutables finales:
  ../ejecutables/Etiquetas2x6.exe
  ../ejecutables/Etiquetas2x6_motor.exe
  Busca Python del usuario actual e instala PyInstaller en .build_tools si falta.
  La primera ejecucion puede necesitar acceso a Internet. Para compilar sin
  abrir la ventana al terminar: recompilar.bat --no-launch

Carpetas principales:

- ../codigo_fuente
  Aqui se modifica el codigo.

- ../ejecutables
  Aqui queda el programa que se usa:
  Etiquetas2x6.exe
  Etiquetas2x6_motor.exe
  logo.png
  etiquetas_db_codigos_logisticos.db
  etiquetas_db_proveedores.db

- ../pdf para imprimir
  Aqui queda el PDF listo para imprimir:
  Etiquetas2x6.pdf

Uso cuando se quiera modificar:

1. Modifica Etiquetas2x6_pdf.py o Etiquetas2x6_app.cs.
2. Ejecuta recompilar.bat.
3. Abre ../ejecutables/Etiquetas2x6.exe para probar.

Nota:

No borres las bases de datos de ../ejecutables si quieres conservar los datos usados por el programa.
