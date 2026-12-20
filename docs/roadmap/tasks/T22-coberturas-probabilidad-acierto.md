---
id: T22
title: Coberturas y probabilidad de acierto
milestone: M4 Combate
status: Por hacer
priority: Alta
area: Combate
estimate_hours: 6
actual_hours: 0
due_date: 2027-04-11
depends_on: [T21]
github_issue: 22
---
## Objetivo
Incorporar la capa táctica estilo *XCOM*: coberturas direccionales (ninguna, media, alta) y cálculo transparente de probabilidad de acierto (`%`).

## Entregable
- `CoverType` (`None`, `Half`, `Full`) en `HexTile` o props de cobertura colocados en el tablero.
- `HitChanceCalculator` que devuelve el porcentaje final y el desglose (`base`, `rango`, `cobertura`, `bonos`).
- Tests EditMode comprobando que los modificadores y límites (`5%`–`95%`) se respetan.

## Guía paso a paso en Unity
1. Añadir `CoverType` al `TerrainType` o a un componente `CoverProp` en casillas de combate.
2. Crear `HitChanceCalculator.cs` en `Assets/_Project/Combat/Rules/`.
3. Determinar cobertura evaluando la casilla adyacente al objetivo en la dirección desde donde dispara el atacante.
4. Aplicar penalizaciones configurables (ej. media cobertura `-20%`, cobertura alta `-40%`).
5. Mostrar el icono de escudo en casillas con cobertura cuando el jugador mueve o apunta.

## Ejemplo / Referencia
```csharp
public int CalculateHitChance(CombatUnit attacker, CombatUnit target, CoverType cover)
{
    int chance = attacker.BaseAccuracy - GetRangePenalty(attacker, target) - GetCoverPenalty(cover);
    return Mathf.Clamp(chance, 5, 95);
}
```

## Criterio de listo
- [ ] El cálculo usa la misma función tanto para mostrar el `%` en UI como para tirar el dado real al atacar.
- [ ] La cobertura protege desde el ángulo correcto (flanquear reduce o anula el bono).
- [ ] Tests EditMode validan límites y casos de flanqueo.

## Notas
Estimación ajustada de 5h → 6h para incluir flanqueo direccional y pruebas estadísticas.
