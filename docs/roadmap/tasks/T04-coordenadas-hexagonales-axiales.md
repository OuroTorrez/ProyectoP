---
id: T04
title: Coordenadas hexagonales axiales
milestone: M1 Grid hex
status: Por hacer
priority: Alta
area: Core
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-10
depends_on: [T02]
github_issue: 4
---
## Objetivo
Implementar la matemática base de coordenadas hexagonales axiales `(q, r)` reutilizable tanto en el mapa de la base como en el mapa táctico de combate.

## Entregable
- Struct inmutable `HexCoord` en `ProyectoP.Core` con vecinos (6 direcciones), distancia, suma/resta, igualdad y conversión a posición de mundo isométrico 2D.
- Tests EditMode cubriendo vecinos, distancia y conversión ida/vuelta.

## Guía paso a paso en Unity
1. En `Assets/_Project/Core/Hex/`: clic derecho → `Create → Scripting → MonoBehaviour Script` (o archivo C# puro) llamado `HexCoord.cs` (namespace `ProyectoP.Core.Hex`).
2. Implementar `public readonly struct HexCoord : IEquatable<HexCoord>` con `Q` y `R`.
3. Añadir `HexMetrics.cs` con el tamaño del hexágono y la relación isométrica 2D (escala vertical, p. ej. `0.5f` o `0.577f` según tu perspectiva visual).
4. En `Assets/_Project/Tests/EditMode/`: crear `HexCoordTests.cs` con tests NUnit (`[Test]`).
5. Abrir `Window → General → Test Runner → EditMode` y pulsar **Run All**.

## Ejemplo / Referencia
```csharp
public static readonly HexCoord[] Directions =
{
    new(1, 0), new(1, -1), new(0, -1),
    new(-1, 0), new(-1, 1), new(0, 1)
};

public int DistanceTo(HexCoord other)
{
    int dq = Q - other.Q;
    int dr = R - other.R;
    return (Mathf.Abs(dq) + Mathf.Abs(dq + dr) + Mathf.Abs(dr)) / 2;
}
```

## Criterio de listo
- [ ] `HexCoord` soporta igualdad, `GetHashCode`, 6 vecinos y distancia.
- [ ] Conversión `AxialToWorld` ↔ `WorldToAxial` coherente en perspectiva isométrica 2D.
- [ ] Todos los tests EditMode en `HexCoordTests` pasan en verde.

## Notas
Mantener `HexCoord` libre de `MonoBehaviour` para que sea rápido de probar y fácil de serializar.
