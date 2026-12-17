# Senales y marcas integradas en el entorno

Revision del 17-12-2026. Se eliminan los nombres flotantes sobre las cajas de municion y las tiendas. La caja conserva cartuchos grandes y un asa; la tienda usa toldo a rayas, mostrador, productos y moneda. Las indicaciones de controles, distancia y recogida del HUD se conservan para explicar la interaccion.

Las calles usan el ancho real de las celdas de asfalto: un eje central mas los dos margenes definidos por RoadHalf. Los pasos de peatones se distribuyen simetricamente dentro de la calzada, con cuatro accesos por cruce. Las lineas centrales se interrumpen antes de ellos y las de borde se interrumpen en las intersecciones. Ya no se pinta un parche rectangular para ocultar lineas en el centro.

Los nombres de calle van en aceras comprobadas, sin cubrir objetos ni estaciones. Los nombres de edificios se fijan en tramos continuos de pared, dejando libres las puertas. Los patios de carga utilizan una franja interior despejada; si no cabe una placa, se omite. Los paneles y textos tienen su propia capa visual sobre las paredes. Se retiran los carteles duplicados colocados alrededor de los puntos de aparicion en hospital/base militar.

Las guias del hospital usan centros de celda enteros mas medio tile, igual que el mapa. Sus segmentos se limitan a pasillos transitables y evitan objetos y habitaciones. Las franjas de entrada se centran en la abertura real de la puerta.

Se mantienen las proporciones corregidas de los dibujos, los puntos de interaccion, las colisiones, mapa 4 y protocolo 9. No se genera arte nuevo ni se cambia el atlas original. Las capturas y resultados de esta revision se guardan en SignagePreviews y SIGNAGE_RESULTS.txt.
