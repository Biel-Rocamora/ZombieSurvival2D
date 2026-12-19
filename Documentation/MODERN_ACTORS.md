> Version sustituida: el retrato deformado se descarta. El sistema activo se describe en ARTICULATED_ACTORS.md.

# Personajes ilustrados y animacion continua

Revision del 18 de diciembre de 2026. Arte original generado para el proyecto en ModernActors.png: dos supervivientes y seis tipos de infectados. Ropa desgastada, materiales y sombras pintadas coordinadas con el entorno. El atlas se recorta por transparencia al cargar, sin deformar la proporcion de las ilustraciones.

ModernActorRig anima una malla de 357 vertices por personaje sobre la misma textura compartida. Los pesos separan piernas, brazos, torso y cabeza. La fase de pasos depende de la distancia recorrida; retroceso, desplazamiento lateral, frenada y giro conservan el apuntado real del actor. Se incluyen respiracion, apoyo alterno de pies, movimiento de brazos, retroceso al disparar, recarga, reaccion al dano, esquiva y caida al morir. Los zombis tienen siluetas y vestimentas distintas; el normal cojea y el corredor/tanque/jefe usan longitudes de paso diferentes.

La animacion solo modifica un hijo visual. No altera el Rigidbody2D, la posicion de juego, la hitbox, el alcance de las armas, la IA, el formato de mapa ni el protocolo. Se conserva la opcion de efectos reducidos. Se elimina el antiguo dibujo de cadaver que se superponia a la nueva caida.

Comprobacion: Tools > Zombie Survival > Validate Modern Actors revisa ocho identidades, diez poses, vertices finitos y geometria de juego inalterada, y guarda capturas. La regresion PvP/tienda comprueba ademas que los cuatro jugadores crean la nueva malla en una partida real. Build Modern Actors Windows and ZIP genera el paquete completo con las mejoras anteriores.

Resultados comprobados en Unity: ocho identidades y diez poses correctas, deformacion de piernas comprobada, sin cambios en colliders/transformaciones de juego. Regresion de partida a las 19:35:54 superada: cuatro jugadores, oleadas, municion y cooldown, tienda por E, compras, dano de proyectiles, puntuacion PvP y reinicio en Supervivencia. Capturas revisadas: All-Identities, dos fases de marcha y Gameplay. El render usa una textura compartida y una malla dinamica propia por actor; no se ha realizado una prueba LAN de varios procesos ni una medicion exhaustiva de rendimiento.

Build Windows final superada a las 19:37:38. Paquete ZombieSurvival2D-Personajes-Modernos-LAN.zip de 91.067.663 bytes, revisado por CRC; su Assembly-CSharp.dll coincide por SHA256 con el ensamblado compilado e incluye ModernActorArt/ModernActorRig. Se restaura la referencia temporal de preloadedAssets generada por Unity. No se crea commit ni push.
