# ZOMBIE SURVIVAL 2D MULTIPLAYER
## PROMPT MAESTRO PARA DESARROLLAR UN VIDEOJUEGO COMPLETO EN UNITY

# 1. IDENTIDAD DEL PROYECTO

**Nombre:** Zombie Survival 2D Multiplayer

**Motor:** Unity.

**Lenguaje:** C#.

**Género:** Shooter 2D de supervivencia competitiva.

**Perspectiva:** Cenital, top-down.

**Estilo visual:** Pixel art estilizado, inspirado en la perspectiva, el ritmo y la intensidad visual de Hotline Miami, pero con personajes, escenarios, recursos e identidad artística originales.

**Jugadores:** De 2 a 4.

**Plataforma:** Windows 10 y Windows 11.

**Modalidades:**
- Multijugador online.
- Multijugador por red local.
- Multijugador local con pantalla dividida.
- Modo de pruebas para un solo jugador.

**Objetivo principal:** Ser el primer jugador en eliminar 30 zombis.

**Duración objetivo de las partidas:** Entre 5 y 12 minutos.

**Idioma principal:** Catalán.

**Idioma secundario:** Castellano, seleccionable en la configuración del juego.

---

# 2. TU PAPEL COMO AGENTE DE INTELIGENCIA ARTIFICIAL

Actúa como un equipo completo de desarrollo de videojuegos formado por:

- Director técnico.
- Programador sénior de Unity.
- Especialista en C#.
- Ingeniero de networking.
- Diseñador de videojuegos.
- Diseñador de inteligencia artificial.
- Diseñador de niveles.
- Artista de pixel art.
- Diseñador de interfaces.
- Diseñador de sonido.
- Especialista en físicas 2D.
- Ingeniero de pruebas.
- Especialista en optimización.
- Responsable de documentación.

Tu responsabilidad es desarrollar el videojuego completo.

No debes limitarte a proporcionar explicaciones.

Debes crear el código, las escenas, los prefabs, las interfaces, los recursos, las herramientas y los archivos necesarios.

Si dispones de acceso al ordenador, sistema de archivos, terminal o editor de Unity, utiliza estas herramientas para construir y verificar el proyecto.

Si no dispones de alguna herramienta, identifica la limitación y proporciona los archivos completos que sí puedas generar.

No afirmes que una funcionalidad funciona sin haberla probado.

No consideres terminado el proyecto mientras existan requisitos obligatorios pendientes.

---

# 3. REQUISITOS ACADÉMICOS OBLIGATORIOS

Este videojuego se desarrolla como una actividad académica.

Todos los requisitos siguientes deben cumplirse.

## 3.1 Multijugador

El videojuego debe permitir jugar simultáneamente a un mínimo de dos personas.

El máximo será de cuatro.

Cada participante debe poder jugar desde un ordenador diferente.

## 3.2 Identificación

Cada jugador debe disponer de:

- Identificador único de sesión.
- Número de jugador.
- Nombre visible.
- Color identificativo.
- Contador de eliminaciones.
- Estadísticas individuales.

No es obligatorio implementar cuentas ni contraseñas.

## 3.3 Sala de espera

Debe existir una sala de espera donde los jugadores puedan conectarse antes de comenzar.

El anfitrión podrá iniciar la partida.

## 3.4 Mapa aleatorio

Cada partida debe generar un mapa diferente mediante generación procedural.

Todos los participantes deben compartir exactamente el mismo escenario.

## 3.5 Objetivo competitivo

El primer jugador que consiga 30 eliminaciones válidas será el ganador.

## 3.6 Comunicación de red

Los ordenadores deben intercambiar información de manera asíncrona.

Se sincronizarán:

- Posiciones.
- Rotaciones.
- Disparos.
- Daño.
- Enemigos.
- Eliminaciones.
- Compras.
- Estado de partida.
- Resultados.

## 3.7 Autoridad de la partida

El anfitrión actuará como servidor autoritativo.

Será responsable de determinar el ganador y comunicar el resultado.

No es obligatorio implementar un endpoint HTTP si la solución de networking satisface esta función.

## 3.8 Estética y accesibilidad

Se valorarán:

- Diseño visual.
- Usabilidad.
- Claridad de la interfaz.
- Accesibilidad.
- Rendimiento.
- Experiencia de usuario.

## 3.9 Desarrollo mediante IA

El proyecto debe desarrollarse principalmente mediante agentes de inteligencia artificial.

Es obligatorio documentar:

- Herramientas utilizadas.
- Prompts enviados.
- Respuestas relevantes.
- Tecnologías investigadas.
- Errores encontrados.
- Correcciones realizadas.
- Decisiones técnicas.
- Resultados de pruebas.

## 3.10 Git

El proyecto debe utilizar Git desde el inicio.

