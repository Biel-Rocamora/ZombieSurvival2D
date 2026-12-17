# Decisiones técnicas
## Fase 1 — 2026-12-14
Unity y C#: requisitos del proyecto, integración del editor, físicas 2D y herramientas automatizables. Se conserva Unity 6000.7.0f1 instalado; no se afirma que esta versión pertenezca a la rama LTS. Migrar a LTS requerirá verificar compatibilidad antes de cambiar versión.
URP: se reutiliza UniversalRP.asset con Renderer2D existente. Sprites unlit para que la prueba básica no dependa de luces.
Core independiente del futuro networking; estados sin reglas competitivas anticipadas. ScriptableObjects para configuración.
Generación incremental: crea únicamente recursos ausentes bajo Assets/Generated. No modifica escenas/prefabs existentes ni elimina escenas ajenas. Para regenerar un recurso, copiar los cambios propios y borrar explícitamente solo ese recurso desde Unity.
Netcode y host-client: decisiones requeridas, implementación aplazada a fase 6; el host validará la partida. Sin servicios Relay en estas fases.
Procedural, Tilemap y A*: decisiones previstas por el maestro, aún sin implementar; semillas para compartir mapas, Tilemap para cuadrícula y A* para rutas en obstáculos.
Fuentes: https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/rigidbody2d/linearvelocity
https://github.com/Unity-Technologies/InputSystem/blob/develop/Packages/com.unity.inputsystem/Documentation~/using-actions-workflow.md
## Fase 2
InputActionMap propio para controles de esta fase; se conserva el asset de entrada de la plantilla.
PlayerInputReader recoge entrada; PlayerController2D simula física en FixedUpdate y expone comandos para futuras fuentes de entrada.
Velocidades 4,5/6,5; aceleración 45 y frenada 30 unidades/s² configurables.
Rigidbody2D dinámico, gravedad cero, rotación física, interpolación y detección continua. Collider circular: la orientación no altera la huella física.
La esquiva barre el cuerpo antes de asignar velocidad; limita el último paso para completar exactamente 2 unidades en 0,25 s, si no hay obstáculo. En impacto se interrumpe; no concede invulnerabilidad.
Cooldown de 2 s desde el inicio; sin dirección de movimiento no hay esquiva. Se ignoran triggers y la propia figura del Rigidbody.
Cámara usa posición interpolada del Transform en LateUpdate; el jugador nunca se traslada mediante Transform.
Recursos existentes incompatibles provocan error explícito en lugar de sobrescribirse.
La futura simulación de red deberá ejecutarse en el host, desactivando el lector local en entidades remotas.

El título de la ventana del editor identifica esta instalación como Unity 6.7 LTS (6000.7.0f1).
La versión exacta se conserva en ProjectSettings/ProjectVersion.txt.
Las validaciones físicas utilizan Play Mode con escenas Physics2D locales; el menú automatiza
entrada/salida de Play y conserva el flujo normal cuando se ejecuta estando ya en Play.

## Fase 3 — 2026-12-15
WeaponData contiene configuración compartida; WeaponState mantiene munición individual sin mutar el ScriptableObject.
WeaponInventory ofrece tres ranuras (principal, secundaria y cuchillo). El jugador empieza con M1911 y cuchillo.
Cambiar arma cancela la recarga sin transferir munición; la cadencia global no se reinicia al cambiar.
El controlador acepta órdenes y dispone de una puerta de autoridad. En esta fase solo se ejecuta en modo local;
la conexión con la autoridad host y la replicación se implementarán en la Fase 6. No equivale a networking ya implementado.
Proyectiles visuales sin collider: barrido CircleCast en la PhysicsScene2D desde la posición previa, antes de mover el visual.
El primer barrido empieza en el centro físico del jugador para impedir tiros a través de paredes con el cañón visual.
Se omiten colliders del tirador y de jugadores. Los impactos se procesan una sola vez; el cuchillo deduplica por IDamageable
y comprueba línea de visión para no golpear a través de paredes.
Pool limitado de proyectiles (192) y anillo de impactos (24); se rechaza el disparo sin consumir munición si no hay capacidad
para todos los perdigones. La escopeta usa ocho proyectiles y consume un cartucho.
Dispersión con RNG local al controlador; el futuro host será responsable de resolver los disparos. Retroceso visual y pérdida
temporal de precisión configurables. Cadencia y recarga avanzan por pasos de simulación.
Se generan WAV originales diferenciados por arma, destello y marcas de impacto básicos, sujetos al acabado de la Fase 14.
Las teclas F1-F7 y T pertenecen exclusivamente a WeaponRangeDiagnostics de la escena de prueba. No constituyen economía ni compras.
Valores no definidos por el maestro: reserva inicial cinco cargadores, máxima diez, recarga 1,5 s (escopeta 2,8; francotirador 2,5),
cuchillo 40 de daño, alcance 1,4 y 120 ataques/min. Todos configurables; precios son datos sin sistema de compra todavía.
Fuente primaria de consulta: https://docs.unity3d.com/cn/6000.0/ScriptReference/PhysicsScene2D.CircleCast.html

