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
