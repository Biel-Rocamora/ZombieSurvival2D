# PvP y primera renovación visual — 2026-12-16

La elección del usuario para este bloque es **todos contra todos con zombis** y un aspecto **dibujado e ilustrado, con animaciones fluidas**. Esta decisión sustituye la dirección pixel art del prompt inicial para la presentación actual.

## Cómo jugar

- En la conexión LAN o en la sala, el anfitrión elige **PvP + ZOMBIS**. También está disponible en pantalla dividida.
- Gana quien consiga **10 bajas de jugadores**. Los zombis permanecen en el mapa y dan monedas, sin sumar al objetivo PvP.
- **Supervivencia** conserva el objetivo de 30 zombis y desactiva el daño entre jugadores.
- Se mantienen cinco segundos de reaparición y dos segundos de protección. En PvP la elección del punto de reaparición tiene en cuenta también a los rivales vivos.
- Para comprar, acércate al terminal naranja **TIENDA** y pulsa **E** (o la tecla reasignada; Y por defecto en mando). El alcance es de 2,5 unidades. La partida continúa mientras compras.
- El HUD indica distancia y dirección hacia la tienda más cercana. Fuera de alcance, pulsar la tecla muestra una indicación.
- Las cajas turquesas reponen automáticamente dos cargadores de reserva de cada arma de fuego al pasar cerca. Tienen un intervalo de veinte segundos por jugador; no rellenan el cargador equipado.

## Presentación

Personajes, armas, objetos y terminales usan dibujos originales rasterizados desde formas con contornos suaves. Las paredes muestran un borde según sus vecinos, en lugar de repetir ventanas o paneles en cada celda. Las texturas de suelo y paredes comparten un atlas por ambientación para conservar el renderizado por bloques.

Caminar y correr usan ocho fotogramas por ciclo, con balanceo y cambios suaves de escala. Se conserva la opción de reducir efectos. Las sombras y animaciones son cosméticas: no cambian los colliders ni la geometría del mapa.

Esta entrega es una primera base ilustrada funcional; las capturas permiten valorar la dirección artística y concretar posteriores mejoras.

## Compatibilidad y comprobación

El protocolo de red pasa a **7**. Todos los equipos deben usar el ejecutable actualizado completo, incluida su carpeta de datos.

Pruebas repetibles en Unity:

- `Tools > Zombie Survival > Validate PvP Shop and Illustrated Art`
- `Tools > Zombie Survival > Build LAN Test`
- `Tools > Zombie Survival > Validate PvP Network (four processes)`

Los informes de este bloque son `QUALITY_RULES_RESULTS.txt`, `QUALITY_BUILD_RESULTS.txt` y `QUALITY_NETWORK_RESULTS.txt`. Los resultados solo se consideran superados si el informe correspondiente termina en `PASSED`. Las capturas reales están en `QualityPreviews/`.

La prueba de cuatro procesos usa UDP de loopback en un equipo. Una nueva partida entre dos equipos físicos sigue siendo necesaria para confirmar el resultado en vuestra LAN.
