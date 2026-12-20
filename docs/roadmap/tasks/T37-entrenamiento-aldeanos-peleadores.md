---
id: T37
title: Entrenamiento de aldeanos a peleadores comunes
milestone: M3 Expedición
status: Por hacer
priority: Alta
area: Expedición
estimate_hours: 5
actual_hours: 0
due_date: 2027-03-14
depends_on: [T12, D04]
github_issue: 37
---
## Objetivo
Implementar el flujo del GDD (págs. 11–12): los peleadores comunes salen de aldeanos que se entrenan lentamente en edificios de combate, conservando nombre generado, rasgos menores e inversión visible.

## Entregable
- `FighterData` (instancia serializable con `id`, `name`, `classId`, `level`, `xp`, `minorTrait`, `isSpecial`, `hp`, `equippedWeaponId`, `equippedArmorId`, `consumables`).
- Cola de entrenamiento vinculada a un edificio de categoría `Entrenamiento` y a `GameClock.OnTick`.
- Lista de nombres y rasgos menores generados al completar el entrenamiento.

## Guía paso a paso en Unity
1. Crear `FighterInstance.cs` y `TrainingManager.cs` en `Assets/_Project/Expedition/Roster/`.
2. Crear un `ScriptableObject` `NamePoolData` con una lista simple de nombres y rasgos menores (ej. `Valiente`, `Cauteloso`, `Tenso`).
3. Añadir un edificio de categoría `Entrenamiento` (ej. `SO_Building_Barracon`) en `Assets/_Project/Data/Buildings/`.
4. En `TrainingManager`: al iniciar entrenamiento de un aldeano `Libre`, cambiar su estado a `Entrenando` y descontar tiempo/recursos por tick.
5. Al llegar al 100%, removerlo del pool de aldeanos trabajadores y registrarlo en `FighterRoster` con inversión visible (`tiempo entrenado`, `nivel 1`).

## Ejemplo / Referencia
```csharp
public void CompleteTraining(TrainingJob job)
{
    var fighter = FighterFactory.CreateCommon(job.Villager, job.TargetClass, namePool);
    _roster.Add(fighter);
    OnFighterTrained?.Invoke(fighter);
}
```

## Criterio de listo
- [ ] Un aldeano libre puede ser enviado a entrenar en un edificio de combate.
- [ ] El entrenamiento avanza lentamente con `GameClock` y respeta la pausa.
- [ ] Al terminar, aparece un peleador común con nombre, clase, rasgo menor y estadísticas en el roster.

## Notas
Nueva tarea agregada para cubrir el GDD. Hace que perder un peleador en una expedición realmente duela por el tiempo y recursos invertidos.
