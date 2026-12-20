# Zombie Survival 2D Multiplayer

Videojoc de supervivència i combat amb vista zenital, desenvolupat amb **Unity 6**. Competeix amb altres jugadors, sobreviu a les onades de zombis i millora l'equip en tres entorns postapocalíptics: una ciutat abandonada, un hospital infectat i una base militar.

El joc inclou partides de **2 a 4 jugadors** per Internet, xarxa local o pantalla dividida, i un entrenament individual. L'idioma predeterminat és el **català**, amb **castellà** seleccionable des de les opcions.

- **Jugar al navegador:** [Zombie Survival 2D a itch.io](https://thexvandal.itch.io/zombie-survival-2d).
- **Versions descarregables:** [versions publicades a GitHub](https://github.com/Biel-Rocamora/ZombieSurvival2D/releases).
- **Autor:** Biel Rocamora Perulles.

## Com començar

### Windows

1. Descarrega `ZombieSurvival2D-Online-Windows.zip` des de l'apartat de versions de GitHub, quan estigui disponible.
2. Extreu **tot el contingut** del ZIP en una carpeta.
3. Obre `ZombieSurvival2D.exe` dins de la carpeta extreta.
4. Tria el mode de joc al menú principal.

Cal conservar l'executable amb la carpeta de dades i la resta de fitxers que l'acompanyen. No cal instal·lar Unity per jugar.

### Navegador

Obre la [pàgina d'itch.io](https://thexvandal.itch.io/zombie-survival-2d) i prem **Run game**. La primera càrrega pot trigar més perquè ha de descarregar i inicialitzar el joc.

La versió web està pensada per a ordinador, amb teclat i ratolí o un comandament compatible. Per connectar-te amb altres jugadors des del navegador, utilitza el mode **En línia**.

### Canviar l'idioma

Entra a **Opcions → Idioma** i selecciona **Català** o **Castellano**. El canvi és immediat i es desa automàticament al perfil local. Cada jugador pot utilitzar el seu idioma sense modificar el dels altres participants.

## Modes de joc

| Modalitat | Jugadors | Funcionament |
|---|---:|---|
| En línia | 2–4 | Connexió per Internet amb Unity Relay i un codi de sala. |
| Xarxa local | 2–4 | Connexió mitjançant la IP local de l'amfitrió i un port UDP. |
| Pantalla dividida | 2–4 | Diversos jugadors al mateix ordinador, cadascun amb la seva càmera i interfície. |
| Entrenament | 1 | Exploració i proves dels mapes, armes, zombis i sistemes del joc. |

A les partides multijugador, l'amfitrió escull una de les regles següents:

| Regles | Objectiu |
|---|---|
| Supervivència | Ser el primer a aconseguir **30 baixes de zombis**. No hi ha dany entre jugadors. |
| PvP + zombis | Tots contra tots: guanya qui aconsegueix **10 baixes de jugadors**. Els zombis donen monedes, però no punts de victòria PvP. |

## Jugar amb amics

### Per Internet

1. Entra a **En línia**, introdueix el teu nom i selecciona les regles i el mapa.
2. Prem **Crear sala en línia**.
3. Comparteix el codi de sis caràcters amb els altres participants.
4. Els altres jugadors entren a **En línia**, escriuen el codi i premen **Unir-se amb codi**.
5. Tothom prem **Estic a punt** i l'amfitrió inicia la partida.

La connexió utilitza **Unity Relay** i autenticació anònima: els jugadors no necessiten crear un compte de Unity ni configurar l'obertura de ports del router. Cal connexió a Internet.

**L'amfitrió ha de mantenir el joc obert durant la partida.** Relay facilita la connexió, però la simulació s'executa a l'ordinador de l'amfitrió; no hi ha un servidor de partida dedicat permanent.

### Per xarxa local

A la versió de Windows, entra a **Xarxa local**. L'amfitrió crea la partida i els altres participants s'hi uneixen amb la seva IP local i el mateix port UDP, **7777** per defecte. Els equips han d'estar a la mateixa xarxa i permetre la connexió del joc al tallafoc.

La sala exigeix entre dos i quatre jugadors, tots a punt. Tots els participants han d'utilitzar la mateixa versió del joc.

### En pantalla dividida

Selecciona el nombre de participants i els dispositius. El primer jugador pot utilitzar teclat i ratolí; cada jugador addicional necessita un comandament diferent. També es pot jugar només amb comandaments.

Cada participant disposa d'una càmera, un HUD i indicadors dels altres jugadors. Durant una partida local, la pausa atura la simulació per a tothom. En una partida en xarxa, el món continua mentre tens obert el menú de pausa.

## Controls predeterminats

Les assignacions es poden canviar a **Opcions**.

### Teclat i ratolí

| Acció | Control |
|---|---|
| Moure's | `W`, `A`, `S`, `D` |
| Apuntar | Ratolí |
| Disparar | Clic esquerre |
| Atacar cos a cos | Clic dret |
| Córrer | Mantenir `Maj` mentre et mous |
| Esquivar | `Espai` mentre et mous |
| Recarregar | `R` |
| Seleccionar arma principal | `1` |
| Seleccionar arma secundària | `2` |
| Seleccionar ganivet | `3` |
| Obrir o tancar la botiga | `E`, a prop d'un punt de botiga |
| Mostrar la classificació | `Tab` |
| Obrir el menú de pausa o tornar | `Esc` |
| Obrir el panell d'entrenament | `F1`, només a l'entrenament |

### Comandament

Els noms dels botons segueixen la disposició d'un comandament Xbox.

| Acció | Control |
|---|---|
| Moure's / apuntar | Joystick esquerre / dret |
| Disparar | `RT` |
| Atacar cos a cos | `RB` |
| Córrer | `LB` |
| Esquivar | `A` |
| Recarregar | `X` |
| Obrir la botiga | `Y` |
| Arma principal / secundària / ganivet | Creueta esquerra / avall / dreta |
| Pausa | `Start` |
| Panell d'entrenament | `Select` |

Als menús, la creueta o el joystick permeten navegar; `A` accepta i `B` torna enrere. A la botiga, `LB` activa la confirmació de substitució d'una arma.

## Combat, zombis i equipament

El jugador comença amb una **M1911 i un ganivet**. Pot portar una arma principal, una secundària i el ganivet. El catàleg inclou M1911, Desert Eagle, MP5, escopeta, AK-47, M4A1 i rifle de franctirador.

La munició és finita. Recarregar transfereix bales de la reserva al carregador; recollir o comprar munició no omple directament el carregador. Les caixes turqueses proporcionen reserva gratuïta i tenen un temps d'espera per jugador abans de poder tornar a utilitzar-les.

Les botigues permeten comprar armes, munició, farmacioles i tres nivells de millores de salut, velocitat, dany, recàrrega i resistència. Acosta't al punt de botiga i prem la tecla d'interacció. Substituir una arma requereix confirmació. **La partida continua mentre compres.**

Hi ha sis variants de zombi: normal, corredor, tanc, tòxic, explosiu i cap. Les onades augmenten progressivament el nombre d'enemics i la seva salut, amb un màxim de **25 zombis vius** i descansos entre onades.

Quan mors en una partida, reapareixes al cap de cinc segons amb una breu protecció. Conserves les armes, les millores, les monedes i les baixes de la ronda. Una partida nova reinicia la progressió de combat.

## Mapes i presentació

| Entorn | Ambientació |
|---|---|
| Ciutat abandonada | Carrers, cruïlles, voreres, vehicles, edificis i ruïnes urbanes. |
| Hospital infectat | Ales clíniques, passadissos, lliteres i equipament mèdic. |
| Base militar | Pati d'operacions, edificis de servei, contenidors i material militar. |

Els mapes es generen a partir de llavors i comparteixen la mateixa distribució entre els participants. Els obstacles afecten les col·lisions i la navegació dels zombis.

La presentació combina escenaris il·lustrats, personatges articulats, animacions de combat, efectes visuals i sons de trets, passos i impactes. Els objectes de botiga i munició s'identifiquen visualment amb pictogrames. Les il·lustracions conserven la proporció en diferents formats de pantalla.

## Entrenament individual

L'entrenament permet entrar a qualsevol dels tres mapes sense connexió ni un segon jugador. El panell de **F1 / Select** pausa la simulació i permet:

- Canviar de mapa o reiniciar l'entrenament.
- Generar zombis de les sis variants i activar o aturar les onades.
- Equipar armes, omplir o buidar la reserva i provar la recàrrega.
- Restaurar salut, provar el dany, la mort i la reaparició.
- Obtenir monedes, aplicar millores i accedir a la botiga.
- Activar invulnerabilitat o reserva infinita per fer proves.

Aquest mode no té límit de baixes i no desa resultats competitius.

## Opcions i dades desades

Les opcions inclouen l'idioma, els volums general, de música i d'efectes, la pantalla completa, l'escala del text, l'alt contrast, la reducció d'efectes, la sensibilitat del comandament, les assignacions de controls, els indicadors i les distàncies.

L'idioma es desa en seleccionar-lo. La resta d'ajustos disposen del botó de desament. El perfil també conserva el nom del jugador i un historial de fins a cent participacions acabades, amb les estadístiques i els resultats.

A Windows, els fitxers del perfil es desen dins de `Profile`, a `Application.persistentDataPath`. Al navegador s'utilitza PlayerPrefs. Les dades són locals a cada instal·lació o navegador; no hi ha sincronització de perfils al núvol.

## Obrir el projecte a Unity

### Requisits de desenvolupament

| Component | Configuració del projecte |
|---|---|
| Editor | **Unity 6000.7.0f1** |
| Llenguatge | C# |
| Renderització | Universal Render Pipeline, renderitzador 2D |
| Entrada | Unity Input System |
| Xarxa | Netcode for GameObjects, Unity Transport i Multiplayer Services / Relay |
| Plataformes de compilació | Windows x64 i WebGL |

Instal·la l'editor amb Unity Hub i afegeix **Web Build Support** si vols generar la versió de navegador.

1. Clona el repositori o descarrega'n el codi font.
2. A Unity Hub, afegeix la carpeta que conté `Assets`, `Packages` i `ProjectSettings`.
3. Espera que Unity importi els recursos i resolgui els paquets.
4. Obre `Assets/Generated/Scenes/MainMenu.unity` i prem **Play**.

Els recursos generats ja formen part del repositori. No cal regenerar el projecte per jugar-hi ni per compilar-lo. L'eina **Tools > Zombie Survival > Generate Complete Project** està disponible per al flux de generació i conserva els recursos i GUID existents compatibles.

El mode en línia requereix una configuració vàlida dels serveis de Unity amb Relay habilitat. Si reutilitzes el projecte amb un altre identificador de projecte de Unity, cal configurar-hi aquests serveis.

## Generar les builds

### Des de Unity

Fora del mode Play, utilitza les eines següents:

| Acció | Menú |
|---|---|
| Validar català i castellà | **Tools > Zombie Survival > Validate Catalan and Spanish** |
| Compilar Windows i generar el ZIP | **Tools > Zombie Survival > Build Online Windows** |
| Compilar WebGL i generar el ZIP web | **Tools > Zombie Survival > Build Web for itch.io** |

### Des de PowerShell

Amb el projecte tancat a l'editor, executa des de l'arrel del repositori:

```powershell
.\Build-Idiomas.ps1
```

El script valida els idiomes i compila les dues plataformes de manera consecutiva. També es pot generar només una versió:

```powershell
.\Build-Idiomas.ps1 -Target Windows
.\Build-Idiomas.ps1 -Target Web
```

La ruta de l'editor està definida al mateix script. Els registres es desen a `Logs/`, amb un nom diferent per a cada intent. El script mostra la ruta del registre per poder consultar el progrés. La compilació WebGL pot continuar una bona estona sense mostrar noves línies a la consola.

Si el projecte està obert o una altra compilació l'està utilitzant, espera que acabi abans de tornar a executar el script. Interrompre PowerShell amb `Ctrl+C` pot deixar Unity treballant en segon pla.

### Fitxers resultants i publicació

| Fitxer | Destinació | Contingut |
|---|---|---|
| `Builds/ZombieSurvival2D-Online-Windows.zip` | Descàrrega per a Windows / GitHub Releases | `ZombieSurvival2D.exe`, dades i dependències del joc. Cal extreure tot el ZIP. |
| `Builds/ZombieSurvival2D-Web-itch.zip` | Allotjament web compatible, com itch.io | `index.html`, JavaScript, WebAssembly i dades. No conté un `.exe`. |

Els ZIP es generen localment i la carpeta `Builds/` està exclosa de Git. Per distribuir-los a GitHub, s'adjunten a una versió publicada a **Releases**. La compilació no publica automàticament els fitxers ni a GitHub ni a itch.io.

A itch.io, el ZIP web es configura com a projecte HTML i es marca perquè es pugui executar al navegador. Cal substituir el fitxer publicat per distribuir una build nova; generar-la localment no actualitza la pàgina.

## Estructura del repositori

| Ruta | Contingut |
|---|---|
| `Assets/Scripts/Core/` | Arrencada, estats del joc i càrrega d'escenes. |
| `Assets/Scripts/Player/` | Moviment, càmeres, jugadors locals i entrenament. |
| `Assets/Scripts/Weapons/` | Armes, inventari, munició i projectils. |
| `Assets/Scripts/Zombies/` | Variants, comportament i navegació dels zombis. |
| `Assets/Scripts/Gameplay/` | Regles de partida, onades, economia i subministraments. |
| `Assets/Scripts/Networking/` | Sessions, Relay, autoritat i replicació de l'estat. |
| `Assets/Scripts/Maps/` | Generació, temes i geometria dels mapes. |
| `Assets/Scripts/UI/` | Menús, HUD, botiga, accessibilitat i selecció d'idioma. |
| `Assets/Scripts/Persistence/` | Opcions, perfil i historial. |
| `Assets/Scripts/Presentation/` | Personatges, animacions, àudio i efectes. |
| `Assets/Resources/GameLanguages.json` | Catàleg de textos en català i castellà. |
| `Assets/Editor/` | Generadors, compilació i validacions. |
| `Assets/Generated/` | Escenes, dades i recursos generats i versionats. |
| `Documentation/` | Decisions, procés de desenvolupament i resultats de proves. |

## Proves i estat de la versió

Les builds de Windows i WebGL amb els dos idiomes es van generar correctament el **20 de desembre de 2026**. La validació d'idiomes dins de Unity comprova el català predeterminat, el canvi immediat, la persistència, els perfils anteriors i les plantilles de missatges. Els ZIP també s'han comprovat per verificar-ne la integritat.

Les proves de xarxa documentades inclouen dos processos Windows connectats mitjançant Relay/DTLS i dues instàncies de navegador connectades mitjançant Relay/WSS, amb sala, estats de preparació i entrada a partida. Aquestes proves es van fer al mateix ordinador; no certifiquen per si soles el comportament entre dues xarxes físiques diferents. La prova del navegador correspon a la build publicada abans del canvi d'idiomes.

El menú **Tools > Zombie Survival** ofereix validacions de moviment, armes, zombis, mapes, economia, interfície, xarxa, accessibilitat i entrenament. Les escenes `MovementTest`, `WeaponsTest`, `ZombiesTest`, `ProceduralTest`, `EnvironmentTest` i `PresentationTest` són eines de diagnòstic; l'entrada normal del joc és `MainMenu`.

Els documents de fases conserven el procés històric i poden descriure versions anteriors. Per consultar les comprovacions concretes, utilitza els informes corresponents:

- [Resultats de la validació d'idiomes](Documentation/LANGUAGE_TEST_RESULTS.txt).
- [Informe de compilació de Windows](Documentation/ONLINE_WINDOWS_BUILD_RESULTS.txt).
- [Informe de compilació web](Documentation/ONLINE_WEB_BUILD_RESULTS.txt).
- [Resultats de la connexió Relay](Documentation/ONLINE_RELAY_RESULTS.txt).
- [Publicació a itch.io i prova del navegador](Documentation/ITCH_PAGE.md).
- [Registre de desenvolupament](Documentation/DEVELOPMENT_LOG.md).
- [Decisions tècniques](Documentation/TECHNICAL_DECISIONS.md).
- [Errors i solucions](Documentation/ERRORS_AND_SOLUTIONS.md).

## Autoria, eines i crèdits

Projecte acadèmic de **Biel Rocamora Perulles**, desenvolupat amb Unity i assistència d'**OpenAI Codex** en la programació, les proves i la documentació. Part de l'art dels escenaris s'ha creat amb eines generatives; altres elements visuals i efectes es generen per codi. El procés i les eines es documenten a [AI_TOOLS.md](Documentation/AI_TOOLS.md) i [PROMPTS.md](Documentation/PROMPTS.md).

- **Trets d'armes:** Q009, *Q009's weapon sounds*, amb llicència **CC BY-SA 3.0**.
- **Passos i impactes:** Kenney, *Impact Sounds*, amb llicència **CC0 1.0**.

Les atribucions i els textos de llicència de l'àudio són a `Assets/Resources/ActionAudio/` i s'inclouen a la carpeta `Audio-Credits` de les builds.