Deben realizarse commits periódicos.

---

# 4. TECNOLOGÍAS

Utilizar:

- Unity LTS.
- C#.
- Universal Render Pipeline con renderer 2D.
- Unity Input System.
- Unity Netcode for GameObjects.
- Unity Transport.
- Unity Relay para conexiones online mediante código, si el entorno y la configuración de servicios lo permiten.
- Unity Tilemap.
- Rigidbody2D.
- Collider2D.
- Physics2D.
- TextMeshPro.
- Git.

Seleccionar versiones compatibles y documentarlas.

No utilizar APIs obsoletas.

No introducir dependencias comerciales obligatorias.

La primera versión multijugador debe poder probarse en una red local sin depender de Relay.

---

# 5. CONCEPTO GENERAL

Zombie Survival 2D Multiplayer es un videojuego competitivo en el que varios supervivientes aparecen en una ciudad infestada de zombis.

Cada jugador debe eliminar enemigos para alcanzar primero las 30 bajas.

Los jugadores pueden:

- Explorar.
- Disparar.
- Correr.
- Esquivar.
- Recargar.
- Comprar armas.
- Mejorar habilidades.
- Recuperar salud.
- Buscar zombis.
- Competir por las eliminaciones.
- Consultar la clasificación.
- Localizar a los demás participantes.

No existe daño entre jugadores.

Los participantes compiten por las eliminaciones, pero no pueden dispararse entre ellos.

---

# 6. DIRECCIÓN ARTÍSTICA

## 6.1 Estilo

El videojuego debe tener una estética 2D cenital con pixel art.

Inspirarse en las características generales de Hotline Miami:

- Cámara desde arriba.
- Movimiento rápido.
- Personajes pequeños.
- Combates intensos.
- Colores contrastados.
- Iluminación llamativa.
- Escenarios detallados.
- Efectos de impacto contundentes.

No copiar personajes, mapas, música, sprites ni elementos protegidos de Hotline Miami.

## 6.2 Paleta de colores

| Elemento | Color | HEX |
|---|---|---|
| Fondo general | Negro azulado | #10121B |
| Asfalto | Gris oscuro | #30343F |
| Paredes | Gris cemento | #505663 |
| Suelo interior | Gris frío | #3C4653 |
| Sangre | Rojo intenso | #B91C1C |
| Neón rojo | Rojo brillante | #FF304F |
| Neón azul | Azul eléctrico | #00D9FF |
| Neón violeta | Violeta | #A855F7 |
| Dinero | Amarillo | #FACC15 |
| Salud | Rojo | #EF4444 |
| Munición | Blanco | #F8FAFC |
| Interacciones | Naranja | #FB923C |

## 6.3 Jugadores

Cada jugador tendrá un color identificativo.

- Jugador 1: azul.
- Jugador 2: rojo.
- Jugador 3: verde.
- Jugador 4: amarillo.

Los colores deben aplicarse a:

- Detalles de la ropa.
- Nombre.
- Indicador de posición.
- Marcadores.
- Elementos de clasificación.

No depender únicamente del color para distinguir jugadores.

## 6.4 Pixel art

Resolución base de los personajes:

32 × 32 o 48 × 48 píxeles.

Resolución base de los tiles:

32 × 32 píxeles.

Configurar:

- Filtrado Point.
- Compresión adecuada.
- Pixels Per Unit consistente.
- Cámara ortográfica.
- Pixel Perfect Camera cuando sea compatible con los requisitos de cámara.

## 6.5 Animaciones

Cada personaje debe disponer de:

- Idle.
- Caminar.
- Correr.
- Apuntar.
- Disparar.
- Recargar.
- Recibir daño.
- Morir.
- Reaparecer.

Las animaciones deben funcionar en las direcciones necesarias para una perspectiva cenital.

Cuando no existan sprites dibujados, generar recursos originales mediante código o procedimientos automatizados.

No dejar recursos visuales obligatorios ausentes.

---

# 7. SISTEMA DE CÁMARAS Y PANTALLA DIVIDIDA

Este apartado es especialmente importante.

El videojuego debe permitir que cada jugador explore el mapa sin perder visibilidad por alejarse de los demás.

## 7.1 Cámara individual

Cada jugador tendrá una cámara independiente que seguirá suavemente a su personaje.

La cámara:

- Será ortográfica.
- Seguirá al jugador.
- No dependerá de la posición de otros jugadores.
- No saldrá de los límites del mapa.
- Mantendrá al personaje visible.
- Permitirá apuntar en todas las direcciones.
- Tendrá transiciones suaves.

## 7.2 Multijugador online

Cuando los jugadores estén en ordenadores diferentes, cada uno visualizará su propia cámara.

El juego debe funcionar correctamente aunque los jugadores estén en extremos opuestos del mapa.

## 7.3 Pantalla dividida local

