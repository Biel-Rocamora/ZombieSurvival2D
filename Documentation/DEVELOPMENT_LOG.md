# Diario de desarrollo
## 2026-12-14 — Fase 1
Leído MASTER_PROMPT.md completo. El directorio inicial contenía otra carpeta ZombieSurvival2D: localizado allí el proyecto real. Git estaba inicializado sin commits. Se añade .gitignore en la raíz correcta.
Creada arquitectura Core: bootstrap, servicios persistentes, estados con evento y carga asíncrona de escenas. GameSettings almacena configuración base.
Generador de editor: recursos originales de 32 px, material URP unlit, pared con collider, escenas Bootstrap/MovementTest y registro en Build Settings. Conserva recursos existentes; no implementa sistemas de fases posteriores.
Pendiente fase 2: controlador y cámara, prefab de jugador y pruebas físicas.
## 2026-12-14 — Fase 2
Implementados PlayerController2D, PlayerInputReader, PlayerCameraController y PlayerMovementSettings.
WASD normalizado, Shift, ratón, aceleración/frenada, Rigidbody2D dinámico y collider circular.
Esquiva con dirección fija, distancia/duración/cooldown configurables, barrido de collider no-trigger y detección continua.
Cámara suave en LateUpdate con límites adaptados a tamaño/aspecto ortográfico.
Generador ampliado con prefab Player, representación geométrica original, material físico sin fricción y recinto de pruebas.
Añadidas comprobaciones ejecutables de física e idempotencia desde el editor. Compilación estática realizada.
Creados dos ScriptableObject assets serializados con referencias GUID a sus scripts.
No se implementan armas, IA, mapas procedurales, red, HUD ni otras fases.

### Verificación de fase 2
El editor abierto importó y compiló los scripts. Un ejecutor temporal verificó generación y
dos ejecuciones idempotentes (hashes SHA256). Tras corregir el uso de escenas físicas fuera
de Play Mode, pasaron los cinco casos físicos en el motor Unity. Evidencia conservada en
PHASE2_GENERATION_RESULTS.txt y PHASE2_PHYSICS_RESULTS.txt.
El ejecutor temporal fue retirado; las herramientas de menú permanecen disponibles.
Quedan pruebas manuales de entrada, seguimiento de cámara y arranque desde Bootstrap.
Se conservan los ajustes de paquetes y plantillas que Unity generó durante la importación; no añaden comportamiento de red a estas fases.

## 2026-12-15 — Fase 3 en desarrollo
Repositorio limpio al iniciar, con los commits de las fases 1 y 2.
Creados WeaponData, WeaponState, WeaponInventory, WeaponController, WeaponProjectile, ProjectileWorld y WeaponEffects.
Añadidos PlayerCombat, contrato IDamageable/DamageInfo, dianas estáticas e instrumentación del campo de tiro.
El generador incorpora CombatPlayer y WeaponsTest sin modificar Player, Bootstrap ni MovementTest.
Datos de las siete armas según tabla del maestro y cuchillo configurable. Sonidos originales sintetizados como WAV.
Compilación estática superada; se corrigieron advertencias de APIs de búsqueda obsoletas para Unity 6000.7.
Pruebas de Unity en curso; no se atribuyen resultados hasta leer la evidencia del editor.

### Cierre verificable de Fase 3
Unity generó ocho WeaponData (siete armas y cuchillo), dieciséis WAV, CombatPlayer, WeaponProjectile,
PracticeTarget y WeaponsTest. Escenas anteriores, Player y GameSettings sin cambios frente a Git.
Idempotencia superada: rutas y SHA256 sin cambios tras dos ejecuciones consecutivas.
Tras corregir la orientación de la prueba de integración y usar el cuerpo físico para apuntar,
pasaron trece comprobaciones, incluida escena real: bootstrap, ciclo de vida de lectores de entrada,
proyectil, recarga y cámara con seguimiento y límites.
Evidencia guardada en PHASE3_GENERATION_RESULTS.txt, PHASE3_TEST_RESULTS.txt y primer fallo conservado
en PHASE3_INITIAL_TEST_FAILURE.txt. Ejecutor temporal retirado después de la verificación.
La Fase 4 no se ha iniciado. No se presenta esta fase como multijugador ya implementado.

## Fase 4 — 2026-12-15
Integrado el código parcial existente de zombis y salud. A* con cuatro vecinos, detección de jugadores vivos,
movimiento físico con barrido, ataques con cooldown y comprobación de paredes. Se limita el paso para no sobrepasar waypoints.
Seis ScriptableObjects y prefabs según el maestro; veneno 4/s durante 3 s y explosión 35 en radio 3.
Muerte protegida contra duplicados y registro local básico de bajas/recompensas, sin reglas competitivas ni tienda.
Generados SurvivalPlayer y ZombiesTest. Nueve comprobaciones en Unity e idempotencia superadas.
Commit local al terminar esta fase. El remoto origin ya estaba configurado; ls-remote/push fallaron por DNS.
Git GUI no proporcionó controles suficientes para verificar una subida. No se modificaron credenciales.

