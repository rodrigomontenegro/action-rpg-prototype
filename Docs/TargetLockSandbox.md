# Milestone 04 · Fijación de objetivo

## Preparación y controles

Abrí el proyecto con **Unity 6000.6.11f1**. Fuera de Play Mode, ejecutá **Tools → Action RPG → Create Locomotion Sandbox** para generar una escena con **Target Lock** en el jugador. Entrá en **Play** y enfocá **Game**. Los dos blancos de práctica están detrás del punto de aparición. Girá la cámara para verlos y pulsá **Q** en teclado, **R1** en PlayStation o **RB** en Xbox para fijar o soltar un blanco.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Selección | Con ambos blancos en pantalla, centrá uno y probá **Q**. Soltalo, centrá el otro y repetí con **R1/RB**. | Se marca el blanco vivo y visible más cercano al centro. Si están a la misma distancia del centro, gana el más cercano al jugador. Una nueva pulsación libera la fijación. |
| ☐ Adquisición bloqueada | Intentá fijar un blanco fuera de pantalla, tapado por la columna **Lock-on Cover** o a más de 12 m. | La cámara sigue en modo manual y no aparece el marcador. |
| ☐ Desplazamiento | Fijá un blanco en terreno abierto. Movete hacia los lados, retrocedé y saltá con teclado y después con mando. | El personaje se orienta hacia el blanco mientras se desplaza. La dirección lateral es tangente al blanco y retroceder aumenta la distancia. El salto conserva su altura y duración en terreno libre. |
| ☐ Ataque | Golpeá a un blanco fijado desde la marca del piso. Retrocedé unos metros, manteniendo la fijación, y atacá otra vez. | El primer golpe apunta al blanco y le resta 1 punto de vida. El segundo queda fuera del alcance del ataque, aunque la fijación siga activa. |
| ☐ Colisión y oclusión | Con un blanco fijado, acercate a un muro con la cámara detrás del jugador. Después cruzá rápido por detrás de **Lock-on Cover** y repetí quedándote detrás de la columna. | La cámara se acorta ante geometría y recupera distancia al despejarse. La fijación se conserva si recuperás la línea de visión antes de 0,35 s. Si la perdés durante más tiempo, desaparece el marcador y vuelve el control manual. |
| ☐ Derrota y alcance | Derrotá al blanco fijado con tres golpes. Reiniciá Play Mode, fijá un blanco y alejate más de 12 m por terreno abierto. | La fijación se libera cuando el blanco llega a cero o sale de alcance. El otro blanco queda disponible para fijarlo con otra pulsación. |
| ☐ Retorno manual | Pulsá **Q** o **R1/RB** para soltar un blanco en terreno abierto. Mové el mouse con el puntero capturado y probá el stick derecho. | La cámara conserva el ángulo al soltar y vuelve a responder a la entrada manual. El encuadre vuelve a centrarse en el jugador de forma gradual. |

Antes de abrir el PR, repetí las comprobaciones principales de [órbita libre](OrbitCameraSandbox.md), [locomoción y salto](LocomotionSandbox.md) y [daño por blanco](GroundAttackSandbox.md). Generá otro sandbox y verificá que `SampleScene` y la configuración del proyecto se conservan.

## Valores iniciales del Inspector

| Componente | Campo | Valor inicial |
| --- | --- | --- |
| Target Lock | Range | 12 m entre el jugador y el blanco |
| Target Lock | Occlusion Grace | 0,35 s de juego |
| Target Lock | Sight Height | 1,2 m sobre el origen del jugador |
| Target Lock | Obstruction Layers | Capas de raycast por defecto de Unity |
| Target Lock | Marker Offset / Marker Size | 0,65 m encima del punto de mira / 24 px |
| Practice Target | Aim Height | 1,1 m sobre el origen del blanco |
| Orbit Camera | Target Focus Weight | 0,45, con el foco entre jugador y blanco |
| Orbit Camera | Lock Yaw Offset / Lock Pitch | 22° de sesgo lateral / 24° de inclinación |
| Orbit Camera | Lock Turn Sharpness | 9 s⁻¹ |

Para adquirir un blanco se comprueba la línea de visión desde el jugador y la cámara. Una vez fijado, la oclusión se mide desde el jugador, así la corrección de colisión de la cámara puede operar durante la fijación. El motor usa el rumbo hacia el blanco para desplazarse y girar. El ataque conserva el rumbo elegido al comenzar el golpe.