## Fase 4
A* de cuatro vecinos evita recortes diagonales. Cuadrícula del recinto fijo derivada de colisiones,
ignorando actores dinámicos; las rutas se recalculan cada 0,5 s y el movimiento usa Rigidbody2D y barrido.
La Fase 5 reutilizará NavigationGrid con los datos del mapa. Salud, IA y spawner tienen puerta de autoridad local;
el cableado de servidor/cliente permanece pendiente de la Fase 6.
PlayerHealth incorpora únicamente salud, muerte y veneno. H restaura salud como control de diagnóstico;
el sistema de reaparición de cinco segundos no se adelanta a su fase.
PlayerRewards es un contador local básico para comprobar la entrega única por muerte, sin economía de compras.

## Fase 5
Generador puro separado de representación y actores. RNG xorshift de enteros y versión del formato en MapDescription;
no consume el estado global de UnityEngine.Random. Cuatro habitaciones garantizadas más intentos de habitaciones adicionales;
un árbol de corredores une todas. Se aceptan obstáculos solo si todo el suelo sigue conectado.
Mapas de 80x80 por defecto, admitiendo 48-128 por eje. Cuatro puntos de jugador y reservas de zombis/tienda con 3x3 libres.
La tienda es solo una reserva espacial, no un comercio adelantado a Fase 11.
Checksum binario canónico de versión, semilla, dimensiones, geometría y puntos. JSON completo como corrección comprobada.
MapSeedManager no transporta datos por red; ofrece reconstrucción/validación para el futuro host-client.
Dos Tilemaps reutilizables con colisión compuesta; se procesan cambios antes de activar apariciones.
La navegación comparte exactamente la cuadrícula del mapa. La regeneración limpia zombis y proyectiles anteriores,
reposiciona el cuerpo físico del jugador y reajusta cámara y spawner. No se inician la Fase 6 ni ambientaciones de la Fase 12.

## Fase 6
Se usa CustomMessagingManager de NGO 3.3 con Unity Transport 6.7. Los actores se replican mediante
snapshots propios en vez de NetworkTransform/NetworkVariable: así se reutiliza sin duplicar la lógica de las fases anteriores.
El host mantiene cuerpos físicos y lógica de combate/IA. Las réplicas del cliente desactivan simulación y daño, interpolan jugadores
y actualizan zombis con estado del servidor. El cliente solo controla su actor, su cámara y envía comandos.
Ritmos iniciales: entrada 20 Hz y snapshots 10 Hz; fiabilidad fragmentada de NGO para el protocolo inicial.
Dos plazas reservadas durante aprobación para evitar aceptar una tercera conexión simultánea.
Entrada finita/normalizada, identidad tomada del remitente, máximo de comandos y cadencia/cooldown/ammo validados en servidor.
Nombres de hasta veinte caracteres; número, color y un identificador de sesión asignado por host.
Se inicia con dos preparados. Una desconexión detiene la partida y vuelve a estado de espera; no hay migración de host.
No se añaden Relay, cuatro jugadores, pantalla dividida ni reglas competitivas de Fase 9.
La UI OnGUI es diagnóstica y provisional, no el acabado de Fase 13.
Los procesos automáticos de verificación usan opciones de línea de comandos explícitas; no se activan al jugar normalmente.

