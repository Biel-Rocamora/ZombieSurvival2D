# Mapas con identidad postapocaliptica — 2026-12-16

Peticion del usuario: que ciudad, hospital y entorno militar se reconozcan al verlos, con una presentacion mas llamativa y evitando la sensacion de salas iguales cambiadas de color.

| Tema | Distribucion fisica | Senales visuales |
|---|---|---|
| Ciudad abandonada | Nueve manzanas con edificios de paredes finas y puertas, calles anchas y aceras | Pasos de peatones, lineas de carril, coches calcinados, autobuses, camiones, ruinas y marquesinas |
| Hospital infectado | Doce alas clinicas conectadas por una espina central y pasillos transversales | Camas con monitor, quirofanos, escaneres, recepcion, ambulancia, cruces, rutas de colores y cuarentena |
| Base militar | Seis edificios rodeando un patio de operaciones abierto | Helipuerto despejado, tanques, blindados, torres, sacos, tiendas, armeria, huellas y perimetro vallado |

Los tres comparten grietas, suciedad, sangre localizada, vegetacion y restos. La decoracion del suelo se agrupa en un mesh por mapa; luces cosmeticas limitadas a doce. Reducir efectos mantiene las luces estaticas. Los objetos mayores tienen huellas fisicas reales, y se comprueba la conectividad tras colocarlos.

## Arte

`Assets/Generated/Resources/WorldSceneryAtlas.png` contiene dieciocho objetos ilustrados originales generados con IA y revisados dentro del motor. El atlas tiene seis columnas y tres filas, una por ambientacion. SceneryAtlas asigna cada region al objeto correspondiente; las dimensiones de los colliders proceden de MapLayoutGenerator.PropSize.

La disposicion, las marcas de suelo, los textos, los puntos seguros y las reglas de colision se crean mediante codigo determinista. La imagen aporta las ilustraciones de objetos, sin decidir rutas ni puntos de juego. Se conservan los recursos antiguos como referencias historicas; el atlas ilustrado es el que usa esta version durante las partidas.

Los puntos de aparicion muestran calles, cruces de pasillos o el patio militar desde el comienzo. El helipuerto se reserva para que no quede ocupado por decoracion.

## Municion

Las cajas turquesas reponen dos cargadores de **reserva** de cada arma de fuego, hasta su limite. La recogida es automatica a 1,1 unidades, con veinte segundos por jugador entre recogidas. Se debe recargar el cargador con R o con la accion reasignada. El HUD avisa de las balas recibidas y muestra una indicacion si no quedan balas ni reserva. La reserva se sincroniza desde el anfitrion.

## Compatibilidad y pruebas

Esta distribucion usa formato de mapa **3** y protocolo **8**. Todos los equipos deben actualizar la carpeta completa del juego.

- `Tools > Zombie Survival > Validate Themed Worlds and Ammo`: determinismo, conectividad, puntos seguros, atlas, colisiones y uso real de la municion en las tres ambientaciones; exporta vistas de juego y generales.
- `Tools > Zombie Survival > Validate PvP Shop and Illustrated Art`: regresion de tienda, combate y objetivos PvP/Supervivencia.
- `Tools > Zombie Survival > Validate Themed Worlds Network (three themes)`: cuatro procesos independientes en cada ambientacion.

Las capturas actuales se guardan en `ThemeIdentityPreviews/`. Los resultados de esta entrega se registran en los informes `THEME_*`; los informes `QUALITY_*` anteriores conservan la evidencia historica del bloque previo.

Entrega verificada el 17-12-2026: 300 mapas en Unity, 1224 combinaciones logicas del generador en harness .NET y tres partidas standalone de cuatro procesos. Tambien se comprueba victoria/revancha despues de descargar recursos. El primer fallo LAN de autoridad de municion se corrige antes de empaquetar. ZIP: Builds/ZombieSurvival2D-Postapocaliptico-LAN.zip. Falta repetir manualmente esta version entre ordenadores fisicos.
