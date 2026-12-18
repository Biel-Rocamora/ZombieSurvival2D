# Calles ilustradas - 18 de diciembre de 2026

Mejora limitada a las calles de Ciudad. Se integra en TilemapBuilder al generar cada mapa; no requiere regenerar escenas ni importar imagenes externas.

- Asfalto continuo con variacion de tono a distintas escalas y grano fino, sin repetir una baldosa cuadrada.
- Aceras calidas de losas rectangulares alternadas, con juntas, biseles y variacion entre piezas.
- Bordillos segmentados, sombra y suciedad en la cuneta, calculados desde el ancho real de las calles.
- Lineas y pasos de peatones con pequenos desconchones deterministas. Se conservan los 16 pasos y sus coordenadas.
- Rejillas de desague junto al bordillo, colocadas solo si el espacio esta libre.
- Se retiran las lineas blancas continuas de borde y los contornos artificiales paralelos a edificios; el bordillo define la separacion con la acera.

La superficie usa un solo sprite por mapa, 32 pixeles por celda, generado al cargar. La textura llega a 4096x4096 en mapas de 128 celdas (64 MiB RGBA en GPU); se libera al cambiar de mapa. No hay trabajo de pintura por fotograma. No modifica datos, colisiones, protocolo de red, personajes ni interiores. Las modificaciones preexistentes del proyecto se conservan. Se restauran dos usos de GetEntityId en ActorPresentation que habian regresado a la API obsoleta GetInstanceID y bloqueaban la compilacion en Unity 6.7.

## Verificacion realizada

Compilacion directa con el compilador C# y las referencias/definiciones de Unity del proyecto: ensamblado de juego y ensamblado de editor correctos. Permanecen avisos de analizadores ya presentes en el proyecto.

La ejecucion del editor en batch no pudo llegar a la prueba: el servicio de licencias rechaza la conexion al canal LicenseClient-rocam desde esta sesion. No se afirma que se haya comprobado el resultado visual, las colisiones en ejecucion o el tiempo de generacion. No se ha actualizado la build existente.

## Comprobacion en Unity

Abrir Tools > Zombie Survival > Validate Street Design fuera de Play. La prueba genera Ciudad a 48, 80 y 128 celdas, comprueba dimensiones del arte, checksum, pasos de peatones y colision de borde/puntos de aparicion; verifica tambien que la superficie no aparece en Hospital/Militar al cambiar de mapa. Guarda el resultado en Documentation/STREET_DESIGN_RESULTS.txt y cuatro capturas en Documentation/StreetPreviews. El mismo aspecto aparece al iniciar una partida nueva de Ciudad.

## Build y entrega

Desde Unity, fuera de Play: Tools > Zombie Survival > Build Streets Windows and ZIP. Primero ejecuta la comprobacion de calles; despues genera Windows x64 con MainMenu, NetworkTest y LocalTest, y empaqueta Builds/ZombieSurvival2D-Calles-Mejoradas-LAN.zip. Alternativa con Unity cerrado: ejecutar Build-Calles.ps1 desde PowerShell. No sustituye la build anterior.

La solicitud de build/push del 18 de diciembre no pudo completarse desde la sesion administrada: Unity queda esperando la inicializacion de licencias; git ls-remote falla porque no puede resolver github.com y .git solo permite lectura. Se prepara Builds/Push-Calles.ps1 y su parche para crear el commit de calles desde la terminal del usuario. El parche excluye los cambios preexistentes de actores, materiales pintados e importacion. No se ha generado un ejecutable nuevo ni realizado commit/push.


## Verificacion final mediante escritorio

Unity Hub permitio abrir el proyecto con el editor normal. Validate Street Design superado: 48/80/128 celdas, 16 pasos de peatones, dimensiones, checksum y colisiones comprobadas. Generacion: 1,06/1,40/2,80 segundos en esa ejecucion. Capturas del cruce y dos relaciones de aspecto revisadas. Build Windows x64 superada y ZIP comprobado por CRC; su Assembly-CSharp.dll coincide por SHA256 con el ejecutable compilado. Prueba visual en Play Mode: Ciudad, cambio a Hospital y vuelta a Ciudad correctos; salida de Play verificada. El arranque del ejecutable independiente no se completo: la aprobacion del control del PC agoto su tiempo de espera. No se repitio una bateria LAN. Los problemas iniciales de licencias quedan limitados al lanzamiento desde la terminal administrada.
