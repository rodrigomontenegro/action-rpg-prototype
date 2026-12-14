# Milestone 02 · Cámara orbital

## Preparación

Abrí el proyecto con **Unity 6000.6.11f1**. Fuera de Play Mode, ejecutá **Tools → Action RPG → Create Locomotion Sandbox** para generar una escena con **Orbit Camera**. Entrá en **Play** y hacé clic dentro de **Game** para capturar el puntero. **Esc** lo libera y otro clic lo vuelve a capturar. El stick derecho funciona con la vista de juego enfocada aunque el puntero esté libre.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Mouse | Mové el mouse horizontal y verticalmente. Dejalo quieto. Liberá el puntero con Esc, movelo y volvé a capturarlo. | La cámara responde en ambos ejes y conserva su ángulo al dejar de recibir entrada. Con el puntero libre y **Lock Cursor** activo, mover el mouse deja la cámara quieta. |
| ☐ Gamepad | Incliná el stick derecho a medias y al máximo, luego centrá el stick. Caminá al mismo tiempo con el izquierdo. | El stick derecho gira más lento a media inclinación y se detiene al centrarlo. El stick izquierdo controla el movimiento por separado. |
| ☐ Límites | Mirá hacia arriba y abajo hasta llegar a los topes. Hacé una vuelta horizontal completa. | El giro vertical se detiene en los límites del Inspector. La vuelta horizontal es continua y el encuadre se mantiene derecho. |
| ☐ Dirección de movimiento | En terreno libre, orbitá unos 90° con el personaje quieto. Avanzá con W o flecha arriba y después con el stick izquierdo. | El personaje queda quieto durante la órbita. Al avanzar, toma la nueva dirección de la cámara proyectada sobre el suelo. |
| ☐ Obstáculos | Acercate al muro y girá hasta ponerlo entre el jugador y la cámara. Repetí bajo la viga mirando al jugador desde arriba. Luego despejá el encuadre y orbitá en espacio abierto. | La cámara se acerca antes de atravesar el obstáculo y recupera la distancia suavemente al despejarse. En terreno abierto, girar alrededor de la cápsula no acorta la distancia. |
| ☐ Salto y aire | Saltá en movimiento. Soltá el control de movimiento y orbitá en el aire. Repetí y volvé a dar una dirección de movimiento durante el salto. | En terreno libre, girar la cámara conserva la altura, duración y rumbo del salto mientras no haya entrada de movimiento. Al retomar la entrada, el control aéreo usa el nuevo ángulo. |
| ☐ Escena | Salí de Play Mode y generá otro sandbox. Revisá los archivos del proyecto. | Cada ejecución abre un sandbox nuevo con la cámara orbital. La escena generada y su `.meta` aparecen en `Assets/Scenes`. `SampleScene` y la configuración del proyecto se conservan. |

## Parámetros de Orbit Camera

| Campo | Valor inicial | Efecto |
| --- | --- | --- |
| Mouse Sensitivity | 0,12 °/px | Giro por el desplazamiento del mouse. |
| Gamepad Turn Speed | 160 °/s | Giro a máxima inclinación del stick derecho. |
| Lock Cursor | Activado | Captura el mouse con un clic en Game. |
| Initial Yaw / Initial Pitch | −32° / 32° | Orientación al iniciar Play Mode. |
| Min Pitch / Max Pitch | −20° / 70° | Extremos de inclinación. El valor positivo eleva la cámara. |
| Distance | 11,2 m | Distancia de seguimiento en terreno libre. |
| Focus Height | 1,2 m | Altura del punto de mira respecto al origen del jugador. |
| Follow Sharpness | 12 s⁻¹ | Rapidez de seguimiento del punto de mira. |
| Obstruction Layers | Capas de raycast por defecto de Unity | Capas de colisionadores que pueden acercar la cámara. |
| Collision Radius | 0,25 m | Radio mínimo de la consulta de obstáculos. Se amplía si hace falta cubrir el plano cercano de la cámara. |
| Collision Padding | 0,05 m | Margen adicional frente al obstáculo. |
| Recovery Sharpness | 5 s⁻¹ | Rapidez con la que la cámara recupera distancia. |

El lector reutiliza `Player/Look` del Input System. El mouse aporta un desplazamiento por fotograma y el stick derecho aporta una velocidad angular. Asigná la raíz del jugador en **Target** y su **Locomotion Input** en **Input** al reutilizar el componente. La consulta de obstáculos ignora los colisionadores de esa raíz y sus hijos, además de los triggers. El motor sigue apuntando al `Transform` de la cámara desde **Movement Camera**.
