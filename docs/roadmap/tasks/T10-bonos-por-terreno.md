---
id: T10
title: Bonos por terreno
milestone: M2 Base
status: Por hacer
priority: Media
area: Base
estimate_hours: 3
actual_hours: 0
due_date: 2027-01-31
depends_on: [T09]
github_issue: 10
---
## Objetivo
Hacer que la ubicación importe en el grid hexagonal: el mismo edificio debe rendir distinto según el tipo de terreno donde se construya (pilar *Civilization VI* del GDD).

## Entregable
- Lista de `TerrainBonus` (terreno + multiplicador) dentro de `BuildingData`.
- Método `CalculateProduction(BuildingInstance)` que devuelve la producción final con desglose (base + bono de terreno).

## Guía paso a paso en Unity
1. Añadir el struct serializable `TerrainBonus` (`TerrainType terrain; float multiplier = 1f;`) en `BuildingData.cs`.
2. Editar en el Inspector los 3 edificios creados en `T09` (ej. `Aserradero` rinde `1.5x` en `SO_Terrain_Bosque` y `0.8x` en `SO_Terrain_Ruina`).
3. Al hacer hover en modo construcción (`BuildingPlacer`), mostrar en pantalla el multiplicador proyectado de la casilla bajo el ratón.

## Ejemplo / Referencia
```csharp
public float GetTerrainMultiplier(TerrainType terrain)
{
    foreach (var b in terrainBonuses)
        if (b.terrain == terrain) return b.multiplier;
    return 1f;
}
```

## Criterio de listo
- [ ] Cada edificio permite configurar multiplicadores por terreno en el Inspector.
- [ ] Dos edificios iguales en distintos terrenos producen valores distintos.
- [ ] El cálculo expone el desglose para mostrarlo en la UI de `T13`.

## Notas
En `T34` se sumará el bono de adyacencia sobre este mismo método de cálculo.