## Fase 5 — 2026-12-15
Generación de mapas por semilla con RNG entero versionado, habitaciones, corredores de tres tiles y obstáculos.
MapDescription conserva geometría y puntos; checksum SHA256 y JSON permiten reconstrucción o corrección futura.
MapValidator comprueba bordes, conectividad completa, cuatro apariciones y espacios reservados para zombis/tienda.
TilemapBuilder produce suelo y paredes con TilemapCollider2D + CompositeCollider2D; A* reutiliza los mismos datos.
ProceduralTest integra jugador, cámara, spawner y combate; N regenera sin duplicar Tilemaps ni conservar zombis anteriores.
Validación de cien semillas, tamaños extremos y escena real en curso.

### Verificación de Fase 5
Se ejecutaron los seis grupos de pruebas, incluyendo cien semillas y escena real, todos superados.
La idempotencia conserva contenido y GUID al ejecutar el generador dos veces.
SpawnPointManager centraliza la conversión de los puntos reservados y se integra con jugador y spawner.
Se conserva la configuración y las escenas de las fases anteriores. Se documenta el estado local/remoto de Git.

## Fase 6 — 2026-12-15, implementación y verificación en curso
Creada escena NetworkTest con host/unión por IP, sala de dos jugadores, preparado e inicio por anfitrión.
NetworkSessionManager usa Netcode for GameObjects y Unity Transport; NetworkGameManager calcula el mundo en el host.
Los mensajes de entrada contienen controles y dirección de apuntado, nunca posiciones, salud, daño, dinero o bajas decididos por cliente.
Snapshots sincronizan dos jugadores, zombis, munición, recarga y recompensas. Disparos remotos son efectos sin daño local.
Semilla/checksum para reconstrucción y descripción dividida en fragmentos si hace falta corregir geometría.
Creados generador, build LAN y comprobación con tres procesos (host, cliente y tercero que debe rechazarse).
Compilación estática superada. Build Windows y pruebas entre procesos en curso; aún no se marca resultado.

### Cierre verificable de Fase 6
Se generó NetworkTest y la prueba de idempotencia pasó. Build Windows de desarrollo completado dos veces.
Se ejecutaron dos pruebas por UDP/loopback con procesos independientes: anfitrión, cliente y tercero rechazado.
Se verificaron checksum idéntico, sala de dos preparados, movimiento enviado por cliente y calculado en host,
cuatro disparos con 8 balas restantes, muerte, baja y 600 monedas, rechazo de tercera conexión y retirada del cliente.
La regresión de armas pasó, incluida la nueva comprobación de que un proyectil cosmético nunca aplica daño.
Evidencias conservadas: PHASE6_FIRST_TEST_RESULTS.txt, PHASE6_TEST_RESULTS.txt, PHASE6_GENERATION_RESULTS.txt y PHASE6_COMBAT_REGRESSION_RESULTS.txt.
Los ejecutores temporales se retiraron. Permanecen las herramientas de menú y bots optativos por argumentos.
La primera compilación migró serialización de URP/volúmenes y registró precargas de Input System/Netcode; se conservan ajustes de build.
El cambio local de activación en UnityConnectSettings no se incluye en el commit de red: la LAN no depende de Unity Services.
No se realizan pushes; se entrega el comando al usuario. No se avanza a Fase 7.

Fase 7: capacidad 2-4, reserva de plazas, primer número libre y cuatro colores. Cinco procesos: cuatro participantes con acciones individuales y quinto rechazado. Compilación, build e idempotencia superados. Evidencia PHASE7_TEST_RESULTS.txt.

Fase 8: LocalTest, 2/3/4 cámaras independientes, solo mandos o teclado/ratón para J1, HUD e indicadores por vista. Se reutilizan físicas, mapa, daño y armas. Prueba virtual comprueba aislamiento de entrada y desconexión. Cuatro grupos superados; commit antes de Fase 9.

2026-12-15 - Fase 9: CompetitiveMatch centraliza las reglas compartidas entre LAN y local. PlayerRewards registra daño efectivo, disparos, proyectiles e impactos; la baja procede del daño fatal único de ZombieHealth. El host congela el resultado y bloquea entradas, daño, IA y proyectiles al llegar a 30. La clasificación usa bajas, daño, instante de última baja y orden de eventos. Se implementan resultados, TAB, retorno a sala, nueva semilla en revancha y reaparición de cinco segundos con protección de dos segundos. Las pruebas de reglas, reaparición y cierre/reinicio local han pasado. La validación entre cuatro procesos se registra al terminar en TEST_RESULTS.md.

