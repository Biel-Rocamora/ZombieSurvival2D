# Errores y soluciones reales
2026-12-14: Documentation/MASTER_PROMPT.md no encontrado en el directorio inicial. Causa: proyecto anidado. Solución: trabajar en C:/ZombieSurvival2D/ZombieSurvival2D. Resultado: documento localizado y leído.
2026-12-14: rg no está instalado. Se utiliza Get-ChildItem/Select-String.
2026-12-14: primera llamada para escribir archivos rechazada por sintaxis del envoltorio JavaScript; no escribió archivos. Corregida usando plantilla literal.Unity batch: proyecto abierto en otra instancia. Se intentó copia temporal: inicialización de licencia bloqueada por acceso WMI/IPC. Control visual no disponible de forma fiable. Se verifica C# con compilador y referencias instaladas, sin afirmar prueba de juego.

2026-12-14: la validación física inicial falló al llamar SceneManager.CreateScene fuera de Play Mode. Unity exige Play Mode para escenas con física local. Solución: la comprobación de menú entra en Play Mode, ejecuta las pruebas en escenas físicas aisladas y sale automáticamente; no altera las físicas de la escena del usuario.
2026-12-14: el editor abierto importó los scripts tras solicitar Refresh, aunque el control visual devolvió timeout. Una comprobación temporal de editor permitió ejecutar el generador y obtener evidencia en un archivo. No se interpreta el timeout de control visual como prueba de funcionalidad.

2026-12-15: el batch de Unity abortó porque el proyecto está abierto en otra instancia; se usa el editor abierto para importar y verificar.
2026-12-15: compilación estática detectó APIs FindFirstObjectByType y FindObjectsByType con orden obsoletas en 6000.7;
sustituidas por FindAnyObjectByType y FindObjectsByType sin orden. Resultado: sin esas advertencias.
2026-12-15: pasaron catálogo y once casos de armas, pero falló el primer tiro de la prueba de integración.
La prueba asumía orientación inicial hacia arriba después de arrancar un lector de ratón real que ya podía haber rotado al jugador.
Se fija explícitamente el ángulo de prueba antes del disparo. Además el combate usa posición/rotación de Rigidbody2D,
en vez del Transform interpolado, como origen y dirección de simulación. Se repite la verificación completa.

2026-12-15: el entorno inicialmente rechazaba rutas de permisos Unix en Windows; tras recibir rutas correctas se recuperó acceso.
Git HTTPS no puede resolver github.com en el entorno de terminal. El push se intentó sin forzar ni sobrescribir historial,
pero no se completó. Pendiente acceso de red/autenticación disponible.
La revisión de IA limitó el paso al waypoint para evitar sobrepasarlo y elimina veneno pendiente al retirar autoridad.
Fase 5: compilación estática con la advertencia CS1701 ya registrada; generación e integración en Unity sin errores en las comprobaciones. GitHub continúa bloqueado por DNS; no se usa force-push ni se declara una subida inexistente.

Fase 6: la primera compilación Windows requirió varios minutos para generar datos/cachés/Burst de paquetes.
No se interpretó la existencia inicial del .exe como build completo: se esperó BuildResult.Succeeded.
Revisión de código: una desconexión de un cliente rechazado no debe detener una partida; RemoveClient retorna
si ese id nunca entró en la sala. Se repitió build y prueba con este ajuste.
Los mensajes informativos de Netcode incluyen trazas con métodos llamados GetOrCreateSystemsAndLogException;
esa cadena por sí sola no indica una excepción. Se inspeccionaron los mensajes completos.

Fase 7: sin errores nuevos en la verificación ejecutada. Se mantiene la advertencia CS1701 de la comprobación estática externa; Unity compila y genera Windows correctamente.

Fase 8: pruebas ejecutadas sin fallos. El control visual puede devolver timeout de Refresh; la evidencia de importación y ejecución se obtiene del propio editor.

Fase 9 - Revisión preventiva: una reaparición pendiente de la ronda anterior podía sobrevivir a un reinicio rápido. Se cancela explícitamente al iniciar ronda. La reconstrucción del mapa de revancha invalida el mapa anterior para permitir recibir fragmentos de corrección si falla el checksum. Son riesgos detectados al revisar el código; no se presentan como fallos observados durante una partida.

