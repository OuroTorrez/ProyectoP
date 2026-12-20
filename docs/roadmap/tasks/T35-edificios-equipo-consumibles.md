---
id: T35
title: Edificios de equipo y consumibles
milestone: M2 Base
status: Por hacer
priority: Media
area: Base
estimate_hours: 5
actual_hours: 0
due_date: 2027-02-21
depends_on: [T09, T13]
github_issue: 35
---
## Objetivo
Dar soporte a la producción de armas, armaduras y consumibles dentro de la base para equipar expediciones, tal como describe el GDD (pág. 8).

## Entregable
- `ItemData` (`ScriptableObject`) con tipo (`Weapon`, `Armor`, `Consumable`), estadísticas/efectos y receta (`ResourceCost[]`).
- `InventoryStore` para guardar ítems crafteados en la base.
- Pestaña/panel de crafteo en edificios de categoría `Equipo` (ej. Herrería, Boticario).

## Guía paso a paso en Unity
1. Crear `ItemData.cs` en `Assets/_Project/Base/Items/` con `[CreateAssetMenu(menuName = "ProyectoP/Items/Item Data")]`.
2. Crear al menos 4 assets de prueba en `Assets/_Project/Data/Items/`: `SO_Item_Lanza`, `SO_Item_RifleRustico`, `SO_Item_ArmaduraCuero`, `SO_Item_Vendaje`.
3. Crear `InventoryStore.cs` (diccionario `itemId → cantidad` con eventos `OnInventoryChanged`).
4. En `BuildingData`, añadir `List<ItemData> craftableItems;` para edificios de categoría `Equipo`.
5. Extender el `BuildingInspectorPanel` para mostrar un botón `Fabricar` por receta válida.

## Ejemplo / Referencia
```csharp
public bool TryCraft(ItemData item, ResourceStore resources)
{
    if (!resources.TrySpendAll(item.recipe)) return false;
    AddItem(item.id, 1);
    return true;
}
```

## Criterio de listo
- [ ] Existen armas, armaduras y al menos un consumible definidos como `ScriptableObject`.
- [ ] Desde la UI del edificio de equipo se puede fabricar un ítem gastando recursos reales.
- [ ] El ítem aparece en el inventario y se persiste en `SaveSystem` (`T14`).

## Notas
Nueva tarea agregada para cubrir el GDD. Estos ítems se equiparán en `T17` y se usarán en `T39`.