Cierre Fase 9: build Windows generado y verificación de dos rondas de 30 bajas en cuatro procesos completada; los datos originales se revalidaron tras corregir una comparación de redondeo temporal. Reglas y reaparición repetidas en Play Mode con éxito; regresiones de armas (14) y local (4 grupos) superadas. Se conservan los intentos fallidos y su explicación. Unity cerrado por el entorno obligó a reabrir el proyecto desde Hub; el lanzamiento batch no pudo conectar con Licensing Client. Se retira el bridge temporal. La siguiente fase es la 10 (oleadas); no se inicia en esta entrega. Los cambios locales de UnityConnectSettings y Dedicated Server se conservan fuera del commit.

2026-12-15 - Fase 10: creados WaveDirector/WaveSnapshot, escalado de salud por instancia y presupuesto de aparición. Integrados en LAN/local, HUD por vista y snapshots autoritativos. Pruebas en Play: oleadas 1-20, desbloqueos, jefes, pausas, reintentos, límite real de 25 con prefabs, normal 108 HP y jefe 2580 HP; victoria y reinicio local. No se crean tiendas ni compras; corresponden a Fase 11. La compilación Windows y la prueba de cuatro procesos quedan registradas en TEST_RESULTS.md al completarse.

Cierre Fase 10: pruebas de reglas/prefabs/local, cuatro procesos de oleadas y regresiones de zombis y victoria superadas. Se generó el ejecutable Windows actualizado. Se conserva evidencia real y se retira el bridge temporal. No se adelanta la Fase 11. Push manual por el usuario; se respetan los ajustes locales de UnityConnect y Dedicated Server fuera del commit.

2026-12-15 - Fase 11: ShopCatalog generado en Resources con referencias a siete armas; ShopService compartido por local y host, monedero con débito validado, PlayerUpgrades y tienda por jugador. Se rechazan compras por estado, autoridad, vida, alcance, fondos, inventario, nivel máximo, repetición y ronda antigua. El anfitrión toma propietario del remitente y precio de su catálogo. E o Y abren; A compra, B cierra, LB confirma sustitución en mando. La partida sigue activa. Se aplican salud, velocidad, daño, recarga y resistencia por instancia; se conservan al reaparecer y se reinician por ronda. El protocolo 4 replica armas compradas, munición y niveles. Pruebas iniciales de reglas y efectos superadas; el cierre verificable se registra después.

Cierre Fase 11: reglas/equipo/efectos/local superados, cuatro procesos de compras superados, 14 comprobaciones de armas y 9 de zombis superadas y dos rondas competitivas de regresión superadas. Se conserva evidencia cruda. HUD con monedas y salud actual/máxima; panel por cámara, sin interacción del ratón en paneles de mando. Se retira el bridge temporal y se descarta únicamente la serialización transitoria de preloadedAssets generada por las pruebas (el archivo estaba limpio al comenzar). UnityConnect y ajustes de Dedicated Server del usuario se conservan fuera del commit. La siguiente fase es la 12; el push sigue siendo manual.
2026-12-15 - Fase 12: integradas Ciudad, Hospital y Base militar mediante MapThemeLibrary, 48 PNG originales, tiles, objetos con huellas multicelda y escena EnvironmentTest. El generador conserva GUIDs al repetirse. MapDescription 2 y protocolo 5 incluyen tema, habitaciones y objetos en serialización/checksum; el host selecciona ambientación y los clientes reconstruyen el mismo mapa. La selección también funciona en local. Se mantienen los puntos seguros y conectividad. Superadas 300 semillas, las pruebas físicas de las tres ambientaciones y tres rondas competitivas con cuatro procesos Windows. Se exportan y revisan tres capturas reales. Se continúa con regresiones antes de cerrar y no se inicia Fase 13.
Cierre Fase 12: reglas/arte/física/render y red de tres rondas superados; regresión histórica de mapas superada tras sustituir su espera fija por condición, y regresión de compras con cuatro procesos superada. Se conservan informes fallidos e interrumpidos y evidencia final. Ejecutable Windows actualizado. Se retira el ejecutor temporal y se restaura únicamente ProjectSettings.asset, que estaba limpio al comenzar; UnityConnectSettings y Dedicated Server del usuario quedan fuera del commit. Quedan las fases 13 (interfaces/menús), 14 (sonidos/animaciones/efectos), 15 (accesibilidad/optimización) y 16 (pruebas/documentación/compilación final). El push es manual.
2026-12-15 - Inicio Fase 13: creados MainMenuUI, LobbyUI, GameplayHUD, SettingsUI, NeonUI y persistencia SettingsData/SaveManager. Menús conectados con NetworkGameManager y LocalMultiplayerManager, pausas con semántica distinta para local/red, opciones, estadísticas por participante local, créditos y confirmación de abandono. MainMenu se genera idempotentemente y encabeza el build Windows; los argumentos de verificación enrutan a NetworkTest. Se amplían resultados con muertes e ID único para deduplicar historial. Compilación estática superada; validación en Unity en curso.
2026-12-16 - Continuación Fase 13: el control de escritorio vuelve a estar disponible. Se abre Unity Hub y el proyecto; se conservan las copias de recuperación de escenas fuera del commit. La importación supera compilación de scripts, aunque Burst registra un fallo interno de caché temporal durante el arranque. La primera validación propia de interfaces termina con éxito y exporta capturas reales de menú, sala y victoria. Se revisan y se prepara ajuste compacto para la ventana pequeña del editor antes del cierre. Se ejecuta regresión de tres rondas y cuatro procesos desde el nuevo punto de entrada.
Cierre Fase 13: interfaces repetidas tras revisión visual, regresión local 2/3/4 y cuatro procesos con tres rondas superados. Último build Windows generado después de los ajustes compactos de menús, prioridad visual y cierre fijo de tienda. Se retira el ejecutor temporal. Se conserva la recuperación de escenas y los ajustes de UnityConnect/Dedicated Server del usuario fuera del commit; se restaura solo la serialización transitoria de preloadedAssets generada por las pruebas. No se inicia Fase 14. Push manual por el usuario.
2026-12-16 - Inicio Fase 14: PresentationLibrary, PresentationSystem, ActorPresentation y generador idempotente. Quince señales sonoras y dos músicas, cuarenta frames de personaje y partículas/halos. Se añaden eventos de daño, curación, compras, armas y zombis; volúmenes independientes y migración de opciones versión 1 a 2. Pool fijo de 192 sprites y 24 voces por escena. Se prepara validación de recursos, estados y estrés de efectos.
Cierre Fase 14: 17 WAV y 42 PNG originales, estados y pooling comprobados; se corrigen APIs retiradas e importación automática de sprites. La prueba de efectos en red detecta uso incorrecto de DontDestroyOnLoad y se corrige con WorldScene. Segunda prueba completa de cuatro procesos superada con 180 efectos procesados por cliente, tres rondas y 90 bajas. Regresiones de interfaz y zombis superadas. Se conserva evidencia fallida y final. La escucha real queda pendiente porque la herramienta no admite audio de entrada; sí se verifican muestras y AudioSource activo. No se inicia Fase 15; push manual.
La regresión final de interfaz se ejecuta de nuevo a las 15:21 con informe temporal eliminado previamente; se conserva su informe fresco y sus cinco capturas en PresentationPreviews sin sustituir la evidencia histórica de Phase13. La regresión de zombis final se completó a las 15:19. Se retira el bridge temporal y se descarta únicamente la serialización transitoria de preloadedAssets generada por build/pruebas; UnityConnect, Dedicated Server y las recuperaciones anteriores permanecen fuera del commit.

