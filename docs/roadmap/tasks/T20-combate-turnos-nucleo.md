---
id: T20
title: Combate por turnos núcleo
milestone: M4 Combate
status: Por hacer
priority: Alta
area: Combate
estimate_hours: 8
actual_hours: 0
due_date: 2027-04-04
depends_on: [T05, D04]
github_issue: 20
---
## Objetivo
Implementar el núcleo del combate táctico por turnos sobre el `HexGrid` reutilizado de `M1`: orden de turnos, acciones de mover/atacar/esperar y resolución de muerte (pilar *XCOM*).

## Entregable
- Escena de prueba `SC_Combat` con `HexGrid` reutilizado.
- `CombatUnit` (HP, puntos de acción, equipo aliado/enemigo, posición `HexCoord`).
- `TurnManager` que alterna turnos entre unidades y detecta victoria/derrota en un 2v2.

## Guía paso a paso en Unity
1. Crear escena `SC_Combat` en `Assets/_Project/Scenes/` y añadirla a `Scenes in Build`.
2. Reutilizar el `HexGridGenerator` (`T05`) y `HexTileView` (`T06`) para generar un tablero táctico pequeño (ej. `8x8`).
3. Crear prefab `PF_Combat_Unit` con `SpriteRenderer`, indicador de equipo (color/aro) y componente `CombatUnit`.
4. Crear GameObject `CombatController` y añadir `TurnManager.cs`.
5. Implementar máquina de estados simple por turno: `SelectUnit → SelectAction → SelectTarget → Execute → NextTurn`.

## Ejemplo / Referencia
```csharp
public enum CombatActionType { Move, Attack, Ability, UseItem, Wait }
public enum CombatTeam { Player, Enemy }
```

## Criterio de listo
- [ ] Un encuentro 2v2 se puede jugar hasta victoria o derrota sin bloqueos.
- [ ] Las unidades muertas se retiran del orden de turnos y liberan su casilla.
- [ ] El turno avanza automáticamente al agotar puntos de acción o al pulsar `Esperar`.

## Notas
Estimación ajustada de 5h → 8h por máquina de estados, integración con `HexGrid` y manejo de muertes/turnos.