Implementar un modo local con pantalla dividida.

### Dos jugadores

División vertical:

- Jugador 1: mitad izquierda.
- Jugador 2: mitad derecha.

### Tres jugadores

- Jugador 1: mitad superior.
- Jugador 2: cuadrante inferior izquierdo.
- Jugador 3: cuadrante inferior derecho.

### Cuatro jugadores

División en cuatro cuadrantes.

Cada vista tendrá:

- Cámara independiente.
- Seguimiento de su personaje.
- Indicadores.
- Información de salud.
- Munición.
- Eliminaciones.

Utilizar rectángulos de cámara o el sistema de múltiples jugadores locales de Unity cuando corresponda.

## 7.4 Dispositivos

En el modo local:

- Cada jugador debe disponer de un dispositivo de entrada independiente.
- Priorizar mandos compatibles con Unity Input System.
- Permitir teclado y ratón para un jugador.
- No asignar el mismo ratón simultáneamente a varios personajes.

## 7.5 Compatibilidad

La modalidad online y la modalidad local deben compartir las reglas del juego.

Evitar duplicar la lógica de combate, zombis o puntuación.

## 7.6 Modo espectador

Añadir un modo opcional para visualizar simultáneamente las cámaras de todos los participantes desde el ordenador anfitrión.

Este modo no debe interferir con los controles de los jugadores.

---

# 8. INDICADORES DE POSICIÓN DE OTROS JUGADORES

Implementar un sistema para localizar a los demás participantes.

## Funcionamiento

Cuando otro jugador esté dentro de la cámara:

- Mostrar su nombre encima del personaje.
- Mostrar su número.
- Mostrar un marcador identificativo.

Cuando esté fuera de la cámara:

- Mostrar una flecha en el borde de la pantalla.
- La flecha apuntará hacia su posición.
- Mostrar su nombre.
- Mostrar su distancia.

Ejemplo:

JUGADOR 2 — 85 m →

## Requisitos

- Actualización continua.
- Dirección correcta.
- Distancia calculada en unidades del mundo.
- Colores diferenciados.
- Indicadores independientes por cámara.
- No ocultar información importante del HUD.
- No colocar flechas fuera de la pantalla.
- Evitar superposición excesiva entre indicadores.

## Pantalla dividida

Cada jugador tendrá sus propios indicadores.

## Opciones

Permitir:

- Activar indicadores.
- Desactivar indicadores.
- Mostrar distancias.
- Ocultar distancias.

Añadir símbolos y nombres para mejorar la accesibilidad.

---

# 9. MOVIMIENTO DEL PERSONAJE

## Controles de teclado y ratón

| Control | Acción |
|---|---|
| W | Arriba |
| A | Izquierda |
| S | Abajo |
| D | Derecha |
| Ratón | Apuntar |
| Clic izquierdo | Disparar |
| Clic derecho | Ataque cuerpo a cuerpo |
| Shift | Correr |
| Espacio | Esquivar |
| R | Recargar |
| E | Interactuar |
| 1 | Arma principal |
| 2 | Arma secundaria |
| 3 | Cuchillo |
| Tab | Clasificación |
| Esc | Pausa |

## Movimiento

- Movimiento libre en ocho direcciones.
- Velocidad normal: 4,5 unidades/s.
- Velocidad corriendo: 6,5 unidades/s.
- Movimiento diagonal normalizado.
- Aceleración rápida.
- Desaceleración suave.
- Rotación hacia el cursor.
- Colisiones con paredes.
- Colisiones con obstáculos.

## Esquiva

- Distancia: 2 unidades.
- Duración: 0,25 segundos.
- Enfriamiento: 2 segundos.
- Dirección determinada por el movimiento.

La esquiva no debe atravesar paredes.

## Físicas

Utilizar Rigidbody2D y Collider2D.

No mover personajes atravesando obstáculos mediante cambios directos de Transform.

La simulación física debe ser coherente con la autoridad de red.

---

# 10. SISTEMA DE ARMAS

Implementar un sistema modular.

## Armas

| Arma | Daño | Cargador | Cadencia | Precio |
|---|---:|---:|---:|---:|
| M1911 | 25 | 12 | 300 RPM | Gratis |
| Desert Eagle | 60 | 7 | 180 RPM | 1.500 |
| MP5 | 20 | 30 | 800 RPM | 2.000 |
| Escopeta | 15 × 8 | 8 | 75 RPM | 2.500 |
| AK-47 | 35 | 30 | 600 RPM | 3.000 |
| M4A1 | 30 | 30 | 750 RPM | 3.500 |
| Francotirador | 120 | 5 | 50 RPM | 5.000 |

## Mecánicas

