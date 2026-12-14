# Crystal Forest — Laboratorio 3, etapa local

Aventura 3D en español: elige Arissa o SkeletonZombie, explora un claro del bosque y reúne exactamente seis cristales. Cada cristal otorga un punto una sola vez. La partida termina en seis puntos y permite volver a jugar o regresar al menú. Incluye vista del personaje, movimiento con animaciones, colisiones, partículas y marcador.

**Multijugador y Firebase todavía no están implementados.** No hay conexiones Host/Cliente, IP, autenticación, base de datos ni resultados simulados. NetworkManager se conserva inactivo y los paquetes de red permanecen instalados.

## Abrir y ejecutar

1. Para el proyecto completo, utiliza el archivo privado `LAB3_VIDEOJUEGOS_P2_PROYECTO.rar`, extráelo a una carpeta nueva y agrega esa carpeta en Unity Hub.
2. Abre con **Unity 6.3 LTS, 6000.3.26f1**. Espera la restauración de paquetes e importación de recursos. La primera apertura necesita acceso al registro de paquetes de Unity.
3. Abre `Assets/Arena.unity` y pulsa Play. Selecciona un personaje y pulsa Jugar.
4. En Windows, extrae todo `LAB3_VIDEOJUEGOS_P2_WINDOWS.zip` y ejecuta `Crystal Forest.exe` conservando sus carpetas y DLL.

Controles: **WASD o flechas** para desplazarse y **Esc** para volver al menú. Solo el personaje seleccionado recibe entrada. Los dos personajes tienen posiciones iniciales distintas. La velocidad de `PlayerMotor` es configurable y comienza en 4 unidades por segundo.

## Repositorio público y entrega editable

Este repositorio público contiene el código propio, la escena, prefabs con referencias, materiales propios, configuración y herramientas de generación. **No incluye los originales de terceros ni constituye por sí solo la entrega completa.** `.gitignore` excluye modelos, texturas y recursos originales de Asset Store, Mixamo y TMP. No sustituir esas exclusiones por una subida pública del RAR.

La entrega local comprimida sí conserva Assets, Packages, ProjectSettings y todos sus `.meta`. No incluye Library, Temp, Logs, Obj, UserSettings, .vs ni .git. Los originales del escritorio no se eliminan. Antes de compartir los archivos fuente con una compañera, el equipo debe comprobar sus derechos sobre cada paquete y los requisitos de licencia aplicables a sus integrantes. El entorno no permite certificar la titularidad o las licencias de otra persona; los créditos no sustituyen permisos.

Para reconstruir desde el código público se requieren los paquetes originales en sus rutas y los seis FBX en `Assets/Characters/{Arissa,SkeletonZombie}/{Models,Animations}`. Importa TMP Essential Resources y utiliza Liberation Sans (OFL incluida con TMP) como `Assets/UI/ForestFont.ttf`. Después ejecuta **Crystal Forest → Construir juego local**. El generador modifica Arena: guarda una copia de tus cambios de diseño antes de reconstruirla.

## Recursos y créditos

- **Pine forest set [Free sample]**, Mayo Games, versión 1.0: pinos, helechos, rocas, ramas y texturas naturales, ya importados por el usuario. Se mantienen sus rutas y GUID. Materiales adaptados a URP/Lit y recorte alfa para vegetación.
- **Gems and Crystals - Free**, Aztech Games, versión 1.0: seis modelos reales de cristales, con materiales URP propios. No se utiliza el shader de pago.
- **Mixamo / Adobe**: Arissa y Skeletonzombie T Avelange, con Idle y Walking; seis FBX copiados de `C:\Users\soyel\Desktop\LAB3VIEOJUEGOSP2`. Rig Humanoid, animaciones en bucle, sin root motion.
- **TextMeshPro** y **Liberation Sans**, con su licencia OFL dentro de los recursos TMP de la entrega editable. Retratos generados en Unity a partir de los modelos.

## Paquetes

Versiones declaradas: URP 17.3.0, Input System 1.20.0, Netcode for GameObjects 2.14.0, Multiplayer Play Mode 2.0.2, Multiplayer Center 1.0.1, uGUI/TMP 2.0.0, AI Navigation 2.0.15, Test Framework 1.6.0, Timeline 1.8.13, Visual Scripting 1.9.12. Unity Transport resuelto: **2.7.4**. Las versiones exactas y dependencias se conservan en `Packages/manifest.json` y `packages-lock.json`.

