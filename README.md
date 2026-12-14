# Zombie Survival 2D Multiplayer
Implementación incremental de las fases 1 y 2 del punto 33 de Documentation/MASTER_PROMPT.md.
Unity instalado: **6000.7.0f1**. Proyecto URP 2D con Input System. No se ha implementado la fase 3.

## Abrir y generar
1. Abrir esta carpeta (la que contiene Assets, Packages y ProjectSettings) desde Unity Hub.
2. Esperar la importación y comprobar la consola: no debe haber errores rojos.
3. Fuera de Play, ejecutar **Tools > Zombie Survival > Generate Complete Project**.
4. Abrir **Assets/Generated/Scenes/Bootstrap.unity** y pulsar Play. Carga MovementTest.
   También puede abrirse MovementTest directamente.

El menú conserva recursos existentes y sus GUID. Las escenas manuales se mantienen.
Los archivos de prueba se generan bajo Assets/Generated: dos escenas, Player y Wall,
material visual, material físico sin fricción, sprite original de 32 px y configuraciones.
Bootstrap se registra en primer lugar cuando se añade por primera vez a Build Settings.
El generador implementa solo los sistemas de las fases actuales; el nombre del menú es el requerido por el maestro.

## Controles y comprobaciones manuales
| Acción | Control | Resultado esperado |
|---|---|---|
| Movimiento | WASD | Ocho direcciones, diagonal normalizada; 4,5 unidades/s al alcanzar velocidad |
| Correr | Mantener Shift + WASD | 6,5 unidades/s |
| Apuntar | Mover el ratón | Marcador blanco orientado al cursor |
| Esquivar | Espacio mientras se mueve | 2 unidades en 0,25 s; cooldown 2 s desde el inicio |
| Colisiones | Caminar/correr/esquivar hacia paredes | No atravesarlas, incluida pared fina a la derecha |
| Detenerse | Soltar WASD | Desaceleración suave |
| Cámara | Recorrer recinto | Seguimiento ortográfico suave; límites interiores 32 x 24 |

Pulsar Espacio estando quieto no inicia la esquiva. Mantenerlo no repite automáticamente.
Probar también diagonales en esquinas, esquiva en paralelo a una pared y cambio de dirección durante la esquiva.
La dirección de esquiva se fija al comenzar. No se implementan disparo ni combate.
Probar la cámara en 16:9 y 4:3. Si la vista es mayor que el recinto, se centra en ese eje.
Tras detener Play y volver a iniciarlo no deben duplicarse servicios.

## Comprobaciones automáticas en Unity
Fuera de Play:
- **Tools > Zombie Survival > Validate Phase 2**: velocidades, diagonal, frenada, esquiva, cooldown, pared fina y triggers en escenas físicas aisladas. Entra y sale automáticamente de Play Mode; lanza una excepción si falla.
- **Tools > Zombie Survival > Validate Generator Idempotence**: genera dos veces y compara rutas y SHA256 de los recursos. Debe conservar contenido y GUID.

Estas comprobaciones no sustituyen la prueba manual de entrada real y cámara.
Los resultados realmente ejecutados y las limitaciones están en Documentation/TEST_RESULTS.md.

## Organización
- Assets/Scripts/Core: servicios, estados, bootstrap, carga asíncrona y configuración general.
- Assets/Scripts/Player: controlador físico, entrada local, cámara y configuración de movimiento.
- Assets/Editor: generación y validación.
- Documentation: herramientas de IA, prompts, diario, decisiones, incidencias, pruebas y exposición.

La entrada local está separada de la simulación para facilitar la futura autoridad host-client.
El jugador actual es una prueba de un solo usuario. Multijugador, armas, zombis y generación procedural
se implementarán en sus fases; no están verificados ni disponibles todavía.