Fase 7: se amplía el protocolo existente sin duplicar combate/IA. Aprobación por plazas reservadas, números 1-4 únicos y cuatro apariciones del mapa. La prueba histórica de Fase 6 conserva capacidad 2 explícita por argumentos; uso normal admite 4.

Fase 8: cada LocalPlayerInput conserva un dispositivo explícito; se rechazan duplicados. Dos vistas verticales, tres con mitad superior y dos cuartos inferiores, cuatro cuadrantes. Indicadores usan coordenadas de cada cámara, nombres/números/colores, flechas y distancias con opciones de ocultación. Sin modo híbrido red+local ni espectador opcional.

Fase 9: una clase de reglas sin MonoBehaviour decide el ganador por orden de eventos del servidor; el resultado es una copia de valores y no lee estadísticas mutables después del cierre. Se bloquean todas las fuentes de puntuación y simulación de combate. Protocolo 2 incorpora ronda, clasificación, resultado y cuenta atrás de reaparición. El daño estadístico se limita a la salud restante del objetivo; precisión = proyectiles que causan daño / proyectiles disparados (cada perdigón cuenta). Nueva ronda restaura salud, carga inicial y estadísticas y genera nueva semilla, manteniendo identidades de la sala. Reaparición conserva inventario, dinero y bajas, rellena un cargador si está vacío y elige el punto de aparición más alejado de los enemigos vivos. Protección solo autoritativa. No se implementan oleadas ni compras en esta fase.

Fase 9: las marcas temporales double se comparan con tolerancia de un microsegundo al verificar JSON recibido y reserializado. Identidades, orden de clasificación, bajas, daño, disparos, monedas, precisión y checksum se comparan exactamente. Se conserva evidencia cruda por proceso y por ronda en Phase9Evidence/.

Fase 10: WaveDirector es una máquina de estados compartida sin dependencia de escenas. Comienza en oleada 1 y solo descansa cuando se han generado todos los enemigos presupuestados y no quedan vivos. Cantidad 8 + 4*(n-1), salud base*(1+0.08*(n-1)), redondeada al entero más cercano; no se modifican ScriptableObjects. Cadencia de aparición 0.5 s y máximo 25 vivos. Una aparición bloqueada se reintenta sin descontar presupuesto. Se desbloquean corredores/3, tanques/5, tóxicos/6, explosivos/7, mezclas/8 y un jefe al comienzo de cada múltiplo de 10, incluido dentro del total de esa oleada. Se detiene por victoria/desconexión y se reinicia al volver a jugar. El protocolo 3 añade WaveSnapshot: número, total, generados, vivos y descanso; solo el host simula en red. Local reutiliza la misma clase. Las escenas individuales antiguas conservan su generador diagnóstico; las partidas NetworkTest y LocalTest usan las nuevas oleadas.

Fase 11: catálogo ScriptableObject en Assets/Generated/Resources/ShopCatalog.asset, creado solo si falta y con GUID conservado. Precios de armas del maestro; mejoras sucesivas 1000/2500/5000. Consumibles configurables: munición 250 (reserva hasta máximo, sin rellenar cargador) y botiquín 300 (+50 HP, con tope). Compras permitidas con vida y partida activa a 2.5 unidades de una tienda, durante combate o descanso; no se pausa ni se aplica protección. Una principal, una secundaria y cuchillo; reemplazar un arma requiere confirmación explícita y no reembolsa la anterior. Todas las condiciones se validan antes del débito y la aplicación ocurre en el hilo del host sin awaits. Secuencias monotónicas por actor y ronda impiden cobrar solicitudes repetidas o antiguas. No se acepta precio ni propietario del cliente. El protocolo 4 replica identificadores de armas y niveles; los clientes reconstruyen equipo desde el mismo catálogo, incluyendo vaciar la primaria en revancha. Salud 120/150/200; movimiento +10/20/30 %, daño +10/20/35 %, recarga y resistencia -10/20/30 %. El daño entero se redondea al más próximo; la bonificación se captura al lanzar cada proyectil. La recarga mejorada se aplica a nuevas recargas, sin modificar la que ya está en curso. La esquiva conserva distancia y duración. Reaparecer conserva mejoras y máximo de salud pero restaura 100 HP, como exige el apartado 15.