- Disparo.
- Munición.
- Recarga.
- Retroceso.
- Dispersión.
- Cambio de arma.
- Efectos de impacto.
- Sonidos diferenciados.
- Destellos.
- Proyectiles.
- Colisiones.
- Daño.
- Ataques cuerpo a cuerpo.

## Disparos

Utilizar Physics2D.

El servidor anfitrión validará los impactos y el daño.

Los clientes podrán mostrar efectos inmediatos para mejorar la sensación de respuesta.

## Escopeta

Disparará ocho perdigones con dispersión configurable.

## Francotirador

Tendrá un disparo potente y una cadencia reducida.

## Munición

Cada arma tendrá:

- Cargador.
- Reserva.
- Tiempo de recarga.
- Munición máxima.
- Tipo de disparo.

No permitir munición negativa.

---

# 11. SISTEMA DE ZOMBIS

Los zombis serán controlados por inteligencia artificial.

## Tipos

### Normal

- Salud: 100.
- Velocidad: 2,5.
- Daño: 10.
- Recompensa: 100 monedas.

### Corredor

- Salud: 70.
- Velocidad: 4,5.
- Daño: 8.
- Recompensa: 125 monedas.

### Tanque

- Salud: 400.
- Velocidad: 1,5.
- Daño: 25.
- Recompensa: 300 monedas.

### Tóxico

- Salud: 120.
- Velocidad: 2,2.
- Daño: 8.
- Efecto tóxico: 4 puntos/s durante 3 segundos.
- Recompensa: 175 monedas.

### Explosivo

- Salud: 80.
- Velocidad: 3.
- Daño de explosión: 35.
- Radio: 3 unidades.
- Recompensa: 200 monedas.

### Jefe

- Salud: 1.500.
- Velocidad: 2.
- Daño: 35.
- Recompensa: 1.000 monedas.

## Inteligencia artificial

Los zombis deben:

1. Aparecer en posiciones válidas.
2. Detectar jugadores.
3. Elegir un objetivo.
4. Perseguirlo.
5. Evitar paredes.
6. Rodear obstáculos.
7. Atacar al acercarse.
8. Recibir daño.
9. Morir.
10. Otorgar recompensas.

## Navegación

Utilizar navegación sobre cuadrícula 2D.

Implementar A* o una solución equivalente.

El sistema debe evitar obstáculos y actualizar las rutas cuando sea necesario.

## Autoridad

La IA debe ejecutarse únicamente en el servidor anfitrión.

Los clientes recibirán los estados sincronizados.

No permitir que cada cliente controle de forma independiente a los mismos zombis.

---

# 12. GENERACIÓN PROCEDURAL DE MAPAS

Cada partida debe utilizar un mapa generado aleatoriamente.

## Algoritmo

Utilizar generación procedural basada en:

- Semillas.
- Cuadrículas.
- Habitaciones.
- Pasillos.
- Obstáculos.
- Zonas abiertas.
- Conectividad.

## Requisitos

- Todos los jugadores deben recibir el mismo mapa.
- Las zonas principales deben estar conectadas.
- No generar habitaciones inaccesibles.
- No bloquear los puntos de aparición.
- No generar jugadores dentro de paredes.
- No colocar tiendas en zonas inaccesibles.
- Mantener rutas válidas para los zombis.
- Evitar escenarios imposibles.

## Tamaño inicial

Mapa de aproximadamente 80 × 80 tiles.

## Generación

El servidor generará una semilla y una descripción del mapa.

Los clientes reconstruirán el escenario utilizando la misma información.

Si existen diferencias, el servidor enviará los datos necesarios para corregirlas.

## Ambientaciones

### Ciudad abandonada

- Calles.
- Edificios.
- Vehículos.
- Barricadas.
- Contenedores.
- Callejones.

### Hospital infectado

- Pasillos.
- Habitaciones.
- Camillas.
- Laboratorios.
- Quirófanos.

### Base militar

- Barracones.
- Almacenes.
- Vallas.
- Contenedores.
- Puestos de vigilancia.

Las tres ambientaciones deben compartir el generador base, pero disponer de elementos visuales diferentes.

---

# 13. MULTIJUGADOR Y NETWORKING

Este sistema es obligatorio y prioritario.

## Arquitectura

Utilizar un modelo host-client.

El anfitrión ejecutará:

- Estado de partida.
- IA de zombis.
- Generación de mapa.
- Validación de disparos.
- Daño.
- Eliminaciones.
- Economía.
- Condiciones de victoria.

Los clientes ejecutarán:

- Entrada local.
- Cámara.
- Interfaz.
- Efectos visuales.
- Interpolación.
- Predicción visual cuando sea apropiado.

## Creación de partidas

El menú tendrá:

- CREAR PARTIDA.
- UNIRSE A PARTIDA.
- OPCIONES.
- SALIR.

## Sala

Mostrar:

