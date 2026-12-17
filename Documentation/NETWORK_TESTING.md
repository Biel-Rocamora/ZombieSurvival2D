# Prueba LAN de dos jugadores — Fase 6

## Estado
La comprobación automatizada entre procesos Windows ha pasado. Resultados: TEST_RESULTS.md y PHASE6_TEST_RESULTS.txt. Una prueba local entre procesos no equivale
a una prueba entre dos ordenadores ni a una partida competitiva completa de fases posteriores.

## Ejecutar
1. Abrir Assets/Generated/Scenes/NetworkTest.unity en Unity.
2. Para obtener un ejecutable: Tools > Zombie Survival > Build LAN Test.
3. Copiar la carpeta completa Builds/LAN al segundo ordenador; el .exe necesita sus archivos y carpeta Data.
4. En el anfitrión, escribir nombre y puerto (7777 por defecto) y pulsar CREAR SALA.
5. En el segundo ordenador, escribir la IP LAN del anfitrión y el mismo puerto; pulsar UNIRSE.
   Para dos procesos del mismo ordenador, usar 127.0.0.1.
6. Ambos pulsan PREPARADO. El anfitrión pulsa INICIAR PARTIDA.
7. Comprobar que ambos muestran la misma semilla y prefijo de checksum.
8. Probar WASD, Shift, Espacio, ratón, clic izquierdo, R, clic derecho y ranuras 1/2/3.
9. Cada ordenador debe seguir a su propio jugador, aunque se separen por el mapa.
10. Comprobar daño, bajas y monedas. Desconectar un cliente debe detener la partida y retirar su actor.
11. Volver a conectar y preparar una nueva partida. Si se desconecta el host, el cliente debe mostrar la desconexión.

Para localizar la IP LAN del anfitrión se puede consultar ipconfig en Windows.
No se configura Relay, redirección de puertos del router ni acceso a Internet en esta fase.
La conectividad entre ordenadores depende de que ambos estén en una red que permita el puerto UDP elegido;
los cambios de firewall, si fueran necesarios, los realiza el usuario.

## Sala y controles
El máximo actual es **dos participantes, incluido el anfitrión**; una tercera conexión se rechaza.
Cada participante dispone de número, nombre, color y un identificador de sesión asignado por host.
Se empieza con M1911 y cuchillo. La ranura principal permanece vacía hasta futuras compras/inventario.
No existen controles F1-F7 ni H/N de las escenas de diagnóstico offline dentro de NetworkTest.

## Autoridad
| Dato o acción | Responsable |
|---|---|
| Controles y cursor | Ordenador del jugador propietario |
| Posición, carrera, esquiva y colisiones | Anfitrión |
| Munición, cadencia, recarga e impactos | Anfitrión |
| IA, salud de zombis y recompensa | Anfitrión |
| Semilla, descripción y checksum | Anfitrión; reconstrucción comprobada en cliente |
| Cámara e interpolación visual | Cada ordenador |
| Estado de preparado e inicio | Preparado por participante; inicio validado por anfitrión |

No se transmiten órdenes que permitan al cliente elegir daño, dinero, bajas o teletransportarse.
Los proyectiles visuales de los clientes no aplican daño.

## Validación automatizada
Tools > Zombie Survival > Validate Phase 6 (three processes):
- Compila Windows.
- Ejecuta un anfitrión y un cliente por loopback UDP.
- Conecta un tercero que debe ser rechazado.
- Comprueba mapa por checksum, sala de dos preparados e inicio.
- El cliente envía movimiento y cuatro disparos; el host calcula daño/muerte/recompensa.
- Verifica munición, baja y monedas replicadas y la retirada del cliente al desconectarse.
- Escribe Temp/phase6-results.txt y los informes/logs de cada proceso en un subdirectorio de Temp.

Los argumentos --zs-role / --zs-results / --zs-port activan exclusivamente el bot de prueba.
No se usan al abrir el ejecutable normalmente.