Fase 12: formato de mapa 2 y protocolo de red 5. Habitaciones, tema y mobiliario forman parte del checksum, además de suelos y apariciones. Se comparten habitaciones/pasillos y se validan obstáculos temáticos de 1x1, 2x1, 1x2 o 2x2 antes de colocarlos: no se aceptan solapamientos, puntos reservados ni desconexión de la superficie transitable. Las imágenes originales tienen 32 píxeles por celda, Point, 32 PPU, sin mipmaps ni compresión. Cada tema tiene seis suelos, cuatro paredes y seis objetos. Los objetos no añaden colisiones paralelas: ocupan las mismas celdas sólidas del Tilemap y A*. Un tile con sprite transparente/color Clear conserva el collider Grid bajo el mobiliario. El CompositeCollider se genera explícitamente al reconstruir con Delaunay. Las pruebas usan consultas físicas de radio 0.035 (el de los proyectiles) en todas las celdas y sondas de punto desplazadas para detectar uniones numéricas, en vez de asumir que una consulta infinitesimal siempre es estable. Assets existentes y GUID se conservan al regenerar. EnvironmentTest reutiliza el mapa individual y añade selección F8/F9/F10; las partidas completas seleccionan tema en los menús LAN/local.
Fase 13 - Se conserva IMGUI y se concentra la navegación en MainMenuUI para integrar los sistemas existentes sin duplicar autoridades ni inventarios. NeonUI proporciona estilos, paneles y fondo original animado; el HUD conserva un área por cámara y las tiendas sus dispositivos. MainMenu es la entrada del ejecutable; los bots explícitos saltan a NetworkTest. El retorno cierra y destruye el NetworkManager persistente para permitir otra sesión.
La pausa local usa Time.timeScale y lo restaura al reanudar/salir. En red no modifica el reloj del host: bloquea únicamente la entrada local y envía movimiento/acciones neutros, con aviso de vulnerabilidad. Escape cierra primero una tienda abierta.
Opciones e historial usan JSON en Application.persistentDataPath/Profile. Escritura por archivo temporal y reemplazo con copia .bak; errores visibles y recuperación de opciones corruptas a valores seguros. El historial conserva hasta 100 participaciones, con ID de resultado y número de jugador para evitar duplicados; local registra a cada participante y LAN solo al jugador del proceso. No se registra una partida abandonada como victoria. Las pruebas usan un directorio Temp independiente y evitan cambiar el modo de pantalla real.
Online por IP pública reutiliza transporte UDP; Relay por código sigue sin configuración y se explica en pantalla. El ID de sesión visible sirve para diagnóstico y no se presenta como código para unirse.
Fase 14 - PresentationLibrary contiene 15 señales originales, dos músicas PCM mono de 8 segundos, 40 frames (dos por estado y familia jugador/zombi), una partícula y un halo. Las seis variantes de zombi comparten ciclo y conservan sus colores. La orientación usa la rotación cenital continua ya calculada por el motor; caminar/correr reutilizan ciclo a distinta cadencia. No se usa un Animator adicional: ActorPresentation selecciona frames y estados de idle, marcha, carrera, apuntado, disparo, recarga, golpe, muerte, reaparición y esquiva.
Cada escena activa tiene un pool de 192 SpriteRenderers y 24 voces de efectos, más una fuente musical. Las emisiones reutilizan índices circulares; un exceso sustituye el efecto más antiguo. Casquillos, sangre, impactos, humo y halos son cosméticos. Las luces se representan mediante halos translúcidos: no se altera la iluminación ni el material unlit de los mapas. Pasos y gruñidos se calculan localmente con atenuación/pan respecto a la cámara más cercana, también en pantalla dividida. No se añade sacudida de cámara.
El host emite mensajes fx para daño, muerte, ataque, explosión, curación y compra. El receptor de servidor ignora fx enviados por clientes; los clientes solo aceptan mensajes del servidor. Proyectiles ya replicados generan sus propios impactos y el mensaje de disparo existente activa audio/destello sin duplicar la escopeta por cada perdigón (ventana de 0,02 s). Los eventos cosméticos no conceden bajas, dinero ni daño. En batch se conservan contadores/efectos para verificar red y se omite reproducción física de audio.
Opciones versión 2 conserva volumen general y añade música/efectos independientes. La migración desde versión 1 mantiene el volumen general y establece niveles seguros por categoría. Los recursos se generan una sola vez y se conservan GUIDs/ediciones al repetir; se añaden componentes de presentación a los nueve prefabs existentes sin sustituir sus componentes de simulación.
Fase 14 introduce protocolo 6 por el nuevo mensaje cosmético fx. Todos los participantes deben usar el mismo build actualizado; se rechaza la versión anterior en el handshake.

