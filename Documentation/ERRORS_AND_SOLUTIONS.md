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