2026-12-16 - Inicio Fase 15 (bloque parcial): se retoma desde 54dc4ef. Opciones persistentes para escala de texto 100-150 %, contraste del texto secundario, sensibilidad de apuntado con mando y reduccion de efectos/fondo animado. Reasignacion de movimiento, carrera, esquiva y recarga compartida entre diagnosticos, local y LAN; intercambio de teclas repetidas en la interfaz. Cancelacion de captura al navegar. Frecuencia de snapshots del host configurable 10-30 Hz, conservando 10 Hz por defecto; no modifica la frecuencia de simulacion. Audio reutiliza un buffer de camaras en lugar de Camera.allCameras por sonido. Se conserva el pool fijo anterior.
Compilacion estatica de runtime y editor: cero errores, advertencias de referencias/analyzers detalladas en PHASE15_STATIC_BUILD_RESULTS.txt. Se anade Validate Phase 15 Settings and Input (perfil temporal y teclado virtual). NO se ha ejecutado esta prueba: el arranque Unity desde terminal termina sin log; la superficie de escritorio detecta Unity abierto pero falla al leer/acceder y Ctrl+R agota el tiempo. No se atribuyen pruebas de juego ni FPS a este bloque.
Pendiente para cerrar Fase 15: ejecutar prueba nueva y regresiones; revisar visualmente escalado/contraste; completar reasignacion de las demas acciones y navegacion de menus con mando; distribuir IA y medir cuatro jugadores con enemigos activos (objetivo 60 FPS). No se inicia Fase 16, no se crea build final ni commit de cierre. Ajustes previos UnityConnect, Dedicated Server y _Recovery conservados.