Fase 9 - Fallo observado en la primera prueba de red: los clientes interpretaron un resultado vacío antes de empezar. JsonUtility no conserva de forma fiable null en una clase anidada del snapshot. Corrección: transmitir finished explícito y permitir mostrar/validar resultados solo si ese estado es verdadero. Se repite la prueba completa después de corregirlo.

Fase 9 - Segunda ejecución: los cuatro procesos completaron dos rondas y sus bots dieron éxito. El comprobador externo exigía JSON idéntico y rechazó un redondeo double de 11.051556965702947 a 11.051556965702948 segundos. Se corrige el comprobador para comparar exactamente todos los campos discretos y aceptar 0.000001 s únicamente en marcas temporales. Se conserva la ejecución y se vuelve a verificar su evidencia; no se modifican los resultados del juego.

Fase 10 - Prevención mediante diseño: el cupo de una oleada no se descuenta si el punto está bloqueado, ocupado o demasiado cerca de un jugador. La salud se calcula en ZombieHealth por instancia para evitar alterar los datos base compartidos de los enemigos. El descanso espera a los enemigos pendientes además de comprobar los vivos. Estos riesgos se verifican en las pruebas; no se presentan como fallos observados en una partida.

Fase 11 - Revisión preventiva: una réplica que solo añadiera armas podría conservar la principal comprada al empezar otra ronda. La sincronización ahora también vacía ranuras cuando el host no tiene arma y replica cargador/reserva/recarga actuales. Se añade una comprobación explícita de reinicio. Es un riesgo detectado al revisar la implementación, no un fallo de partida observado.

2026-12-15 - Fase 12, primer intento: los 48 PNG y 300 mapas pasaron. La carga de la escena recién creada devolvió un error de referencia nula antes de comprobar física/render. Se sustituye la carga por EditorSceneManager.LoadSceneAsyncInPlayMode y se comprueba explícitamente el modo Play y la operación devuelta para distinguir interrupciones de fallos de escena. Se repite la verificación; no se marca esta parte como superada todavía.

