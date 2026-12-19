# Online y navegador

Objetivo acordado: itch.io para la version de navegador y Unity Relay para conectar de 2 a 4 jugadores mediante codigo. GitHub Releases puede alojar el ejecutable Windows. No se usa GitHub Pages.

## Funcionamiento

En ONLINE, el anfitrion crea una asignacion Relay para tres invitados y comparte el codigo de seis caracteres. Los invitados introducen el codigo. Windows usa DTLS y Web usa WSS. Relay admite la mezcla de protocolos en una sala. La prueba entre plataformas sigue pendiente de la validacion publicada en navegador. La simulacion, las colisiones, el daño y las compras siguen siendo responsabilidad del anfitrion. Cuando el anfitrion sale, termina la sala. El anfitrion debe mantener abierto y activo el juego.

Se utiliza autenticacion anonima de Unity; no se piden cuentas a los jugadores. Las solicitudes pendientes se invalidan al cancelar o salir. El cliente tiene un plazo de conexion para poder volver a intentar cuando una sala no responde. LAN conserva IP/UDP en Windows y restablece el transporte directo. En navegador se utiliza ONLINE.

## Publicacion

La herramienta Tools / Zombie Survival / Build Web for itch.io genera Builds/ZombieSurvival2D-Web-itch.zip con index.html en la raiz. La compilacion usa los tres mapas, el menu, entrenamiento y multijugador. Los ajustes e historial del navegador se guardan mediante PlayerPrefs/IndexedDB, separados del perfil Windows.

En itch.io: crear un proyecto de tipo HTML, subir el ZIP y marcarlo para jugar en navegador. Usar lanzar a pantalla completa y comenzar al pulsar. La pagina debe probarse con dos navegadores antes de anunciarla como online verificado. Creditos y licencias de audio se incluyen en el paquete.

El proyecto esta vinculado a Unity Cloud. Relay y Authentication deben estar habilitados para ese proyecto. El tramo gratuito depende de las condiciones y consumo de Unity; el codigo no configura facturacion ni compra servicios. Cualquier activacion que requiera aceptar condiciones o contratar un plan se realiza por el propietario.

## Evidencia

ONLINE_WINDOWS_BUILD_RESULTS.txt, ONLINE_RELAY_RESULTS.txt y ONLINE_WEB_BUILD_RESULTS.txt registran las compilaciones y la prueba real de Relay. Una compilacion correcta no sustituye una prueba publicada entre navegadores.

Fuentes tecnicas: https://docs.unity.com/en-us/mps-sdk/tutorials/relay-and-ngo y https://itch.io/docs/creators/html5

## Resultado nativo

La prueba de dos procesos Windows a traves del servicio Relay real ha pasado con DTLS: ambos reciben el mismo checksum, preparan la sala y observan una partida activa con oleadas. Esto no equivale a una prueba entre dos redes fisicas. La variante WSS ejecutada como programa Windows no mantuvo el trafico de retorno; queda registrada como intento fallido y no se presenta como validada. Web usa la implementacion de WebSocket del navegador y necesita su propia prueba.

## Paquete web entregado

Compilacion Web correcta; ZIP de 30027975 bytes, 22 archivos y 101708825 bytes extraidos. Archivo mayor: 78032624 bytes. Se comprobaron estructura, integridad, limites de itch.io, index con canvas y cargador Unity, respuestas HTTP y MIME de WASM/JS. Estas comprobaciones no prueban la ejecucion del juego en navegador. La autorizacion para controlar Chrome caduco, por lo que esa prueba y la publicacion quedan pendientes. El usuario todavia debe crear su cuenta de itch.io.
