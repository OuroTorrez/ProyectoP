---
id: T21
title: Pathfinding A* y rango de movimiento en hex
milestone: M4 Combate
status: Por hacer
priority: Alta
area: Combate
estimate_hours: 4
actual_hours: 0
due_date: 2027-04-04
depends_on: [T20]
github_issue: 21
---
## Objetivo
Permitir que las unidades se muevan de forma válida sobre casillas hexagonales respetando costos de terreno, obstáculos, unidades ocupantes y su rango de movimiento.

## Entregable
- `HexPathfinder` en `ProyectoP.Core` con A* y `GetReachableTiles(start, maxCost)`.
- Resaltado visual de casillas alcanzables al seleccionar la acción `Mover`.
- Tests EditMode de caminos alrededor de obstáculos.

## Guía paso a paso en Unity
1. Crear `HexPathfinder.cs` en `Assets/_Project/Core/Hex/` (reutilizable fuera de combate).
2. Usar `HexCoord.DistanceTo` como heurística de A* y `TerrainType.moveCost` / `walkable` como peso.
3. Ignorar casillas ocupadas por otras unidades (excepto origen).
4. En `CombatController`, al seleccionar `Mover`, pintar en azul claro las casillas devueltas por `GetReachableTiles`.
5. Añadir tests en `Assets/_Project/Tests/EditMode/HexPathfinderTests.cs` verificando rutas con obstáculos y límites de rango.

## Ejemplo / Referencia
```csharp
public List<HexCoord> FindPath(HexGrid grid, HexCoord start, HexCoord goal, Func<HexTile, bool> isPassable)
{
    // A* clásico con heurística start.DistanceTo(goal)
}
```

## Criterio de listo
- [ ] El movimiento nunca atraviesa casillas no transitables ni ocupadas.
- [ ] Las casillas mostradas como rango coinciden exactamente con el límite de costo.
- [ ] Los tests EditMode de A* pasan en verde.

## Notas
Dejar `GetReachableTiles` expuesto para que la IA enemiga (`T24`) también lo use.
