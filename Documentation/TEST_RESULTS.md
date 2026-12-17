# Resultados de pruebas
## 2026-12-14 — Fases 1 y 2

| Prueba | Resultado real | Evidencia / alcance |
|---|---|---|
| Inspección de Unity, paquetes, Input System y URP | Superada | ProjectVersion, manifest, packages-lock y ProjectSettings |
| Compilación estática fase 1 | Superada, exit 0 | Roslyn instalado con Unity; CS1701 del conjunto de referencias de la comprobación |
| Compilación estática fase 2 | Superada, exit 0 | Incluye scripts runtime, generador y comprobaciones |
| Compilación e importación por el editor abierto | Superada | Library/ScriptAssemblies/Assembly-CSharp.dll y Assembly-CSharp-Editor.dll regeneradas; Bee informa exitcode 0; las validaciones ejecutaron ese código |
| Generación de escenas/prefabs/materiales/sprite | Superada | Ejecutada por Unity 6000.7.0f1 en el proyecto real; Assets/Generated |
| Referencias básicas de prefabs y ScriptableObjects | Superada | ValidateReferences dentro del generador |
| Dos ejecuciones sucesivas del generador | Superada | Rutas y SHA256 sin cambios, incluidos los .meta |
| Caminar a 4,5 y correr a 6,5 unidades/s | Superada | Simulación PhysicsScene2D en Play Mode |
| Diagonal normalizada y frenada a cero | Superada | Simulación física |
| Esquiva de 2 unidades, final de duración, cooldown y recuperación | Superada | Simulación a pasos de 0,02 s; el último paso limita distancia |
| Esquiva contra pared fina de 0,2 unidades | Superada | El collider no cruza la pared |
| Orientación hacia la derecha | Superada | AimAt y rotación de Rigidbody2D |
| Triggers no bloquean esquiva | Superada | Recorrido de 2 unidades conservado |
| Entrada física de teclado/ratón por una persona | Pendiente | Ver controles en README |
| Cámara suave, límites y distintos aspectos visuales | Pendiente de comprobación visual | Ver recorrido manual en README |
| Inicio desde Bootstrap y repetición de Play | Pendiente de prueba manual | Escenas generadas y registradas, pero no se presenta la prueba física como prueba del arranque completo |
| Build Windows | No ejecutada | Fuera de la validación realizada; fase 16 |
| Armas/red/IA y fases posteriores | No implementadas | Fuera del alcance autorizado |

## Evidencia conservada
- PHASE2_GENERATION_RESULTS.txt: salida real del generador y comparación de hashes.
- PHASE2_PHYSICS_RESULTS.txt: salida real de las cinco comprobaciones físicas.
La comprobación física corre en escenas con física local, sin simular la escena del usuario.
No se afirma una validación visual ni una partida multijugador.

## Incidencias de verificación
El primer batch abortó por proyecto abierto. Una copia temporal no pudo inicializar la licencia
(acceso WMI y canal IPC); ese proceso se interrumpió y no se usó como evidencia de éxito.
La captura/control visual de Unity devolvió timeouts. Las solicitudes Refresh sí provocaron
importación, verificada por los ensamblados y registros producidos por el editor.
Un ejecutor temporal de editor realizó generación y validación y se retiró al terminar.
La primera prueba física falló por usar CreateScene fuera de Play Mode; se corrigió y
se repitieron los cinco casos, todos superados.
## 2026-12-15 — Fase 3

| Comprobación ejecutada en Unity 6000.7.0f1 | Resultado |
|---|---|
| Catálogo de siete armas según tabla y referencias de audio | Superada |
| Munición no negativa, recarga parcial/temporizada y reserva máxima | Superada |
| Cadencia, cargador vacío y bloqueo durante recarga | Superada |
| Cambio conserva munición, cancela recarga y mantiene cadencia | Superada |
| Escopeta: ocho perdigones, un cartucho y 120 de daño total | Superada |
| Proyectil rápido: impacto único e ignorar tirador | Superada |
| Pared fina bloquea incluso con cañón visual al otro lado | Superada |
| Jugadores amigos no reciben daño por proyectil | Superada |
| Alcance máximo y reutilización del pool | Superada |
| Cuchillo: arco frontal, cooldown y un golpe por objetivo | Superada |
| Cuchillo no atraviesa paredes | Superada |
| Puerta de autoridad rechaza órdenes y detiene proyectiles | Superada; prueba local, no de red |
| Escena WeaponsTest: arranque, lectores de entrada, disparo y recarga reales, cámara y límites | Superada |
| Generador ejecutado dos veces, rutas/hashes idénticos | Superada |
| Prefab Player, Bootstrap, MovementTest y GameSettings anteriores sin cambios | Superada mediante Git |
| Compilación estática e importación/ejecución del editor abierto | Superada |
| Percepción de audio/efectos y teclado/ratón por una persona | Pendiente |
| Build Windows y sincronización host/client | No ejecutadas; fases posteriores |

