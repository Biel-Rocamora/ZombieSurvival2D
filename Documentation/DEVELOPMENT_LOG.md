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
