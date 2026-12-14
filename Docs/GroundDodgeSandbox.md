# Milestone 06 · Esquiva de suelo

## Preparación

Abrí el proyecto en **Unity 6000.6.11f1** y generá una escena nueva con **Tools → Action RPG → Create Locomotion Sandbox**. Entrá en **Play** y enfocá **Game**. Usá **Ctrl izquierdo** en teclado, **Cuadrado** en PlayStation o **X** en Xbox. Para fijar al enemigo violeta de **Practice Encounter**, usá **Q** o **R1/RB**.

El botón comparte dos acciones. Con dirección se activa la esquiva. En neutro, una pulsación inicia la guardia en suelo si **Ground Guard → Skill Unlocked** está habilitado. La guardia se completa aunque sueltes el botón. El jugador recupera el control al terminar la animación o su reacción al impacto.

El sandbox nuevo habilita **Skill Unlocked** para la prueba. Desmarcalo en el Inspector del jugador para probar cómo se comporta el mismo control antes de desbloquear la habilidad.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Dirección y distancia | En terreno plano, partí desde quieto. Probá adelante, atrás, a un lado y en diagonal, primero con teclado y después con mando. | La fase de desplazamiento cubre unos 3 m en cada dirección con los valores iniciales. La diagonal conserva la distancia. |
| ☐ Guardia de una pulsación | Sin tocar ninguna dirección, pulsá y soltá el botón defensivo. Durante la guardia probá mover el stick o saltar. Repetí manteniendo el botón, y después con **Skill Unlocked** desmarcado. | Con la habilidad activa, el jugador levanta la guardia y queda en su lugar hasta que termina. El movimiento responde al terminar. Mantener el botón produce una sola guardia. Con la habilidad desactivada, la pulsación en neutro deja al jugador quieto y vulnerable. |
| ☐ Ventana frontal y reacción | Pulsá y soltá en neutro de frente al enemigo unos 0,3 s antes del impacto. Repetí muy tarde, demasiado temprano o de espaldas, sin fijación. | Dentro de la ventana frontal se conserva la vida, aparece **Golpe bloqueado** y el indicador hace una reacción breve. Durante el arranque, la salida o ante un golpe por la espalda, el ataque resta un punto. |
| ☐ Lock-on | Con el enemigo fijado en terreno abierto, esquivá lateralmente y seguí moviéndote hacia el mismo lado. | La esquiva conserva la fijación mientras el blanco sea válido. Al terminar el desplazamiento, vuelve el movimiento circular alrededor del blanco. |
| ☐ Pared y borde | Esquivá contra un muro. Después esquivá hacia el borde de una plataforma elevada. Al perder apoyo, cambiá de dirección e intentá volver a esquivar antes de aterrizar. | El controlador impide atravesar el muro. En el borde termina el impulso de esquiva y vuelve el control aéreo con velocidad horizontal limitada. La esquiva se puede iniciar otra vez desde suelo, tras la recuperación. |
| ☐ Arranque, invulnerabilidad y recuperación | Frente al enemigo, aumentá temporalmente su **Width** a 10 m en el Inspector para que una esquiva lateral conserve la cápsula dentro del aviso. Con los tiempos iniciales, intentá esquivar unos 0,12 s antes del impacto, después apenas antes del impacto y finalmente unos 0,40 s antes. | Si el impacto coincide con la ventana de invulnerabilidad, aparece **Golpe esquivado** y la vida queda igual. En el instante inicial de la esquiva o durante la recuperación, el impacto dentro del área resta 1 punto. |
| ☐ Pulsaciones y ataque | Mantené el botón de esquiva, después repetí pulsaciones rápidas. Alterná ataque y esquiva durante la anticipación, el desplazamiento y sus recuperaciones. Probá pulsar salto y esquiva juntos desde el suelo. | Mantener el botón hace una sola esquiva. Las pulsaciones bloqueadas se descartan. Una pulsación nueva cuando termina la recuperación vuelve a funcionar. Si las dos acciones están disponibles y pulsás ataque y esquiva a la vez, tiene prioridad la esquiva. Si pulsás salto y esquiva a la vez, tiene prioridad el salto. |
| ☐ Encuentro completo | Restaurá **Width** o reiniciá Play. Esquivá un golpe saliendo del área y contraatacá durante la recuperación del enemigo. Repetí con teclado y mando. | Al salir del área, conservás la vida sin el mensaje **Golpe esquivado**. Podés derrotar al enemigo tras las evasiones y reiniciar Play para repetir el encuentro. |

Si te cuesta distinguir las fases al probar invulnerabilidad, aumentá temporalmente **Duration** a 0,8 s, **Invulnerability Start** a 0,2 s, **Invulnerability End** a 0,6 s y **Recovery** a 0,6 s en **Ground Dodge**. Estos valores solo facilitan la prueba. Repetí el encuentro con los valores iniciales antes de abrir el PR.

## Valores iniciales del Inspector

| Campo de Ground Dodge | Valor |
| --- | --- |
| Distance | 3 m |
| Duration | 0,30 s |
| Recovery | 0,18 s |
| Invulnerability Start | 0,06 s desde el inicio |
| Invulnerability End | 0,22 s desde el inicio |

| Campo de Ground Guard | Valor |
| --- | --- |
| Duration | 1,2 s si la guardia termina sin recibir un golpe |
| Block Start / Block End | 0,10 s / 0,62 s desde la pulsación |
| Coverage Angle | 120° frontales en el plano horizontal |
| Recoil Duration | 0,30 s tras bloquear, con cobertura frontal de 180° durante esa reacción |

El sandbox activa **Skill Unlocked** al generarse. La referencia comunitaria de KH2 distingue la pulsación de guardia de la reacción al impacto y documenta una ventana efectiva entre los cuadros 6 y 37 en una línea de tiempo de 60 Hz. Los tiempos de duración total y reacción de esta escena se pueden ajustar en el Inspector. [Notas de combate](https://github.com/PM2CRAZY/KH2-Combat-in-KH1/blob/4adb946b642f6b9bd84f83d12ec16944e0638b8b/docs/combat-model.md#clashes-and-guarding) · [Base de tiempo](https://github.com/PM2CRAZY/KH2-Combat-in-KH1/blob/4adb946b642f6b9bd84f83d12ec16944e0638b8b/docs/animation.md#time)

La recuperación bloquea un nuevo ataque o esquiva y permite retomar la locomoción normal. La ventana de protección termina al salir del suelo. **Golpe esquivado** aparece únicamente cuando la invulnerabilidad descarta un daño entrante, independientemente de la colisión física del personaje.