Fase 12 - Diagnóstico físico: la consulta puntual OverlapPoint fallaba en dos centros de celdas sólidas del mapa de prueba, y las celdas afectadas variaban con la triangulación. Se comprobaron cuatro desplazamientos de 0.001 unidades y una consulta circular de radio 0.035: todos detectaron la pared. Se registra esta limitación numérica de las sondas puntuales y se verifica la colisión con el radio real de los proyectiles en las 6400 celdas de cada tema. No se afirma que se haya observado a un jugador atravesar paredes. Se conserva el diagnóstico original. La generación explícita del collider y el tile invisible con sprite válido se mantienen para asegurar reconstrucción y geometría independientes del aspecto visual.
La primera exportación de capturas produjo tres PNG negros: la espera de frames no aseguró que la cámara renderizara al estar el editor en segundo plano. Se revisa el API instalado de URP para solicitar el render explícitamente; las imágenes negras no se consideran evidencia visual válida.
Cierre de capturas Fase 12: se solicita explícitamente el render con RenderPipeline.SubmitRenderRequest y UniversalRenderPipeline.SingleCameraRequest. Cada captura debe contener al menos 32 colores distintos antes de guardarse. La prueba final pasa y los tres PNG se revisan visualmente: Ciudad oscura, Hospital verde azulado y Base militar oliva, cada uno con objetos propios.
Regresión de mapas Fase 12: la prueba histórica esperaba solo 0,8 segundos de reloj real para una aparición automática gobernada por Time.deltaTime. Falló en el editor en segundo plano. Se sustituye esa espera fija por una espera de condición limitada a 15 segundos; no se fuerza una aparición desde la prueba. Se conserva el primer informe fallido y se repite antes de afirmar el resultado.
Repetición de regresión de mapas: un intento se interrumpió al salir de Play y se conserva separado. Tras importar la espera por condición, la ejecución completa termina con PHASE 5 VERIFICATION PASSED, incluida aparición automática y dos regeneraciones. No se modificaron las reglas de aparición del juego.
Fase 13 - Arranque del editor tras la sesión anterior: Unity ofrece copias de escenas y se conservan en Assets/_Recovery sin añadirlas al commit. Un segundo intento de apertura genera un aviso de instancia duplicada que se cierra; se continúa con la instancia ya abierta. Burst registra un DirectoryNotFoundException interno en una ruta temporal durante la compilación inicial; no es un error de los scripts del juego. La compilación Windows y la prueba posterior de cuatro procesos terminan con éxito.
Fase 13 - Revisión visual real: en la vista Game de 880x406 el menú obligaba a desplazar para ver las últimas opciones, y el botón Cerrar de tienda quedaba fuera del panel. Se añade formato compacto, se mantienen todos los botones principales visibles, y se fija Cerrar al pie mientras se desplaza el contenido de tienda. Se dibuja la tienda por delante de las flechas de jugadores. Las pruebas funcionales habían pasado; estas correcciones proceden de inspeccionar capturas, no de inventar fallos de lógica.
Fase 14 - La primera compilación estática detectó APIs retiradas en Unity 6000.7: conversión implícita de SceneHandle a int, GetInstanceID y AudioImporter.preloadAudioData. Se usa Scene como clave del registro, GetEntityId().GetHashCode() para variaciones y preloadAudioData en los ajustes de muestras del importador. Se repite compilación antes de ejecutar pruebas.
Fase 14 - Primera prueba en Play: audio importado correctamente, pero falló el tamaño de frames. Unity había aplicado importación automática/múltiple y recortado las regiones de sprites. Se fuerza SpriteImportMode.Single, se corrigen las importaciones existentes conservando GUIDs y se reasignan sus referencias internas. Se conserva el informe fallido y se repite la prueba.
Fase 14 - Primera regresión de red: combate/mapas/resultados pasan, pero la comprobación añadida de efectos falla. NetworkManager mueve su objeto a DontDestroyOnLoad, mientras los pools pertenecen a la escena de navegación. Receive consultaba el pool con la escena persistente y descartaba el render de los 180 eventos recibidos; el informe también leía esa escena incorrecta. Se añade WorldScene basada en Navigation y se comprueba explícitamente el número de efectos remotos procesados, no solo mensajes recibidos. Se repite build y tres rondas completas.

## Fase 15: pruebas y revision de accesibilidad
- La primera prueba de poblacion incluia explosivos; estos se autodestruian y el contador final dejaba de ser 25. Se excluyeron explosivos del escenario de poblacion constante. Su comportamiento sigue cubierto por la regresion de zombis. Se conserva PHASE15_FIRST_PLAY_RESULTS.txt.
- Una repeticion de navegacion fallo y otra ejecucion se quedo sin informe al importarse scripts durante Play. Se detuvo Play y se conservaron PHASE15_SECOND_PLAY_RESULTS.txt y PHASE15_INTERRUPTED_SUITE_RESULTS.txt. El ejecutor espera a que terminen importacion/compilacion antes de procesar una solicitud de reinicio. La repeticion estable completo todas las pruebas.
- Las capturas mostraban etiquetas de jugadores superpuestas en pantalla dividida. Se separaron en filas y se anadio el numero junto a las flechas.
- Se reparo la codificacion del texto Musica y se ajustaron alturas/padding de campos y HUD para texto ampliado.
- Cancelar la captura de teclado con un mando necesitaba una salida explicita: B ahora cancela la captura sin salir de Opciones. Los controles internos de compra permanecen estables aunque cambie el boton de apertura de tienda.

Durante la compilacion se detecto que GetInstanceID esta retirado en Unity 6000.7; la asignacion de grupos de IA se realiza mediante un ordinal reiniciado por SubsystemRegistration. La compilacion del motor y el build final pasaron tras la correccion.