2026-12-16 - Cierre Fase 15: controles configurables de teclado/raton y seis acciones de mando; menus con mando y selector de caracteres; escala/contraste, FX reducidos, nombres en filas e identificacion por numero. A* reutiliza arrays/cola/lista de ruta y escalona recálculos; audio reutiliza buffer de camaras; snapshots ajustables 10-30 Hz. B cancela captura sin salir de Opciones. La tienda conserva controles internos de compra aunque se reasigne su apertura.
Superadas opciones/entrada, menus y carga de cuatro vistas con 25 enemigos vivos; regresiones de zombis, local 2/3/4 e interfaces. Superada prueba con cuatro procesos, tres rondas/ambientaciones, 90 bajas y 180 eventos de FX remotos por cliente. Despues de ajustes finales exclusivos de interfaz, se repitio la prueba dirigida con cancelacion B y apertura/compra A/cierre B, con exito a las 16:01:28. Medicion final: media 11,67 ms y p95 16,53 ms durante ocho segundos, jugadores quietos. No se convierte esta medicion del editor en una certificacion de 60 FPS durante combate en standalone.
Build Windows de desarrollo actualizado despues de los ultimos ajustes, confirmado por BuildPlayer y LAN build PASSED; informe PHASE15_BUILD_RESULTS.txt. Se archivan capturas e informes crudos, incluidos fallos/interrupcion. Se restauran solo la serializacion transitoria de preloadedAssets en ProjectSettings.asset y las capturas historicas de Phase13, que estaban limpias al comenzar. UnityConnect, Dedicated Server y _Recovery previos quedan fuera de los cambios de fase.
Fase 16 sigue pendiente: documentacion/paquete y comprobaciones finales del proyecto. Persisten pruebas fisicas de LAN entre equipos, mandos reales y medicion del ejecutable en partida completa, ademas de Relay por codigo sin servicios configurados. No se hace push; la subida sigue siendo manual.

## 2026-12-16: renovacion posterior a prueba LAN
Se revisan los cambios parciales existentes y se completan reglas PvP, marcadores de tienda, suministros, clasificacion por modo y presentacion ilustrada. Se confirma la eleccion del usuario: todos contra todos con zombis y animaciones fluidas.
Primera prueba detecta recogida de municion con transform visual desactualizado; se usa Rigidbody2D.position. Prueba dirigida comprueba apertura real con E, compra, rechazo fuera de alcance, proyectil contra jugador, proteccion, victoria PvP y regresion de Supervivencia. Se incorporan capturas de las tres ambientaciones y comprobacion de que el terreno aparece realmente. Las capturas esperan fotogramas del juego, evitando capturar solo objetos antes de actualizar la presentacion.
El control de escritorio fue detenido por Escape; se retoma con autorizacion explicita del usuario. Unity se abre desde Hub porque el lanzamiento directo no exponia editor operativo. Las recompilaciones durante una prueba asincrona se recuperan regresando a Edit Mode antes de reiniciarla. Resultados actuales y build se registran en los informes QUALITY al completar sus ejecuciones.

Cierre del bloque PvP/visual: pruebas dirigidas en Play y capturas reales de los tres temas superadas; apertura por E y compra verificadas. Build final superado a las 21:09:26; segunda prueba de cuatro procesos con zombis, tres compras remotas, reaparicion real y resultado identico superada, sin el aviso de contornos del primer intento. Unity actualiza OverridePhysicsShape a OverridePhysicsOutline en el archivo propio durante el build. Se archivan JSON, flags y logs finales en QualityNetworkEvidence. Se prepara ZIP de distribucion con EXE, DLLs y datos; se excluye la carpeta de depuracion que Unity marca para no distribuir.
Se restaura solo la referencia transitoria de preloadedAssets generada por el build en ProjectSettings.asset, que estaba limpia al iniciar. Se conservan los ajustes previos de UnityConnect, Dedicated Server y las recuperaciones del usuario. No se hace push ni se atribuye una nueva prueba LAN fisica a esta version.

## 2026-12-16: mapas postapocalipticos reconocibles
La inspeccion inicial confirma que las tres ambientaciones usaban el mismo generador de salas y corredores. Se implementan distribuciones fisicas diferentes: nueve manzanas con calles y aceras, doce alas clinicas con pasillos y seis edificios alrededor de un patio militar. Se reservan cruces de aparicion y el helipuerto. Los objetos mayores tienen huellas y colisiones adaptadas; las colocaciones conservan la conectividad.
Se crea un atlas ilustrado original de dieciocho objetos mediante image_gen. Se revisan las imagenes en Unity y se elige la primera variante; el atlas se importa sin mipmaps, con transparencia y filtrado bilinear. Se anaden marcas de suelo, rutas medicas, senales, huellas, deterioro y vegetacion en un mesh por mapa; maximo doce luces cosmeticas.
Las capturas permiten corregir colores de vertices en espacio lineal, juntas de atlas, textos cruzando paredes y orden de dibujo que ocultaba al jugador bajo las cajas. No se modifican colliders con estos ajustes visuales. Se anaden avisos de reserva recibida y falta de municion al HUD.
La validacion separa 1224 combinaciones logicas en .NET (con los archivos reales del generador y tipos matematicos equivalentes) de 300 mapas y colisiones reales dentro de Unity. Se verifican recogida, recarga y expiracion del cooldown en ciudad, hospital y base. Los intentos de captura fallidos se conservan; se espera al recorte de camara antes de exportar vistas de juego y generales.

