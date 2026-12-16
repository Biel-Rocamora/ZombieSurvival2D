# Recursos de presentación de Fase 14

Los 17 WAV y 42 PNG de Assets/Generated/Presentation son originales generados por PresentationProjectGenerator.cs para este proyecto. No se descargan ni extraen sonidos, música, sprites o efectos de otros juegos.

Audio: PCM mono, 22050 Hz, 16 bits. MenuMusic y CombatMusic son bucles de 8 segundos sintetizados con notas, envolventes y ruido determinista. Quince señales cubren armas, pasos, zombis, impactos, salud, compras, interfaz y resultados. Unity los importa descomprimidos para estas muestras pequeñas.

Arte: dos frames por cada uno de diez estados para las familias jugador/zombi, más Particle y Glow. PNG 32x32, importación Single, PPU 32, filtrado Point, sin mipmaps ni compresión. Correr reutiliza el ciclo de caminar con mayor cadencia; las variantes de zombi comparten frames con colores propios. La orientación se obtiene rotando el personaje; no son ocho juegos de sprites dibujados por separado.

Los halos son luz estilizada mediante sprites translúcidos y no iluminación física de los tiles unlit. La sangre es abstracta. Los efectos reutilizan un pool y no incluyen colliders ni lógica de daño.

La fuente de interfaz y los paquetes del motor siguen sujetos a las licencias incluidas por Unity. No se atribuye una licencia externa ficticia a los recursos originales ni se toma material de Hotline Miami.