La primera pasada falló en el tiro de integración porque el ratón podía cambiar la orientación asumida por la prueba.
Tras fijar esa orientación y usar el ángulo físico como dirección de simulación, se repitió la suite completa con éxito.
Se conserva el fallo inicial como evidencia; no se oculta en el registro académico.
La compilación estática emitió CS1701 por netstandard del conjunto de referencias de comprobación,
como en la entrega anterior. Las APIs obsoletas detectadas inicialmente se sustituyeron antes de la ejecución final.
La generación y pruebas se ejecutaron en el editor abierto porque el batch detectó el proyecto ya en uso.
Informes: PHASE3_GENERATION_RESULTS.txt, PHASE3_TEST_RESULTS.txt y PHASE3_INITIAL_TEST_FAILURE.txt.

## Fase 4 — 2026-12-15
Superadas en Unity: 1) seis datos según tabla, 2) A* con desvío y desconexión, 3) ataque/cooldown/autoridad,
4) veneno total 12, 5) muerte y recompensa únicas, 6) explosión, 7) persecución física,
8) aparición válida/rechazo fuera del mapa/cerca del jugador/sin autoridad,
9) arranque real de ZombiesTest y aparición automática. Generador idempotente y compilación también superados.
Evidencia: PHASE4_TEST_RESULTS.txt y PHASE4_GENERATION_RESULTS.txt. No son pruebas de networking ni de cuatro jugadores.
Push a GitHub: intentado, fallido por resolución DNS. No se marca como realizado.

## Fase 5 — 2026-12-15
Superados seis grupos de comprobaciones en Unity:
1. Cien semillas reproducibles, todo el suelo conectado y reservas despejadas.
2. Rutas A* a todos los puntos reservados en diez mapas y al menos 95 geometrías distintas.
3. Dimensiones 48/80/128 y semillas negativas, cero e int.MinValue/int.MaxValue.
4. JSON, checksum, reconstrucción por semilla, corrección completa válida y rechazo de datos incorrectos.
5. Escena real con dos Tilemaps, geometría CompositeCollider2D y punto de aparición libre de pared.
6. Rechazo de generación sin autoridad, dos regeneraciones sin duplicados y zombis en el mapa resultante.
Incluida correspondencia de SpawnPointManager entre coordenadas de celda y mundo.
Generador idempotente y compilación superados. Evidencia: PHASE5_TEST_RESULTS.txt y PHASE5_GENERATION_RESULTS.txt.
No se afirma sincronización entre ordenadores ni pruebas de cuatro jugadores: corresponden a fases posteriores.
Pendiente revisión perceptiva con teclado/ratón por el usuario y build Windows.

## Fase 6 — 2026-12-15
| Comprobación | Resultado real |
|---|---|
| Compilación estática e importación en Unity 6000.7.0f1 | Superada |
| Generación de NetworkTest e idempotencia | Superada |
| Build Windows de desarrollo | Superada en dos ejecuciones |
| Host y cliente en procesos Windows independientes por loopback UDP | Superada |
| Dos preparados e inicio por anfitrión | Superada |
| Checksum de mapa idéntico en ambos procesos | Superada |
| Entrada del cliente mueve el actor calculado por servidor | Superada |
| Cuatro disparos causan muerte validada por host | Superada |
| Munición 8, una baja y 600 monedas replicadas | Superada |
| Tercer proceso rechazado por límite de dos | Superada |
| Desconexión retira el cliente del servidor | Superada |
| Regresión de armas, incluida simulación cosmética sin daño | Superada: catorce comprobaciones |
| Dos ordenadores distintos, latencia real y firewall de LAN | Pendiente |
| Reconexión repetida, desconexión forzada del host y corrección fragmentada entre binarios diferentes | Pendiente de comprobación manual/adicional |
| Cuatro jugadores, pantalla dividida y Relay | No implementados en esta fase |

Los informes contienen campos específicos de cada rol: por ejemplo moved se comprueba en cliente,
serverInput/serverKill en host, y twoPlayers=false es lo esperado para el tercero rechazado.
No se presentan estas pruebas como una partida competitiva completa ni como una prueba entre ordenadores.
La prueba automatizada usa un zombi inmóvil para hacer deterministas los cuatro impactos; la IA se verificó en Fase 4.
Se inspeccionaron los logs de procesos. Una traza informativa del bootstrap contiene el nombre
GetOrCreateSystemsAndLogException, pero el mensaje original es informativo y no una excepción observada.

Fase 7: superada prueba de cinco procesos independientes por UDP/loopback: cuatro preparados, identidades/números únicos, mapa idéntico, tres clientes con movimiento/cuatro disparos/baja/recompensa, rechazo del quinto y retirada tras desconexión. Prueba en cuatro ordenadores pendiente. PHASE7_TEST_RESULTS.txt.

Fase 8: superados cobertura/no solapamiento de viewports, bordes de flechas, sesiones locales 2/3/4 con dispositivos únicos, modo solo mandos, rechazo de duplicados, movimiento exclusivo del mando asignado y detección de desconexión. Mandos físicos y acabado visual pendientes. PHASE8_TEST_RESULTS.txt.

## Fase 9 - 2026-12-15

