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
