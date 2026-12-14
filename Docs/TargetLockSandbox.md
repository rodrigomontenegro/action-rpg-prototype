# Milestone 04 · Fijación de objetivo

## Preparación y controles

Abrí el proyecto con **Unity 6000.6.11f1**. Fuera de Play Mode, ejecutá **Tools → Action RPG → Create Locomotion Sandbox** para generar una escena con **Target Lock** en el jugador. Entrá en **Play** y enfocá **Game**. Los dos blancos de práctica están detrás del punto de aparición. Girá la cámara para verlos y pulsá **Q** en teclado, **R1** en PlayStation o **RB** en Xbox para fijar o soltar un blanco.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Selección | Sin fijar, mové la cámara entre los dos blancos. Pulsá **Q** cuando veas el marcador amarillo. Soltá y repetí con **R1/RB**. | El amarillo identifica al blanco vivo, visible y en alcance más cercano al centro. La pulsación fija ese mismo blanco y el marcador pasa a azul. Al soltar, el amarillo vuelve si hay un candidato válido. |
| ☐ Adquisición bloqueada | Sacá los blancos de pantalla, poné **Lock-on Cover** entre vos y ellos, o alejate a más de 12 m. Probá **R1/RB** en cada caso. Luego volvé a dejar un blanco visible y en alcance. | Sin un blanco elegible no se dibuja ningún marcador y la pulsación no fija nada. Cuando reaparece el amarillo, **R1/RB** fija el blanco que indica. |
| ☐ Desplazamiento | Fijá un blanco desde unos 5 m, en terreno abierto y con el personaje quieto. Mantené **A** o **D** sin avanzar ni retroceder hasta dar una vuelta. Repetí con el stick en horizontal. Probá avanzar, retroceder y saltar. | La entrada puramente lateral traza un círculo y conserva la distancia al blanco en terreno libre. Avanzar y retroceder cambian el radio. El personaje sigue orientado hacia el blanco y el salto conserva su altura y duración. |
| ☐ Ataque | Golpeá a un blanco fijado desde la marca del piso. Retrocedé unos metros, manteniendo la fijación, y atacá otra vez. | El primer golpe apunta al blanco y le resta 1 punto de vida. El segundo queda fuera del alcance del ataque, aunque la fijación siga activa. |
| ☐ Colisión y oclusión | Con un blanco fijado, acercate a un muro con la cámara detrás del jugador. Pasá cerca del borde de **Lock-on Cover** y repetí quedándote detrás del centro de la columna. | La cámara se acorta ante geometría y recupera distancia al despejarse. Un borde que tapa solo parte de la zona de mira conserva la fijación. El azul se oculta si la estructura tapa toda la zona. Si recuperás la visión antes de 0,35 s, reaparece en azul. Si la oclusión completa desde el jugador dura más, vuelve el control manual. |
| ☐ Derrota y alcance | Derrotá al blanco fijado con tres golpes. Reiniciá Play Mode, fijá un blanco y alejate más de 12 m por terreno abierto. | El azul desaparece al derrotar al blanco o salir de alcance. Si el otro blanco es elegible, aparece en amarillo y queda disponible para fijarlo con otra pulsación. |
| ☐ Retorno manual | Pulsá **Q** o **R1/RB** para soltar un blanco en terreno abierto. Mové el mouse con el puntero capturado y probá el stick derecho. | La cámara conserva el ángulo al soltar y vuelve a responder a la entrada manual. El encuadre vuelve a centrarse en el jugador de forma gradual. |

Antes de abrir el PR, repetí las comprobaciones principales de [órbita libre](OrbitCameraSandbox.md), [locomoción y salto](LocomotionSandbox.md) y [daño por blanco](GroundAttackSandbox.md). Generá otro sandbox y verificá que `SampleScene` y la configuración del proyecto se conservan.

## Valores iniciales del Inspector

| Componente | Campo | Valor inicial |
| --- | --- | --- |
| Target Lock | Range | 12 m entre el jugador y el blanco |
| Target Lock | Occlusion Grace | 0,35 s de juego |
| Target Lock | Sight Height | 1,2 m sobre el origen del jugador |
| Target Lock | Obstruction Layers | Capas de raycast por defecto de Unity |
| Target Lock | Cover Sample Offset | 0,25 m desde el centro hacia cada lado, arriba y abajo |
| Target Lock | Marker Offset / Marker Size | 0,65 m encima del punto de mira / 24 px |
| Practice Target | Aim Height | 1,1 m sobre el origen del blanco |
| Orbit Camera | Target Focus Weight | 0,45, con el foco entre jugador y blanco |
| Orbit Camera | Lock Yaw Offset / Lock Pitch | 22° de sesgo lateral / 24° de inclinación |
| Orbit Camera | Lock Turn Sharpness | 9 s⁻¹ |

Los dos colores del marcador requieren que el blanco esté vivo, dentro del alcance, en pantalla y visible desde el jugador y la cámara. Para la fijación, una estructura tapa el blanco cuando bloquea los cinco puntos de la zona de mira. Los otros enemigos y blancos de práctica se ignoran en esa comprobación. La pulsación usa el candidato mostrado en amarillo y vuelve a verificar su alcance y visibilidad. Una vez fijado, la tolerancia de oclusión se mide desde el jugador y solo afecta a la duración del encuadre. El movimiento lateral cambia el ángulo alrededor del blanco y el movimiento hacia delante o atrás cambia el radio. Los obstáculos pueden desviar el recorrido por la colisión del personaje. El ataque conserva el rumbo elegido al comenzar el golpe.