| Comprobación ejecutada | Resultado |
|---|---|
| Compilación en Unity 6000.7.0f1 y build Windows de desarrollo | Superada |
| Umbral 29/30, un ganador, bloqueo de estadísticas, desempates, precisión y reinicio | Superada en Play Mode |
| Reaparición a los 5 s, 100 HP, conservación de bajas/monedas y protección durante 2 s | Superada en Play Mode |
| Victoria compartida en pantalla dividida, bloqueo de actores y nueva partida limpia | Superada en Play Mode |
| Dos rondas completas, 30 bajas cada una, cuatro procesos Windows por UDP/loopback | Superada |
| Resultado de cada ronda en los cuatro procesos: ganador, clasificación y todos los datos discretos iguales | Superada; tolerancia temporal de 0.000001 s por redondeo JSON double |
| Regreso a sala, preparados, otra semilla y checksum común en revancha | Superada |
| Regresión de armas | 14 comprobaciones superadas |
| Regresión local: sesiones 2/3/4, cámaras, indicadores, dispositivos virtuales e independencia de entrada | 4 grupos superados |
| Cuatro ordenadores físicos, latencia real y mandos físicos | Pendiente |
| Revisión visual final, balance de duración, accesibilidad y rendimiento objetivo | Fases posteriores |

La primera ejecución detectó resultados vacíos por serialización de null; se añadió finished explícito.
La segunda ejecución completó ambas rondas con éxito en los cuatro bots; el comprobador rechazó únicamente una diferencia de redondeo de 1e-15 s. Sus archivos originales se verificaron de nuevo con la comparación corregida. Los informes de ambos intentos y la evidencia JSON original se conservan; no se reescribieron los resultados del juego.
La prueba de red usa blancos inmóviles de 1 HP creados exclusivamente con --zs-victory 1, con daño, proyectiles, recarga y recompensas reales. Los assets normales mantienen sus valores. No es una medición de duración de una partida normal.
Evidencias: PHASE9_RULES_TEST_RESULTS.txt, PHASE9_NETWORK_TEST_RESULTS.txt, PHASE9_COMBAT_REGRESSION_RESULTS.txt, PHASE9_LOCAL_REGRESSION_RESULTS.txt y Phase9Evidence/.
En los logs inspeccionados de la ejecución completa no se observaron excepciones del juego. Unity mantiene advertencias de análisis de estáticos UAL0010/UAL0013 ya existentes; no son errores de compilación.

## Fase 10 - 2026-12-15

| Comprobación ejecutada | Resultado |
|---|---|
| Compilación Unity 6000.7.0f1 y builds Windows | Superada |
| Reglas hasta oleada 20: presupuestos, tipos, jefes, pausas, reintentos, cap, parada y reinicio | Superada |
| Escena física aislada con prefabs: 25 vivos, rechazo del 26, reutilización de hueco y autoridad | Superada |
| Normal de oleada 2: 108 HP; jefe de oleada 10: 2580 HP; datos base intactos | Superada |
| Inicio local, parada por victoria, vuelta a sala, reinicio y aislamiento de pruebas sin zombis | Superada |
| Cuatro procesos Windows: oleada 1 de 8, descanso real de 10 s y oleada 2 de 12 con 108 HP | Superada por UDP/loopback |
| Regresión de zombis: catálogo, A*, persecución, ataques, toxicidad, explosión, baja/recompensa única y apariciones | 9 comprobaciones superadas |
| Regresión competitiva: dos rondas de 30 bajas, resultados compartidos y otro mapa | Superada de nuevo en cuatro procesos |
| Varios ordenadores físicos, rendimiento con 25 enemigos y balance con personas | Pendiente |

Evidencias: PHASE10_RULES_TEST_RESULTS.txt, PHASE10_NETWORK_TEST_RESULTS.txt, PHASE10_ZOMBIE_REGRESSION_RESULTS.txt y PHASE10_VICTORY_REGRESSION_RESULTS.txt. Los cuatro informes individuales de la prueba de oleadas se guardan en Phase10Evidence/.
En la prueba de red de oleadas, el host inmoviliza y elimina enemigos de la primera oleada sin sumar bajas para aislar la transición y la espera. La prueba competitiva separada usa los blancos acelerados de Fase 9; las reglas de oleadas se desactivan en ese fixture. El límite de 25 se alcanzó en la prueba de prefabs, no en la de red (máximo observado: 2).
Se inspeccionaron los logs de la prueba de oleadas: no se observaron excepciones ni errores del juego. Continúan las advertencias de análisis de estáticos ya documentadas.

## Fase 11 - 2026-12-15

| Comprobación ejecutada | Resultado |
|---|---|
| Compilación Unity 6000.7.0f1, generación repetida de catálogo y builds Windows | Superada; GUID del catálogo conservado |
| Precios de las siete armas, quince niveles de mejora y débitos exactos | Superada |
| Rechazo de fondos insuficientes, importes negativos, producto desconocido, autoridad/estado/ronda/alcance/vida inválidos | Superada |
| Propiedad, ranuras, confirmación de sustitución, nivel máximo, solicitudes duplicadas/antiguas | Superada |
| Velocidad 5.85 unidades/s, resistencia al daño, recarga al 70 %, daño de proyectil 34 conservado desde el lanzamiento | Superada con componentes y física 2D reales |
| Límites de salud y munición, cargador intacto al comprar reserva, rechazo con salud/reserva llenas y cuchillo | Superada |
| Reaparición conserva mejoras, arma, dinero y bajas; 100 HP y máximo mejorado de 200 | Superada |
| La réplica retira armas de la ronda anterior | Superada |
| Tienda por jugador local, supresión de movimiento durante compra, monederos separados, marcadores y reinicio | Superada con mando virtual y API de apertura de tienda |
| Cuatro procesos Windows: tres compradores remotos, MP5, cinco mejoras, munición y botiquín | Superada; saldo final 12950, salud 120 y reserva 300 en cada cliente |
| Precio/propietario falsificados, producto desconocido y repetición en red | Rechazados o ignorados como corresponde; monedero del host permanece en 500 |
| Regresión de armas | 14 comprobaciones superadas |
| Regresión de zombis | 9 comprobaciones superadas |
| Regresión de victoria/revancha en cuatro procesos | Dos rondas de 30 bajas superadas |
| E/Y, navegación y compras con mandos físicos y varios ordenadores físicos | Pendiente de comprobación manual |
| Balance de precios, diseño final del panel y accesibilidad | Fases posteriores |

