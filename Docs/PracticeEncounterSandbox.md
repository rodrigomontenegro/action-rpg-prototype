# Milestone 05 · Enemigo y encuentro de práctica

## Preparación

Abrí el proyecto con **Unity 6000.6.11f1**. Fuera de Play Mode, ejecutá **Tools → Action RPG → Create Locomotion Sandbox** para generar la escena del hito. Entrá en **Play** y enfocá la vista **Game**. En el sector del encuentro hay un enemigo violeta, una plataforma visual plana (**Arena Floor**) y una pared de cobertura (**Encounter Cover**). El grupo **Practice Encounter** está hacia +X y −Z desde el jugador. Los dos blancos del ejercicio anterior siguen detrás del punto de aparición.

Fijá un objetivo con **Q** o **R1/RB**, atacá con **Enter**, clic izquierdo o **Cruz/A**, y saltá con **Espacio** o **Círculo/B**. El primer clic en Game captura el mouse. **Esc** lo libera. La vida del jugador se muestra arriba a la izquierda. La vida del enemigo también se puede consultar en el Inspector del componente **Practice Target**.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Detección y acercamiento | Desde el inicio, observá al enemigo sin entrar en su alcance. Después parate del lado oeste de **Encounter Cover**, cerca de su centro (aproximadamente X 4,5 y Z −8,5). Rodeá un extremo de la pared. | El enemigo espera fuera de los 8 m o sin línea de visión, incluso si estás a unos 6 m detrás de la cobertura. Al despejarse la vista, se acerca y se detiene antes de atacar. |
| ☐ Aviso y evasión | Acercate hasta provocar el aviso naranja en el suelo. Mientras el aviso está activo, desplazate de costado fuera del rectángulo. | El enemigo se planta y el rectángulo conserva su orientación durante 0,65 s. Si salís por completo de la zona antes del golpe, conservás tu vida. |
| ☐ Daño y recuperación | Quedate dentro del rectángulo durante un ataque. Tras el golpe, entrá a tu alcance y atacá mientras el enemigo se recupera. | El contador baja en 1 al resolverse el aviso. El enemigo permanece quieto durante 0,8 s de recuperación, una ventana para responder. |
| ☐ Fijación y respuesta | Fijá al enemigo con **Q** y repetí con **R1/RB**. Orbitá con movimiento lateral en terreno libre y golpeá desde el alcance de tu ataque. | El amarillo pasa a azul sobre el mismo enemigo. Podés orbitarlo y un golpe dentro del alcance le resta 1 punto de vida. |
| ☐ Otro enemigo en medio | Antes de Play, duplicá **Practice Enemy** y mové la copia a X 8, Z −7. Para aislar la prueba, desactivá **Encounter Enemy** en ambos y dejá **Practice Target** activo. Fijá al original y acercate a X 5, Z −5,2 para interponer la copia durante más de 0,35 s. Después poné **Encounter Cover** entre vos y el original. | La fijación y el marcador azul siguen sobre el original cuando se interpone la copia. La pared oculta el marcador si tapa toda la zona de mira y libera la fijación al superar la tolerancia. |
| ☐ Derrota del enemigo | Aplicá tres golpes desde vida completa. Si podés, aplicá el último durante un aviso que ya empezó. | El enemigo deja de atacar, pierde la fijación y desaparece después del destello. Si lo derrotás durante el aviso, ese golpe se cancela. |
| ☐ Derrota y reinicio del jugador | Reiniciá Play, dejá que el enemigo te alcance tres veces y después intentá moverte y atacar. Salí de Play y volvé a entrar. | Aparece **Derrota** con vida 0/3. El jugador queda inmóvil y el ataque se cancela. Al volver a Play, ambos tienen 3 puntos de vida y el enemigo vuelve a su posición inicial. |
| ☐ Regresión | Probá un blanco estático, la órbita libre y el salto. Generá otro sandbox fuera de Play Mode. | Los blancos siguen recibiendo daño y se pueden fijar. La cámara libre y el salto responden igual. Se crea una escena nueva y se conservan `SampleScene` y la configuración del proyecto. |

Completá el encuentro con teclado y con mando, esquivá al menos un golpe saliendo del aviso y derrotá al enemigo aprovechando la recuperación antes de abrir el PR.

## Valores iniciales del Inspector

| Componente | Campo | Valor inicial |
| --- | --- | --- |
| Encounter Enemy | Detection Range / Move Speed | 8 m / 3 m/s |
| Encounter Enemy | Attack Distance | 1,6 m de distancia horizontal al jugador para preparar el golpe |
| Encounter Enemy | Windup / Recovery | 0,65 s / 0,8 s |
| Encounter Enemy | Damage | 1 punto por golpe |
| Encounter Enemy | Reach / Width / Height | 2,2 m hacia delante / 1,6 m de ancho / 1,4 m de alto |
| Encounter Enemy | Obstruction Layers | Capas de raycast por defecto de Unity |
| Practice Target / Player Health | Max Health | 3 puntos cada uno |

El aviso muestra la huella del volumen de impacto. Al finalizar la anticipación, el golpe aplica daño una sola vez si la cápsula del jugador intersecta el volumen y hay línea de visión. El enemigo se acerca en línea directa cuando ve al jugador. La escena generada proporciona el espacio plano y la cobertura del encuentro.
