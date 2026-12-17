# Proporciones de objetos y camara

Revision del 17-12-2026. Las 18 ilustraciones conservan su relacion entre ancho y alto: TilemapBuilder aplica un unico factor de escala y ajusta el dibujo dentro del espacio reservado. Las posiciones, giros y colisiones del mapa se conservan.

WorldArtImport calcula limites alfa con margen de dos pixeles y guarda WorldSceneryBounds.json. El PNG original no se modifica. Las celdas se calculan sobre sus dimensiones reales, 1774 x 887, sin asumir divisibilidad exacta entre seis columnas y tres filas. El juego carga metadatos; no necesita leer pixeles de la textura durante la partida. La cache se reinicia al entrar en Play Mode, incluso sin recarga de dominio.

PlayerCameraController actualiza la relacion de aspecto desde el viewport real. Mantiene el zoom vertical y adapta el campo horizontal al cambiar la ventana, resolucion o distribucion de pantalla dividida.

La validacion en Unity comprueba escala uniforme y ajuste dentro de la reserva en los tres mapas, 300 semillas y tamanos adicionales de 48/128. Comprueba que una unidad horizontal y vertical ocupan los mismos pixeles en vistas de uno a cuatro jugadores y en capturas 1280x720, 1024x768 y 1920x810. Se conservan 21 capturas reales en ProportionPreviews y el resultado en PROPORTION_RESULTS.txt. Las pruebas incluyen colisiones, municion, recarga y revancha.

Esta correccion visual conserva mapa 4 y protocolo 9 de la revision de escenarios. El paquete debe extraerse completo.