Evidencias: PHASE11_RULES_TEST_RESULTS.txt, PHASE11_NETWORK_TEST_RESULTS.txt, PHASE11_COMBAT_REGRESSION_RESULTS.txt, PHASE11_ZOMBIE_REGRESSION_RESULTS.txt y PHASE11_VICTORY_REGRESSION_RESULTS.txt. Informes individuales en Phase11Evidence/.
El fixture de red se activa solo con --zs-shop 1: el host coloca a los compradores junto a la tienda, les concede 20000 monedas mediante una baja de prueba y les aplica 50 de daño. Desde las 20500 monedas compran productos por 7550; no se presenta esa financiación artificial como economía normal. Se comprueba tanto el snapshot como los componentes de equipo, salud y mejoras reconstruidos en cliente.
La regresión competitiva conserva sus blancos acelerados de 1 HP y el fixture de oleadas desactivado; no mide balance o duración de una partida normal.
Los logs inspeccionados de la prueba de compras no muestran errores o excepciones del juego. Continúan las advertencias de análisis de estáticos ya documentadas.
## Fase 12 — 2026-12-15

| Comprobación | Resultado |
| --- | --- |
| Generador completo ejecutado dos veces, identidad de assets | Superada; GUIDs conservados |
| Biblioteca Ciudad/Hospital/Base militar | 48 PNG distintos, seis objetos por tema, tiles de 32 píxeles, PPU 32, Point y sin compresión |
| Cien semillas por tema | 300 mapas deterministas, conectados, posiciones seguras y tiendas accesibles |
| Semillas extremas, dimensiones 48/128, JSON, checksum y corrección | Superada; huellas corruptas rechazadas |
| Física por tema | 6400 celdas por tema con sondas circulares de radio 0,035; coinciden con la navegación |
| Sondas puntuales exactas sobre triangulación | Dos discrepancias por tema; cuatro desplazamientos de 0,001 y la sonda circular detectan correctamente los sólidos |
| EnvironmentTest y regeneración | Tres temas, huellas visuales/físicas coherentes, dos Tilemaps conservados |
| Render real URP | Tres capturas revisadas, cada una supera el control de al menos 32 colores |
| Windows y cuatro procesos por loopback | Tres rondas, Ciudad/Hospital/Base militar; mismos mapas/resultados en los cuatro participantes |
| Victoria y regreso a sala | 30 bajas por ronda, 90 impactos letales reales con fixture acelerado de 1 HP |
| LAN en ordenadores físicos y mandos físicos | Pendiente de comprobación manual |

Evidencias principales: PHASE12_RULES_TEST_RESULTS.txt, PHASE12_NETWORK_TEST_RESULTS.txt, Phase12Evidence/ y EnvironmentPreviews/. Los intentos fallidos y diagnósticos se conservan; su corrección está descrita en ERRORS_AND_SOLUTIONS.md. La prueba de red verifica funcionamiento y sincronización; los blancos de 1 HP no miden balance, dificultad o duración normales. Los informes de regresión se añaden al completar sus ejecuciones.
Regresión adicional de mapas: PHASE12_MAP_REGRESSION_RESULTS.txt supera cien semillas, A*, tamaños/semillas extremas, JSON/corrección, generación física, autoridad, dos regeneraciones y aparición automática de zombis. Se conservan por separado el primer fallo de espera y el intento interrumpido.
Regresión adicional de tiendas: PHASE12_SHOP_REGRESSION_RESULTS.txt supera compras con cuatro procesos Windows y tres compradores remotos; costes exactos, equipo/mejoras/munición/salud replicados y rechazo de repetición/falsificación. Se guarda el JSON individual en Phase12Evidence/shops/. Logs inspeccionados sin excepciones/errores del juego.
La compilación estática final también supera todos los scripts: advertencia CS1701 propia del ensamblado del comprobador y CS4014 ya existentes en limpiezas de las validaciones 10/11. Build Windows actualizado en Builds/LAN/. Las modificaciones temporales de preloadedAssets generadas durante pruebas se restauran al estado inicial.
## Fase 13 — 2026-12-16