## Fase 15, primer bloque
Conservar version 2 de opciones y campos aditivos con inicializadores para perfiles anteriores. Validar numeros no finitos y nombres de Key; limitar cache de teclas a 256 entradas. Reasignaciones compartidas por lectores local/LAN/diagnostico, conservando asignacion independiente de dispositivos. Sensibilidad del mando mediante suavizado exponencial dependiente del tiempo; raton conserva apuntado absoluto. Reducir efectos conserva sonidos y eventos/estados de animacion, omitiendo emision de particulas. Sin sacudidas de camara en la implementacion actual. Frecuencia de snapshots solo modifica envio de estado del anfitrion; por defecto 10 Hz como antes. Medicion y pruebas del motor pendientes.

## Fase 15: controles, menus y rutas
Las acciones de teclado/raton de combate, inventario, tienda y clasificacion usan AccessibleInput compartido por LAN, local y escenas de diagnostico. Escape/Start permanecen reservados para pausa/retorno. Se validan y persisten asignaciones; las colisiones se intercambian cuando el tipo de control lo permite. Las seis acciones de mando de juego tambien admiten cambio de boton; sticks/cruceta y controles de menu permanecen estables. El menu permite escribir con selector de caracteres, cancelar captura con B y alternar con raton. En tienda abierta se conservan A para comprar, LB para confirmar reemplazo y Y/B para cerrar, de forma independiente al boton elegido para abrirla.
NavigationGrid conserva workspace y MinHeap por mapa; FindPath admite lista de salida reutilizable por actor. Consultas sincronas, sin uso concurrente. Los recálculos iniciales se reparten en cinco grupos de 20 ms; ataques y fisica no se retrasan. Las pruebas conservan la ruta minima y limpian rutas invalidas.
Las mediciones de ocho segundos en editor con cuatro vistas y 25 enemigos vivos son diagnosticas; no se extrapolan a todos los equipos ni al combate completo en standalone. Se conservan informes de intentos fallidos/interrumpidos y evidencia final.

## 2026-12-16: PvP y direccion ilustrada
Tras la prueba LAN comunicada por el usuario se priorizan la localizacion de tiendas, el modo todos contra todos con zombis y la renovacion visual. El usuario elige estilo dibujado e ilustrado; esta eleccion actualiza la direccion pixel art inicial.
PvP separa PlayerKills de bajas de zombis y fija un objetivo inicial de 10; Supervivencia mantiene 30 zombis. Host y local comparten CompetitiveMatch. El protocolo 7 incluye modo actual y siguiente modo de sala; los clientes no deciden dano, dinero ni puntuacion. Las bajas de zombis no actualizan el instante de desempate PvP.
Las tiendas conservan alcance 2,5 y compras durante la partida. Se anaden terminales, distancia/direccion y aviso al intentar abrir fuera de alcance. Las cajas de municion recargan reserva con cooldown individual de 20 segundos. La posicion fisica se usa para comprobar la recogida.
IllustratedArt comparte dibujos y un atlas por tema; TilemapRenderer conserva modo Chunk y colliders Grid. Los bordes de pared dependen de sus vecinos; no cambian la semilla, geometria o checksum del mapa. Personajes usan ocho fotogramas de movimiento y deformacion suave, sin modificar fisica. Recursos se preparan al construir el mapa para evitar generacion durante el movimiento.

