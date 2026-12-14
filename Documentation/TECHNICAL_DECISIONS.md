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