# Milestone 09 · Combo aéreo básico

## Preparación

Abrí el proyecto en **Unity 6000.6.11f1**. Generá una escena nueva desde **Tools → Action RPG → Create Locomotion Sandbox**. En **Game**, buscá el blanco naranja **Air Combo Target** en el grupo **Practice Targets**. Parate sobre **Air Combo Position** y mirá al blanco. El componente **Practice Target** muestra **Current Health** en el Inspector y arranca en 8.

Saltá con **Espacio** o **Círculo/B**. Atacá con **Enter**, clic izquierdo o **Cruz/A**. Si usás mouse, hacé clic primero para capturar el puntero. Pulsá ataque poco después de despegar y volvé a pulsar cuando el HUD muestre **Aéreo 1/2 · Enlace abierto**. Para fijar el blanco, usá **Q** o **R1/RB**.

## Checklist de aceptación

| Caso | Acción | Resultado esperado |
| --- | --- | --- |
| ☐ Alcance vertical | Desde la marca, atacá en suelo, esperá que termine la recuperación y repetí durante un salto. | El golpe de suelo deja al blanco en 8. El primer golpe aéreo, a la altura adecuada, le resta 1. |
| ☐ Cadena y límite | Reiniciá Play para recuperar vida. Hacé los dos golpes aéreos con teclado y mando. Repetí manteniendo el botón desde el primer golpe. Para probar el límite con más tiempo en el aire, iniciá la cadena al salir de una plataforma elevada. | La secuencia completa muestra **Aéreo 1/2 → 2/2** y la vida baja **8 → 7 → 6**. Mantener el botón produce un solo golpe. Los dos golpes agotan la cadena hasta el siguiente contacto con el suelo. |
| ☐ Dirección y control | Probá en cámara libre y con el blanco fijado. Cambiá de dirección entre los dos golpes y compará la trayectoria con un salto normal. | Cada golpe toma el rumbo al iniciarse. La gravedad y el control aéreo siguen activos. |
| ☐ Aterrizaje antes del golpe | Iniciá el ataque cuando estés por tocar el suelo, de modo que la anticipación todavía esté activa al aterrizar. Repetí preparando **Aéreo 2/2** cerca del suelo. Si necesitás más margen, subí temporalmente **Air Link Delay** a 0,18 s y **Air Second Windup** a 0,35 s. | Al tocar el suelo se borra el golpe o enlace pendiente. Una pulsación nueva después de aterrizar inicia **Golpe 1/3**. |
| ☐ Interrupción por daño | En **Practice Encounter**, quedate sobre el aviso enemigo. Saltá y prepará un enlace durante el descenso, antes del impacto. Para aislar la prueba, podés subir **Encounter Enemy → Height** a 2 m y **Ground Attack → Air Link Delay** a 0,18 s temporalmente. | Al recibir daño aparece **Aturdido**, se borra la cadena aérea y la caída continúa. Otra pulsación durante esa misma caída no inicia otra cadena si ya la habías comenzado. |
| ☐ Regresión | Volvé a los valores iniciales. Probá el combo en el **Combo Target** verde y un remate terrestre a tiempo contra el aviso del enemigo. Volvé a entrar en Play. | El blanco de suelo pasa **8 → 7 → 6 → 4** y el remate terrestre interrumpe el ataque anunciado. Los blancos recuperan su vida al reiniciar Play. |

Antes de abrir el PR, completá los dos golpes aéreos con teclado y mando. Confirmá que un golpe pendiente se descarta al aterrizar y que recibir daño corta el enlace antes de iniciar el segundo golpe.

## Valores iniciales

| Golpe | Anticipación | Recuperación desde el impacto | Daño |
| --- | --- | --- | --- |
| Aéreo 1 | 0,12 s | 0,25 s | 1 |
| Aéreo 2 | 0,16 s | 0,30 s | 1 |

**Air Link Window** abre el enlace durante 0,20 s desde el primer impacto. Si pulsás temprano, **Air Link Delay** guarda el enlace hasta 0,08 s después del impacto. La ventana se abre también si el primer golpe falla. Cada golpe usa el volumen de **Ground Attack** a la altura actual del jugador y aplica daño una sola vez por blanco.