2026-12-17 - Continuacion: se reabre el proyecto desde Unity Hub y se verifica la correccion de cache. La regresion QUALITY completa termina con exito; se fuerza descarga de recursos y se conservan sprites, contornos fisicos y animacion. Se archiva el informe fresco como THEME_GAMEPLAY_REGRESSION_RESULTS.txt. Se continua con la comprobacion visual y de reaparicion de mundos antes de construir el ejecutable.

2026-12-17 - Comprobacion final de mundos: 300 mapas en Unity, colisiones, recogida y recarga de municion, cooldown y capturas de las tres ambientaciones superados. Se fuerza descarga de recursos entre victoria y revancha; las tres revanchas renderizan correctamente tras la correccion de cache. Informe THEME_IDENTITY_RESULTS.txt y nueve capturas actuales en ThemeIdentityPreviews. Se inicia el build Windows actualizado.

2026-12-17 - Cierre de esta entrega: build Windows superado a las 14:18:35 tras corregir autoridad de municion en la primera ronda LAN. Tres partidas de cuatro procesos independientes superadas a partir de las 14:20:29, con suministro y compra replicados; doce informes correctos y logs revisados. Se crea Builds/ZombieSurvival2D-Postapocaliptico-LAN.zip (90.561.152 bytes), se comprueban entradas y SHA256 de la DLL contra la version probada. Se restaura ProjectSettings desde la copia exacta anterior al build, conservando cambios previos del usuario. No se crea commit ni push.

2026-12-17 - Entrenamiento solicitado: se reutiliza el mundo local con un arranque individual separado del registro competitivo. Nueva entrada de menu, seleccion de mapa/dispositivo y panel F1/Select con simulacion pausada. Herramientas de zombis/oleadas, catalogo de armas, suministros, salud, reaparicion, tienda, monedas y mejoras. Se prepara validacion de los tres mapas, armas reales y regresion de victoria para dos jugadores.

2026-12-17 - Entrenamiento final: la bateria completa pasa a las 14:48:04, incluidos F1 y Select mediante dispositivos virtuales, cuchillo, reserva infinita activable/desactivable y bloqueo de movimiento. Se revisa tambien el ejecutable de forma interactiva en los tres mapas: tabs, generacion de cinco zombis, AK-47, pausa, regreso al menu y salida. Se ajusta la pausa para indicar entrenamiento individual y permitir regresar directamente al menu. Build final superado a las 14:48:57; paquete Builds/ZombieSurvival2D-Entrenamiento-LAN.zip. Sin commit ni push; cambios previos de configuracion preservados.

2026-12-17 - Renovacion de menus solicitada: superficies redondeadas antialias, azul noche con acentos menta/coral/lavanda/ambar, portada con tarjetas de modos, iconos, fondo de luces suaves y entradas/hover animados con efectos reducidos. Se conservan controles, accesibilidad y flujos existentes; se extiende navegacion con mando a tarjetas Rect. Las etiquetas cortas de tienda dejan de usar el padding de contenedores grandes.

Menus: prueba funcional final superada a las 19:41:31, con tarjeta de LAN accionada por mando virtual, escala 150 %, contraste, efectos reducidos, entrenamiento, pausa y compra real. Capturas ampliadas revisadas; se ajustan etiquetas decorativas, separacion de texto ampliado, botones de tamaño explicito, interruptores y acceso corto a panel/pausa. Se inicia el build Windows y se preparara un paquete completo nuevo.

Cierre de menus: build Windows superado a las 19:42:58. Se revisa el ejecutable nativo: portada, hover, opciones, interruptor de contraste activado/desactivado, scroll, entrada a entrenamiento, retorno y salida. Sin excepciones de runtime comprobadas en MODERN_MENU_STANDALONE_PLAYER.log. Se preservan las opciones existentes y se restauran los cambios temporales de build y la serializacion de TimeManager. Se empaqueta Builds/ZombieSurvival2D-Menus-Modernos-LAN.zip; no se crea commit ni push.

2026-12-17 - Revision de colocacion y desgaste solicitada: se detectan objetos de todos los tipos asignados al azar a calles/interiores y grupos de discos usados para vegetacion, humedad y sangre. Se introducen reglas por uso, limites por tipo, separacion y proteccion de puertas. Las paradas se reservan a aceras junto a calles horizontales; coches/autobuses se orientan con los carriles y los camiones van a patios de carga. El hospital limita escaneres, coloca ambulancia en la entrada y evita equipo en pasillos. La base mantiene vehiculos, torres y tiendas fuera de los edificios y municion en armerias. El desgaste pasa a grietas, parches irregulares y marcas de ruedas, recortados al suelo correspondiente. Se prueban cambios de esquema mapa 4/protocolo 9 para sincronizar orientacion y variantes.

Revision visual: se inspeccionan detalles de parada/autobus en bordillo, sala de diagnostico y tanque junto al perimetro. La bateria de 300 mapas pasa con Ciudad 16-18 objetos, Hospital 19-25 y Militar 20; colisiones del arte girado y revancha correctas. La regresion completa de tienda por E, PvP y Supervivencia pasa a las 20:08:53 tras corregir la inyeccion de teclado del ejecutor. Se inicia el build con mapa 4/protocolo 9 para verificar la red en las tres ambientaciones.

