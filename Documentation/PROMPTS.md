# Registro de prompts
## 2026-12-14 — Primera petición de implementación
Usuario: leer Documentation/MASTER_PROMPT.md completo; seguir el orden del punto 33; ejecutar únicamente fases 1 y 2, crear los siete documentos académicos, Core y ScriptableObjects, generador idempotente con menú Tools/Zombie Survival/Generate Complete Project, movimiento físico en ocho direcciones, apuntado, carrera, esquiva y cámara; realizar un commit por fase e indicar pruebas de Unity. No avanzar a fase 3.
Resultado fase 1: arquitectura y generador base escritos, configuración existente inspeccionada. Resultado de ejecución del editor se registra en TEST_RESULTS.md.
No se han solicitado cambios adicionales ni utilizado otros agentes.
Resultado fase 2: código de movimiento/cámara, ampliación del generador, assets de configuración y validaciones de editor creados. Ver TEST_RESULTS.md para distinguir comprobaciones ejecutadas y pendientes.
Verificación final: generación real e idempotencia superadas; cinco casos físicos superados en Unity. Pendientes las pruebas manuales de teclado/ratón, cámara y flujo Bootstrap.

## 2026-12-15 — Continuación
Prompt del usuario: «Continua».
Interpretación contextual: avanzar a la siguiente fase del punto 33, la Fase 3 (armas), y detenerse antes de la Fase 4.
Objetivo: siete armas configurables, munición, recarga, cambio, efectos básicos, proyectiles y cuchillo integrados con el jugador.
Se conserva la documentación y los recursos de las fases anteriores. Resultado y evidencias se registran al terminar las comprobaciones.
Resultado de «Continua»: Fase 3 implementada y generada; trece comprobaciones de armas/integración e idempotencia superadas en Unity. Sin avanzar a Fase 4.

## 2026-12-15 — Fases 4 y 5 y GitHub
Usuario: subir los commits al repositorio https://github.com/Biel-Rocamora/ZombieSurvival2D.git y realizar las fases 4 y 5 propuestas.
Tras corregir la configuración del entorno, «Continua pues» mantiene esa autorización.
Se detectó código parcial de Fase 4 ya presente, que se revisó e integró sin descartarlo.
Resultado Fase 4: seis tipos de zombi, A*, combate/daño, veneno, explosiones, recompensas y escena ZombiesTest.
Resultado de Fase 5: ProceduralTest, generador por semilla, validación de conectividad, Tilemaps físicos y descripción con checksum. Suite de cien semillas e integración real ejecutada. Sin avanzar a Fase 6.

## 2026-12-15 — Fase 6 y consulta de diseño
Usuario: los push los hará manualmente con el comando entregado al final; pide continuar y pregunta si el diseño es definitivo.
Respuesta: los recursos actuales son provisionales; ambientaciones en Fase 12, interfaces en Fase 13 y acabado audiovisual en Fase 14.
Se continúa únicamente con Fase 6, multijugador para dos jugadores. No se realizan nuevos intentos de push.

2026-12-15: «Continua» autoriza las fases 7, 8 y 9 en orden. Fase 7 completada antes de iniciar la 8; push manual.

Fase 8 completada en orden tras commit de Fase 7; sin modificar la autorización de push manual.

2026-12-15 - Continuación autorizada por el usuario tras acordar priorizar fases 7, 8 y 9 con el presupuesto restante. Prompt literal: «Continua». Objetivo de Fase 9: cerrar el ciclo competitivo y volver a jugar. Se mantienen los pushes manuales y se posponen oleadas, tiendas y acabado a sus fases correspondientes.

2026-12-15 - Prompt literal: «continua». Objetivo de esta iteración: Fase 10, oleadas compartidas entre local y LAN, sin adelantar compras o mejoras de Fase 11. Se sigue el apartado 16 del prompt maestro y se mantiene el push manual por el usuario.

2026-12-15 - Prompt literal: «Continua». Se desarrolla la Fase 11 después del commit 45b8176. Alcance: economía, tienda y mejoras; precios y efectos del prompt maestro. Al no existir precios para consumibles en el maestro, se eligen y documentan 250 monedas por reserva completa y 300 por 50 HP. Se conserva el push manual por el usuario.

