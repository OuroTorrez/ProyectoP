---
id: T36
title: Cola de investigación limitada
milestone: M2 Base
status: Por hacer
priority: Media
area: Base
estimate_hours: 5
actual_hours: 0
due_date: 2027-02-28
depends_on: [T11, T13]
github_issue: 36
---
## Objetivo
Implementar la investigación con cola limitada inspirada en *XCOM* (GDD págs. 7–8), obligando al jugador a priorizar qué mejoras o recetas desbloquear primero.

## Entregable
- `ResearchData` (`ScriptableObject`): id, nombre, costo en recursos, duración en ticks, prerequisitos y efecto/desbloqueo.
- `ResearchQueue` con tamaño máximo configurable (ej. 2 espacios).
- UI sencilla para encolar, ver progreso y desbloquear investigaciones.

## Guía paso a paso en Unity
1. Crear `ResearchData.cs` en `Assets/_Project/Base/Research/` con `[CreateAssetMenu(menuName = "ProyectoP/Base/Research Data")]`.
2. Crear 3 investigaciones de prueba en `Assets/_Project/Data/Research/` (ej. `SO_Tech_Herramientas`, `SO_Tech_Botiquin`, `SO_Tech_ArmasLigeras`).
3. Crear `ResearchQueue.cs` y suscribirlo a `GameClock.OnTick` (`T11`).
4. Al completarse el primer elemento de la cola, emitir `OnResearchCompleted(ResearchData)` para desbloquear un bono o receta en `T35`.
5. Añadir un botón/panel `Investigación` en la UI de la base (visible al construir un edificio de categoría `Investigacion` o desde el HUD).

## Ejemplo / Referencia
```csharp
public class ResearchQueue
{
    public int MaxQueueSize { get; } = 2;
    public readonly List<ResearchProgress> Queue = new();
    public readonly HashSet<string> CompletedIds = new();
}
```

## Criterio de listo
- [ ] No se pueden encolar más investigaciones que `MaxQueueSize`.
- [ ] El progreso avanza con `GameClock` y se detiene al pausar.
- [ ] Al completarse una investigación, queda registrada como hecha y aplica/emite su desbloqueo.

## Notas
Nueva tarea agregada para cubrir el pilar *XCOM* del GDD.
