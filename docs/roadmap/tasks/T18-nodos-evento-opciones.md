---
id: T18
title: Nodos de evento con opciones
milestone: M3 Expedición
status: Por hacer
priority: Alta
area: Narrativa
estimate_hours: 5
actual_hours: 0
due_date: 2027-03-21
depends_on: [T16]
github_issue: 18
---
## Objetivo
Implementar los encuentros narrativos de texto corto y decisiones con peso (pilar *A Dark Room* / *Slay the Spire*) que aparecen en los nodos `Event` del mapa de expedición.

## Entregable
- `EventData` (`ScriptableObject`): id, título, texto narrativo, lista de `EventChoice` con texto, requisito opcional y consecuencias (recursos, daño/curación, ítem, cambio de amenaza, cambio de relación con facción, desbloquear peleador especial).
- `EventModalUI` para mostrar el evento y aplicar la opción elegida.
- 3 eventos de prueba configurados como assets.

## Guía paso a paso en Unity
1. Crear `EventData.cs` en `Assets/_Project/Narrative/Events/` con `[CreateAssetMenu(menuName = "ProyectoP/Narrative/Event Data")]`.
2. Definir `EventOutcome` como struct/clase serializable con campos simples (`resourceId`, `amount`, `hpDelta`, `threatDelta`, `factionId`, `factionDelta`, `unlockSpecialId`).
3. Crear 3 assets de prueba en `Assets/_Project/Data/Events/`.
4. Crear prefab `PF_UI_EventModal` con título, cuerpo de texto, contenedor de botones de opción y pantalla de resultado.
5. Conectar los nodos de tipo `Event` en `ExpeditionMapUI` para abrir `EventModalUI` con un `EventData` elegido aleatoriamente.

## Ejemplo / Referencia
```csharp
[Serializable]
public class EventChoice
{
    public string label;
    [TextArea] public string resultText;
    public List<EventOutcome> outcomes = new();
}
```

## Criterio de listo
- [ ] Existen 3 eventos de prueba en `Assets/_Project/Data/Events/`.
- [ ] Al entrar a un nodo `Event`, se muestra la UI, se elige una opción y se ven las consecuencias reales.
- [ ] El modal bloquea avanzar en el mapa hasta cerrar el resultado del evento.

## Notas
Los campos `factionId`/`factionDelta` se conectarán realmente en `T40` y `threatDelta` en `T26`.