| Comprobación | Resultado |
| --- | --- |
| Generación de MainMenu repetida y orden del build | Superada; GUID conservado y menú como primera escena |
| Perfil de opciones aislado | Guardado/recarga, límites, nombre normalizado y recuperación de JSON corrupto superados |
| Dirección/puerto | IP inválida, puerto 0 y 65536 rechazados; IP/puerto válidos aceptados |
| Menú principal, opciones, estadísticas y créditos | OnGUI renderiza las cuatro páginas sin errores |
| Ruta LAN desde menú y creación de host | Superada con sala real, ID de 8 caracteres y bloqueo de inicio con un solo jugador |
| Regreso al menú desde red | Superado; NetworkSessionManager persistente retirado |
| Pausa | Local detiene el reloj y bloquea mando virtual; red mantiene el reloj y bloquea entrada local |
| Tienda y Escape | Se abre cerca del marcador; volver cierra tienda sin abrir pausa |
| Resultados e historial | Una muerte autoritativa registrada, dos participantes locales guardados y duplicados rechazados |
| Revancha y regreso al menú | Superados; muertes reiniciadas y reloj restaurado |
| Regresión de pantalla dividida | Dos/tres/cuatro participantes, viewports e indicadores, asignación de mandos virtuales y desconexión superados |
| Regresión Windows desde MainMenu | Cuatro procesos, tres temas/rondas, 90 bajas aceleradas y resultados iguales en los cuatro participantes |
| Revisión visual | Cinco capturas reales: menú, sala, HUD local, tienda y victoria; formato compacto y cierre fijo de tienda revisados |
| Mandos físicos, LAN física y conexión WAN directa | Pendientes de prueba manual |
| Relay por código | Pendiente de configuración de servicios; se indica en el menú |

Informes: PHASE13_INTERFACE_TEST_RESULTS.txt, PHASE13_LOCAL_REGRESSION_RESULTS.txt y PHASE13_NETWORK_REGRESSION_RESULTS.txt. Datos originales en Phase13Evidence/ y capturas en InterfacePreviews/. Se conserva la primera validación y la siguiente revisión visual por separado. La regresión de red reutiliza el comprobador de Fase 12 con el build de Fase 13: de ahí su etiqueta interna PHASE 12 NETWORK PASSED. Los bots saltan desde la primera escena MainMenu a NetworkTest, mientras el usuario entra por el menú.
Las capturas de victoria de las pruebas locales usan registros de bajas otorgados por la API para verificar interfaz e historial; no se presentan como una partida humana ni como impactos de proyectil. La regresión de cuatro procesos sí usa 90 bajas por proyectiles y objetivos acelerados de 1 HP. No mide balance ni conectividad entre ordenadores físicos.
Los perfiles reales y el modo de pantalla del usuario no se modifican por la validación: SaveManager usa una ruta temporal exclusiva en el editor. Los ajustes de volumen y reloj se restauran al terminar.
Compilación Windows final tras los ajustes visuales: LAN build PASSED, registrada en PHASE13_BUILD_RESULTS.txt. No se repite la prueba de combate después de esos ajustes de tamaños/orden de dibujo; las reglas de autoridad y networking permanecen iguales a las de la regresión superada.
## Fase 14 — 2026-12-16

| Comprobación | Resultado |
| --- | --- |
| Generador repetido | GUIDs conservados, nueve prefabs con presentación |
| Audio original | 17 WAV mono: muestras finitas, no silenciosas y sin recorte digital; dos bucles de 8 segundos |
| Sprites y estados | 40 frames 32x32, dos familias y diez estados comprobados |
| Pool | Mil explosiones sin aumentar los 192 sprites ni las 24 voces; todas las partículas expiran |
| Eventos de juego | Daño, curación, disparo y recarga reales activan presentación |
| Opciones de audio | Migración de versión 1 a 2 y persistencia de música/efectos independientes superadas |
| Datos cosméticos inválidos | Posición NaN rechazada por el receptor de presentación |
| Reproducción en Unity | AudioSource activo y captura visual revisada; no equivale a verificar altavoces |
| Cuatro procesos Windows | Tres rondas, tres temas y 90 bajas aceleradas; mapas y resultados iguales |
| Efectos remotos | Cada cliente procesa 180 eventos del servidor; coincide con mensajes recibidos |
| Regresión de menús/tienda/pausa/historial | Fase 13 superada con la presentación integrada |
| Regresión de zombis | Nueve grupos de comprobaciones superados, incluidos veneno, explosión y recompensa única |
| Escucha por altavoces/auriculares | Pendiente de comprobación manual; la captura de sistema requiere un modelo con entrada de audio y no está disponible en esta sesión |
| LAN y mandos físicos | Pendientes de prueba manual |

Evidencias: PHASE14_PRESENTATION_TEST_RESULTS.txt, PHASE14_NETWORK_TEST_RESULTS.txt, PHASE14_UI_REGRESSION_RESULTS.txt y PHASE14_ZOMBIE_REGRESSION_RESULTS.txt. Datos originales en Phase14Evidence/; captura de Unity en PresentationPreviews/Effects.png. El informe de red conserva también la etiqueta del comprobador de Fase 12 reutilizado, y añade PHASE 14 NETWORK FX PASSED.
El host produjo 413 efectos locales. Los clientes produjeron 393/392/394, incluidos 180 eventos remotos cada uno. Los procesos batch verifican recepción y activación del pool; no generan audio físico ni demuestran render de píxeles en sus ventanas sin gráficos. La captura de editor verifica por separado el aspecto de los efectos.
El primer intento de red pasó combate pero falló la presentación por una referencia a la escena persistente; no se presenta como éxito de efectos. Los dos informes iniciales de recursos fallidos se conservan. Tras regenerar Single y reparar referencias, las comprobaciones completas pasan.
La prueba de red usa objetivos de 1 HP para acelerar 90 bajas por proyectiles y no mide balance de una partida normal. Los perfiles de prueba son temporales y los niveles de AudioListener se restauran. No se modificó el volumen o silencio del sistema para intentar escuchar.

