# Zombie Survival 2D Multiplayer

## Senales y marcas alineadas

Tienda y municion se reconocen por pictogramas, sin rotulos flotantes. Nombres de edificios en paredes, calles en aceras despejadas y pasos de peatones centrados en la calzada. Guias hospitalarias ajustadas a pasillos y puertas. Detalles en [SIGNAGE_ALIGNMENT.md](Documentation/SIGNAGE_ALIGNMENT.md).


## Proporciones corregidas

Las ilustraciones conservan su proporcion original y la camara adapta su aspecto al viewport. Comprobado en 16:9, 4:3, panoramico y pantalla dividida de uno a cuatro jugadores. Detalles y capturas en [PROPORTIONS.md](Documentation/PROPORTIONS.md).


## Objetos y suelo integrados en el entorno

Las paradas de autobus se colocan en aceras, los vehiculos siguen los carriles y los camiones van a patios de carga. Se limita la repeticion y se protege el acceso a puertas, tiendas y puntos de aparicion. Hospital y base militar aplican reglas equivalentes por funcion del objeto. El desgaste utiliza grietas, rodadas y fragmentos discretos en lugar de grupos de manchas circulares. Consulta [SCENERY_PLACEMENT.md](Documentation/SCENERY_PLACEMENT.md). **Esta entrega requiere protocolo 9 y formato de mapa 4 en todos los equipos.**

## Menus renovados

Portada con tarjetas de modos, iconos circulares y acentos menta, coral, lavanda y ambar sobre azul noche. Los menus comparten paneles y controles redondeados, interruptores, fondo de luces suaves y transiciones que se desactivan con Efectos reducidos. Se conservan mando, alto contraste y escala de interfaz. Consulta [MODERN_MENUS.md](Documentation/MODERN_MENUS.md) y `Documentation/ModernMenuPreviews/`.

## Entrenamiento para un jugador

El menu principal incluye **ENTRENAMIENTO · 1 JUGADOR**. Elige Ciudad, Hospital o Base militar y entra sin conexion ni segundo jugador. **F1 / Select** abre un panel pausado para cambiar mapa, generar los seis tipos de zombi, activar oleadas, equipar armas, probar municion, salud, reaparicion, tienda y mejoras. Incluye invulnerabilidad y reserva infinita opcionales. No hay limite de bajas ni resultados guardados. Consulta [TRAINING.md](Documentation/TRAINING.md).

## Mapas postapocalipticos con identidad propia

La version actual usa calles y nueve manzanas para **Ciudad**, doce alas clinicas para **Hospital** y un patio de operaciones con seis edificios para **Base militar**. Se integran dieciocho objetos ilustrados: ruinas y vehiculos, equipos medicos, tanques y material militar, junto con marcas de suelo, vegetacion y deterioro.

Consulta [POSTAPOCALYPTIC_MAPS.md](Documentation/POSTAPOCALYPTIC_MAPS.md) y las capturas en `Documentation/ThemeIdentityPreviews/`. **Protocolo actual: 9; formato de mapa: 4.** Los apartados posteriores de fases y protocolo 7 son historicos.

La municion gratuita se recoge en cajas turquesas: repone reserva, se recarga con R y tiene veinte segundos de espera por jugador. El HUD indica recogidas y falta de municion.

## Actualización: PvP y estilo ilustrado

El anfitrión puede elegir **PvP + ZOMBIS**: todos contra todos, con victoria a diez bajas de jugadores y zombis que dan monedas. **Supervivencia** conserva sus reglas anteriores. Las tiendas tienen terminal naranja, distancia y aviso para abrir con E al acercarse. Las cajas turquesas reponen munición de reserva.

La primera renovación visual sustituye los paneles repetidos por paredes continuas y dibujos suaves para personajes, armas y objetos. Consulta [PVP_AND_VISUAL_UPDATE.md](Documentation/PVP_AND_VISUAL_UPDATE.md) para controles, compatibilidad del protocolo 7 y pruebas. Los apartados de fases siguientes conservan el registro histórico; la dirección ilustrada es la elección actual del usuario.

Implementación incremental de las **fases 1 a 14** del punto 33 de Documentation/MASTER_PROMPT.md.
Unity **6000.7.0f1**, URP 2D y Unity Input System. La siguiente fase es la Fase 15: accesibilidad y optimización.

## Abrir y generar

