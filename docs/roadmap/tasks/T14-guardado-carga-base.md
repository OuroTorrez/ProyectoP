---
id: T14
title: Guardado y carga de la base
milestone: M2 Base
status: Por hacer
priority: Alta
area: Core
estimate_hours: 6
actual_hours: 0
due_date: 2027-02-14
depends_on: [T13]
github_issue: 14
---
## Objetivo
Persistir el estado completo de la base (recursos, grid, edificios, aldeanos, reloj) en JSON local para no perder el progreso entre sesiones.

## Entregable
- `SaveData` serializable (versión de esquema incluida).
- `SaveSystem` en `ProyectoP.Core` con 1 slot (`Application.persistentDataPath/save_slot_0.json`).
- Botones o atajos `Guardar` / `Cargar` para probar fácilmente.

## Guía paso a paso en Unity
1. Crear `SaveData.cs` y `SaveSystem.cs` en `Assets/_Project/Core/Persistence/`.
2. Usar `JsonUtility.ToJson(data, true)` (incluido en `com.unity.modules.jsonserialize`) y escribir/leer con `System.IO.File`.
3. Guardar solo **IDs** de `ScriptableObject` (ej. `terrainId`, `buildingId`, `resourceId`), nunca referencias directas de objetos de Unity.
4. Crear un `ContentDatabase` (`ScriptableObject`) o catálogo para resolver `id → ScriptableObject` al cargar.
5. Probar: construir 3 edificios, asignar aldeanos, guardar, detener Play Mode, volver a entrar y cargar.

## Ejemplo / Referencia
```csharp
[Serializable]
public class SaveData
{
    public int schemaVersion = 1;
    public int tickCount;
    public List<ResourceEntry> resources = new();
    public List<SavedBuilding> buildings = new();
    public List<SavedVillager> villagers = new();
}
```

## Criterio de listo
- [ ] Cerrar y volver a abrir el juego restaura recursos, edificios en sus coordenadas y aldeanos asignados.
- [ ] Incluye `schemaVersion` para futuras migraciones (`T35`–`T40`).
- [ ] Si no existe archivo de guardado o está corrupto, el juego lo maneja sin lanzar excepciones fatales.

## Notas
Estimación ajustada de 4h → 6h por la necesidad de resolver IDs ↔ `ScriptableObject` y validar carga limpia.