## Diseño visual
Los rectángulos, personajes geométricos y paneles OnGUI son recursos provisionales de validación.
La dirección final es pixel art cenital con estética oscura y neón original:
ambientaciones en Fase 12, interfaces/HUD en Fase 13 y acabado audiovisual en Fase 14.
## Estado actual (fases 7-9)
La capacidad normal es cuatro. Para pruebas actuales usar Validate Phase 7 (five processes), Validate Phase 8 y las dos herramientas Validate Phase 9.
La herramienta Phase 6 conserva su escenario histórico de capacidad dos mediante argumentos del bot.
El ganador se determina exclusivamente en el host al validar la baja número 30. Resultados y clasificación viajan en snapshots del servidor.
Tras el resultado, cualquier participante puede pedir volver a la sala; se requiere que todos vuelvan a estar preparados antes de iniciar otra ronda.
El host genera otra semilla al iniciar la revancha y los clientes reconstruyen el nuevo mapa.
La interfaz de resultados y el HUD son funcionales provisionales; el acabado visual corresponde a fases posteriores.

## Fase 10 - Oleadas autoritativas
Los cuatro jugadores reciben número, total, generados, vivos y descanso en cada snapshot del host. Protocolo 3: deben usar el mismo build actualizado.
Validate Phase 10 Network (four processes) compila Windows y ejecuta cuatro participantes: observa oleada 1 de ocho, la espera real de diez segundos y oleada 2 de doce con zombis normales de 108 HP.
El fixture inmoviliza zombis y elimina los de la primera oleada en el host sin atribuir bajas; no verifica combate humano ni IA en esta ejecución.
El límite de 25 y el escalado del jefe se comprueban además con prefabs reales en una escena de física aislada; la progresión 1-20 se comprueba sobre las reglas compartidas.
La prueba entre varios ordenadores y la medición de rendimiento con cuatro jugadores humanos siguen pendientes.

## Fase 11 - Compras
Protocolo 4. El cliente envía producto, secuencia, ronda y confirmación de sustitución; el propietario procede del remitente y el precio del catálogo del host.
Se requiere partida activa, jugador vivo, autoridad, fondos, ranura/nivel válido y una tienda a 2.5 unidades. El descanso no es la única ventana de compra; el combate continúa.
Validate Phase 11 Network ejecuta tres compradores remotos más host. El fixture posiciona y financia a los clientes exclusivamente con --zs-shop 1: compra MP5, cinco mejoras de nivel 1, reserva y botiquín, y comprueba 12950 monedas finales desde 20500. También intenta precio/propietario falsificados, producto desconocido y repetición. El host conserva sus 500 monedas.
No se activa esa financiación al iniciar el ejecutable normalmente. La economía normal usa recompensas por bajas.
## Fase 12: ambientaciones sincronizadas
Todos los participantes deben usar el build actualizado: protocolo 5 y formato de mapa 2. El anfitrión selecciona Ciudad, Hospital o Base militar desde el menú/sala; se aplica al iniciar la ronda. Los clientes reconstruyen tema, habitaciones y huellas de objetos mediante semilla/checksum; la corrección JSON también valida el tema.
Validate Phase 12 Network (three themes) compila Windows y abre cuatro procesos por loopback. Comprueba tres rondas con regreso a sala: Ciudad, Hospital y Base militar. Todos reciben el mismo mapa y clasificación, con un ganador a 30 bajas por ronda. El fixture usa blancos de 1 HP para acelerar 90 bajas reales; no representa el balance de enemigos normal. Evidencia: PHASE12_NETWORK_TEST_RESULTS.txt y Phase12Evidence/.
Quedan pendientes la LAN entre ordenadores físicos y la revisión con mandos físicos.
## Fase 13: entrada por menú y sala
El ejecutable abre MainMenu. RED LOCAL permite crear/unirse con nombre, IP y puerto validados. ONLINE permite conexión UDP directa por IP pública y explica que Relay aún no está configurado. No se ha verificado WAN ni apertura de puertos.
La sala muestra host y participantes identificados, preparación, tema y estado de conexión. El ID de sesión copiable es diagnóstico y no sustituye IP/puerto. El host conserva la elección de ambientación para iniciar; se requieren 2-4 preparados.
Esc/Start abre una pausa de entrada local: no detiene la simulación de red ni protege al participante. Abandonar confirma, cierra la sesión y elimina el NetworkManager persistente antes de volver al menú. Los resultados incluyen ID y muertes; todos deben usar el build actualizado.
La regresión con cuatro procesos, tres rondas y tres temas pasa desde el nuevo punto de entrada. Informes y JSON: PHASE13_NETWORK_REGRESSION_RESULTS.txt y Phase13Evidence/.
## Fase 14: presentación sincronizada
Protocolo 6: todos deben usar el nuevo ejecutable. El host envía fx para daño/muerte, ataques/explosiones, salud y compras. El cliente solo acepta al servidor; el servidor ignora fx de clientes. Los disparos siguen replicándose por shot y los impactos se calculan cosméticamente en cada proceso.
El pool reside en la escena del mapa, mientras NetworkManager vive en DontDestroyOnLoad. WorldScene enlaza el receptor con el pool correcto. Validate Phase 14 Network FX (four processes) comprueba tres rondas de 30 bajas, resultados idénticos y efectos remotos realmente procesados en los tres clientes; no basta con contar mensajes recibidos.
En modo batch se omite reproducción física de audio. Los contadores y efectos cosméticos siguen activos. La salida sonora se verifica por separado en el editor; la prueba en red no afirma verificar altavoces.
La salida sonora se comprueba por muestras y estado de reproducción en el editor. La escucha real por altavoces sigue pendiente: el intento de grabación del sistema no es compatible con el modelo disponible.

