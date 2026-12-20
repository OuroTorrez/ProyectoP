---
id: T26
title: Barra de amenaza (cuenta regresiva)
milestone: M5 Bucle cerrado
status: Por hacer
priority: Alta
area: Core
estimate_hours: 4
actual_hours: 0
due_date: 2027-05-02
depends_on: [T19, D05]
github_issue: 26
---
## Objetivo
Implementar la presión global del juego descrita en el GDD (pág. 10): una amenaza ligada a la ruina que avanza con el tiempo, retrocede con expediciones exitosas y se acelera con las fallidas.

## Entregable
- `ThreatSystem` en `ProyectoP.Core` (`0` a `100`, umbrales de alerta y eventos `OnThreatChanged`, `OnThreatMaxed`).
- Barra visual en el HUD principal de la base y en la pantalla de expedición.

## Guía paso a paso en Unity
1. Crear `ThreatSystem.cs` en `Assets/_Project/Core/Threat/`.
2. Suscribir `ThreatSystem` a `GameClock.OnTick` usando la tasa definida en `D05`.
3. Añadir métodos `ModifyThreat(float delta, string reason)` y `Clamp(0, maxThreat)`.
4. Conectar `ExpeditionResult` (`T19`): victoria reduce la amenaza (ej. `-10`), derrota la acelera (ej. `+15`).
5. Colocar un `Slider` o barra de progreso en el HUD superior con cambio de color en umbrales (`50%`, `80%`).

## Ejemplo / Referencia
```csharp
public void ApplyExpeditionOutcome(ExpeditionStatus status)
{
    if (status == ExpeditionStatus.Victory) ModifyThreat(-victoryReduction, "Expedición exitosa");
    else if (status == ExpeditionStatus.Defeat) ModifyThreat(+defeatPenalty, "Expedición fallida");
}
```

## Criterio de listo
- [ ] La amenaza sube lentamente con los ticks del juego (y se detiene en pausa).
- [ ] Las expediciones exitosas la frenan o reducen; las fallidas la aceleran.
- [ ] Al llegar al 100%, dispara `OnThreatMaxed` hacia `T27`.

## Notas
Persistir el valor de la amenaza dentro de `SaveData` (`T14`).
