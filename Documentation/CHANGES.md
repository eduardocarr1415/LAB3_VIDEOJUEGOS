# Cambios y validación de la etapa local

## Implementado

- Bosque en la escena Arena existente: suelo natural, pinos, helechos, ramas, rocas, luz ambiental, sombras, cuatro límites físicos, cámara elevada y dos posiciones iniciales.
- Dos personajes Humanoid de Mixamo, materiales URP, Idle/Walking en bucle, parámetro Caminando y transiciones sin Exit Time. Prefabs JugadorArissa y JugadorSkeletonZombie.
- Entrada con Input System y movimiento separado mediante CharacterController. Solo un personaje controlable por partida.
- Menú en español, retratos de ambos modelos, Jugar y Salir; Canvas Scaler y TextMeshPro.
- Seis modelos reales de cristales con giro, flotación y partículas. IDs únicos, un punto por cristal y rechazo de duplicados.
- Marcador inmediato con personaje, puntuación, recolectados, restantes y estado. Pantalla de finalización, reinicio y regreso al menú.

## Archivos creados

- Scripts de Player: LocalPlayerInput.cs, PlayerMotor.cs y PlayerAnimation.cs.
- Scripts de Gameplay: RoundState.cs, LocalGame.cs, CrystalCollectible.cs y CrystalVisual.cs.
- Script de UI: ForestUI.cs.
- Editor: CrystalForestBuilder.cs y CrystalForestVerification.cs.
- Assets/Prefabs/JugadorArissa.prefab y JugadorSkeletonZombie.prefab, con sus .meta.
- Assets/Animations/Arissa.controller y SkeletonZombie.controller, con sus .meta.
- Assets/Materials: suelo, tierra, piedra, seis materiales de cristal y Destello.
- Assets/Characters: seis FBX copiados, materiales y texturas extraídos, metadatos de importación.
- Assets/UI: fuente con licencia OFL, atlas TMP y dos retratos renderizados.
- README.md, .gitignore, registros de validación y capturas en Documentation.

## Archivos modificados

- Assets/Arena.unity: contenido completo de la arena y referencias de Inspector/OnClick persistentes.
- ProjectSettings/EditorBuildSettings.asset: Arena habilitada para compilar.
- ProjectSettings/ProjectSettings.asset: nombre del producto, ventana y resolución inicial.
- Materiales del paquete del bosque y cristales: adaptación a URP y texturas correspondientes. Los paquetes conservan ubicación y archivos .meta.

## Errores corregidos

- Faltaban los recursos esenciales de TextMeshPro: importados desde el paquete ya instalado.
- Los materiales de vegetación dependían de un shader distinto: migrados a URP/Lit con textura de follaje y recorte alfa.
- Los materiales de los personajes no tenían las texturas extraídas asignadas; se remapearon. SkeletonZombie tenía emisión blanca heredada que se desactivó.
- La cápsula automática del cilindro decorativo del claro se expandía y expulsaba al personaje: se retiró de los discos decorativos, conservando el suelo sólido y los límites.
- Las partículas se configuraban mientras estaban reproduciéndose: ahora se detienen antes de configurar y usan un material serializado incluido en la compilación.
- La prueba de entrada necesita un teclado virtual del Input System para evitar que la entrada nativa del editor la sobrescriba.

## Resultados ejecutados

La última ejecución de Play Mode tiene **63 comprobaciones PASS y cero FAIL**, con cero errores de ejecución registrados. Recorre ambos personajes y valida estados Idle/Walking, movimiento real por Input System, colisiones de suelo/límites, recolección por triggers, puntaje, duplicados, finalización, reinicio y menú. Consulta runtime-verification.txt y Evidence.

Se comprobó por SHA-256 que las seis copias FBX son idénticas a sus originales del escritorio, que se conservan. Consulta source-files-verification.txt.

La revisión visual de capturas comprobó menú, retratos, bosque, personaje en arena, marcador y resultados. Las pruebas de trigger colocan al personaje sobre cada cristal; no equivalen a una partida completa recorrida a mano. No se han medido FPS ni certificado otros equipos.

Los resultados de Windows, portabilidad e integridad de archivos se añaden a sus registros correspondientes cuando cada proceso finaliza. No se hicieron pruebas de red ni de Firebase.

## Pendientes

Integrar posteriormente autoridad de servidor, NetworkObject/NetworkTransform, sincronización de animaciones y puntajes, conexión Host/Cliente y pruebas LAN. Firebase y su configuración corresponden a la siguiente etapa de la compañera. El equipo debe comprobar los permisos de cada integrante para compartir recursos fuente de terceros; no se publican esos originales en GitHub.