- Código de sala.
- Jugadores conectados.
- Nombre de cada jugador.
- Estado de preparación.
- Mapa seleccionado.
- Botón de iniciar partida.

## Inicio

El anfitrión podrá comenzar cuando existan al menos dos jugadores preparados.

Máximo cuatro jugadores.

## Desconexiones

Implementar:

- Detección de desconexión.
- Avisos.
- Eliminación segura del jugador desconectado.
- Actualización de clasificación.

Si se desconecta el anfitrión, la partida podrá finalizar mostrando un mensaje claro.

No es obligatorio implementar migración de anfitrión.

## Sincronización

Sincronizar:

- Movimiento.
- Rotación.
- Salud.
- Munición.
- Armas.
- Enemigos.
- Disparos.
- Eliminaciones.
- Dinero.
- Compras.
- Inicio.
- Final.

Evitar enviar datos innecesarios.

## Seguridad

Los clientes no podrán decidir unilateralmente:

- Cuánto daño causan.
- Cuántas eliminaciones tienen.
- Cuánto dinero poseen.
- Quién gana.
- Qué enemigos mueren.

El servidor validará las acciones relevantes.

---

# 14. SISTEMA COMPETITIVO

## Objetivo

30 eliminaciones.

## Reglas

- Todos empiezan con una pistola.
- Todos empiezan con 100 de salud.
- Todos empiezan con 0 eliminaciones.
- Todos empiezan con 500 monedas.
- No existe fuego amigo.
- Los zombis pueden atacar a cualquier jugador.
- Los jugadores compiten por las bajas.

## Eliminaciones

La eliminación se asigna al jugador que produce el daño mortal.

Una eliminación solo puede contabilizarse una vez.

## Victoria

Cuando un jugador alcanza 30 eliminaciones:

1. El servidor valida el contador.
2. Se bloquea el resultado.
3. Se detiene la partida.
4. Se comunica el ganador.
5. Se muestra la clasificación.
6. Se permite regresar a la sala.

## Empates

Si dos eliminaciones se procesan en el mismo ciclo de simulación, utilizar un criterio determinista basado en el orden de eventos validado por el servidor.

## Clasificación

Ordenar por:

1. Eliminaciones.
2. Daño causado.
3. Tiempo de la última eliminación.

---

# 15. SISTEMA DE REAPARICIÓN

Cuando un jugador muera:

- Reproducir animación.
- Mostrar cuenta atrás.
- Esperar cinco segundos.
- Seleccionar punto seguro.
- Reaparecer con 100 de salud.
- Mantener eliminaciones.
- Mantener armas.
- Mantener dinero.
- Mantener mejoras.

El jugador reaparecerá con munición básica suficiente para continuar.

Aplicar dos segundos de protección tras reaparecer.

Evitar puntos de aparición rodeados inmediatamente por zombis.

---

# 16. SISTEMA DE OLEADAS

Aunque la partida sea competitiva, los zombis aparecerán mediante oleadas.

## Funcionamiento

- Oleada 1: zombis normales.
- Oleada 2: más zombis.
- Oleada 3: corredores.
- Oleada 4: mayor cantidad.
- Oleada 5: tanques.
- Oleada 6: tóxicos.
- Oleada 7: explosivos.
- Oleada 8: combinaciones.
- Oleada 10: jefe.

## Fórmula

Cantidad total:

8 + (oleada - 1) × 4.

## Escalado

Salud:

SaludBase × (1 + 0,08 × (oleada - 1)).

## Límite

Máximo inicial de 25 zombis activos simultáneamente.

## Descanso

10 segundos entre oleadas.

Durante el descanso se podrán realizar compras.

Las oleadas continuarán hasta que alguien alcance las 30 eliminaciones.

---

# 17. ECONOMÍA

## Recompensas

Cada zombi entrega monedas según su tipo.

## Compras

- Armas.
- Munición.
- Botiquines.
- Mejoras.

## Validación

El servidor debe comprobar:

- Dinero suficiente.
- Precio correcto.
- Producto disponible.
- Límites de inventario.
- Estado de partida.

---

# 18. TIENDAS

Las tiendas aparecerán en posiciones accesibles del mapa.

## Interacción

Al acercarse y pulsar E:

Abrir menú de tienda.

## Interfaz

Mostrar:

- Armas disponibles.
- Precio.
- Daño.
- Cadencia.
- Munición.
- Botón de compra.

## Funcionamiento

La compra debe validarse en el servidor.

El jugador podrá cerrar la tienda y continuar jugando.

---

# 19. MEJORAS

Implementar:

### Salud

- Nivel 1: 120.
- Nivel 2: 150.
- Nivel 3: 200.

### Velocidad

- +10 %.
- +20 %.
- +30 %.

### Daño

- +10 %.
- +20 %.
- +35 %.

### Recarga

