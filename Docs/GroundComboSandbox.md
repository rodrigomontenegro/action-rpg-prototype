# Milestone 07 · Combo básico de suelo

## Preparación

Abrí el proyecto en **Unity 6000.6.11f1** y generá un sandbox nuevo con **Tools → Action RPG → Create Locomotion Sandbox**. Entrá en **Play** y enfocá **Game**. Atacá con **Enter**, clic izquierdo, **Cruz** en PlayStation o **A** en Xbox. Si usás el mouse, el primer clic captura el puntero.

Buscá el blanco verde **Combo Target** en el grupo **Practice Targets** y parate sobre **Combo Position** mirándolo de frente. El componente **Practice Target** muestra **Current Health** en el Inspector. Arranca en 8 al entrar en Play. El recuadro en la vista **Game** indica el golpe y su fase. Cuando aparezca **Enlace abierto**, pulsá una vez para preparar el siguiente golpe.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Pulsación única | Desde vida completa, pulsá ataque una vez y mantenelo. | El recuadro muestra **Golpe 1/3** y el blanco queda en 7. La cadena finaliza al terminar la recuperación. |
| ☐ Cadena completa | Reiniciá Play para recuperar vida. Pulsá ataque y, tras cada uno de los dos primeros impactos, pulsá otra vez cuando aparezca **Enlace abierto**. Repetí con teclado y con mando. | La secuencia es **1/3 → 2/3 → 3/3**. La vida cambia **8 → 7 → 6 → 4** aunque el volumen alcance los dos colliders. |
| ☐ Ventana y una pulsación en reserva | Probá una pulsación durante la anticipación y otra después de que cambie a **Recuperación**, antes de que termine. En otro intento, pulsá varias veces durante un solo **Enlace abierto** y dejá el botón en reposo cuando arranque el segundo golpe. | Las pulsaciones fuera de ventana se descartan. El enlace guarda un solo golpe aunque pulses varias veces en la misma ventana. Para llegar al tercero hace falta una pulsación dentro de la ventana del segundo. La pulsación nueva tras la recuperación vuelve a **1/3**. |
| ☐ Fallo y rumbo | Empezá fuera del alcance y enlazá mientras avanzás hasta el blanco. Repetí con lock-on y desplazate alrededor del blanco entre golpes. | Si el primer golpe falla, el enlace vuelve a ejecutar **1/3**. Si ese intento conecta, el siguiente enlace ejecuta **2/3**. Cada intento toma el rumbo al iniciarse. |
| ☐ Esquiva, guardia y salto | Pulsá defensa durante la anticipación o la recuperación. Repetí al terminar con dirección y en neutro. En otro intento, prepará un enlace y saltá antes de que arranque el siguiente golpe. | Las pulsaciones defensivas durante el golpe se descartan. Una pulsación nueva al terminar activa la esquiva o la guardia según la dirección. Si perdés contacto con el suelo, se descarta el enlace. |
| ☐ Encuentro | Esquivá o bloqueá el ataque anunciado y contraatacá contra el enemigo del encuentro. Alterná un golpe, dos y la cadena completa. | Después de uno o dos golpes podés salir al terminar su recuperación. El remate aplica más daño y deja una recuperación más larga. |
| ☐ Regresión | Volvé a probar salto, cámara libre, lock-on y un solo ataque desde la marca de los dos blancos originales. Generá otro sandbox. | La marca original permite hacer un punto de daño a cada blanco con un solo golpe. El generador conserva `SampleScene` y la configuración del proyecto. |

## Valores iniciales

| Golpe | Anticipación | Recuperación desde el impacto | Daño |
| --- | --- | --- | --- |
| 1 | 0,12 s | 0,30 s | 1 |
| 2 | 0,13 s | 0,30 s | 1 |
| 3 | 0,21 s | 0,48 s | 2 |

La ventana de enlace de los golpes 1 y 2 va desde la resolución del golpe hasta **0,22 s** después. Una pulsación temprana queda en reserva hasta **0,12 s** después de la resolución. Una pulsación posterior dentro de la ventana inicia el golpe al instante. Un acierto avanza la cadena y un fallo repite el mismo paso. El remate conectado cierra la cadena. Un remate fallido abre la ventana para volver a intentar **3/3**. [Checklist de fallos del Milestone 10](GroundComboWhiffSandbox.md)

Los tiempos, el daño, el alcance y la visualización se ajustan en **Ground Attack**. El recuadro de combo se puede ocultar con **Show Combo Status**. Para probar ventanas más lentamente, subí temporalmente **Windup**, **Recovery**, **Link Delay** y **Link Window** juntos. La ventana queda limitada por la recuperación del golpe.
