---
id: T34
title: Regla base de adyacencia de edificios
milestone: M2 Base
status: Por hacer
priority: Media
area: Base
estimate_hours: 4
actual_hours: 0
due_date: 2027-02-14
depends_on: [T10, T13]
github_issue: 34
---
## Objetivo
Incorporar la regla base de adyacencia descrita en el GDD (págs. 7–8, inspiración *Civilization VI*): agrupar edificios del mismo tipo/categoría en casillas vecinas otorga un bono de producción.

## Entregable
- Campos `adjacencyBonusPerNeighbor` y `maxAdjacencyBonus` en `BuildingData`.
- `AdjacencyCalculator` que inspecciona los 6 vecinos hexagonales usando `HexCoord.Directions`.
- Indicador visual del bono proyectado al colocar y en el panel de edificio (`T13`).

## Guía paso a paso en Unity
1. En `BuildingData.cs`: añadir `float adjacencyBonusPerNeighbor = 0.15f;` y `float maxAdjacencyBonus = 0.6f;`.
2. Crear `AdjacencyCalculator.cs` en `Assets/_Project/Base/Buildings/`.
3. Consultar `HexGrid.GetNeighbors(tile.Coord)` y contar cuántos vecinos tienen un edificio de la misma `BuildingCategory` (o `id`).
4. Multiplicar ese conteo por `adjacencyBonusPerNeighbor`, limitado por `maxAdjacencyBonus`.
5. Sumar este bono al cálculo de `ProductionSystem` y mostrar `+X% adyacencia` en la vista previa de `BuildingPlacer` y en el `BuildingInspectorPanel`.

## Ejemplo / Referencia
```csharp
public float GetAdjacencyMultiplier(HexGrid grid, HexCoord coord, BuildingData data)
{
    int matches = 0;
    foreach (var neighbor in grid.GetNeighbors(coord))
        if (neighbor.Building != null && neighbor.Building.Data.category == data.category)
            matches++;
    return 1f + Mathf.Min(matches * data.adjacencyBonusPerNeighbor, data.maxAdjacencyBonus);
}
```

## Criterio de listo
- [ ] Dos o más edificios del mismo tipo juntos aumentan su producción respecto a estar aislados.
- [ ] Construir o demoler un vecino recalcula automáticamente el bono del edificio afectado.
- [ ] El panel de edificio muestra claramente el bono por adyacencia.

## Notas
Nueva tarea agregada para cubrir el GDD. Los bonos cruzados complejos entre distintos tipos quedan aparcados en `D08` para fase 2.
