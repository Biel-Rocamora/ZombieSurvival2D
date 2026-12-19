# Personajes cenitales articulados

La version de retratos pintados se descarta tras la revision del usuario: perspectiva inclinada y deformacion artificial de las piernas. Se conserva el arte anterior en Documentation/RejectedActorArtwork, fuera de Resources y de la build.

El sistema activo dibuja piezas para una camara vertical: cuatro paletas de superviviente y seis formas de zombi. Cada actor tiene 16 piezas rigidas (botas, piernas, brazos, manos, mochila, torso, cabeza y parche), con materiales, costuras, guantes, rodilleras y equipo dibujados por codigo y agrupados en un atlas compartido. No se usa un retrato completo ni una malla que lo estire.

Las manos siguen la posicion real del arma y su retroceso. Los codos se resuelven desde hombros y manos; la mano de apoyo se mueve al cargador durante la recarga. Cabeza y torso siguen el apuntado, sin balanceo global, inclinacion ni escala del cuerpo. La parte inferior adapta su orientacion para marcha atras y desplazamiento lateral.

Los pies alternan apoyo y avance. Durante el apoyo conservan su posicion mundial, y durante el avance interpolan hacia la siguiente pisada. Las rodillas conectan cadera y pie. Hay recolocacion de pies al girar y al detenerse. La fisica, hitboxes, armas, IA y protocolo permanecen independientes de esta representacion.

Pruebas en Unity: diez identidades y diez poses; ausencia de deformacion de retrato; colliders y transformacion de juego inalterados. Avance, retroceso, dos laterales y diagonal a 2.5/4.5/6.5 unidades/s: 1185 contactos de pies verificados, torso alineado durante 360 grados y agarre fijo. La secuencia Movimiento-Cenital.gif recoge 78 fotogramas de avance/lateral/retroceso/giro sobre las calles. GIF decodificado completamente para verificar sus 78 cuadros.

Regresion de partida a las 20:04:03 superada: cuatro jugadores, oleadas, municion/cooldown, abrir tienda por E, compras, impactos, puntuacion y reinicio en Supervivencia. Build final superada a las 20:03:15. ZIP revisado por CRC y por SHA256 del ensamblado. No se repite una bateria LAN de varios procesos ni se realiza commit/push.
