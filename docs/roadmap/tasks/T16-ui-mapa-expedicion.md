---
id: T16
title: UI del mapa de expedición
milestone: M3 Expedición
status: Por hacer
priority: Alta
area: UI
estimate_hours: 4
actual_hours: 0
due_date: 2027-03-07
depends_on: [T15]
github_issue: 16
---
## Objetivo
Mostrar visualmente el grafo en ramas generado en `T15`, permitiendo al jugador elegir el siguiente nodo o abortar la expedición antes de tiempo para mitigar pérdidas (GDD pág. 9).

## Entregable
- Escena `SC_Expedition` o panel dedicado con nodos interactivos y líneas/conexiones entre ramas.
- Botón `Abortar expedición` con diálogo de confirmación.
- Navegación funcional con nodos dummy (muestra tipo de nodo al entrar).

## Guía paso a paso en Unity
1. Crear escena `SC_Expedition` en `Assets/_Project/Scenes/` y añadirla en `File → Build Profiles` (`Scenes in Build`).
2. Crear `Canvas` con un contenedor `GraphContainer` (`RectTransform`).
3. Crear prefab `PF_UI_ExpeditionNode` con `Button`, `Image` (icono por tipo) y texto de etiqueta.
4. En `ExpeditionMapUI.cs`, posicionar cada nodo según `(layer, row)` y dibujar conexiones (con `Image` rotada/escalada o `LineRenderer`).
5. Bloquear clics en nodos que no estén en `currentNode.nextNodeIds` y conectar el botón `Abortar` a `ExpeditionController.Abort()`.

## Ejemplo / Referencia
```csharp
bool isReachable = state.CurrentNode == null
    ? node.Layer == 0
    : state.CurrentNode.NextNodeIds.Contains(node.Id);
nodeButton.interactable = isReachable;
```

## Criterio de listo
- [ ] El mapa en ramas se dibuja con conexiones legibles entre capas.
- [ ] Solo los nodos conectados al nodo actual son cliqueables.
- [ ] Se puede recorrer una expedición de inicio a jefe o abortar en cualquier momento.

## Notas
Cuando estén listos `T18` y `T25`, los nodos `Event` y `Battle` abrirán sus pantallas reales.
