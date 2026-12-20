---
id: T38
title: Peleadores especiales
milestone: M3 Expedición
status: Por hacer
priority: Media
area: Expedición
estimate_hours: 4
actual_hours: 0
due_date: 2027-03-14
depends_on: [T37, D04]
github_issue: 38
---
## Objetivo
Soporte de datos y reclutamiento para los peleadores especiales descritos en el GDD (pág. 12): personajes con rasgos únicos, relevancia narrativa y gran impacto si se pierden.

## Entregable
- `SpecialFighterData` (`ScriptableObject`) con id único, nombre, retrato, clase, rasgo único, descripción breve y condición de desbloqueo.
- Método `Roster.UnlockSpecialFighter(id)` usable desde eventos (`T18`) o hitos de progreso.

## Guía paso a paso en Unity
1. Crear `SpecialFighterData.cs` en `Assets/_Project/Expedition/Roster/` con `[CreateAssetMenu(menuName = "ProyectoP/Roster/Special Fighter")]`.
2. Crear al menos 1 peleador especial de prueba en `Assets/_Project/Data/Roster/` (ej. `SO_Special_ExploradorViejo`).
3. En `FighterRoster`, validar que un peleador especial no se duplique si ya fue desbloqueado (ni regrese si murió en expedición).
4. Diferenciar visualmente en la UI a los peleadores especiales con un borde/etiqueta `Especial`.

## Ejemplo / Referencia
```csharp
[CreateAssetMenu(menuName = "ProyectoP/Roster/Special Fighter")]
public class SpecialFighterData : ScriptableObject
{
    public string id;
    public string displayName;
    public string uniqueTraitName;
    [TextArea] public string loreNote;
    public int bonusMaxHp;
    public int bonusAccuracy;
}
```

## Criterio de listo
- [ ] Existe al menos 1 `SpecialFighterData` configurable desde el Inspector.
- [ ] Un evento o comando de prueba puede reclutarlo en el roster.
- [ ] Su bandera `isSpecial` y su rasgo único se muestran en la selección de equipo (`T17`).

## Notas
Nueva tarea agregada para cubrir el GDD.
