# Milestone 10 · Reintento del golpe terrestre

Abrí el proyecto en **Unity 6000.6.11f1**. Usá tu sandbox del Milestone 09 o generá uno nuevo con **Tools → Action RPG → Create Locomotion Sandbox**. Probá con **Enter** en teclado y **Cruz/A** en mando. Mirá el número de golpe y **Enlace abierto** en el HUD, y **Current Health** en **Practice Target**.

Usá **Combo Target**, el blanco verde de 8 puntos. En el sandbox generado, podés provocar un fallo mirando hacia −Z desde **X −4,5, Z −2,8**, a unos 3 m del centro del blanco. **Combo Position** está a unos 1,8 m y sirve para acertar.

| Caso | Prueba | Resultado esperado |
| --- | --- | --- |
| ☐ Primer golpe fallido | Atacá desde 3 m y volvé a pulsar cuando aparezca **Enlace abierto**. Repetí acercándote durante el reintento. | El HUD muestra **1/3 → 1/3**. Mientras esté fuera de alcance, el blanco queda en 8. Si el reintento conecta, baja a 7 y el siguiente enlace inicia **2/3**. |
| ☐ Segundo golpe fallido | Acertá **1/3**, enlazá y retrocedé fuera de alcance durante la anticipación de **2/3**. Pulsá otra vez en la ventana. | El fallo deja la vida en 7 y el enlace repite **2/3**. Al conectar ese paso, el siguiente enlace inicia **3/3**. |
| ☐ Remate fallido | Acertá **1/3** y **2/3** y salí de alcance durante la anticipación de **3/3**. Pulsá durante el enlace del remate fallido. | El fallo deja la vida en 6 y el enlace repite **3/3**. Un remate que conecta resta 2 puntos y cierra la cadena. |
| ☐ Vencimiento y botón sostenido | Tras un fallo, dejá pasar toda la recuperación y pulsá otra vez. Repetí sosteniendo el botón desde el primer golpe. | Una pulsación nueva tras la recuperación empieza en **1/3**. Mantener el botón ejecuta un solo golpe. |
| ☐ Combo completo y daño único | Reiniciá Play y acertá los tres golpes consecutivos. Probá también en la marca de los dos blancos originales. | La vida del blanco verde baja **8 → 7 → 6 → 4**. En la marca original, un golpe puede dañar a los dos blancos, una vez a cada uno. |
| ☐ Combo aéreo | Saltá fuera de alcance y enlazá después de un primer golpe aéreo fallido. | El HUD avanza de **Aéreo 1/2** a **Aéreo 2/2**. |

Para probar los fallos intermedios con más margen, fijá el blanco y subí temporalmente **Second Windup** y **Finisher Windup** a **0,60 s** en el Inspector de **Ground Attack**. Restaurá esos valores antes de verificar la cadena con los tiempos iniciales.

El enlace terrestre se guarda con una pulsación dentro de los **0,22 s** posteriores a la resolución del golpe. Si ningún blanco recibió daño, el enlace repite ese paso. La recuperación completa reinicia la cadena.
