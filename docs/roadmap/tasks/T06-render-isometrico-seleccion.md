---
id: T06
title: Render isométrico placeholder y selección
milestone: M1 Grid hex
status: Por hacer
priority: Alta
area: Core
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-17
depends_on: [T05]
github_issue: 6
---
## Objetivo
Visualizar el grid hexagonal en perspectiva isométrica 2D con orden de dibujo correcto y permitir resaltar (hover) y seleccionar (clic) casillas con el mouse.

## Entregable
- Prefab `PF_Grid_HexTile` con `SpriteRenderer` y `PolygonCollider2D` (o selección matemática por `WorldToAxial`).
- `HexTileView` que muestra el color/sprite del `TerrainType` y un resaltado visual.
- `HexSelector` que detecta hover y clic e imprime/emite la coordenada `(q, r)` seleccionada.

## Guía paso a paso en Unity
1. Crear un sprite hexagonal isométrico placeholder (o importar uno simple PNG en `Assets/_Project/Art/Placeholders/`).
2. Crear un GameObject vacío `PF_Grid_HexTile` en Hierarchy:
   - En **Inspector → Add Component**: añadir `SpriteRenderer`.
   - Añadir componente `HexTileView` (script propio).
   - Opcional: `Add Component → PolygonCollider2D` (solo si usas raycast 2D en lugar de conversión matemática `WorldToAxial`).
   - Arrastrar a `Assets/_Project/Prefabs/Grid/` para guardarlo como prefab.
3. En `HexTileView`: ajustar `sortingOrder` según `-worldPos.y * 100` para evitar solapamientos visuales en isométrico.
4. Crear GameObject `HexSelector` en la escena, añadir script `HexSelector.cs` que lea la posición del ratón vía `Camera.main.ScreenToWorldPoint(...)`.
5. Probar en Play Mode moviendo el ratón y haciendo clic en distintas casillas.

## Ejemplo / Referencia
```csharp
// Orden isométrico típico para evitar que tiles traseros tapen delanteros
spriteRenderer.sortingOrder = Mathf.RoundToInt(-transform.position.y * 100f);
```

## Criterio de listo
- [ ] El mapa `10x10` se ve en isométrico 2D sin tiles mal ordenados.
- [ ] Al pasar el mouse, la casilla se resalta visualmente.
- [ ] Al hacer clic, se dispara evento `OnTileSelected(HexCoord)` y se muestra `(q, r)` en Console o texto de depuración.

## Notas
Usar `WorldToAxial` suele ser más preciso y ligero que muchos `PolygonCollider2D` cuando crezca el mapa.
