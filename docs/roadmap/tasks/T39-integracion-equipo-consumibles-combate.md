---
id: T39
title: Integración de equipo y consumibles en combate
milestone: M4 Combate
status: Por hacer
priority: Media
area: Combate
estimate_hours: 4
actual_hours: 0
due_date: 2027-04-18
depends_on: [T20, T22, T35]
github_issue: 39
---
## Objetivo
Conectar el equipo crafteado en la base (`T35`) y llevado a la expedición (`T17`) con las estadísticas y acciones reales del combate táctico.

## Entregable
- Aplicación de bonos de arma (daño/rango/precisión) y armadura (HP/defensa) al instanciar cada `CombatUnit`.
- Acción `Usar consumible` en el turno de combate (ej. vendaje que cura HP y se descuenta del inventario de la unidad).

## Guía paso a paso en Unity
1. En `CombatUnit.InitializeFromFighter(FighterInstance fighter)`, leer `weaponData` y `armorData` desde el `ContentDatabase`.
2. Sumar bonos de daño/precisión/rango al ataque y defensa/HP máximo a la unidad.
3. Añadir la acción `UseItem` en `TurnManager` para seleccionar un consumible equipado (ej. `SO_Item_Vendaje`) y aplicarlo sobre sí mismo o un aliado adyacente.
4. Consumir 1 unidad del ítem al usarlo; persistir el estado restante al finalizar el combate.

## Ejemplo / Referencia
```csharp
int finalDamage = Mathf.Max(1, baseDamage + weaponBonus - targetArmorReduction);
```

## Criterio de listo
- [ ] Equipar un arma o armadura distinta cambia realmente el daño/resistencia en combate.
- [ ] Usar un consumible en combate aplica su efecto y se descuenta del inventario.
- [ ] Los consumibles gastados no reaparecen al volver a la base.

## Notas
Nueva tarea agregada para cerrar la retroalimentación Base ↔ Expedición ↔ Combate descrita en el GDD (págs. 6, 9, 11).