Cierre de escenarios: build Windows superado a las 20:10:04; red final en tres temas superada con cuatro procesos por tema y doce informes correctos. Se conserva evidencia propia de esta revision y se verifica el ZIP completo contra la DLL probada por SHA256. Se restauran cambios temporales de build y TimeManager, conservando configuracion previa del usuario. No se crea commit ni push.

2026-12-17 - Proporciones solicitadas: el renderer escalaba cada eje por separado para llenar la huella y el atlas tenia margenes transparentes. Se recorta cada sprite a sus limites alfa (metadatos, sin modificar la ilustracion) y se aplica escala uniforme dentro de la reserva de colocacion. La camara recalcula su relacion de aspecto a partir del viewport real cuando cambia su tamaño. Se comprueba ausencia de estiramiento en ilustraciones, tres resoluciones y vistas de uno a cuatro jugadores.

Cierre de proporciones: bateria superada a las 20:23:13 y build Windows a las 20:26:17. Se revisan capturas del coche, ambulancia y tanque; las 18 ilustraciones se ajustan sin deformacion. Se prepara Builds/ZombieSurvival2D-Proporciones-Corregidas-LAN.zip y se preservan los ajustes previos del usuario. Sin commit ni push.

2026-12-17 - Senales y alineacion: se eliminan los rotulos flotantes de tienda/municion; se dibujan toldo, mostrador y cartuchos como identificadores. Se alinean pasos de peatones y bordes con las celdas reales de carretera, cortando las lineas en los cruces. Placas de calle solo en aceras despejadas; nombres de edificios sobre tramos solidos de pared, sin puertas. Hospital ajusta guias y umbrales a la reticula real. Bateria SIGNAGE_RESULTS superada a las 20:40:06; se revisan capturas de cruce urbano y hospital.

Cierre de senaletica: regresion de tienda, municion y PvP superada a las 20:41:05; build Windows a las 20:41:53. Paquete nuevo Builds/ZombieSurvival2D-Senales-Alineadas-LAN.zip, con todas las mejoras previas. Configuracion temporal de build/tiempo restaurada desde copia previa; configuracion propia del usuario preservada. Sin commit ni push.


2026-12-18 - Mejora limitada a calles: superficie continua de asfalto, losas de acera, bordillos con juntas/sombra y cunetas; pintura vial desgastada y desagues despejados. Integrada en TilemapBuilder, sin alterar datos del mapa ni colisiones. Compilacion directa de juego/editor correcta. Ejecucion visual bloqueada por conexion rechazada al servicio de licencias de Unity; se incluye Validate Street Design para completar la comprobacion en el editor. Detalles y limites en STREET_DESIGN.md. Sin nueva build, commit ni push.

2026-12-18 - Cierre de calles mediante control del escritorio: Unity abierto desde Hub, validacion 48/80/128 superada, capturas revisadas y build Windows empaquetada. ZIP verificado por CRC y DLL por SHA256. Play Mode comprobado con cambio Ciudad/Hospital/Ciudad y salida de Play. Inicio standalone bloqueado por timeout de aprobacion del control del PC. Se restaura solo la referencia temporal de preloadedAssets modificada por el proceso de build. Sin commit ni push.

2026-12-18 - Limpieza visual solicitada: retirados nombres de calles/edificios en tres escenarios; el sprite de edificio asignado a interiores se sustituye por mobiliario destrozado sin cambiar las colisiones. Tienda y municion redibujadas, sin disco de color y sin letras. Se incorpora validacion de 300 mapas, margenes transparentes y ausencia de rotulos, mas empaquetado Windows propio. Se corrige una llamada redundante a contornos fisicos rechazada por Unity 6.7; las paredes siguen usando collider Grid.

Cierre de limpieza visual: 300 mapas, ausencia de rotulos, muebles interiores y transparencias de estaciones correctos; regresion de tienda/municion/PvP superada. Build final a las 17:44:09 y ZIP completo verificado; no se ha hecho commit/push.

2026-12-18 - Personajes: creado atlas original con dos supervivientes y seis zombis. Integracion de malla animada continua para extremidades, respiracion y acciones, sin modificar la fisica. Se detecta y corrige durante la prueba de partida la incompatibilidad de adjuntar MeshRenderer a un objeto con SpriteRenderer; la nueva piel reside en un hijo independiente. Se preserva el apuntado y los controladores de juego.

Verificacion de personajes: ocho identidades/diez poses superadas; regresion de partida superada a las 19:35:54 con cuatro cuerpos animados activos y sin errores. Se revisan captura de marcha y captura real del mapa. Se inicia el empaquetado Windows de Personajes Modernos.