1. Abrir la carpeta que contiene Assets, Packages y ProjectSettings desde Unity Hub.
2. Esperar la importación y comprobar que la consola no muestra errores rojos.
3. Fuera de Play, ejecutar **Tools > Zombie Survival > Generate Complete Project**.
4. Para armas, abrir **Assets/Generated/Scenes/WeaponsTest.unity** y pulsar Play.
5. Para movimiento, abrir **Assets/Generated/Scenes/Bootstrap.unity** y pulsar Play: carga MovementTest.

Los recursos ya están generados y versionados. El menú puede ejecutarse de nuevo: conserva
los assets y GUID existentes. No sobrescribe cambios manuales importantes. Las escenas anteriores
y el prefab Player de la Fase 2 se conservan; CombatPlayer es una variante con los componentes de combate.
Si un recurso existente es incompatible, se informa del problema para revisarlo manualmente.
WeaponsTest está registrada en Build Settings; Bootstrap conserva su función de prueba de movimiento.

## Controles de movimiento

| Acción | Control | Resultado esperado |
|---|---|---|
| Movimiento | WASD | Ocho direcciones, diagonal normalizada; 4,5 unidades/s |
| Correr | Mantener Shift + WASD | 6,5 unidades/s |
| Apuntar | Ratón | Orientación del jugador hacia el cursor |
| Esquivar | Espacio mientras se mueve | 2 unidades en 0,25 s; cooldown 2 s desde el inicio |
| Colisiones | Caminar/correr/esquivar hacia paredes | No atravesarlas |
| Detenerse | Soltar WASD | Desaceleración suave |
| Cámara | Recorrer recinto | Seguimiento ortográfico suave con límites 32 x 24 |

Espacio estando quieto no inicia la esquiva. Mantenerlo no la repite.
Probar diagonales en esquinas y esquivar en paralelo a una pared.

## Campo de tiro — Fase 3

El jugador empieza con **M1911 y cuchillo**. Hay cuatro dianas de 500 HP, una pared fina,
proyectiles visibles, destellos, impactos y sonidos originales sintetizados.

| Acción | Control |
|---|---|
| Disparar | Clic izquierdo; mantener en MP5, AK-47 y M4A1 |
| Recargar | R |
| Ataque cuerpo a cuerpo | Clic derecho; alcance 1,4, arco frontal |
| Seleccionar arma principal | 1 |
| Seleccionar secundaria | 2 |
| Seleccionar cuchillo | 3; clic izquierdo para atacar |
| Probar M1911 / Desert Eagle / MP5 / Escopeta | F1 / F2 / F3 / F4 |
| Probar AK-47 / M4A1 / Francotirador | F5 / F6 / F7 |
| Reiniciar dianas | T |

**F1-F7 y T son controles de diagnóstico exclusivos de WeaponsTest**, no compras ni controles de partida.
Seleccionar repetidamente el mismo arma no rellena su cargador. Cambiar a otra arma de la misma ranura
la sustituye para facilitar las pruebas. Reiniciar Play repone el inventario inicial.
No hay arma principal hasta conceder una con F3-F7. Una ranura vacía no puede seleccionarse.

| Arma | Daño por proyectil | Cargador | RPM | Precio configurado |
|---|---:|---:|---:|---:|
| M1911 | 25 | 12 | 300 | 0 |
| Desert Eagle | 60 | 7 | 180 | 1500 |
| MP5 | 20 | 30 | 800 | 2000 |
| Escopeta | 15 x 8 | 8 | 75 | 2500 |
| AK-47 | 35 | 30 | 600 | 3000 |
| M4A1 | 30 | 30 | 750 | 3500 |
| Francotirador | 120 | 5 | 50 | 5000 |

