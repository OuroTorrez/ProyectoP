---
id: T24
title: IA enemiga básica
milestone: M4 Combate
status: Por hacer
priority: Alta
area: Combate
estimate_hours: 7
actual_hours: 0
due_date: 2027-04-18
depends_on: [T22]
github_issue: 24
---
## Objetivo
Implementar una IA táctica legible y retadora para los enemigos (criaturas de la ruina y grupos hostiles): acercarse al objetivo, buscar cobertura y atacar con la mejor probabilidad.

## Entregable
- `EnemyAIController` que evalúa las casillas alcanzables y puntúa cobertura + distancia + probabilidad de acierto.
- Breve pausa/corutina entre acciones para que el jugador alcance a ver qué hace el enemigo.

## Guía paso a paso en Unity
1. Crear `EnemyAIController.cs` en `Assets/_Project/Combat/AI/`.
2. En el turno de una unidad `Enemy`, obtener `reachable = pathfinder.GetReachableTiles(...)`.
3. Puntuar cada casilla candidata según: cobertura respecto a aliados, rango óptimo de ataque y daño esperado (`hitChance * dmg`).
4. Mover a la mejor casilla con una pequeña pausa (`WaitForSeconds(0.4f)`), luego ejecutar ataque o `Wait`.
5. Asegurar que la IA nunca congele el `TurnManager` aunque no tenga línea de visión o esté rodeada.

## Ejemplo / Referencia
```csharp
float ScoreTile(HexCoord tile, CombatUnit self, CombatUnit target)
{
    float coverScore = GetCoverValue(tile, target) * 20f;
    float hitScore = hitCalculator.Calculate(self, tile, target) * 0.5f;
    return coverScore + hitScore;
}
```

## Criterio de listo
- [ ] Los enemigos se mueven usando cobertura y atacan objetivos viables.
- [ ] Ningún caso extremo (sin ruta, sin enemigos visibles) bloquea el turno.
- [ ] El ritmo visual de las acciones enemigas es fácil de seguir.

## Notas
Estimación ajustada de 5h → 7h por afinado de heurística y pruebas de casos límite.