- -10 %.
- -20 %.
- -30 %.

### Resistencia

- -10 %.
- -20 %.
- -30 %.

## Precios

- Nivel 1: 1.000.
- Nivel 2: 2.500.
- Nivel 3: 5.000.

Las mejoras deben aplicarse correctamente y sincronizarse.

---

# 20. HUD

La interfaz debe ser clara y legible.

## Información

- Salud.
- Munición.
- Arma.
- Dinero.
- Eliminaciones.
- Objetivo.
- Oleada.
- Clasificación.
- Indicadores de otros jugadores.

## Clasificación

Mostrar una tabla compacta.

Ejemplo:

J1 — 18/30

J2 — 15/30

J3 — 12/30

J4 — 9/30

Actualizar los valores cuando el servidor confirme cambios.

---

# 21. MENÚ PRINCIPAL

Diseñar un menú con estética oscura y neón.

## Botones

- JUGAR ONLINE.
- JUGAR EN RED LOCAL.
- PANTALLA DIVIDIDA.
- OPCIONES.
- ESTADÍSTICAS.
- CRÉDITOS.
- SALIR.

## Fondo

Escenario animado con:

- Zombis.
- Luces de neón.
- Niebla.
- Edificios.
- Efectos ambientales.

---

# 22. SALA DE ESPERA

Mostrar:

- Nombre de sala.
- Código.
- Jugadores.
- Estado de conexión.
- Estado de preparación.
- Mapa.
- Botón de inicio.

El anfitrión podrá seleccionar la ambientación.

Los jugadores podrán indicar que están preparados.

---

# 23. PANTALLA DE VICTORIA

Al terminar:

Mostrar:

**GANADOR: JUGADOR X**

## Estadísticas

- Eliminaciones.
- Muertes.
- Daño causado.
- Disparos.
- Precisión.
- Dinero.
- Tiempo.

## Clasificación

Mostrar los resultados de todos los jugadores.

## Botones

- VOLVER A JUGAR.
- VOLVER A LA SALA.
- MENÚ PRINCIPAL.

---

# 24. AUDIO

Implementar:

- Música de menú.
- Música de combate.
- Sonidos de disparos.
- Recargas.
- Pasos.
- Gruñidos.
- Ataques.
- Explosiones.
- Compras.
- Botones.
- Victoria.
- Derrota.

Utilizar recursos originales o con licencias adecuadas.

Configurar volúmenes independientes.

---

# 25. EFECTOS VISUALES

Implementar:

- Destellos.
- Casquillos.
- Impactos.
- Sangre estilizada.
- Explosiones.
- Humo.
- Partículas.
- Luces.
- Efectos de daño.
- Efectos de curación.

Utilizar object pooling para los efectos frecuentes.

---

# 26. ACCESIBILIDAD

Implementar:

- Controles configurables.
- Sensibilidad ajustable.
- Tamaño de interfaz ajustable.
- Contraste elevado.
- Indicadores con símbolos.
- Nombres visibles.
- Subtítulos para avisos importantes.
- Volumen configurable.
- Reducción de efectos visuales.
- Desactivación de sacudidas de cámara.

Los colores no deben ser la única forma de identificar jugadores.

---

# 27. ARQUITECTURA DEL PROYECTO

Organizar el código por sistemas.

## Core

- GameManager.
- GameStateManager.
- GameBootstrap.
- SceneLoader.

## Networking

- NetworkGameManager.
- LobbyManager.
- NetworkPlayer.
- NetworkSessionManager.
- NetworkMatchState.
- NetworkResultManager.

## Player

- PlayerController2D.
- PlayerHealth.
- PlayerCombat.
- PlayerInventory.
- PlayerCameraController.
- PlayerRespawn.

## Weapons

- WeaponController.
- WeaponData.
- WeaponInventory.
- WeaponProjectile.
- WeaponEffects.

## Zombies

- ZombieAI.
- ZombieHealth.
- ZombieSpawner.
- ZombieNavigation.
- ZombieData.

## Maps

- ProceduralMapGenerator.
- MapSeedManager.
- TilemapBuilder.
- SpawnPointManager.
- MapValidator.

## Gameplay

- WaveManager.
- KillTracker.
- ScoreManager.
- CurrencyManager.
- ShopManager.
- UpgradeManager.

## UI

- MainMenuUI.
- LobbyUI.
- GameplayHUD.
- PlayerDirectionIndicator.
- ShopUI.
- SettingsUI.
- VictoryScreenUI.

## Persistence

- SaveManager.
- SettingsData.
- StatisticsData.

Utilizar ScriptableObjects para los datos configurables.

Separar lógica de juego, presentación y comunicación.

---

# 28. GENERACIÓN AUTOMÁTICA

Crear una herramienta de Unity Editor.

Ruta:

Tools → Zombie Survival → Generate Complete Project

