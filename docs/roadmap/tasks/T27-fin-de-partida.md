---
id: T27
title: Fin de partida (victoria y derrota)
milestone: M5 Bucle cerrado
status: Por hacer
priority: Alta
area: Core
estimate_hours: 3
actual_hours: 0
due_date: 2027-05-09
depends_on: [T26]
github_issue: 27
---
## Objetivo
Cerrar las condiciones de fin de partida: derrota cuando la amenaza de la ruina llega a su cénit y victoria cuando se supera la expedición/jefe de la ruina.

## Entregable
- Pantalla de `Derrota` y pantalla de `Victoria` con resumen mínimo (días/ticks sobrevividos, expediciones, bajas).
- Botones `Reintentar` (limpia estado y empieza nueva partida) y `Volver al menú`.

## Guía paso a paso en Unity
1. Crear prefab `PF_UI_GameOverModal` con variante para `Victoria` y `Derrota`.
2. Suscribir un `GameStateController` al evento `ThreatSystem.OnThreatMaxed` (derrota) y al evento de victoria contra el jefe final de la ruina.
3. Congelar `GameClock` al abrir la pantalla de fin de partida.
4. Asegurar que `Reintentar` reinicie `ResourceStore`, `HexGrid`, `ThreatSystem`, `FactionRelationSystem` y `SaveData`.

## Ejemplo / Referencia
```csharp
public void TriggerEndGame(bool victory, EndGameSummary summary)
{
    gameClock.SetPaused(true);
    endGameModal.Show(victory, summary);
}
```

## Criterio de listo
- [ ] Llenar la barra de amenaza abre la pantalla de derrota.
- [ ] Vencer al jefe objetivo abre la pantalla de victoria.
- [ ] `Reintentar` inicia una partida limpia sin datos residuales de la anterior.

## Notas
Para el Acto 1 (`M6`), puede considerarse "victoria de vertical slice" vencer al primer jefe de la ruina.