## 2026-12-16: tiendas, PvP y sprites ilustrados
- El usuario confirma funcionamiento de la version anterior entre equipos LAN. La tienda solo abre cerca de sus puntos; se hace visible esta condicion con terminal naranja, distancia/direccion, etiqueta y mensaje al pulsar fuera de alcance. Se verifica la apertura por E mediante entrada virtual, ademas de la compra real.
- La recogida inicial de municion podia consultar el transform interpolado anterior a la aparicion. Se usa la posicion fisica del Rigidbody2D simulado.
- Las primeras capturas se tomaban antes de actualizar la presentacion y podian mostrar terreno ausente o cuerpos iniciales. La prueba espera fotogramas reales y comprueba contenido del render. El sprite ilustrado inicial tambien se asigna en Awake.
- Los sprites de pared generados se agrupan en un atlas por tema; los colliders Grid y la superposicion fisica del borde se verifican. La primera prueba standalone de red detecto un aviso al generar contornos con texturas no legibles: el atlas conserva copia CPU y cada tile recibe un contorno rectangular explicito. No se descarta este aviso solo porque la puntuacion de red funcionara.
- Los recursos temporales excluyen guardado en editor/build, pero permiten su descarga al quedar sin referencias; la cache comparte los dibujos durante una sesion.

## 2026-12-16: revision visual de las nuevas ambientaciones
Se corrigen marcas de suelo lavadas: los colores de vertices se convierten a lineal para el proyecto Linear. Se extruye un texel en los margenes del atlas de tiles para evitar lineas oscuras entre celdas. Se eleva el orden visual del jugador y su arma respecto a los iconos de recogida. Las senales de hospital se situan en el pasillo para que no queden ocultas por paredes.
Los ejecutores antiguos tomaban capturas despues de simular varias victorias y reinicios dentro de un mismo flujo inmediato. Algunas capturas devolvian terreno ausente aun con colliders; se conservan los informes fallidos. La comprobacion visual y fisica se concentra ahora en ThemeIdentityValidation, que espera fotogramas reales, exporta cada mapa durante una ronda activa y comprueba tambien una revancha despues de ganar. La regresion de tienda/PvP conserva sus comprobaciones de combate y contratos del atlas, sin duplicar esa exportacion de imagenes.

La regresion de contratos del atlas detecto MissingReferenceException en un sprite de pared que no se estaba dibujando: el Tile seguia vivo, pero su referencia nativa a Sprite no garantizaba conservar todas las variantes durante la descarga de recursos. Se anade una cache de referencias Sprite administradas, comprobacion completa de salud del atlas y reconstruccion coherente del conjunto si falta algun recurso. Las pruebas fuerzan UnloadUnusedAssets y comprueban tanto las variantes no usadas como una revancha renderizada despues de esa limpieza. Se conserva THEME_CACHE_FAILURE_RESULTS.txt.

2026-12-17: la nueva prueba standalone detecta un fallo real que no cubria la regresion local: PrepareHost crea el primer mapa antes de StartHost, por lo que IsServer aun era false y las estaciones de municion quedaban sin autoridad durante la primera ronda LAN. PrepareHost declara explicitamente la autoridad de ese mapa; clientes siguen sin conceder balas. La prueba vacia reservas y exige reposicion real del host y replica exacta en cada cliente. Primer fallo conservado en THEME_NETWORK_FIRST_ATTEMPT.txt y THEME_NETWORK_FIRST_DETAIL.txt.

2026-12-17 - Entrenamiento: se mantiene el minimo de dos jugadores en StartLocal; el arranque individual utiliza un flujo separado sin registrar CompetitiveMatch. El panel restaura Time.timeScale al cerrar, pausar, cambiar mapa y salir. La muerte usa la reaparicion real existente. La primera prueba de teclado intento cambiar un control de bits como float, API no admitida; se corrige el ejecutor para enviar KeyboardState/GamepadState completos y se verifican F1 y Select. El fallo del ejecutor se conserva en TRAINING_INPUT_FIRST_ATTEMPT.txt; la repeticion completa pasa.

2026-12-17 - Menus: la importacion incremental de Unity no incluyo el nuevo ejecutor de validacion en el assembly del editor y produjo CS0103. Se integra el ejecutor en el archivo de validacion ya registrado para desbloquear la compilacion. Las etiquetas cortas de tienda usaban el padding del panel grande y podian quedar ocultas; ahora usan capsulas con padding propio.

La primera captura de tarjetas mostro superficies blancas: la sobrecarga de GUI.DrawTexture con radio usa su argumento de color explicito. Se pasa el tinte directamente a esa sobrecarga, conservando el alpha de las transiciones. Se conserva Home-FirstTintAttempt.png para distinguir la primera prueba funcional de la revision visual final.
