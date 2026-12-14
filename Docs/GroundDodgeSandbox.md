# Milestone 06 · Esquiva de suelo

## Preparación

Abrí el proyecto en **Unity 6000.6.11f1** y generá una escena nueva con **Tools → Action RPG → Create Locomotion Sandbox**. Entrá en **Play** y enfocá **Game**. Usá **Ctrl izquierdo** en teclado, **Cuadrado** en PlayStation o **X** en Xbox. Para fijar al enemigo violeta de **Practice Encounter**, usá **Q** o **R1/RB**.

El botón comparte dos acciones. Con dirección se activa la esquiva. En neutro, mantenerlo activa el bloqueo en suelo si **Ground Guard → Skill Unlocked** está habilitado. Al soltar el botón o mover el stick, se baja la guardia. Con un blanco fijado, el desplazamiento toma su dirección relativa al blanco y el personaje puede seguir girando hacia él.

El sandbox nuevo habilita **Skill Unlocked** para la prueba. Desmarcalo en el Inspector del jugador para probar cómo se comporta el mismo control antes de desbloquear la habilidad.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Dirección y distancia | En terreno plano, partí desde quieto. Probá adelante, atrás, a un lado y en diagonal, primero con teclado y después con mando. | La fase de desplazamiento cubre unos 3 m en cada dirección con los valores iniciales. La diagonal conserva la distancia. |
| ☐ Botón en neutro y habilidad | Sin tocar ninguna dirección, mantené el botón defensivo desde quieto. Repetí con **Skill Unlocked** desmarcado. | Con la habilidad activa aparece **Bloqueo** y el jugador se queda en su lugar. Con la habilidad desactivada y el control en neutro, la pulsación deja al jugador quieto y vulnerable. |
| ☐ Bloqueo frontal | Con la habilidad activa, mantené el botón en neutro de frente al enemigo hasta recibir un ataque. Repetí de espaldas, sin fijación, o soltá el botón antes de un ataque frontal. | El golpe frontal bloqueado conserva la vida y muestra **Golpe bloqueado**. El ataque por la espalda o con la guardia baja resta un punto. |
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

**Ground Guard** usa un arco frontal de **120°** en el plano horizontal. **Skill Unlocked** se configura en el Inspector y el sandbox lo activa al generarse.

La recuperación bloquea un nuevo ataque o esquiva y permite retomar la locomoción normal. La ventana de protección termina al salir del suelo. **Golpe esquivado** aparece únicamente cuando la invulnerabilidad descarta un daño entrante, independientemente de la colisión física del personaje.