Cierre de personajes: build Windows superada a las 19:37:38, ZIP final verificado por CRC y hash de ensamblado. Incluye todos los cambios previos del escenario. Se conserva el arte nuevo en Resources y se restaura la referencia temporal de build en ProjectSettings. Sin commit ni push.

2026-12-18 - Correccion tras rechazo visual: se retira la imagen completa y se reemplaza por un modelo cenital de 16 piezas por actor. Pies apoyados en coordenadas mundiales, articulaciones conectadas, torso alineado con el apuntado y manos ligadas al arma. Pruebas de 1185 apoyos/giro 360 y regresion de partida superadas. Build Personajes-Articulados a las 20:03:15 verificada por CRC/hash; GIF de 78 cuadros para revisar el movimiento. Se restaura solo la referencia temporal de preloadedAssets. Sin commit ni push.


## 2026-12-18 - Corrección de pies y nuevos efectos de sonido

Se corrige la postura retrasada de ambos pies y se limita el giro de las punteras respecto al cuerpo. Se conserva el apoyo en el suelo al caminar, correr, retroceder y desplazarse lateralmente. Se redibuja la bota con puntera ancha y talón estrecho.

Se incorporan 27 clips OGG de Kenney (CC0) y Q009 (CC BY-SA 3.0), con atribución y licencias incluidas en la build. Cuatro familias de disparo, cinco pasos de hormigón y dos tipos de impacto con cinco variantes cada uno sustituyen los antiguos sonidos tonales.

Verificación: ModernActorValidation pasa 1185 comprobaciones de apoyo, recorridos en cinco direcciones a tres velocidades, giro completo y orientación de punteras. ActionAudioValidation verifica clips, variantes y serialización; QualityUpgradeValidation pasa daño de proyectiles real, tienda, munición, PvP y reinicio Survival. La muestra Audio-Preview.wav reúne los nuevos efectos; sus segmentos Q009 conservan licencia CC BY-SA 3.0 y sus segmentos Kenney CC0.


## 2026-12-19 - Entradas sin paneles superpuestos

Se elimina de RuinedSceneDressing.City el dibujo repetido de rectángulos verde oscuro con tablas diagonales marrones que aparecía frente a las fachadas y puertas. Se retira el elemento completo señalado por el usuario. Cambio exclusivamente visual; no altera el mapa ni sus colisiones.


## 2026-12-19 - Online por Relay y exportacion web

Se instala Web Build Support para Unity 6000.7.0f1 y Multiplayer Services 2.6.0. ONLINE usa autenticacion anonima y asignaciones Relay para anfitrion y tres invitados. Windows usa DTLS y navegador WSS a traves de Relay; LAN conserva UDP e IP. El menu permite crear sala, compartir codigo, unirse y cancelar solicitudes pendientes. Se invalida una solicitud al salir para evitar conexiones que terminen despues de abandonar el menu.

Se adapta el perfil web a PlayerPrefs y se evita aplicar automaticamente pantalla completa al cargar opciones en navegador. Se añaden herramientas de compilacion Windows y Web/itch.io, junto con una prueba entre dos procesos que exige conexion Relay, mismo mapa, sala preparada, partida activa y snapshots de oleadas. Los resultados concretos se registran en ONLINE_*_RESULTS.txt.

La publicacion sigue pendiente mientras no se verifique el acceso a itch.io. No se ha anunciado una URL publica ni se han aceptado nuevas condiciones de facturacion.


Resultado final del bloque online: prueba real de dos procesos Windows por Relay/DTLS superada con sala preparada, mismo checksum y partida/oleadas activas. La exportacion Web termino correctamente y se verificaron integridad ZIP, index.html en raiz, limites de itch.io y servicio HTTP con MIME WebAssembly correcto. ZIP web: 30027975 bytes; SHA256 3e66f7e7b664b4adc559933b7c70c66d271b12facb2412ed74aaa800412bb288. La ejecucion en Chrome sigue pendiente: la autorizacion de control de esa aplicacion caduco. El usuario confirma que aun no tiene cuenta de itch.io; publicacion pendiente de crearla y acceder. No se afirma que la version web haya sido jugada ni publicada. La compilacion original termino antes de reiniciarla con generacion compacta; no se cambio esa opcion ni se repitio la build terminada.

## 2026-12-20 - Catalan y castellano
Se anade catalogo de 340 textos, idioma catalan por defecto, selector persistente en opciones y traduccion local de menus, HUD, tienda, entrenamiento y resultados. Los avisos de red conservan el idioma canonico en transporte y se traducen al mostrar; nombres y codigos no se modifican. Perfiles anteriores migran a version 3 conservando ajustes. Compilacion C# runtime/Web/editor y 1377 aserciones con adaptadores .NET superadas. Prueba en Unity y builds pendientes por fallo del Licensing Client (error 199); no se reemplazan los ZIP ni la version publica con archivos sin verificar. Ver LANGUAGES.md y LANGUAGE_TEST_RESULTS.txt.
