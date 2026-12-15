# Milestone 03 · Ataque básico y blancos de práctica

## Preparación y controles

Abrí el proyecto con **Unity 6000.6.11f1**. Fuera de Play Mode, generá una escena nueva con **Tools → Action RPG → Create Locomotion Sandbox**. Buscá los dos blancos detrás del punto de aparición. Para alcanzar a ambos, parate sobre la marca rectangular del piso y mirá hacia ellos. En Play Mode podés leer **Current Health** en **Practice Target**. Seleccioná **Player** y activá **Gizmos** en la vista **Scene** para ver el volumen de alcance.

El mapeo de mando sigue la disposición occidental de KH2FM para las acciones de este hito.

| Acción | Teclado y mouse | PlayStation | Xbox |
| --- | --- | --- | --- |
| Movimiento | WASD o flechas | Stick izquierdo | Stick izquierdo |
| Cámara | Mouse capturado | Stick derecho | Stick derecho |
| Ataque | Clic izquierdo o Enter | Cruz (botón sur) | A (botón sur) |
| Salto | Espacio | Círculo (botón este) | B (botón este) |

Con **Lock Cursor** activado, hacé clic en **Game** para capturar el puntero y usá **Esc** para soltarlo. El clic que captura el puntero se consume antes de procesar el ataque.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Captura y entradas | En alcance y mirando a un blanco, liberá el puntero con Esc, hacé clic en Game para recapturarlo y revisá su vida. Probá el siguiente clic, Enter y el botón sur en intentos separados. | El clic de captura deja la vida intacta. Las tres entradas de ataque aplican el mismo golpe. El botón este y Espacio hacen saltar. |
| ☐ Anticipación y recuperación | Mantené el ataque. En otro intento, pulsá cuando el recuadro muestre **Recuperación**, después de que cierre el enlace. Volvé a pulsar tras la recuperación. | La vida baja una vez al terminar la anticipación. Mantener el botón produce un solo golpe y las pulsaciones fuera de la ventana se descartan. Una pulsación nueva al terminar inicia otro. |
| ☐ Alcance y dirección | Probá cerca y de frente a un blanco. Repetí fuera de alcance y con el blanco a tu espalda. Con anticipación más larga, girá la cámara o cambiá el rumbo del jugador durante el ataque. | Solo reciben daño los blancos dentro del volumen. La orientación del volumen se fija al iniciar el ataque aunque el jugador siga moviéndose. |
| ☐ Un impacto por blanco | Desde la marca, atacá a ambos blancos con **Current Health** en 3. Revisá que cada uno tenga los colliders de **Body** y **Cap**. | Los dos quedan en 2 aunque el volumen incluya ambos colliders de cada blanco. |
| ☐ Destello y reinicio | Golpeá tres veces a un blanco desde vida completa. Salí de Play y volvé a entrar. | Hay un destello por golpe, incluido el último. Al llegar a cero el blanco deja de bloquear el paso y se desactiva al terminar el destello. Ambos reaparecen con 3 puntos de vida al reiniciar. |
| ☐ Salto, locomoción y cámara | Pulsá ataque durante un salto y soltá el botón antes de aterrizar. Después iniciá un ataque en tierra. Caminá y orbitá durante otro ataque. | En el aire se ejecuta el ataque aéreo. Una pulsación nueva tras aterrizar inicia el combo terrestre. Los sticks y la locomoción con teclado responden durante el ataque. |
| ☐ Regeneración | Generá otro sandbox fuera de Play Mode. | Se abre una escena nueva con los dos blancos. El generador conserva `SampleScene` y la configuración del proyecto. |

## Valores iniciales del Inspector

| Componente | Campo | Valor inicial |
| --- | --- | --- |
| Ground Attack | Windup / Recovery | 0,12 s / 0,30 s |
| Ground Attack | Damage | 1 punto por blanco |
| Ground Attack | Reach / Width / Height | 2,3 m hacia delante / 1,8 m de ancho / 1,4 m de alto |
| Ground Attack | Center Height | 1 m desde el origen del jugador |
| Practice Target | Max Health | 3 puntos |
| Practice Target | Flash Duration | 0,12 s |
| Practice Target | Idle Color / Hit Color | Azul / ámbar |

El ataque terrestre empieza en suelo. El mismo botón inicia un [combo aéreo](AirComboSandbox.md) al saltar o caer. En el momento del impacto, el volumen usa la posición actual del jugador y la orientación elegida al iniciar cada golpe. Con [fijación de objetivo](TargetLockSandbox.md), esa orientación apunta al blanco fijado. Una sola consulta aplica daño por blanco y descarta colliders adicionales de ese mismo blanco. La recuperación empieza al aplicar el impacto. Para probar las pulsaciones de un solo golpe, dejá terminar la recuperación entre intentos. Las pulsaciones dentro de la ventana de enlace siguen las reglas del [combo del Milestone 07](GroundComboSandbox.md).
