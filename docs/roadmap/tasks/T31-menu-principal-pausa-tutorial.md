---
id: T31
title: Menú principal, pausa y tutorial mínimo
milestone: M6 Vertical slice
status: Por hacer
priority: Alta
area: UI
estimate_hours: 5
actual_hours: 0
due_date: 2027-06-06
depends_on: [T30, T41, T42]
github_issue: 31
---
## Objetivo
Dar el acabado de entrada y acompañamiento mínimo para que una persona nueva pueda empezar a jugar desde `MainMenu.unity` sin explicaciones externas.

## Entregable
- `MainMenu.unity` funcional: `Nueva partida`, `Continuar` (habilitado solo si existe save), `Opciones` (volumen), `Salir`.
- Menú de pausa (`Esc`) con `Reanudar`, `Guardar`, `Volumen` y `Menú principal`.
- 3 pistas contextuales breves (ej. construir primer edificio, asignar un aldeano, enviar primera expedición).

## Guía paso a paso en Unity
1. Abrir `Assets/Scenes/MainMenu.unity` y montar el `Canvas` con los 4 botones principales.
2. En el script `MainMenuUI`, validar `SaveSystem.HasSaveFile()` para activar/desactivar `Continuar`.
3. Crear prefab `PF_UI_PauseMenu` con sliders de volumen conectados a los parámetros expuestos del `AudioMixer` (`T42`).
4. Crear `OnboardingHints.cs` que muestre una única pista discreta a la vez y se descarte al completar la acción real.

## Ejemplo / Referencia
```text
Pista 1: "Construye tu primer edificio para producir recursos."
Pista 2: "Haz clic en el edificio y asigna un aldeano."
Pista 3: "Entrena un peleador y envía una expedición."
```

## Criterio de listo
- [ ] El flujo Menú principal → Partida → Pausa → Guardar/Continuar funciona sin errores.
- [ ] Las 3 pistas aparecen una sola vez en el orden correcto.
- [ ] Los controles de volumen afectan música y SFX en tiempo real.

## Notas
Usar la misma paleta visual y tipografía definida en `T41`.
