---
id: T40
title: Sistema de facciones y relación oculta
milestone: M5 Bucle cerrado
status: Por hacer
priority: Media
area: Narrativa
estimate_hours: 5
actual_hours: 0
due_date: 2027-05-09
depends_on: [T18, D07]
github_issue: 40
---
## Objetivo
Implementar el sistema de grupos/asentamientos del GDD (pág. 12): cada facción mantiene una relación oculta (`Hostil`, `Neutral`, `Favorable`) que cambia con decisiones y expediciones y activa eventos al cruzar umbrales.

## Entregable
- `FactionData` (`ScriptableObject`) con id, nombre, relación inicial y umbrales (`hostileThreshold`, `favorableThreshold`).
- `FactionRelationSystem` que registra valores ocultos y dispara `OnThresholdCrossed(FactionData, RelationTier)`.
- Conexión con `EventOutcome.factionDelta` (`T18`) y combates contra grupos humanos.

## Guía paso a paso en Unity
1. Crear `FactionData.cs` y `FactionRelationSystem.cs` en `Assets/_Project/Narrative/Factions/`.
2. En `Assets/_Project/Data/Factions/`: crear al menos 2 facciones según `D07`.
3. Definir enum `RelationTier { Hostile, Neutral, Favorable }` y no exponer el número exacto en la UI (solo pistas narrativas o comentarios en eventos, respetando el tono misterioso del GDD).
4. En `SaveData`, añadir lista de relaciones por `factionId` para que persistan entre sesiones.

## Ejemplo / Referencia
```csharp
public RelationTier GetTier(FactionData faction)
{
    int value = GetValue(faction.id);
    if (value <= faction.hostileThreshold) return RelationTier.Hostile;
    if (value >= faction.favorableThreshold) return RelationTier.Favorable;
    return RelationTier.Neutral;
}
```

## Criterio de listo
- [ ] Existen al menos 2 facciones configuradas en `Assets/_Project/Data/Factions/`.
- [ ] Las decisiones de eventos modifican su relación oculta.
- [ ] Cruzar un umbral dispara un evento o bandera de represalia/recompensa.

## Notas
Nueva tarea agregada para cubrir el GDD y conectar `D07` al código real.