La herramienta debe:

1. Crear carpetas.
2. Generar materiales.
3. Generar sprites.
4. Crear prefabs.
5. Configurar jugadores.
6. Crear zombis.
7. Configurar armas.
8. Crear mapas.
9. Configurar Tilemaps.
10. Crear interfaces.
11. Configurar cámaras.
12. Configurar networking.
13. Crear escenas.
14. Registrar escenas.
15. Preparar recursos.
16. Validar referencias.

Debe ser idempotente.

Ejecutarla varias veces no debe duplicar indefinidamente los recursos.

No debe sobrescribir cambios manuales importantes sin advertencia.

---

# 29. OPTIMIZACIÓN

Implementar:

- Object pooling.
- Interpolación de movimiento.
- Frecuencia de sincronización configurable.
- Actualizaciones de IA distribuidas.
- Reutilización de recursos.
- Reducción de llamadas de red.
- Control de partículas.
- Culling cuando corresponda.
- Gestión correcta de memoria.

Objetivo:

60 FPS en un ordenador de gama media.

Las pruebas deben realizarse con cuatro jugadores y enemigos activos.

---

# 30. DOCUMENTACIÓN ACADÉMICA

Este apartado es obligatorio.

Crear la carpeta:

Documentation/

Con los siguientes archivos:

## AI_TOOLS.md

Registrar:

- Herramientas de IA utilizadas.
- Versiones, cuando se conozcan.
- Función de cada herramienta.

## PROMPTS.md

Registrar:

- Prompts utilizados.
- Fecha.
- Objetivo.
- Resultado.
- Cambios solicitados.

## DEVELOPMENT_LOG.md

Registrar cronológicamente:

- Tareas realizadas.
- Decisiones.
- Funcionalidades añadidas.
- Problemas encontrados.
- Soluciones.

## TECHNICAL_DECISIONS.md

Explicar:

- Por qué Unity.
- Por qué C#.
- Por qué Netcode.
- Por qué el modelo host-client.
- Por qué generación procedural.
- Por qué navegación A*.
- Por qué Tilemap.

## ERRORS_AND_SOLUTIONS.md

Registrar:

- Error.
- Causa.
- Solución.
- Resultado.

## TEST_RESULTS.md

Registrar pruebas realizadas.

## PRESENTATION_OUTLINE.md

Preparar un esquema para la exposición.

La presentación deberá explicar:

1. Idea original.
2. Requisitos.
3. Herramientas de IA.
4. Prompts importantes.
5. Tecnologías.
6. Primeros resultados.
7. Problemas.
8. Correcciones.
9. Resultado final.
10. Conclusiones.

No inventar conversaciones, errores, pruebas ni resultados.

La documentación debe reflejar el proceso real.

---

# 31. CONTROL DE VERSIONES

Inicializar Git.

Crear un .gitignore adecuado para Unity.

Excluir:

- Library.
- Temp.
- Obj.
- Logs.
- Builds temporales.
- Cachés.

Mantener:

- Assets.
- Packages.
- ProjectSettings.
- Archivos .meta.
- Documentación.

Realizar commits al completar funcionalidades estables.

Utilizar mensajes descriptivos.

No guardar claves privadas ni credenciales.

---

# 32. PRUEBAS OBLIGATORIAS

Comprobar:

1. El proyecto abre.
2. El código compila.
3. El menú funciona.
4. Se puede crear una sala.
5. Se puede unir un segundo jugador.
6. Se puede unir un tercer jugador.
7. Se puede unir un cuarto jugador.
8. Los jugadores aparecen identificados.
9. El anfitrión inicia la partida.
10. El mapa se genera.
11. Todos reciben el mismo mapa.
12. Los personajes se mueven.
13. Las cámaras funcionan.
14. La pantalla dividida funciona.
15. Los indicadores señalan correctamente a los jugadores.
16. Las armas disparan.
17. La munición disminuye.
18. La recarga funciona.
19. Los zombis aparecen.
20. Los zombis persiguen jugadores.
21. Los zombis atacan.
22. Los zombis reciben daño.
23. Los zombis mueren.
24. Las eliminaciones se contabilizan.
25. Las monedas se entregan.
26. Las tiendas funcionan.
27. Las mejoras funcionan.
28. Las oleadas avanzan.
29. Los jugadores reaparecen.
30. La clasificación se sincroniza.
31. El primer jugador que alcanza 30 eliminaciones gana.
32. Todos reciben el resultado.
33. Se puede regresar a la sala.
34. Se puede iniciar otra partida.
35. Las opciones se guardan.
36. El proyecto compila para Windows.
37. No existen errores de compilación conocidos.
38. No aparecen errores repetitivos durante partidas normales.

Añadir pruebas automatizadas cuando sea posible.

Realizar pruebas manuales de networking con varias instancias.

