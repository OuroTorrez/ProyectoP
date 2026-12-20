---
id: T28
title: Conectar combate, expedición y base
milestone: M5 Bucle cerrado
status: Por hacer
priority: Alta
area: Core
estimate_hours: 5
actual_hours: 0
due_date: 2027-05-16
depends_on: [T25, T27, T40]
github_issue: 28
---
## Objetivo
Integrar las tres escenas/capas principales (`SC_Base`, `SC_Expedition`, `SC_Combat`) en un bucle continuo sin fugas de estado ni errores al cambiar de escena.

## Entregable
- `GameSession` persistente (`DontDestroyOnLoad` o bootstrap en escena raíz) que mantiene el estado compartido entre base, expedición y combate.
- Transiciones limpias: Base → Expedición → Evento/Combate → Resumen → Base.

## Guía paso a paso en Unity
1. Crear `GameSession.cs` en `Assets/_Project/Core/` con referencias a `ResourceStore`, `InventoryStore`, `FighterRoster`, `ThreatSystem`, `ResearchQueue` y `FactionRelationSystem`.
2. Asegurar que todas las escenas (`MainMenu`, `SC_Base`, `SC_Expedition`, `SC_Combat`) estén registradas en `Build Profiles → Scenes in Build`.
3. Verificar que al volver a `SC_Base` se reconstruyan visualmente edificios, aldeanos y recursos actuales sin duplicar objetos `DontDestroyOnLoad`.
4. Jugar una partida completa de prueba en Play Mode desde la base hasta el regreso con botín y amenaza actualizada.

## Ejemplo / Referencia
```csharp
// Flujo principal
// SC_Base -> (Partir) -> SC_Expedition -> (Battle) -> SC_Combat -> (Win/Lose) -> SC_Expedition -> (Fin/Abortar) -> SC_Base
```

## Criterio de listo
- [ ] Una partida corta se juega de principio a fin sin errores en Console.
- [ ] No se duplican `GameSession` ni `EventSystem` al cambiar entre escenas.
- [ ] El guardado/carga funciona correctamente tras regresar de una expedición.

## Notas
Usar un patrón simple de `SceneLoader` con fade opcional para evitar cortes bruscos.
