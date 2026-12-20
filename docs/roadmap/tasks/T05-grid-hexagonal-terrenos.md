---
id: T05
title: Grid hexagonal y tipos de terreno
milestone: M1 Grid hex
status: Por hacer
priority: Alta
area: Core
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-10
depends_on: [T04]
github_issue: 5
---
## Objetivo
Construir la estructura de datos del mapa hexagonal (`HexGrid`, `HexTile`) y los tipos de terreno configurables desde el Inspector mediante `ScriptableObject`.

## Entregable
- `TerrainType` (`ScriptableObject`) con id, nombre, color/sprite placeholder, costo de movimiento, transitable y modificadores.
- `HexTile` (coord, terreno, edificio/unidad ocupante).
- `HexGrid` que almacena `Dictionary<HexCoord, HexTile>` y genera un mapa de prueba de `10x10` con 3 terrenos.

## Guía paso a paso en Unity
1. Crear `TerrainType.cs` en `Assets/_Project/Core/Hex/` heredando de `ScriptableObject` con `[CreateAssetMenu(menuName = "ProyectoP/Hex/Terrain Type")]`.
2. En `Assets/_Project/Data/Terrains/`: clic derecho → `Create → ProyectoP → Hex → Terrain Type` para crear 3 assets: `SO_Terrain_Pradera`, `SO_Terrain_Bosque`, `SO_Terrain_Ruina`.
3. Asignar colores/sprites distintos a cada uno en el Inspector.
4. Crear `HexTile.cs` y `HexGrid.cs` (clase C# + `HexGridGenerator` `MonoBehaviour` para generar mapas de prueba desde Inspector con `[ContextMenu("Generate Test Grid")]`).
5. Verificar en la escena de prueba que se generan `100` casillas válidas con coordenadas únicas.

## Ejemplo / Referencia
```csharp
[CreateAssetMenu(menuName = "ProyectoP/Hex/Terrain Type")]
public class TerrainType : ScriptableObject
{
    public string id;
    public string displayName;
    public Color placeholderColor = Color.white;
    public Sprite sprite;
    public int moveCost = 1;
    public bool walkable = true;
}
```

## Criterio de listo
- [ ] Existen 3 `TerrainType` como `ScriptableObject` en `Assets/_Project/Data/Terrains/`.
- [ ] `HexGrid` permite consultar `GetTile(coord)`, `GetNeighbors(coord)` y `IsInBounds(coord)`.
- [ ] Se genera un mapa de prueba `10x10` con los 3 terrenos sin errores.

## Notas
Este mismo `HexGrid` se reutilizará en `M2` (base) y `M4` (combate táctico).