## 2026-12-16: estructura y presentacion por ambientacion
Formato de mapa 3 y protocolo 8 identifican el cambio de generacion fisica y huellas de objetos. La semilla y las decisiones de generacion siguen siendo enteras y deterministas; se conserva el checksum autoritativo y la correccion por descripcion. El cliente no decide colisiones, recogidas ni compras.
Cada tema tiene su propia disposicion. Ciudad ofrece calles abiertas entre manzanas; Hospital conecta alas clinicas; Base militar conserva un patio central y una zona de aterrizaje despejada. Los puntos de aparicion muestran el entorno principal y las posiciones reservadas se respetan al colocar objetos.
El atlas ilustrado es visual: sus regiones no definen rutas ni colisiones. PropSize establece la huella y TilemapBuilder escala cada sprite a ella. Los suelos y paredes siguen compartiendo atlas; se extruye un texel en el margen para evitar juntas por filtrado bilinear. La decoracion pintada usa colores lineales cuando el proyecto renderiza en Linear, para conservar el contraste elegido.
Los recursos antiguos se conservan para trazabilidad. La validacion historica de Fase 12 comprueba su existencia y la de los objetos ilustrados activos; las huellas vigentes se comprueban en el motor con la validacion de mundos actual.

2026-12-17: la preparacion inicial del mapa del anfitrion declara su autoridad explicitamente, porque ocurre antes de StartHost y no puede depender de IsServer. El resto de mapas y las replicas mantienen el control del servidor. Las pruebas standalone validan la reserva exacta de cada cliente; el lector de logs usa FileShare.ReadWrite mientras el proceso sigue vivo.

2026-12-17 - Entrenamiento: reutilizar LocalTest, mapas, IA, armas, tienda y suministros reales con un arranque StartTraining de un jugador; StartLocal conserva el minimo de dos. No se registra el jugador de entrenamiento en CompetitiveMatch ni se llama a Begin, por lo que las bajas no terminan el sandbox ni producen resultados/historial. El panel tiene pausa temporal propia y restaura el tiempo al cerrarse, cambiar mapa o salir. Las herramientas solo se habilitan con IsTraining y no tienen endpoints de red.

2026-12-17 - Menus modernos: conservar IMGUI y su navegacion probada, con texturas redondeadas antialias en cache, controles compartidos y tarjetas Rect integradas en MenuNavigation. Transiciones con tiempo no escalado y apagado por efectos reducidos. Separar estilo de botones de tamaño explicito del estilo de GUILayout evita que fixedHeight recorte controles y fuentes ampliadas. Las capsulas decorativas ajustan su texto a una linea; botones principales y texto de interfaz respetan la escala.

2026-12-17 - Objetos por contexto: separar reglas de colocacion del dibujo, con comprobaciones compartidas por generador/validador. El formato 4 serializa quarterTurns y variant y los incluye en checksum; protocolo 9 impide mezclar ejecutables que interpretan distinto los objetos. El renderer aplica el giro conservando las dimensiones de collider. No se usa un objetivo de relleno; el rango observado en 100 semillas de 80x80 es Ciudad 16-18, Hospital 19-25 y Militar 20. La decoracion sustituye discos por fragmentos alargados y trazos recortados al suelo/material.

2026-12-17 - Proporciones: ajustar cada dibujo dentro de su reserva con escala uniforme, recortando primero los margenes alfa mediante metadatos generados en editor. La textura de runtime sigue sin lectura de CPU. Los limites usan las dimensiones reales 1774x887 y celdas normalizadas; el viewport determina el aspecto ortografico. La geometria autoritativa y el protocolo no cambian. Detalles en PROPORTIONS.md.

2026-12-17 - Senaletica: conservar texto contextual de edificios/calles y retirar etiquetas GUI ancladas a estaciones. Los pictogramas comparten el cache de IllustratedArt; los carteles se anclan a paredes/aceras comprobadas, con paneles sobre paredes y textos en la capa siguiente. Las marcas viales toman un ancho de 2*RoadHalf+1 y franjas simetricas; no necesitan parches opacos en los cruces. Se mantienen geometria, suministros, controles y protocolo 9/mapa 4.