## 2026-12-16 - Fase 15, primer bloque
Compilacion estatica de Assembly-CSharp y Assembly-CSharp-Editor superada (0 errores). Registro: PHASE15_STATIC_BUILD_RESULTS.txt. git diff --check sin errores.
Prueba preparada: Tools > Zombie Survival > Validate Phase 15 Settings and Input. Comprueba reparacion de opciones invalidas, limites, persistencia, teclado virtual reasignado y sensibilidad. Escribe Temp/phase15-settings-results.txt. NO EJECUTADA en esta sesion: acceso al editor por escritorio agotado; lanzamiento terminal sin log. Las pruebas runtime, la inspeccion visual y la medicion de rendimiento de cuatro jugadores siguen pendientes. No se declara Fase 15 superada.

## 2026-12-16 - Fase 15, resultados de cierre

| Grupo | Resultado | Evidencia |
| --- | --- | --- |
| Opciones, persistencia, valores invalidos, teclado y mando virtual | Superado | PHASE15_SETTINGS_RESULTS.txt |
| Navegacion con mando, slider y retorno; captura cancelable con B | Superado | PHASE15_PLAY_RESULTS.txt |
| Tienda con apertura reasignada a A: abrir, comprar sin cerrar y cerrar con B | Superado | PHASE15_PLAY_RESULTS.txt |
| Cuatro camaras, 25 enemigos vivos, reduccion de FX y salida A* reutilizable | Superado | PHASE15_PLAY_RESULTS.txt |
| Regresion de zombis | Superado | PHASE15_ZOMBIE_REGRESSION_RESULTS.txt |
| Regresion local 2/3/4 y aislamiento de dispositivos | Superado | PHASE15_LOCAL_REGRESSION_RESULTS.txt |
| Regresion de interfaz, pausa, historial, resultados y retorno | Superado | PHASE15_UI_REGRESSION_RESULTS.txt |
| Cuatro procesos, tres temas/rondas y 180 eventos remotos por cliente | Superado | PHASE15_NETWORK_REGRESSION_RESULTS.txt |

La bateria completa termino con PHASE 15 SUITE PASSED a partir de las 15:56. Despues de dos ajustes de interaccion en menus/tienda se repitio la prueba dirigida, que termino a las 16:01:28 con exito; no se repitio networking por cambios exclusivos de interfaz.
Ultima medicion del editor: i5-11400H / RTX 3050 Laptop, cuatro vistas y 25 enemigos vivos; 686 frames durante ocho segundos, media 11,67 ms y percentil 95 de 16,53 ms, 434 busquedas A*. Son jugadores quietos: no se certifica el objetivo de 60 FPS en el ejecutable durante una partida completa ni en otros equipos.
Capturas revisadas en Phase15Evidence: opciones ampliadas, cuatro vistas con etiquetas separadas e interfaz de regresion. Se conservaron los intentos fallidos/interrumpidos; las capturas historicas de Phase13 se restauraron tras archivar las nuevas en su carpeta propia.
Quedan para la comprobacion final del proyecto: LAN entre ordenadores diferentes, mandos fisicos y rendimiento del ejecutable durante combate completo. Relay por codigo sigue pendiente de configurar servicios.

Build Windows final de Fase 15 superado despues de los ajustes de interfaz; MainMenu/NetworkTest/LocalTest incluidos, DLL actualizada el 16-12-2026 a las 16:02:16. PHASE15_BUILD_RESULTS.txt conserva resultado nativo, duracion y SHA256. La red se verifico antes de los ultimos ajustes exclusivos de interfaz; estos se verificaron despues mediante la prueba dirigida de menu/tienda. No se afirma que la Fase 16 ni las pruebas en equipos fisicos esten completadas.

## 2026-12-16: PvP, tienda y primera renovacion ilustrada

