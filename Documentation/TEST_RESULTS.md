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