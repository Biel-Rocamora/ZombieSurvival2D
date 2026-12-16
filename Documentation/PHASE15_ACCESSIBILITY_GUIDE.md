# Accesibilidad y rendimiento

## Opciones

Las opciones se guardan con GUARDAR OPCIONES. Los ajustes de audio y accesibilidad se previsualizan en el menu. La pantalla completa se aplica al guardar. Los datos se conservan en Profile/settings.json bajo Application.persistentDataPath; los perfiles anteriores reciben valores predeterminados en los campos nuevos.

| Opcion | Alcance |
| --- | --- |
| Escala 100-150 % | Texto, botones, campos y HUD. Los paneles permiten desplazamiento. |
| Contraste | Texto secundario y nombres de indicadores; se conservan numero y simbolo. |
| Sensibilidad 0,25-3 | Suavizado angular del stick de apuntado, independiente del tiempo entre frames. El raton apunta a una posicion absoluta. |
| Reducir efectos | Detiene el fondo animado y omite emision de particulas. Conserva audio, animacion de actores y reglas. |
| Volumen | General, musica y efectos independientes. |
| Sincronizacion 10-30 Hz | Frecuencia de snapshots del anfitrion; no cambia simulacion/fisica ni autoridad. |

## Controles

Teclado: selecciona una accion y pulsa una tecla. Escape cancela y permanece reservado para pausa/retorno. Disparo y cuerpo a cuerpo aceptan tambien clic izquierdo, derecho o central. Las teclas repetidas se intercambian; al sustituir un boton del raton por una tecla ocupada se pide elegir una libre, para evitar asignar un raton a una accion de teclado.

Mando: pulsa una fila para recorrer los botones disponibles. Las seis acciones de combate/interaccion se pueden intercambiar. El dispositivo sigue asignado a su propio jugador local; cambiar una asignacion no comparte dispositivos. Los menus conservan sus propios controles estables.

| Uso en menu | Control |
| --- | --- |
| Cambiar fila | Cruceta o stick arriba/abajo |
| Aceptar / cambiar boton de juego | A |
| Volver | B |
| Ajustar slider, tema o cantidad | Izquierda/derecha |
| Escribir sin teclado | Elegir caracter con izquierda/derecha, A anade y X borra |
| Pausa | Start |

Los avisos de oleada, recarga, reaparicion, compra y resultado incluyen texto. El juego no tiene sacudidas de camara. La identificacion combina numero, nombre, flecha y color.

## Rendimiento y limites de la evidencia

A* reutiliza costes, padres, nodos visitados y cola por NavigationGrid. Cada zombi conserva su lista de ruta. Las consultas son sincronas en el hilo principal; estos buffers no son una API concurrente. Los recálculos se escalonan en cinco grupos, con un retraso inicial maximo de 80 ms al adquirir un objetivo. Ataques y movimiento siguen usando fisica autoritativa.

Se conserva el pool de 192 sprites y 24 voces por escena. El audio reutiliza un array para consultar camaras. Interpolacion fisica y replicas mantienen el comportamiento previo.

La prueba de carga usa cuatro jugadores quietos, cuatro camaras y 25 enemigos normales/corredores/tanques/toxicos durante ocho segundos. Se excluyen explosivos para mantener la poblacion estable. Registra media y percentil 95 de los tiempos reales del editor, junto con CPU/GPU y numero de busquedas. No equivale a certificar 60 FPS en el ejecutable durante combate intenso, en todos los mapas o en otros equipos. Los informes PHASE15_* conservan el resultado exacto de cada comprobacion.

Pendientes de la validacion final del proyecto: partida LAN entre ordenadores diferentes, mandos fisicos y medicion del ejecutable durante una partida completa. Relay por codigo sigue requiriendo configurar servicios.
