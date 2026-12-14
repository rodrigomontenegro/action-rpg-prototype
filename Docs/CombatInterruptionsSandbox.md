# Milestone 08 · Reacciones e interrupciones

## Preparación

Abrí el proyecto con **Unity 6000.6.11f1**. Generá una escena nueva desde **Tools → Action RPG → Create Locomotion Sandbox** y entrá en **Play**. El enemigo violeta está en **Practice Encounter**. Usá **Q** o **R1/RB** para fijarlo, **Enter** o **Cruz/A** para atacar y **Ctrl izquierdo** o **Cuadrado/X** para defenderte. En neutro, el botón defensivo activa la guardia si está habilitada. Con dirección, activa la esquiva.

Para observar una interrupción sin derrotar al enemigo, antes de Play ajustá **Practice Enemy → Practice Target → Max Health** a 8. **Max Health** se aplica al iniciar Play. Los siguientes ajustes son opcionales para reproducir cada caso. Podés generar otro sandbox para recuperar los valores iniciales.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Un golpe recibido corta el combo | Antes de Play, ajustá en el jugador **Ground Attack → Recovery** a 0,65 s, **Link Delay** a 0,45 s y **Link Window** a 0,55 s. Empezá el primer golpe cuando aparezca el aviso naranja del enemigo y pulsá otra vez durante **Enlace abierto**. Quedate dentro del área del ataque. | **Enlace preparado** desaparece al recibir daño. La vida baja en 1 y aparece **Aturdido**. El golpe en reserva no se ejecuta. Una pulsación nueva después del aturdimiento empieza en **1/3**. |
| ☐ Recuperación del jugador | Mantené una dirección al recibir el golpe y probá ataque, salto y defensa durante **Aturdido**. Repetí recibiendo un golpe mientras descendés cerca del suelo. | El movimiento dirigido y las acciones se suspenden durante 0,30 s. La cámara responde y la caída continúa. Al terminar, el movimiento toma la dirección que mantenés. Las acciones requieren una pulsación nueva. |
| ☐ Guardia y esquiva exitosas | Bloqueá un golpe frontal dentro de la ventana de guardia. Repetí con una esquiva que coincida con la ventana de invulnerabilidad. Si hace falta, ensanchá el ataque del enemigo para que la cápsula siga dentro del área. | Aparece **Golpe bloqueado** o **Golpe esquivado**, según el caso. La vida se conserva y cada defensa completa su propia reacción. |
| ☐ Golpes normales | Golpeá una vez al enemigo durante su aviso naranja y alejate de la zona. Repetí enlazando el segundo golpe. | Cada golpe baja 1 punto de vida y produce el destello habitual. El aviso sigue activo hasta que el ataque enemigo se resuelve. |
| ☐ Remate a tiempo | Usá 8 puntos de vida en el enemigo y dejá los tiempos de combo iniciales. Ajustá **Encounter Enemy → Windup** a 1,2 s. Empezá la cadena al ver el aviso y completá los dos enlaces antes del impacto. | El remate baja 2 puntos de vida, apaga el aviso naranja y muestra un indicador celeste durante 0,50 s. El golpe anunciado queda cancelado. Al terminar el aturdimiento, el enemigo vuelve a evaluar distancia y línea de visión. |
| ☐ Remate después del impacto | Configurá 8 puntos de vida en el enemigo y **Encounter Enemy → Recovery** a 1,8 s. Dejá que el golpe enemigo se resuelva, esperá que termine tu aturdimiento y completá la cadena durante su recuperación. | El remate aturde al enemigo desde el momento del impacto. El punto de vida que ya perdiste se mantiene. |
| ☐ Regresión | Con los valores iniciales, probá el combo completo en **Combo Target**, la fijación sobre los blancos, el salto y la cámara. Salí de Play y volvé a entrar. | El blanco de 8 puntos pasa por **8 → 7 → 6 → 4**. El lock-on, el salto y la cámara siguen disponibles. El reinicio recupera la vida inicial y los dos aturdimientos se borran. La escena generada conserva `SampleScene` y la configuración del proyecto. |

Antes de abrir el PR, reproducí con teclado y mando los dos casos principales. Comprobá que recibir daño corta un enlace preparado y que el remate alcanza a un enemigo vivo antes de que resuelva su aviso.

## Parámetros

| Componente | Campo | Valor inicial |
| --- | --- | --- |
| Player Health | Hit Stun Duration | 0,30 s después de sufrir daño |
| Encounter Enemy | Finisher Stun Duration | 0,50 s después de recibir un remate no letal |

Los tiempos usan el reloj de juego. Cada golpe que causa daño reinicia el aturdimiento del jugador. El remate se identifica por su lugar en el combo, con independencia del valor de daño configurado. Si el remate y el ataque anunciado vencen en el mismo fotograma, se resuelve primero el golpe del jugador.