Los precios son datos; la economía corresponde a la Fase 11.
La recarga transfiere munición de reserva al terminar. Cambiar arma o usar el cuchillo la cancela.
No hay munición negativa ni fuego amigo. Proyectiles y cuchillo comprueban paredes.
Los datos configurables están en **Assets/Generated/Data/Weapons/**.

## Comprobaciones automáticas en Unity

Fuera de Play:

- **Tools > Zombie Survival > Validate Phase 2**: movimiento, esquiva, colisiones y rotación en escenas físicas aisladas.
- **Tools > Zombie Survival > Validate Phase 3**: catálogo, munición, cadencia, recarga, cambio,
  escopeta, impactos, paredes, fuego amigo, rango, reutilización de proyectiles y cuchillo.
  También carga WeaponsTest para probar arranque, disparo, recarga y límites de cámara.
- **Tools > Zombie Survival > Validate Generator Idempotence**: dos generaciones con comparación de rutas y SHA256.

Las validaciones de las fases entran y salen automáticamente de Play Mode cuando se lanzan fuera de Play.
Validate Phase 3 carga WeaponsTest durante su ejecución; ejecutarla fuera de Play para conservar
la escena del editor al terminar. Evitar iniciarla durante una sesión manual de juego que se quiera conservar.
Su informe está en Temp/phase3-results.txt y las evidencias de esta entrega en Documentation/.

Pruebas manuales recomendadas: apuntar mientras se camina, vaciar y recargar cada arma, escuchar sus sonidos,
comprobar retroceso/dispersión, disparar junto a paredes y atacar dianas con el cuchillo.
Probar también la cámara en 16:9 y 4:3. Estas comprobaciones perceptivas no se presentan como ya realizadas.

## Organización y alcance

- Assets/Scripts/Core: bootstrap, servicios, estados, carga asíncrona y configuración general.
- Assets/Scripts/Player: movimiento, entrada, cámara y órdenes locales de combate.
- Assets/Scripts/Weapons: datos, estado por arma, inventario, disparos, proyectiles, efectos y dianas.
- Assets/Editor: generación y validación.
- Assets/Generated: recursos producidos por el generador y versionados con sus .meta.
- Documentation: registro académico y evidencia real de las pruebas.

La configuración compartida no contiene munición mutable. El combate expone órdenes y una puerta
de autoridad para integrarse con el host en la Fase 6; el funcionamiento actual es local.
Las dianas son instrumentos de prueba estáticos. Compras
y reglas competitivas se implementarán en sus fases correspondientes.
## Fase 4: zombis
Abrir Assets/Generated/Scenes/ZombiesTest.unity y pulsar Play.
F1-F6 generan normal, corredor, tanque, tóxico, explosivo y jefe; H restaura salud para probar.
Hay persecución A*, colisiones, ataques, daño, muerte y recompensa única. No hay respawn automático ni reglas de victoria aún.
Tools > Zombie Survival > Validate Phase 4 ejecuta nueve comprobaciones en Play Mode y vuelve al editor.

## Fase 5: mapa procedural
Abrir **Assets/Generated/Scenes/ProceduralTest.unity** y pulsar Play.
Cada inicio crea un mapa de unos 80x80 tiles; **N** genera otro mapa y muestra la nueva semilla.
Incluye habitaciones, corredores conectados, obstáculos, colisiones y puntos seguros de jugador/zombis.
Conserva los controles de ZombiesTest: F1-F6 tipos y H restaurar salud para diagnóstico.
El formato también reserva cuatro puntos de jugador y un espacio accesible de tienda; todavía se instancia un solo jugador.
Ajustes de dimensiones: Assets/Generated/Data/MapSettings.asset.
Tools > Zombie Survival > Validate Phase 5 verifica cien semillas, A*, serialización/checksums,
Tilemaps y regeneración real en Unity. Los informes están en Documentation/PHASE5_TEST_RESULTS.txt.


## Fase 6: multijugador LAN para dos jugadores

Abrir **Assets/Generated/Scenes/NetworkTest.unity**.
Para compilar: **Tools > Zombie Survival > Build LAN Test**.
Ejecutable: **Builds/LAN/ZombieSurvival2D.exe**; copiar toda la carpeta LAN para usarlo en otro ordenador.

1. Un participante pulsa CREAR SALA; el otro UNIRSE con la IP del anfitrión y el mismo puerto UDP (7777 por defecto).
2. Ambos pulsan PREPARADO. El anfitrión pulsa INICIAR PARTIDA.
3. Cada uno maneja su jugador y cámara con los controles habituales.
4. El host calcula movimiento, daño, munición, IA y recompensas. El cliente recibe estado y efectos visuales.
5. Una tercera conexión se rechaza; desconectar un participante detiene la partida y retira su actor.

**Verificado con dos procesos Windows por loopback**, más un tercero rechazado: mismo checksum del mapa,
movimiento del cliente calculado por host, cuatro disparos, munición, baja, recompensa y desconexión.
La prueba entre dos ordenadores de una LAN sigue pendiente.
Cuatro jugadores, pantalla dividida y victoria competitiva integrados. Relay sigue pendiente de configuración de servicios.
La guía completa está en **Documentation/NETWORK_TESTING.md**.

Validación repetible: **Tools > Zombie Survival > Validate Phase 6 (three processes)**.
Los bots solo se activan con argumentos específicos de verificación, no durante el uso normal.

## Diseño visual

Las formas, colores y paneles actuales son provisionales. La dirección prevista es pixel art cenital,
oscuro y con neón, con recursos originales. Las ambientaciones de la Fase 12 ya incluyen pixel art original. Menús/HUD: Fase 13.
Animaciones, sonido y efectos finales: Fase 14. Los menús actuales sirven para probar funciones reales.

## GitHub

Remoto: https://github.com/Biel-Rocamora/ZombieSurvival2D.git, rama local master.
Por indicación del usuario, los push se realizan manualmente al terminar cada fase:

git -C "C:\ZombieSurvival2D\ZombieSurvival2D" push -u origin master
## Fase 7: cuatro participantes
NetworkTest admite de dos a cuatro participantes. Todos deben estar preparados; el host inicia. El quinto se rechaza. Validate Phase 7 (five processes) verificó cuatro procesos con movimiento, disparos y recompensas. La Fase 6 sigue documentada como entrega histórica.
## Fase 8: pantalla dividida e indicadores
Abrir Assets/Generated/Scenes/LocalTest.unity o pulsar PANTALLA DIVIDIDA LOCAL en el menú de red.
Elegir 2-4 jugadores. Se puede usar solo mandos, o teclado/ratón para J1 y un mando diferente por jugador restante.
Mandos: stick izquierdo mover, derecho apuntar, gatillo derecho disparar, A esquivar, X recargar, RB cuchillo,
stick izquierdo pulsado o LB correr; cruceta izquierda/abajo/derecha selecciona principal/secundaria/cuchillo.
Cada vista tiene HUD, nombres, número/color y flechas con distancias. Los botones inferiores ocultan indicadores/distancias.
Validate Phase 8 comprueba cámaras y dispositivos virtuales; la revisión con mandos físicos queda pendiente.


## Fase 9: partida competitiva
El primer jugador en alcanzar 30 bajas gana. El host valida daño, baja y recompensa; decide el único ganador y replica una tabla congelada de resultados.
TAB muestra la clasificación durante la partida: bajas, daño y monedas. Los resultados incluyen disparos, precisión por proyectil y duración.
Al morir, se esperan cinco segundos; se reaparece con 100 HP, dos segundos de protección, armas, bajas y monedas conservadas.
La reaparición elige entre los puntos transitables el más alejado del zombi vivo más próximo.
VOLVER A LA SALA permite preparar a los jugadores e iniciar otra ronda con un mapa nuevo; VOLVER A JUGAR del host vuelve a la sala y lo prepara.
En local, VOLVER A JUGAR conserva los dispositivos y crea otra partida.
Validaciones repetibles: Tools > Zombie Survival > Validate Phase 9 Rules / Validate Phase 9 Network (two rounds).
La prueba de red usa cuatro procesos en el mismo ordenador y blancos de 1 HP exclusivos del modo de verificación para acelerar 60 bajas reales; los zombis normales del juego mantienen 100 HP.
Las pruebas entre ordenadores físicos y con mandos físicos siguen pendientes.

## Fase 10: oleadas
NetworkTest y LocalTest generan oleadas: 8 enemigos al inicio y cuatro más por nivel.
La salud crece linealmente un 8 % de la salud base por nivel. Hay un máximo de 25 zombis vivos y diez segundos de descanso tras eliminar toda la oleada.
Corredores desde la 3, tanques/5, tóxicos/6, explosivos/7, mezclas/8 y jefe/10 (y cada diez).
El HUD muestra oleada, pendientes, vivos y cuenta atrás. El host controla la progresión en LAN; cada cámara local muestra el mismo estado.
Las oleadas se detienen al ganar y comienzan de nuevo en 1 al repetir partida. Las tiendas ya permiten comprar durante el descanso (Fase 11).
Pruebas: Tools > Zombie Survival > Validate Phase 10 Rules / Validate Phase 10 Network (four processes).
Las escenas de diagnóstico anteriores mantienen sus pruebas individuales; las oleadas se prueban en NetworkTest y LocalTest.

## Fase 11: economía, tiendas y mejoras
Acércate al marcador naranja y pulsa E (teclado) o Y (mando). La partida continúa y puedes recibir daño mientras compras.
Teclado: botones del panel y E/Esc para cerrar. Mando: cruceta arriba/abajo, A comprar, B/Y cerrar y LB confirmar reemplazo de arma. Cada jugador local usa su propio dispositivo; el ratón no compra en paneles de mando.
El HUD muestra monedas y salud actual/máxima. El catálogo incluye precios, daño, cadencia, cargador y reserva.
Una principal, una secundaria y cuchillo. Sustituir un arma requiere activar la confirmación; no hay reembolso.
Munición: 250 monedas por reserva completa del arma equipada, sin rellenar el cargador. Botiquín: 300 por 50 HP con límite de salud máxima.
Mejoras de salud, velocidad, daño, recarga y resistencia: tres niveles a 1000/2500/5000 monedas.
Armas, monedas, bajas y mejoras se conservan al reaparecer; se vuelve con 100 HP y protección de dos segundos. Una partida nueva restablece equipo, mejoras y 500 monedas.
El host valida cada transacción, ignora precio/propietario declarados por el cliente y rechaza solicitudes duplicadas o de rondas anteriores. Todos deben usar el mismo build (protocolo 6 desde Fase 14).
Validaciones: Tools > Zombie Survival > Validate Phase 11 Rules / Validate Phase 11 Network (four processes).
El catálogo generado es editable en Assets/Generated/Resources/ShopCatalog.asset; Generate Complete Project conserva el asset y su GUID al repetirse.

## Fase 12: mapas y ambientaciones
Ciudad, Hospital y Base militar tienen suelos, paredes y seis objetos propios por tema: coches y barricadas; camillas y equipos médicos; contenedores, cajas y torre militar. Son 48 PNG originales generados por C#, con tiles de 32 píxeles y filtrado Point.
En NetworkTest el anfitrión elige el tema antes de crear sala o iniciar la ronda. En LocalTest se elige antes de iniciar la partida local.
Para inspeccionarlos: abrir Assets/Generated/Scenes/EnvironmentTest.unity y pulsar Play. F8 cambia a Ciudad, F9 a Hospital y F10 a Base militar, conservando la semilla. N genera otra distribución. Los botones inferiores hacen lo mismo.
Los objetos bloquean su huella real en física y navegación; las posiciones reservadas de jugadores, zombis y tiendas siguen accesibles. Tema, habitaciones y objetos forman parte del checksum y de la reconstrucción en clientes (formato de mapa 2, protocolo 5).
Pruebas repetibles: Tools > Zombie Survival > Validate Phase 12 Rules and Art / Validate Phase 12 Network (three themes).
Las capturas reales están en Documentation/EnvironmentPreviews/. Personajes, animaciones y efectos siguen pendientes de la Fase 14; la interfaz definitiva corresponde a la Fase 13.

## Fase 13: interfaz y menús
La entrada del juego es Assets/Generated/Scenes/MainMenu.unity. Generate Complete Project la crea y conserva su GUID. El build Windows arranca en este menú; los modos de validación explícitos saltan a NetworkTest.
El menú ofrece conexión online directa por IP, LAN, pantalla dividida, opciones, estadísticas, créditos y salir. El fondo original incluye edificios, luces, siluetas de zombis y niebla en movimiento. Los paneles permiten desplazarse si no caben en la ventana.
La sala muestra participantes, host, estado preparado, tema actual y siguiente, e ID de sesión copiable. El ID es diagnóstico: para unirse se introduce IP y puerto; Relay por código sigue pendiente de configurar servicios. Se exigen de 2 a 4 jugadores preparados.
Esc o Start abre el menú de pausa. En local detiene a todos; en red la partida continúa y solo se bloquean tus controles: sigues siendo vulnerable. Escape cierra primero una tienda abierta. Abandonar pide confirmación y limpia la conexión antes de volver al menú.
Opciones: volumen general, pantalla completa, indicadores, distancias y nombre. GUARDAR OPCIONES las conserva entre ejecuciones. Los JSON se guardan en la subcarpeta Profile de Application.persistentDataPath, con copia .bak al reemplazarlos.
El HUD incluye salud, arma, munición, recarga, monedas, bajas, objetivo y oleada por cámara. Tab muestra la clasificación. Victoria muestra también muertes, daño, disparos, precisión y duración, con regreso a sala, revancha y menú principal.
El historial conserva hasta 100 participaciones terminadas del equipo, sin duplicar la misma ronda/jugador. En LAN se registra solo al participante del proceso; en local, a cada participante. Una partida abandonada no cuenta como terminada.
Validación repetible: Tools > Zombie Survival > Validate Phase 13 Interfaces. Usa un perfil temporal y mando virtual sin tocar tus partidas guardadas. La navegación completa con mandos y los ajustes ampliados de accesibilidad corresponden a Fase 15.
## Fase 14: audio, animación y efectos
Los jugadores y seis variantes de zombi usan pixel art original de 32 píxeles y animación por estados: idle, caminar/correr, apuntar, disparar, recargar, recibir daño, morir, reaparecer y esquivar. La orientación sigue la rotación cenital del personaje. Los zombis comparten ciclo y conservan sus colores.
Hay música original sintetizada de menú/combate y efectos de disparos, recargas, pasos, gruñidos, ataques, explosiones, compras, botones y resultados. OPCIONES permite ajustar general, música y efectos por separado; los ajustes anteriores se migran conservando el volumen general.
Destellos, casquillos, impactos, sangre estilizada, humo, halos de luz, curación y reaparición se dibujan mediante un pool fijo de 192 sprites y 24 voces por escena. Son efectos cosméticos y no cambian daño, inventario ni puntuación. El host replica los eventos de daño/ataque/muerte/explosión/curación/compra (protocolo 6); los proyectiles ya replicados generan sus efectos de disparo/impacto. Todos deben usar el nuevo build.
Para revisarlos: abrir Assets/Generated/Scenes/PresentationTest.unity y pulsar Play. Los botones de la esquina superior derecha muestran destello/casquillo, daño, curación y explosión/humo sin modificar la salud por sí mismos. Los controles de combate normales siguen disponibles.
Validate Phase 14 Network FX (four processes) compila y verifica tres rondas y 180 eventos remotos por cliente. Validate Phase 14 Presentation comprueba recursos, migración de audio, estados, eventos reales y mil explosiones sin aumentar el pool. Los WAV/PNG originales están en Assets/Generated/Presentation/; la biblioteca editable es Assets/Generated/Resources/PresentationLibrary.asset. Se conservan GUIDs al repetir Generate Complete Project.

## Fase 15: accesibilidad y rendimiento
OPCIONES permite ajustar texto 100-150 %, contraste del texto secundario, sensibilidad del apuntado con mando y reduccion de efectos/fondo animado. Movimiento, carrera, esquiva, recarga, disparo, cuerpo a cuerpo, armas, tienda y clasificacion tienen teclas configurables. Disparo y cuerpo a cuerpo tambien aceptan botones del raton. Escape se reserva para cancelar/pausar. Las asignaciones se guardan en el perfil.
Los botones de disparo, cuerpo a cuerpo, esquiva, recarga, carrera y tienda del mando se pueden cambiar recorriendo las opciones; se intercambian asignaciones repetidas. Sticks y cruceta conservan movimiento/apuntado y seleccion de armas. En menus: cruceta/stick navega, A acepta, B vuelve, izquierda/derecha ajusta valores; los campos de texto ofrecen un selector de caracteres con A para anadir y X para borrar. Start mantiene la pausa.
Los indicadores fuera de pantalla muestran numero/nombre y distancia en filas separadas, ademas de flechas con numero. La identificacion funciona sin depender solo del color. Los avisos importantes (oleada, municion/recarga, reaparicion y resultado) se muestran como texto. El juego no aplica sacudidas de camara.
El anfitrion puede ajustar snapshots a 10-30 Hz (10 por defecto). A* reutiliza buffers por mapa y salida por zombi; los recálculos se escalonan en cinco grupos. Audio reutiliza el buffer de camaras; los efectos mantienen el pool fijo.
Validacion: Tools > Zombie Survival > Validate Phase 15 Full Suite. Incluye opciones/teclado/mando virtual, menus, cuatro vistas con 25 enemigos vivos y regresiones de zombis, pantalla dividida, interfaz y cuatro procesos de red. Las mediciones del editor no certifican el rendimiento de una partida real en otros equipos. Guia: Documentation/PHASE15_ACCESSIBILITY_GUIDE.md.

## Idiomas (20-12-2026)
Catalan predeterminado y castellano seleccionable desde OPCIONS / OPCIONES > IDIOMA. La eleccion se guarda automaticamente en el perfil local. Implementacion y estado de las nuevas builds: Documentation/LANGUAGES.md.
