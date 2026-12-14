# Diario de desarrollo
## 2026-12-14 — Fase 1
Leído MASTER_PROMPT.md completo. El directorio inicial contenía otra carpeta ZombieSurvival2D: localizado allí el proyecto real. Git estaba inicializado sin commits. Se añade .gitignore en la raíz correcta.
Creada arquitectura Core: bootstrap, servicios persistentes, estados con evento y carga asíncrona de escenas. GameSettings almacena configuración base.
Generador de editor: recursos originales de 32 px, material URP unlit, pared con collider, escenas Bootstrap/MovementTest y registro en Build Settings. Conserva recursos existentes; no implementa sistemas de fases posteriores.
Pendiente fase 2: controlador y cámara, prefab de jugador y pruebas físicas.