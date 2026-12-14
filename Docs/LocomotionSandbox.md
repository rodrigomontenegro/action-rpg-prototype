# Milestone 01 · Locomoción y sandbox

## Prueba en Unity

El generador actual usa la [cámara orbital del Milestone 02](OrbitCameraSandbox.md). Si ya tenés un sandbox con la cámara fija, generá uno nuevo para probarla.

1. Abrí el proyecto con Unity **6000.6.11f1**. Usa URP 17.6.0 e Input System 1.20.1, ya fijados en el proyecto.
2. Guardá o descartá los cambios pendientes en escenas abiertas. Ejecutá **Tools → Action RPG → Create Locomotion Sandbox**. El comando abre el sandbox como única escena y lo guarda en `Assets/Scenes/LocomotionSandbox.unity`. Cada repetición elige un nombre libre y genera la misma disposición. Unity crea el `.meta` de cada escena generada.
3. Entrá en **Play** y enfocá la vista **Game**. Movete con **WASD**, las **flechas** o el **stick izquierdo**. Saltá con **Espacio** o el **botón este** del mando (B en Xbox, Círculo en PlayStation, según el [mapeo del Milestone 03](GroundAttackSandbox.md)).
4. Probá diagonales con teclado y recorridos con el stick a media y máxima inclinación. Hacia adelante deberías avanzar sobre el suelo en la dirección de la cámara. Soltá el control para sentir el frenado. Observá el marcador frontal al invertir el rumbo.
5. Saltá desde el suelo y cambiá de dirección en el aire. Soltá el movimiento durante otro salto para comprobar la inercia. Mantené el botón de salto al aterrizar para comprobar que hace falta otra pulsación. Probá la rampa, las plataformas, el muro y el salto bajo la viga. Si caés fuera del suelo, salí de **Play** y volvé a entrar.

## Parámetros iniciales del Inspector

Usamos 1 unidad de Unity como 1 metro.

| Componente | Campo | Valor inicial | Efecto |
| --- | --- | --- | --- |
| Character Motor | Max Speed | 6 m/s | Velocidad horizontal con entrada al máximo. |
| Character Motor | Ground Acceleration | 36 m/s² | Cambio de velocidad hacia la entrada en suelo. |
| Character Motor | Ground Braking | 44 m/s² | Pérdida de velocidad en suelo al soltar la entrada. |
| Character Motor | Ground Turn Speed | 720 °/s | Giro máximo en suelo. |
| Character Motor | Ground Contact Speed | 2 m/s | Velocidad hacia abajo para mantener el contacto. |
| Character Motor | Jump Height | 1,65 m | Altura teórica sobre el despegue con espacio libre. |
| Character Motor | Gravity | 24 m/s² | Aceleración hacia abajo. |
| Character Motor | Max Fall Speed | 30 m/s | Límite de velocidad hacia abajo en el aire. |
| Character Motor | Air Acceleration | 15 m/s² | Cambio de velocidad hacia la entrada en el aire. |
| Character Motor | Air Braking | 1,5 m/s² | Pérdida de velocidad en el aire al soltar la entrada. |
| Character Motor | Air Turn Speed | 540 °/s | Giro máximo en el aire. |
| Follow Camera (fija) | Focus Height | 1,2 m | Altura del punto de mira respecto al origen del jugador. |
| Follow Camera (fija) | World Offset | (5, 6, −8) m | Posición de la cámara respecto al punto de mira, en ejes del mundo. |
| Follow Camera (fija) | Follow Sharpness | 10 s⁻¹ | Rapidez del seguimiento exponencial. Con 0, la cámara queda en su posición inicial. |

El `CharacterController` del sandbox tiene altura de 2 m, radio de 0,45 m, centro a 1 m del origen, `Skin Width` de 0,045 m, `Step Offset` de 0,3 m, pendiente máxima de 45° y `Min Move Distance` de 0 m.

## Decisiones

- `Assets/ActionRpg/Runtime/LocomotionInput.cs` clona el mapa `Player` del asset existente por grupo de bindings y activa `Move`, `Jump` y, si están disponibles, `Look`, `Attack`, `LockOn` y `Dodge`. En movimiento gana el vector de mayor magnitud, con prioridad al teclado en empate. Cualquiera de los dos dispositivos puede iniciar el salto. Para reutilizar el lector, asigná `Assets/InputSystem_Actions.inputactions` en **Actions**.
- `CharacterMotor` aplica el movimiento y la gravedad con una llamada a `CharacterController.Move` por actualización. Proyecta la orientación de **Movement Camera** sobre el suelo y conserva la magnitud de la entrada. Si el campo está vacío, usa los ejes del mundo. En el aire permite corregir el rumbo y conserva parte de la velocidad al soltar el control. El salto requiere contacto con el suelo.
- `FollowCamera` sigue **Target** en `LateUpdate`. El motor sólo necesita la referencia a un `Transform` para el movimiento relativo a cámara, así que se puede conectar otra cámara desde el Inspector.
- `Assets/ActionRpg/Editor/LocomotionSandboxMenu.cs` genera primitivas, una luz, el jugador y las referencias de cámara en una escena nueva. Guarda únicamente esa escena y abre el resultado. La configuración de compilación y `SampleScene` quedan intactas.

## Próximos pasos

Ajustar los valores en Play Mode con ambos dispositivos y comprobar el comportamiento de pendientes, escalones y bordes. Evaluar después si una ventana breve para registrar el salto antes de aterrizar o después de dejar un borde mejora la respuesta.
