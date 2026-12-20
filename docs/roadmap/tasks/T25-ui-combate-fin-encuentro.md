---
id: T25
title: UI de combate y fin del encuentro
milestone: M4 Combate
status: Por hacer
priority: Alta
area: UI
estimate_hours: 4
actual_hours: 0
due_date: 2027-04-25
depends_on: [T24, T39]
github_issue: 25
---
## Objetivo
Mostrar al jugador toda la información clave durante un combate táctico (orden de turnos, vida, habilidades, consumibles y `%` de acierto) y devolver el resultado a la expedición.

## Entregable
- HUD de combate en `SC_Combat`: barra superior de orden de turnos, barra de vida por unidad, botones de acción (`Mover`, `Atacar`, `Habilidades`, `Ítem`, `Esperar`) y tooltip con `%` de acierto al apuntar.
- Panel de `Victoria` / `Derrota` que reporta HP final, bajas y botín a la expedición.

## Guía paso a paso en Unity
1. En el `Canvas` de `SC_Combat`, crear `ActionBarPanel` (abajo), `TurnOrderPanel` (arriba) y `TargetPreviewPanel` (junto al cursor o lateral).
2. Enlazar los botones de acción a `CombatController` y desactivar los que no tengan PA o estén en cooldown.
3. Añadir barra de vida `World Space` (o `SpriteRenderer` escalado) encima de `PF_Combat_Unit`.
4. Al terminar el combate, mostrar panel de resultado y botón `Continuar` que devuelva a `SC_Expedition`.

## Ejemplo / Referencia
```csharp
public void ShowHitPreview(HitBreakdown breakdown)
{
    previewText.text = $"{breakdown.FinalChance}%  (Base {breakdown.Base}% | Cob {breakdown.CoverPenalty}%)";
}
```

## Criterio de listo
- [ ] Un jugador ve claramente de quién es el turno, cuánta vida queda y qué `%` tiene de acertar.
- [ ] Se muestran mensajes flotantes simples de daño, fallo o curación.
- [ ] Terminar el combate devuelve correctamente el resultado y estado de las unidades a la expedición.

## Notas
Mantener la UI minimalista y con alto contraste para facilitar playtests en `M6`.
