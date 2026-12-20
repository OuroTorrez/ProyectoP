---
id: T08
title: Sistema de recursos y HUD mínimo
milestone: M2 Base
status: Por hacer
priority: Alta
area: Base
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-24
depends_on: [T02, D03]
github_issue: 8
---
## Objetivo
Implementar el almacén central de recursos del asentamiento con eventos de cambio y un HUD mínimo legible para validar ganancias y gastos.

## Entregable
- `ResourceType` (`ScriptableObject`) con id, nombre e icono.
- `ResourceStore` con `Add`, `TrySpend`, `GetAmount` y evento `OnResourceChanged`.
- HUD superior con texto (TextMeshPro o UI Toolkit) reflejando los valores en vivo.

## Guía paso a paso en Unity
1. Crear `ResourceType.cs` en `Assets/_Project/Base/Resources/` con `[CreateAssetMenu(menuName = "ProyectoP/Base/Resource Type")]`.
2. Crear los assets definidos en `D03` (ej. `SO_Resource_Madera`, `SO_Resource_Alimento`, `SO_Resource_Chatarra`) en `Assets/_Project/Data/Resources/`.
3. Crear `ResourceStore.cs` (serializable para facilitar `T14 Guardado`).
4. En Hierarchy: clic derecho → `UI → Canvas` (si usas uGUI) y añadir un panel horizontal arriba con un prefab `PF_UI_ResourceCounter` por recurso.
5. En el script del HUD, suscribirse a `ResourceStore.OnResourceChanged` en `OnEnable` y desuscribirse en `OnDisable`.

## Ejemplo / Referencia
```csharp
public bool TrySpend(ResourceType type, int amount)
{
    if (GetAmount(type) < amount) return false;
    _amounts[type.id] -= amount;
    OnResourceChanged?.Invoke(type, _amounts[type.id]);
    return true;
}
```

## Criterio de listo
- [ ] Existen los `ResourceType` definidos en `D03`.
- [ ] Sumar o gastar recursos actualiza el HUD automáticamente sin usar `Update()`.
- [ ] No permite saldo negativo en `TrySpend`.

## Notas
Usar `ResourceCost[]` como struct reutilizable (`ResourceType type; int amount;`) para edificios, investigación y crafteo.
