---
id: T17
title: Equipo de expedición
milestone: M3 Expedición
status: Por hacer
priority: Alta
area: Expedición
estimate_hours: 4
actual_hours: 0
due_date: 2027-03-21
depends_on: [T14, T16, T35, T37, T38]
github_issue: 17
---
## Objetivo
Permitir armar el escuadrón que saldrá de la base hacia una expedición, asignando peleadores (comunes o especiales) y equipo/consumibles del inventario.

## Entregable
- Pantalla/panel `ExpeditionPrepUI` para elegir hasta `N` peleadores (ej. 2–4) y equiparles arma, armadura y consumibles de `InventoryStore` (`T35`).
- Al confirmar salida, los peleadores pasan a estado `EnExpedicion` y los ítems se descuentan de la base.

## Guía paso a paso en Unity
1. Crear `ExpeditionParty.cs` en `Assets/_Project/Expedition/Party/`.
2. En la escena de base, añadir un botón `Preparar Expedición` que abra `ExpeditionPrepUI`.
3. Mostrar la lista de peleadores disponibles (`!isInExpedition && !isDead`) y dropdowns/slots para asignar arma, armadura y consumible desde `InventoryStore`.
4. Al pulsar `Partir`, guardar el estado de la base (`SaveSystem`), marcar los peleadores como `EnExpedicion` y cargar `SC_Expedition`.

## Ejemplo / Referencia
```csharp
public class ExpeditionLoadout
{
    public List<string> FighterIds = new();
    public Dictionary<string, EquippedItems> EquipmentByFighter = new();
}
```

## Criterio de listo
- [ ] Se pueden elegir peleadores y asignar equipo fabricado en la base.
- [ ] No se puede salir con 0 peleadores ni duplicar el mismo ítem en dos slots.
- [ ] Los peleadores elegidos quedan no disponibles en la base mientras dure la expedición.

## Notas
Cuando termine la expedición (`T19`), los sobrevivientes y su equipo vuelven a estar disponibles.
