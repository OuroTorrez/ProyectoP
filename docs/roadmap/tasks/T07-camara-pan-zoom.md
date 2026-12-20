---
id: T07
title: Cámara con pan y zoom
milestone: M1 Grid hex
status: Por hacer
priority: Media
area: Core
estimate_hours: 3
actual_hours: 0
due_date: 2027-01-17
depends_on: [T06]
github_issue: 7
---
## Objetivo
Permitir explorar cómodamente todo el mapa hexagonal con desplazamiento (pan) y acercamiento (zoom) limitados al área válida del grid.

## Entregable
Script `CameraController2D` configurable desde el Inspector con límites derivados del tamaño del mapa, velocidad de pan y rango de `orthographicSize`.

## Guía paso a paso en Unity
1. Seleccionar `Main Camera` en Hierarchy.
2. Verificar en Inspector que **Projection** sea `Orthographic`.
3. En **Inspector → Add Component**: añadir `CameraController2D`.
4. Configurar campos serializados en el Inspector:
   - `panSpeed` (ej. `12`)
   - `zoomSpeed` (ej. `5`)
   - `minZoom` (`3`) y `maxZoom` (`10`)
   - `boundsMin` / `boundsMax` (o asignar referencia al `HexGridGenerator` para calcularlos automáticamente).
5. Soportar WASD/flechas y arrastre con botón medio/derecho del ratón, más rueda del ratón para zoom.

## Ejemplo / Referencia
```csharp
Vector3 pos = transform.position;
pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);
transform.position = pos;
```

## Criterio de listo
- [ ] El usuario puede hacer pan y zoom suavemente en Play Mode.
- [ ] La cámara no puede salirse de los límites del mapa ni invertir `orthographicSize`.
- [ ] Hacer clic en UI (cuando exista) no arrastra la cámara por accidente.

## Notas
Dejar listo un método público `FocusOn(Vector3 worldPos)` para enfocar unidades en `M4 Combate`.
