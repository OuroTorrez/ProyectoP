---
id: T09
title: Datos de edificios y colocación en casillas
milestone: M2 Base
status: Por hacer
priority: Alta
area: Base
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-24
depends_on: [T06, T08]
github_issue: 9
---
## Objetivo
Permitir definir edificios desde datos (`ScriptableObject`) y colocarlos sobre casillas válidas del grid hexagonal descontando sus costos.

## Entregable
- `BuildingData` (`ScriptableObject`): id, nombre, categoría (`Produccion`, `Entrenamiento`, `Equipo`, `Investigacion`), prefab, costos, terrenos permitidos y producción base.
- `BuildingPlacer` que valida terreno/ocupación/recursos y coloca la instancia en la casilla seleccionada.

## Guía paso a paso en Unity
1. Crear `BuildingData.cs` en `Assets/_Project/Base/Buildings/` con `[CreateAssetMenu(menuName = "ProyectoP/Base/Building Data")]`.
2. Crear 3 edificios placeholder en `Assets/_Project/Data/Buildings/` (ej. `SO_Building_Cabaña`, `SO_Building_Aserradero`, `SO_Building_Huerto`).
3. Crear un prefab base `PF_Building_Placeholder` con `SpriteRenderer` y asignarlo a cada `BuildingData`.
4. Crear GameObject `BaseManager` en la escena de base; en **Inspector → Add Component**: añadir `BuildingPlacer`.
5. Conectar `BuildingPlacer` al evento `OnTileSelected` de `HexSelector` (`T06`) y al `ResourceStore` (`T08`).

## Ejemplo / Referencia
```csharp
public bool CanPlace(BuildingData data, HexTile tile)
{
    if (tile == null || tile.HasBuilding) return false;
    if (!data.IsTerrainAllowed(tile.Terrain)) return false;
    return _resourceStore.CanAfford(data.buildCosts);
}
```

## Criterio de listo
- [ ] Existen 3 `BuildingData` placeholder configurables desde el Inspector.
- [ ] No se puede construir sobre casillas ocupadas, inválidas o sin recursos suficientes.
- [ ] Construir instancia el prefab en la casilla correcta y descuenta el costo en el HUD.

## Notas
Dejar el campo `BuildingCategory` listo para `T34` (adyacencia por tipo) y `T35` (equipo/consumibles).