## Estructura y scripts

- `Assets/Arena.unity`: escena existente transformada y habilitada en Build Settings; NetworkManager preservado e inactivo.
- `Assets/Scripts/Player`: `LocalPlayerInput` lee el Input System, `PlayerMotor` aplica CharacterController, gravedad y rotación; `PlayerAnimation` actualiza el booleano `Caminando`.
- `Assets/Scripts/Gameplay`: `RoundState` valida IDs, duplicados y límite de seis; `LocalGame` controla selección, ronda, reinicio y menú; `CrystalCollectible` detecta al jugador; `CrystalVisual` controla flotación y partículas.
- `Assets/Scripts/UI/ForestUI.cs`: presenta estado real, puntaje, nombre, restantes y resultados mediante Canvas y TextMeshPro. No inventa un segundo jugador.
- `Assets/Editor/CrystalForestBuilder.cs`: importa Humanoid, extrae texturas, adapta materiales, genera Animator Controllers, prefabs, bosque, interfaz y referencias OnClick persistentes mediante API de Unity. También compila Windows x64.
- `Assets/Editor/CrystalForestVerification.cs`: verificación automatizada en Play Mode; componente temporal, excluido de compilaciones.
- `Assets/Characters`, `Assets/Animations`, `Assets/Prefabs`, `Assets/Materials`, `Assets/UI`: recursos editables organizados. Los paquetes originales no se reorganizan.
- `Documentation`: resultados reales y capturas de ejecución.

## Verificación

Los resultados ejecutados se guardan en `Documentation/runtime-verification.txt`; las capturas de menú, partida y resultados están en `Documentation/Evidence`. `windows-build.txt` registra el resultado real de BuildPipeline. Los errores encontrados durante desarrollo se corrigieron antes de repetir las pruebas. Consulta estos registros para distinguir lo comprobado de lo pendiente; una revisión visual no sustituye una prueba en el equipo receptor.

Resultado final: **63 comprobaciones PASS, cero FAIL y cero errores de ejecución registrados** en Play Mode. Windows x64 se compiló correctamente con cero errores. Una copia completa sin Library se abrió, importó y compiló en otra carpeta con Unity batchmode, que terminó con código 0. El ejecutable se abrió y se comprobaron selección, Jugar, Menú y Salir. La ventana es redimensionable; la resolución inicial para nuevas preferencias es 1100 × 650. Los registros `portability-verification.txt`, `windows-runtime-verification.txt` y `archive-verification.txt` detallan el alcance real de esas comprobaciones.

La verificación de Play Mode utiliza un teclado virtual del Input System para recorrer los mismos componentes de entrada y movimiento. La recolección se comprueba mediante los triggers físicos al colocar al jugador sobre los cristales; no certifica una partida completa recorrida manualmente. Se ejercitan los eventos OnClick de reinicio y menú. Salir termina el ejecutable y en el editor detiene Play Mode.

## Preparación para la siguiente etapa

`RoundState` no depende de Unity ni de red. Para multijugador, el servidor deberá poseer y validar este estado, asignar el dueño de cada jugador, sincronizar puntajes y aceptar cada cristal una sola vez. Añadir NetworkObject y NetworkTransform a las raíces de los prefabs; adaptar la entrada a autorización del propietario y la simulación al modelo de autoridad elegido. Sincronizar `Caminando` y reemplazar la recolección local por solicitudes validadas por el servidor. El final de ronda deberá basarse en la suma de puntajes reales, con máximo seis.

Quedan para otra etapa: conexión Host/Cliente, puerto 7777 y pruebas LAN, sincronización de objetos y marcador para dos participantes. Firebase, autenticación, Firestore y reglas por UID quedan a cargo de la compañera. Nada de esto se configura en esta entrega.

Limitaciones: no se ha certificado el rendimiento en equipos distintos; vegetación y sombras tienen coste gráfico. La vista previa es un retrato del modelo 3D renderizado en Unity, no un visor interactivo. Las licencias del equipo receptor deben comprobarse por sus titulares.
