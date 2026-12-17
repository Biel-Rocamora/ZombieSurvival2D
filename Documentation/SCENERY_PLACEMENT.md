# Colocacion coherente de objetos y desgaste integrado

Revision del 17-12-2026: se elimina el relleno aleatorio de hasta 40 objetos. Cada tipo tiene un limite, una ubicacion permitida, separacion respecto a duplicados y paso libre en puertas y puntos de juego.

| Entorno | Objetos y ubicacion | Desgaste |
|---|---|---|
| Ciudad | Paradas en la acera norte de calles horizontales, autobuses junto al bordillo, coches orientados con los carriles; camiones/barreras en patios de carga. Seis bloques edificados y tres patios. | Asfalto reparado, grietas discretas, marcas de ruedas y algo de vegetacion en bordes; sin racimos de circulos en la calzada. |
| Hospital | Una ambulancia en la entrada, una recepcion, maximo dos escaneres, mesas de operacion en quirofanos y camas/armarios en salas. | Rozaduras, fisuras y rastros pequenos junto a accesos; sin vegetacion ni manchas circulares repartidas por los pasillos. |
| Base militar | Dos tanques como maximo, jeeps/tiendas en exteriores, torres en el perimetro y cajas en armerias; helipuerto despejado. | Rodadas, polvo y restos concentrados en bordes; el circulo del helipuerto se conserva como señal intencionada. |

Las variaciones de orientacion, reflejo y tinte son deterministas. No se crean nuevas ilustraciones: se aprovecha el atlas existente con menor repeticion y mejores ubicaciones. Los vehiculos girados mantienen la huella fisica correcta. Las marcas pequenas se descartan si cruzan paredes, objetos o materiales distintos.

Pruebas: 100 semillas por entorno de 80x80, casos de 48/128, determinismo, JSON, conectividad, limites, separacion y reglas de ubicacion. Tambien colisiones reales, dimensiones del arte girado, municion y revancha tras descarga de recursos. Resultado y capturas actuales: SCENERY_PLACEMENT_RESULTS.txt y SceneryPlacementPreviews/.

Compatibilidad: formato de mapa 4 y protocolo 9. Actualizar la carpeta completa en todos los equipos. Las referencias a 3/8 en documentos de entregas anteriores son historicas.
