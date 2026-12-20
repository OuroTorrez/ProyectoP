---
id: T19
title: Resolución de expedición, botín y bajas
milestone: M3 Expedición
status: Por hacer
priority: Alta
area: Expedición
estimate_hours: 4
actual_hours: 0
due_date: 2027-03-28
depends_on: [T17, T18]
github_issue: 19
---
## Objetivo
Cerrar el ciclo de la expedición: resumir botín, experiencia, bajas y equipo perdido, y devolver los sobrevivientes (y recursos obtenidos) a la base (GDD págs. 9, 11).

## Entregable
- `ExpeditionResult` (`Victoria`, `Abortada`, `Derrota`, botín acumulado, XP, lista de bajas, ítemes perdidos).
- Pantalla `ExpeditionSummaryUI` con botón `Volver a la base`.
- Lógica de transferencia al `ResourceStore`, `InventoryStore` y `FighterRoster`.

## Guía paso a paso en Unity
1. Crear `ExpeditionResult.cs` en `Assets/_Project/Expedition/`.
2. Llevar un acumulador de botín (`pendingLoot`) durante la expedición para que solo se entregue si el jugador termina o aborta con sobrevivientes.
3. En caso de `Derrota` (todos muertos), marcar a los peleadores como muertos y perder tanto el equipo equipado como el botín no asegurado.
4. Crear prefab/panel `ExpeditionSummaryUI` mostrando claramente: recursos obtenidos, peleadores sobrevivientes y bajas (con su equipo perdido).
5. Al confirmar, aplicar cambios al estado persistente de la base y volver a la escena de base.

## Ejemplo / Referencia
```csharp
if (result.Status == ExpeditionStatus.Defeat)
{
    result.PendingLoot.Clear();
    MarkPartyDeadAndLoseGear(party);
}
else
{
    ApplyLootAndReturnSurvivors(result, party);
}
```

## Criterio de listo
- [ ] Al completar o abortar una expedición, el botín llega a la base y los sobrevivientes quedan disponibles.
- [ ] Al fracasar, los peleadores caídos y su equipo se pierden de forma permanente.
- [ ] La pantalla de resumen muestra claramente lo ganado y lo perdido.

## Notas
En `T26` se conectará el resultado (`Victoria` / `Derrota`) con la barra de amenaza global.