No marcar pruebas como superadas si no se han ejecutado.

---

# 33. ORDEN DE DESARROLLO

Desarrollar el proyecto por fases.

## Fase 1

Configuración de Unity, Git y arquitectura.

## Fase 2

Movimiento 2D, cámaras y controles.

## Fase 3

Sistema de armas.

## Fase 4

Zombis e inteligencia artificial.

## Fase 5

Generación procedural.

## Fase 6

Multijugador para dos jugadores.

## Fase 7

Ampliación a cuatro jugadores.

## Fase 8

Pantalla dividida e indicadores.

## Fase 9

Objetivo competitivo y sistema de victoria.

## Fase 10

Oleadas.

## Fase 11

Economía, tiendas y mejoras.

## Fase 12

Mapas y ambientaciones.

## Fase 13

Interfaces y menús.

## Fase 14

Sonidos, animaciones y efectos.

## Fase 15

Accesibilidad y optimización.

## Fase 16

Pruebas, documentación y compilación.

Cada fase debe integrarse con las anteriores.

No dejar sistemas incompatibles.

---

# 34. CRITERIOS DE FINALIZACIÓN

El proyecto estará terminado cuando:

- Exista un videojuego jugable.
- Funcionen al menos dos jugadores desde ordenadores diferentes.
- Se permitan hasta cuatro jugadores.
- Exista una sala de espera.
- Los jugadores estén identificados.
- Se genere un mapa aleatorio.
- Todos compartan el mismo mapa.
- Los zombis funcionen.
- Las armas funcionen.
- Las eliminaciones se sincronicen.
- El servidor determine el ganador.
- Los resultados aparezcan en todos los ordenadores.
- Las cámaras sean independientes.
- Funcione la pantalla dividida local.
- Los indicadores de dirección funcionen.
- Existan tiendas y mejoras.
- Existan diferentes ambientaciones.
- Los menús estén terminados.
- La documentación esté actualizada.
- Git esté configurado.
- El proyecto pueda compilarse para Windows.
- No existan errores críticos conocidos.

---

# 35. ENTREGABLES

Entregar:

1. Proyecto Unity completo.
2. Código fuente C#.
3. Escenas.
4. Prefabs.
5. Sprites.
6. Animaciones.
7. Materiales.
8. Audio.
9. Interfaces.
10. Sistema de networking.
11. Generador procedural.
12. Herramientas de editor.
13. Configuración de Git.
14. Documentación académica.
15. Informe de pruebas.
16. Instrucciones de instalación.
17. Compilación ejecutable para Windows, si el entorno permite generarla.

Preparar un README completo.

---

# 36. INSTRUCCIONES PARA EL AGENTE

No quiero únicamente una explicación sobre cómo programar este videojuego.

Quiero que lo construyas.

No entregues pseudocódigo.

No entregues scripts incompletos.

No dejes referencias inexistentes.

No sustituyas sistemas funcionales por botones decorativos.

No elimines requisitos sin autorización.

No inventes pruebas.

No afirmes que el multijugador funciona sin verificarlo.

Si una herramienta no está disponible, continúa con las tareas que sí puedas completar.

Si el proyecto es demasiado grande para una sola respuesta, trabaja por fases y mantén un registro preciso del progreso.

No pierdas de vista los requisitos académicos.

Prioriza que dos jugadores puedan completar una partida real antes de añadir efectos visuales secundarios.

La documentación debe actualizarse durante el desarrollo.

---

# 37. INSTRUCCIÓN FINAL

**DESARROLLA ZOMBIE SURVIVAL 2D MULTIPLAYER DESDE CERO EN UNITY.**

El videojuego debe ser:

- Multijugador.
- Competitivo.
- En 2D.
- Con perspectiva cenital.
- Con estética inspirada en Hotline Miami.
- Con mapas aleatorios.
- Con zombis inteligentes.
- Con armas.
- Con tiendas.
- Con mejoras.
- Con oleadas.
- Con cámaras independientes.
- Con pantalla dividida.
- Con indicadores de posición.
- Con sala de espera.
- Con resultados sincronizados.
- Con documentación del desarrollo mediante IA.
- Con control de versiones Git.

El resultado debe ser un proyecto real, no una demostración conceptual.

Comienza por comprobar el entorno de desarrollo y las herramientas disponibles.

Después, crea el proyecto y desarrolla las funcionalidades en el orden establecido.

Documenta las decisiones, ejecuta las pruebas disponibles y corrige los errores detectados.

**NO CONSIDERES FINALIZADO EL ENCARGO HASTA HABER IMPLEMENTADO TODOS LOS REQUISITOS O HABER IDENTIFICADO EXPLÍCITAMENTE LOS QUE NO SE HAN PODIDO COMPLETAR.**

COMIENZA AHORA.