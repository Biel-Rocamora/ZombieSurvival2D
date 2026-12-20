# Català i castellano

El idioma principal es catalán. En **OPCIONS / OPCIONES > IDIOMA**, los botones **Català** y **Castellano** cambian la interfaz inmediatamente y guardan la elección en el perfil local. La preferencia se conserva al cambiar de escena y volver a abrir el juego. Cada participante puede utilizar un idioma distinto.

Se traducen los menús, las opciones, la sala LAN/Relay, los avisos de conexión, las tiendas y mejoras, el HUD de combate y onadas/oleadas, el entrenamiento, los resultados y el historial. No se traducen nombres escritos por jugadores, códigos de sala, identificadores de productos ni mensajes del protocolo.

El catálogo está en `Assets/Resources/GameLanguages.json`. `GameLanguage.Text` se aplica a textos del juego y `GameLanguage.Message` a avisos canónicos con plantillas ancladas que conservan sus argumentos. Las respuestas de compra se transportan en castellano canónico y se traducen al mostrarlas en cada cliente. No se realizan sustituciones sobre nombres de jugadores ni sobre frases completas del HUD que contengan esos nombres.

Los perfiles anteriores pasan a versión 3, con catalán por defecto y conservando los otros ajustes. Un valor de idioma ausente, nulo o no admitido vuelve a `ca`. Windows utiliza el guardado existente en `Profile/settings.json`; Web utiliza el guardado existente en PlayerPrefs. Si falla el guardado de un cambio de idioma, se conserva la selección anterior y se informa del error.

## Validación y compilación

- Comprobación del catálogo y sus 340 entradas: superada.
- Compilación C# de los scripts con referencias reales del proyecto Unity, para editor/Windows y para las ramas WebGL: superada, sin errores. No es una exportación de BuildPipeline.
- 1377 aserciones sobre los archivos reales `GameLanguage.cs` y `SettingsData.cs`: superadas en un ejecutor .NET con adaptadores para las APIs de recursos, JSON y perfil. Incluyen ambos idiomas, argumentos protegidos, avisos dinámicos, selección persistida, fallo de guardado y migración de perfiles. Estos adaptadores no verifican el almacenamiento PlayerPrefs de un navegador real.
- Prueba de integración preparada en **Tools > Zombie Survival > Validate Catalan and Spanish**. Su ejecución en Unity y las nuevas builds están pendientes: Unity abortó al conectar con `Unity Licensing Client` (error 199 / `LicenseClient-rocam` rechazado).

Tras abrir correctamente Unity, ejecutar la validación y **Build Online Windows** / **Build Web for itch.io**. También se pueden ejecutar `ZombieSurvival.Editor.LanguageValidation.BuildWindows` y `.BuildWeb` por línea de comandos para validar antes de compilar.

La build publicada en itch.io y los ZIP existentes corresponden a la versión anterior en castellano. Hay que regenerarlos antes de publicar esta modificación o subir la versión bilingüe a GitHub Releases.