## 2026-12-16: PvP posterior a la prueba LAN del usuario
La prueba manual de LAN de la version anterior fue comunicada por el usuario como funcional. Esta renovacion requiere usar el build nuevo en todos los equipos: protocolo 7, con modo actual y modo de la siguiente ronda en snapshots.
El anfitrion elige PvP + ZOMBIS en sala; el cliente ve la seleccion. El objetivo es 10 bajas de jugadores, manteniendo zombis y monedas. Las compras y el dano siguen siendo autoritativos del host. La reaparicion de cinco segundos conserva proteccion de dos segundos y elige punto considerando rivales vivos ademas de zombis.
La validacion nueva se ejecuta con cuatro procesos independientes por UDP/loopback y revisa modo de sala, tres compras remotas desde PlayerShopUI, monedas y salud replicadas, negativa a aplicar dano en replicas, zombis presentes, bajas zombi sin puntuacion PvP, cuenta atras real y mismo resultado final. Se comprueban tambien los logs del ejecutable para detectar errores de sprites o excepciones de runtime.
Herramienta: Tools > Zombie Survival > Validate PvP Network (four processes). Informes QUALITY_NETWORK_RESULTS.txt; la ruta indicada en el informe conserva la evidencia de cada proceso. La prueba entre equipos fisicos de esta nueva version queda para la repeticion del usuario.

## 2026-12-16: distribuciones postapocalipticas, protocolo 8
Mapa formato 3: ciudad, hospital y base militar se generan con estructuras distintas, no solo diferentes recursos visuales. Se requieren los mismos binarios nuevos en todos los equipos. Semilla, tema, huellas, spawns y checksum siguen siendo autoritativos del host.
La bateria de red de tres temas arranca cuatro procesos independientes por ambientacion. El fixture vacia la reserva y usa el servicio real de suministros en el anfitrion; cada cliente debe recibir exactamente dos cargadores de reserva antes de aceptar su comprobacion de compra. Tambien se verifican precio, monedas, cuenta atras real de reaparicion, diez bajas PvP y resultado identico.
La bateria usa dano de prueba del host para acelerar el resultado, y UDP/loopback en un equipo. No sustituye una nueva partida LAN entre ordenadores fisicos con esta distribucion.

Resultado final 17-12-2026: THEME NETWORK PASSED para Ciudad, Hospital y Militar. Cuatro procesos por tema, doce informes correctos, reserva de municion confirmada en cliente y servidor. Se verifica la primera ronda LAN, que ahora concede autoridad a las estaciones antes de StartHost. Empaquetado completo en Builds/ZombieSurvival2D-Postapocaliptico-LAN.zip; todos deben actualizar (protocolo 8).

2026-12-17 - Revision de objetos: protocolo 9 / mapa 4. quarterTurns y variant se incluyen en JSON y checksum; los dos clientes deben usar esta entrega completa. El giro de vehiculos intercambia su huella al construir colisiones y mantiene el mismo resultado en cada proceso. Se repetira la bateria de cuatro procesos en Ciudad, Hospital y Militar tras el build actualizado.

Resultado final: SCENERY_NETWORK_RESULTS.txt pasa los tres temas con cuatro procesos por entorno y doce informes correctos, tras el build de protocolo 9. Paquete completo: Builds/ZombieSurvival2D-Escenarios-Revisados-LAN.zip. Repetir manualmente en los equipos LAN del usuario con la misma version completa.
