---
id: T13
title: UI de construcción y panel de edificio
milestone: M2 Base
status: Por hacer
priority: Alta
area: UI
estimate_hours: 4
actual_hours: 0
due_date: 2027-02-07
depends_on: [T12]
github_issue: 13
---
## Objetivo
Permitir jugar todo el ciclo básico de la base desde la interfaz gráfica sin necesidad de tocar el Inspector de Unity.

## Entregable
- Menú de construcción con botones dinámicos generados desde la lista de `BuildingData` (mostrando costos y si alcanza el saldo).
- Panel lateral de inspección al seleccionar un edificio ya construido: nombre, terreno, desglose de producción (base, terreno, adyacencia), botones `+ / -` para asignar aldeanos.

## Guía paso a paso en Unity
1. En el `Canvas` principal, crear `BuildMenuPanel` (parte inferior) y `BuildingInspectorPanel` (lateral derecho, oculto por defecto).
2. Crear prefab `PF_UI_BuildButton` con nombre, icono y texto de costo; instanciar uno por cada `BuildingData`.
3. Conectar cada botón a `BuildingPlacer.StartPlacement(data)`.
4. Conectar los botones `+` y `-` del panel de inspección a `VillagerManager.AssignToBuilding(...)` y `UnassignFromBuilding(...)`.
5. Añadir soporte de tecla `Esc` o clic derecho para cancelar el modo construcción y cerrar el panel.

## Ejemplo / Referencia
```csharp
public void RefreshPanel(BuildingInstance instance)
{
    titleText.text = instance.Data.displayName;
    workersText.text = $"{instance.AssignedVillagerIds.Count}/{instance.Data.maxWorkers}";
    outputText.text = $"+{productionSystem.PreviewOutput(instance):0.0} / tick";
}
```

## Criterio de listo
- [ ] El jugador puede elegir un edificio, ver su costo y construirlo en el mapa.
- [ ] Al seleccionar un edificio existente, ve su producción desglosada y puede asignar/quitar aldeanos.
- [ ] Todo el ciclo base es jugable en Play Mode sin tocar el editor.

## Notas
Cuando se agregue `T34` (adyacencia), este panel mostrará también el bono por vecinos.
