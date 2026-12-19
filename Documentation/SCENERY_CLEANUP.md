# Escenario sin rotulos y estaciones de suministros

Revision del 18 de diciembre de 2026.

Se retiran los carteles con nombres de calles, edificios y dependencias de Ciudad, Hospital y Base militar. No se crean paneles ni textos de nombres en el mundo. Las indicaciones de controles del HUD se conservan.

La variante urbana 3 se colocaba en habitaciones, pero mostraba un edificio completo del atlas. Ahora presenta un conjunto de estanterias, sofa roto y escombros. Se conservan las dimensiones, las posiciones, las colisiones y los datos del mapa; no hay obstaculos invisibles por ocultar el sprite ni cambios del protocolo de red.

Tienda y municion reciben dibujos nuevos de 192 pixeles, con materiales desgastados y sombra corta de contacto. Se elimina el disco de color alrededor. La tienda muestra toldo, mostrador, arma, cuchillo, botiquin y moneda. La municion es un cofre militar abierto con bisagras, asas y bandejas de cartuchos. No incorporan letras y mantienen la misma escala de 1,6 unidades y sus interacciones anteriores.

Durante las comprobaciones se detecto una llamada redundante a OverridePhysicsOutline rechazada por Unity 6.7. Se elimina: las paredes ya usan Tile.ColliderType.Grid. La comprobacion de recursos pasa a verificar ese tipo de colision y la persistencia del sprite/atlas.

Pruebas: Tools > Zombie Survival > Validate Clean Scenery. Comprueba 100 semillas por entorno, ausencia de TextMesh/carteles, checksum inalterado, material correcto de interiores y transparencia en los margenes de ambas estaciones. Capturas en SceneryCleanupPreviews. El menu Build Clean Scenery Windows and ZIP ejecuta estas pruebas y las de calles antes de compilar el paquete completo.

Cierre: SCENERY_CLEANUP_RESULTS y STREET_DESIGN_RESULTS superados en el editor. QUALITY_RULES_RESULTS superado a las 17:42:00, incluidas recogida/cooldown de municion, abrir tienda por E, compra, PvP y Supervivencia. Build final superada a las 17:44:09. ZIP revisado por CRC y comparacion SHA256 de su DLL con la compilada; la correccion de contornos fisicos esta incluida. No se repite la prueba con varios procesos LAN. Se restaura la referencia temporal de preloadedAssets, sin alterar los demas ajustes.