| Comprobacion | Resultado | Evidencia |
|---|---|---|
| Compilacion estatica de runtime/editor | Cero errores; avisos de referencias/analyzers | Temp/quality-static-build.txt |
| PvP local con cuatro jugadores y oleadas activas | Superado | QUALITY_RULES_RESULTS.txt |
| Apertura con E, alcance y compra de botiquin | Superado; compra invalida no gasta monedas | QUALITY_RULES_RESULTS.txt |
| Proyectil real contra rival, autolesion bloqueada, proteccion y baja unica | Superado | QUALITY_RULES_RESULTS.txt |
| Zombis sin puntos PvP; victoria a 10, resultado congelado y reinicio | Superado | QUALITY_RULES_RESULTS.txt |
| Regresion Supervivencia: sin fuego entre jugadores y objetivo 30 | Superado | QUALITY_RULES_RESULTS.txt |
| Suministros autoritativos y cooldown individual | Superado | QUALITY_RULES_RESULTS.txt |
| Tres temas ilustrados, atlas compartido y collider real de pared | Superado; capturas inspeccionadas | QUALITY_RULES_RESULTS.txt, QualityPreviews/ |
| Build Windows MainMenu/NetworkTest/LocalTest | Superado a las 21:09:26 | QUALITY_BUILD_RESULTS.txt |
| Cuatro procesos UDP/loopback: modo, tres compras, zombis, reaparicion y resultado identico | Superado | QUALITY_NETWORK_RESULTS.txt, QualityNetworkEvidence/ |
| Logs finales sin aviso de contornos ni excepciones de runtime comprobadas | Superado | QualityNetworkEvidence/*.log |

La prueba de red usa dano fatal preparado por el host para acelerar el final; la primera reaparicion espera los cinco segundos reales. No sustituye una partida manual entre equipos fisicos ni una medicion de rendimiento del ejecutable. El usuario ya confirmo la LAN de la version anterior; esta actualizacion necesita repetirse en sus equipos.
La primera prueba standalone completo las reglas de red pero mostro avisos de contornos de sprites. Se conservan QUALITY_NETWORK_FIRST_ATTEMPT.txt y la evidencia temporal de ese intento. La repeticion final verifica tambien los logs y el resultado completo de todos los participantes tras corregir lectura de atlas/contorno.
La API de contornos fue actualizada por Unity a OverridePhysicsOutline durante el build final; se conserva el comportamiento rectangular probado. La Fase 16 completa y Relay por codigo siguen pendientes.

## 2026-12-17: mapas postapocalipticos y municion LAN

| Comprobacion | Resultado | Evidencia |
|---|---|---|
| Generador real en harness .NET: tres temas, cuatro tamanos, 102 semillas | 1224 mapas conectados y deterministas | THEME_MAP_LOGIC_RESULTS.txt |
| Motor Unity: distribuciones propias, puntos seguros, JSON y 18 objetos ilustrados | 300 mapas superados | THEME_IDENTITY_RESULTS.txt |
| Colisiones reales, reserva, recarga y cooldown en cada tema | Superado | THEME_IDENTITY_RESULTS.txt |
| Victoria, descarga forzada de recursos y revancha visible en los tres temas | Superado; nueve capturas revisadas | ThemeIdentityPreviews/, THEME_IDENTITY_RESULTS.txt |
| Regresion de tienda, PvP y Supervivencia, atlas y sprites descargables | Superado | THEME_GAMEPLAY_REGRESSION_RESULTS.txt |
| Compilacion Windows actualizada | Superado | THEME_BUILD_RESULTS.txt |

La prueba standalone descubrio que la primera ronda LAN dejaba las cajas de municion sin autoridad: el mapa se crea antes de StartHost. Se corrige explicitamente la autoridad de PrepareHost y se exige reserva exacta en cada cliente. La regresion local anterior no cubria este orden de arranque. Los intentos fallidos y el arreglo del lector de logs compartidos se conservan en THEME_NETWORK_FIRST_* y THEME_NETWORK_LOG_READER_ATTEMPT.txt.

Red final: THEME NETWORK PASSED. Ciudad, hospital y militar completan cuatro procesos UDP/loopback cada uno (12 informes correctos): reserva de suministro replicada, tres compras remotas, zombis vivos, primera reaparicion real de cinco segundos, diez bajas PvP y resultado identico. Los doce logs no contienen MissingReferenceException, NullReferenceException, InvalidOperationException ni errores de contorno comprobados. Evidencia: THEME_NETWORK_RESULTS.txt, THEME_NETWORK_{CITY,HOSPITAL,MILITARY}_RESULTS.txt y ThemeNetworkEvidence/.
El ZIP ZombieSurvival2D-Postapocaliptico-LAN.zip contiene la DLL probada, verificada por SHA256. Usar la carpeta completa en todos los equipos (protocolo 8). Esta prueba loopback no sustituye la repeticion manual entre ordenadores ni mide FPS durante combate completo.

## 2026-12-17: entrenamiento para un jugador

TRAINING PASSED: entrada desde menu, seleccion de mapa, un jugador y una camara completa; seis tipos de zombi y limite de 25, oleadas, limpieza, armas del catalogo y cuchillo reales, recarga, reserva infinita activable/desactivable, cajas, compra de botiquin, cinco mejoras, invulnerabilidad, panel pausado con controles bloqueados y 40 bajas sin terminar en las tres ambientaciones. Se verifica muerte/reaparicion real a cinco segundos, reinicio, mando virtual individual, retorno al menu e historial vacio. La victoria normal a 30 con dos jugadores sigue funcionando.
Evidencia: TRAINING_RESULTS.txt y TrainingPreviews/. Regresion completa de cuatro jugadores, PvP, tienda, Supervivencia y cache de sprites superada: TRAINING_MULTIPLAYER_REGRESSION_RESULTS.txt. El primer intento se interrumpio sin avanzar fotogramas y se conserva en TRAINING_FIRST_ATTEMPT.txt; las repeticiones completas pasaron.

Repeticion final de entrenamiento a las 14:48:04: TRAINING PASSED, incluido F1 y Select mediante eventos del Input System, cuchillo, reserva infinita activada/desactivada y bloqueo de movimiento. Prueba interactiva standalone: entrada desde menu, tres mapas, cuatro pestañas, cinco zombis, AK-47, pausa, regreso al menu y salida. TRAINING_BUILD_RESULTS.txt conserva ese primer build y la prueba interactiva; TRAINING_FINAL_BUILD_RESULTS.txt registra la compilacion final tras ajustar los textos de pausa y la comprobacion de entradas.

Build final de entrenamiento superado a las 14:48:57. ZombieSurvival2D-Entrenamiento-LAN.zip: 90.568.805 bytes; EXE/DLL/datos/instrucciones comprobados y DLL del paquete identica por SHA256 a la compilacion final. Se conserva el formato original de TimeManager.asset tras una migracion automatica del serializador de Unity; no se cambia el paso de fisica. Ver TRAINING_FINAL_BUILD_RESULTS.txt.

## 2026-12-17: menus modernos

MODERN MENUS PASSED (19:38:58). La tarjeta de Red local se activa con un mando virtual y abre la conexion; opciones, entrenamiento, historial y creditos se renderizan. Se verifican escala 150 %, alto contraste y efectos reducidos, panel de entrenamiento, pausa, tienda con compra real y retorno al menu. Capturas compactas/ampliadas revisadas en ModernMenuPreviews/. Se corrigen tinte explicito de las superficies, altura de botones Rect y espacio de etiquetas con texto ampliado antes de la compilacion final. La prueba interactiva y el build se registran aparte.

Repeticion final de menus (19:41:31): MODERN MENUS PASSED despues de ajustar interruptores y altura explicita de botones de tienda. Se revisan las capturas finales: la portada y sus botones con escala 150 % ya no recortan textos y la tienda no solapa botones con detalles. Regresion de PvP/Supervivencia, tienda por E, combate y atlas superada en MODERN_MENU_GAMEPLAY_REGRESSION_RESULTS.txt.

Compilacion Windows de menus superada a las 19:42:58. Revision interactiva nativa superada para portada, hover, opciones, interruptor de contraste (restaurado), desplazamiento, entrenamiento, retorno y salida. No hay MissingReferenceException, NullReferenceException, InvalidOperationException ni error de contorno en el log comprobado. No se repite una partida entre equipos fisicos en este bloque de presentacion. MODERN_MENU_BUILD_RESULTS.txt recoge build, prueba nativa y verificacion del paquete.

## 2026-12-17: objetos por contexto y suelo sin discos

SCENERY_PLACEMENT_RESULTS.txt supera 300 mapas (100 semillas de 80x80 por entorno), casos extremos de 48/128, determinismo/JSON, conectividad, limites de duplicados, separacion y ubicaciones. Ciudad: 16-18 objetos; Hospital: 19-25; Militar: 20. Paradas fuera de la calzada, ambulancia en entrada y equipo militar exterior fuera de edificios. Tambien se verifican dimensiones del arte girado contra colisiones, recogida/recarga/cooldown y revancha tras descargar recursos. Doce capturas actuales en SceneryPlacementPreviews/, incluidas vistas de detalle de parada, diagnostico y patio militar; revisadas visualmente.

Build de escenarios superado a las 20:10:04. SCENERY_NETWORK_RESULTS.txt supera Ciudad/Hospital/Militar con cuatro procesos por tema: doce informes correctos y checksum que incluye orientacion/variante, compra, reserva de municion, reaparicion y resultado identico. Los logs se comprueban sin errores de referencia ni contorno. Evidencia conservada en SceneryNetworkEvidence/. ZIP final: ZombieSurvival2D-Escenarios-Revisados-LAN.zip, 90.579.178 bytes; DLL comparada por SHA256 contra el build probado. No sustituye una repeticion manual entre equipos fisicos.

2026-12-17 - Proporciones: PROPORTION_RESULTS.txt superado a las 20:23:13. Se comprueba escala uniforme de las 18 ilustraciones y ajuste dentro de la huella, 300 mapas mas extremos 48/128, colisiones y municion/recarga/revancha en tres temas. Proyeccion con pixeles por unidad iguales en ambos ejes: 1-4 viewports y capturas 1280x720, 1024x768 y 1920x810. Se exportan 21 capturas reales a ProportionPreviews. No se repite la bateria de red del bloque anterior porque este cambio conserva generacion fisica, formato 4 y protocolo 9.

Build de proporciones: Windows superado a las 20:26:17, resultado en PROPORTION_BUILD_RESULTS.txt. Esta revision se verifica con pruebas y capturas del motor; no se atribuye una nueva prueba LAN o sesion interactiva standalone.

2026-12-17 - Senaletica: SIGNAGE_RESULTS.txt superado a las 20:40:06. 300 mapas deterministas mas tamanos 48/128; en los tres mundos construidos, placas dentro del mapa y libres de objetos/tiendas, 16 pasos sobre calzada urbana y ausencia del OnGUI de rotulos de municion. Se comprueban colisiones, recogida, recarga, cooldown, revancha, escala uniforme y proyeccion. 22 capturas reales en SignagePreviews; revision visual de cruce y hospital. No se repite red porque se conservan mapa fisico y protocolo.

Regresion de senaletica: SIGNAGE_GAMEPLAY_RESULTS.txt superado a las 20:41:05. Tienda abierta por E solo en rango, compra real y validacion de saldo; municion con cooldown; PvP y Supervivencia correctos. Se conservan las indicaciones del HUD y las reasignaciones de controles.

Build de senaletica: Windows superado a las 20:41:53; resultado y verificacion de paquete en SIGNAGE_BUILD_RESULTS.txt. Capturas revisadas: cruce urbano, pasillo hospitalario y vista general militar. Pruebas de esta revision realizadas en Unity; no se atribuye una nueva sesion LAN ni una prueba interactiva standalone.