2026-12-15 - Prompt literal: «continua». Objetivo: Fase 12 tras el commit c22b1f2, ciudad abandonada, hospital infectado y base militar. Se comparten generación y reglas, con selección de tema en LAN/local y escena de recorrido individual. Ante la caída del controlador de escritorio se solicitó refrescar Unity; respuesta del usuario: «He pulsado Ctrl+R en Unity». No se adelantan los menús finales ni las animaciones.
2026-12-15 - Prompt literal: «continua». Se desarrolla Fase 13 tras 2c4ecf2: menú principal, sala, HUD, tienda y victoria con estética oscura/neón, opciones persistentes, historial y créditos. La conexión online expone IP directa y el estado real de Relay; no se configura un servicio externo ni se presenta Relay como operativo. Fase 14 no iniciada.
2026-12-16 - Prompt literal: «Continua». Se desarrolla Fase 14 tras 250f3a8: recursos originales de audio/animación, eventos cosméticos locales y autoritativos, pooling y pruebas. Se mantienen los cambios del usuario fuera del commit y el push manual.

## 2026-12-16 - Continuacion
Usuario: «Continua donde te quedaste». Se inspecciona el repositorio real: Fase 14 cerrada en 54dc4ef. Se inicia el primer bloque de accesibilidad/optimizacion de Fase 15 y se documenta el bloqueo de acceso a Unity sin inventar resultados.

## 2026-12-16 - Continuacion de Fase 15
Usuario: «Continua». Se completa el bloque de controles de combate/tienda/clasificacion y botones de mando, navegacion sin teclado en menus, indicadores legibles y reutilizacion/escalonado de A*. Se recupera el acceso al editor, se ejecutan pruebas reales de entrada e interfaz y se miden cuatro vistas con 25 enemigos vivos. Se conservan fallos de pruebas y su correccion. La bateria incluye zombis, local, interfaz y cuatro procesos de red. No se realiza push.

## 2026-12-16: mapas reconocibles
Usuario: el juego ha mejorado, pero los mapas parecen backrooms de colores; deben reconocerse como ciudad, hospital y entorno militar postapocalipticos y llamar la atencion. Pregunta adicional sobre la solucion de municion.
Decision: cambiar la distribucion fisica de cada tema y crear objetos de mayor detalle. Las cajas de municion existentes se conservan; se verifica reserva, recarga y expiracion del cooldown, y se hace visible la recogida en el HUD.
Prompt de arte: atlas ilustrado de supervivencia postapocaliptica, vista superior, fondo transparente, 18 objetos aislados y centrados en seis columnas por tres filas; contornos definidos, materiales envejecidos, oxido y colores legibles. Fila ciudad: coche calcinado, autobus, camion accidentado, tienda en ruinas, marquesina, barricada. Fila hospital: cama y monitor, mesa de quirofano con lampara, escaner CT, recepcion, ambulancia, armario medico. Fila militar: tanque, torre de vigilancia, sacos y ametralladora, tienda de suministros, blindado, cajas de municion. Sin textos ni cuadricula en la imagen. Se genera una segunda variante para probar limpieza de halos sin alterar el orden; la primera es la elegida despues de inspeccionarla en el motor.

2026-12-17: usuario solicita modo separado de entrenamiento individual desde menu, probar los tres mapas, generar zombis, armas y funciones. Implementacion: sandbox offline sin registro competitivo, panel pausado F1/Select y controles de pruebas; verificar tambien aislamiento del historial y regreso a multijugador.

2026-12-17: usuario pide modernizar menus, demasiado rectangulares, y colores mas atractivos. Se aplica una paleta azul noche/menta/coral/lavanda/ambar, tarjetas de modos, esquinas suaves, fondo con luces difusas y transiciones compatibles con efectos reducidos. Revision en vista compacta y ampliada; conservar mando, accesibilidad y flujos reales.

2026-12-17: usuario pide reducir repeticion y mala ubicacion de objetos, en particular paradas de autobus en medio de la calle, eliminar manchas circulares poco naturales y revisar los otros mapas. Se implementan ubicaciones por funcion, limites y separacion, orientacion de vehiculos, patios de carga y desgaste integrado por superficie; revisar capturas y verificar conectividad y sincronizacion.

2026-12-17 - Usuario: algunas imagenes, incluido el coche rojo, se ven estiradas y pueden variar al cambiar de resolucion. Implementacion: preservar proporcion del arte, ajustar limites transparentes y comprobar camara en distintos formatos y pantalla dividida.

2026-12-17 - Usuario: identificar caja de municion y tienda sin letras; mantener nombres de edificios/calles corrigiendo posiciones, y alinear pasos de peatones y otras marcas con el entorno. Implementacion y pruebas descritas en SIGNAGE_ALIGNMENT.md.
