---
id: T12
title: Aldeanos y asignación a edificios
milestone: M2 Base
status: Por hacer
priority: Alta
area: Base
estimate_hours: 5
actual_hours: 0
due_date: 2027-02-07
depends_on: [T11]
github_issue: 12
---
## Objetivo
Implementar la población del asentamiento: aldeanos que llegan de forma programada y se pueden asignar o quitar de edificios para activar o potenciar su producción (pilar *A Dark Room*).

## Entregable
- `Villager` (id, nombre generado, estado: `Libre`, `Trabajando`, `Entrenando`, `EnExpedicion`).
- `VillagerManager` que genera llegadas periódicas y gestiona la asignación a un `BuildingInstance` respetando sus espacios máximos (`maxWorkers`).
- La producción de cada edificio escala según los aldeanos asignados.

## Guía paso a paso en Unity
1. Crear `Villager.cs` y `VillagerManager.cs` en `Assets/_Project/Base/Villagers/`.
2. Añadir campo `maxWorkers` y `workerBonusPerSlot` a `BuildingData.cs`.
3. Añadir `VillagerManager` a `BaseManager` en Hierarchy (`Add Component → VillagerManager`).
4. Conectar `VillagerManager` al evento `OnTick` de `GameClock` para simular llegadas progresivas al inicio de la partida.
5. Verificar en consola/inspector que asignar y quitar aldeanos cambia inmediatamente la producción calculada del edificio.

## Ejemplo / Referencia
```csharp
public float GetWorkerEfficiency(BuildingInstance building)
{
    int assigned = building.AssignedVillagerIds.Count;
    if (building.Data.requiresWorker && assigned == 0) return 0f;
    return 1f + assigned * building.Data.workerBonusPerSlot;
}
```

## Criterio de listo
- [ ] Llegan aldeanos nuevos conforme avanzan los ticks (o al cumplir capacidad de vivienda).
- [ ] No se puede superar `maxWorkers` de un edificio ni asignar un aldeano ya ocupado.
- [ ] Asignar o quitar un aldeano cambia la producción real en el siguiente tick.

## Notas
Los estados `Entrenando` y `EnExpedicion` serán usados directamente por `T37` y `T17`.
