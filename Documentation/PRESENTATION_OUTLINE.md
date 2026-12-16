# Esquema de exposición
1. Idea: supervivencia competitiva cenital de 2 a 4 jugadores.
2. Requisitos académicos y fases del documento maestro.
3. IA: ChatGPT/Codex, responsabilidades y revisión de resultados reales.
4. Prompt inicial: limitar trabajo a fases 1 y 2.
5. Tecnologías y versiones detectadas.
6. Primer resultado: arquitectura y herramienta de generación; después movimiento y cámara.
7. Problemas reales: estructura anidada del proyecto y herramientas disponibles.
8. Correcciones: raíz de trabajo, gitignore y verificación.
9. Demostración: regenerar recursos y probar controles/colisiones.
10. Resultado final del videojuego y conclusiones: pendientes de fases posteriores.
## Evidencia disponible tras la fase 2
Mostrar Bootstrap y MovementTest, prefab del jugador, configuración en ScriptableObjects,
el menú de generación y los dos registros de verificación. Cinco casos físicos e
idempotencia superados en Unity. Demostración manual pendiente de controles y cámara.
Explicar el error real de creación de escenas físicas fuera de Play Mode y su corrección.
El juego completo todavía requiere las fases 3 a 16.

## Demostración tras Fase 3
1. Abrir WeaponsTest: M1911 y cuchillo iniciales.
2. Mostrar recarga, munición, cambio de ranura y controles F1-F7 exclusivos de diagnóstico.
3. Escopeta: ocho perdigones, un cartucho; daño visible en las dianas.
4. Pared fina, límites de alcance y ataque cuerpo a cuerpo.
5. Datos configurables, pool y separación de autoridad futura.
6. Enseñar trece comprobaciones superadas, idempotencia y el fallo de integración corregido.
7. Límites: dianas estáticas, modo local; zombis y red todavía pendientes de sus fases.
Fase 4: demostrar ZombiesTest, F1-F6 tipos y H restaurar salud; enseñar nueve pruebas y separar autoridad local de networking pendiente.
Fase 5: enseñar ProceduralTest y N, semilla, Tilemaps, A* compartido, cien semillas verificadas y descripción/checksum para la futura red.

Fase 6: demostrar sala, dos preparados y comienzo; mover y disparar desde el segundo proceso;
comparar checksum, munición, baja y recompensa. Mostrar rechazo del tercero y desconexión.
Distinguir prueba loopback realizada de prueba entre ordenadores aún pendiente.
Explicar que el aspecto actual es provisional; acabado visual en las fases 12-14.

Fase 7: mostrar sala de cuatro, cuatro números/colores, igualdad de checksum y rechazo del quinto; explicar que los ensayos usan procesos locales.

Fase 8: abrir LocalTest, enseñar dos/tres/cuatro vistas y dispositivos independientes, HUD e indicadores con nombres/números/distancias; explicar el ensayo con mandos virtuales.

Demostración Fase 9: enseñar TAB, alcanzar 30 bajas, comparar ganador/tabla en todos los participantes, intentar combatir tras finalizar, volver a sala y preparar otra ronda con otra semilla. Explicar autoridad del host y orden determinista de eventos. Mostrar reaparición en cinco segundos y conservación de bajas/dinero. Distinguir pruebas de cuatro procesos en un ordenador de una futura prueba con cuatro equipos; los blancos acelerados de verificación no son el balance final.

Fase 10: mostrar número de oleada, pendientes/vivos y descanso de diez segundos en local y LAN. Explicar la fórmula lineal de cantidad y salud, el límite de 25 activos y el envío autoritativo del estado. Mostrar pruebas de desbloqueos hasta oleada 20 y prefabs con salud escalada. Aclarar que el fixture de red inmoviliza y elimina enemigos de la primera oleada sin premiar bajas para aislar la transición; no sustituye a las pruebas de IA o combate.

Fase 11: acercarse al marcador naranja, abrir con E/Y, mostrar precios y estadísticas, comprar un arma y una mejora, comprobar el débito en todas las instancias y repetir una solicitud para mostrar su rechazo. Enseñar fondos separados en pantalla dividida. Explicar precios definidos por el catálogo del host, protección frente a precio/propietario falsificados y conservación al reaparecer. Diferenciar el fixture con financiación artificial de la economía normal por bajas.

Fase 12: recorrer la ciudad, el hospital y la base militar con F8/F9/F10 en EnvironmentTest; señalar vehículos/barricadas/contenedores, camillas/laboratorio/quirófano y contenedores/vallas/vigilancia. Explicar la creación de pixel art original por código y la coincidencia entre huella visual, Tilemap físico y A*. Comparar checksum y tema de los cuatro participantes y cambiar ambientación entre partidas. Mostrar capturas reales solo después de comprobar que contienen imagen válida.
Fase 13: mostrar entrada desde MainMenu, sala real y preparación, opciones conservadas al recargar, pausa local/red, HUD por cámara, tabla con muertes y un historial deduplicado después de la victoria. Explicar claramente conexión UDP directa frente a Relay pendiente.
Fase 14: recorrer PresentationTest, mostrar actor animado y controles de efectos, escuchar música/armas y modificar música/efectos por separado. Explicar síntesis original, pool fijo, animación por estados y efectos autoritativos replicados sin cambiar puntuación.

Fase 15: reasignar una tecla y un boton de mando, guardar y recargar; recorrer opciones solo con mando, cancelar captura con B y comprar con A tras reasignar apertura de tienda a A. Mostrar escala 150 %, contraste, reduccion de FX e identificacion por numero/nombre/flecha. Explicar buffers A* reutilizables y escalonado. Presentar los tiempos medidos con cuatro vistas/25 enemigos como diagnostico del editor, diferenciandolos del objetivo de 60 FPS durante una partida real en standalone. Mostrar la bateria y los informes de fallos conservados.
