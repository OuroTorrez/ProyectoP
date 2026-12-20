---
id: T15
title: Generador de expedición en ramas
milestone: M3 Expedición
status: Por hacer
priority: Alta
area: Expedición
estimate_hours: 5
actual_hours: 0
due_date: 2027-03-07
depends_on: [T02, D02]
github_issue: 15
---
## Objetivo
Generar mapas de expedición en forma de grafo acíclico dirigido (ramas tipo *Slay the Spire*) de forma determinista mediante una semilla (`seed`).

## Entregable
- `ExpeditionNodeType` (`Start`, `Battle`, `Event`, `Loot`, `Boss`).
- `ExpeditionGraph` y `ExpeditionGenerator` en `ProyectoP.Expedition` que producen rutas por capas garantizando que todas lleguen al jefe.
- Tests EditMode validando determinismo por semilla y alcanzabilidad del nodo `Boss`.

## Guía paso a paso en Unity
1. Crear carpeta `Assets/_Project/Expedition/Map/`.
2. Implementar `ExpeditionNode.cs` (id, layer, row, tipo, lista de `nextNodeIds`).
3. Implementar `ExpeditionGenerator.cs` usando `new System.Random(seed)` (evitar `UnityEngine.Random` global para determinismo).
4. Generar `N` capas (ej. 5 capas + nodo jefe) según lo decidido en `D02`, asegurando que todo nodo tenga al menos 1 salida hacia la siguiente capa.
5. Crear `ExpeditionGeneratorTests.cs` en `Assets/_Project/Tests/EditMode/` y ejecutarlo en Test Runner.

## Ejemplo / Referencia
```csharp
public ExpeditionGraph Generate(int seed, int layers = 5, int minWidth = 2, int maxWidth = 3)
{
    var rng = new System.Random(seed);
    // Capa 0: Start -> Capas 1..layers-1: Battle/Event/Loot -> Capa final: Boss
}
```

## Criterio de listo
- [ ] La misma semilla produce exactamente el mismo grafo de expedición.
- [ ] No existen nodos huérfanos ni callejones sin salida; toda ruta alcanza el jefe.
- [ ] Los tests EditMode pasan en verde.

## Notas
No usar `UnityEngine.Random` dentro del generador para poder reproducir bugs con solo el número de semilla.
