---
id: T23
title: Clases y habilidades (2 clases)
milestone: M4 Combate
status: Por hacer
priority: Alta
area: Combate
estimate_hours: 4
actual_hours: 0
due_date: 2027-04-11
depends_on: [T20]
github_issue: 23
---
## Objetivo
Dar identidad táctica distinta a los peleadores mediante clases configurables y habilidades activas desde `ScriptableObject`.

## Entregable
- `AbilityData` (`ScriptableObject`): id, nombre, costo PA, rango, cooldown, tipo de efecto (daño, curación, empuje, buff).
- `ClassData` (`ScriptableObject`): id, nombre, HP base, precisión, movimiento y lista de 2 `AbilityData`.
- 2 clases de prueba (ej. `Guardia` cuerpo a cuerpo y `Tirador` a distancia).

## Guía paso a paso en Unity
1. Crear `AbilityData.cs` y `ClassData.cs` en `Assets/_Project/Combat/Data/`.
2. En `Assets/_Project/Data/Classes/`: crear `SO_Class_Guardia` y `SO_Class_Tirador` (con 2 habilidades cada una en `Assets/_Project/Data/Abilities/`).
3. Añadir `AbilityCooldowns` a `CombatUnit`.
4. Al ejecutar una habilidad en `TurnManager`, aplicar el efecto según el `AbilityData` y activar su cooldown.

## Ejemplo / Referencia
```csharp
[CreateAssetMenu(menuName = "ProyectoP/Combat/Class Data")]
public class ClassData : ScriptableObject
{
    public string id;
    public string displayName;
    public int maxHp = 10;
    public int baseAccuracy = 75;
    public int moveRange = 4;
    public List<AbilityData> abilities = new();
}
```

## Criterio de listo
- [ ] Existen 2 clases distintas con 2 habilidades funcionales cada una.
- [ ] Los cooldowns se descuentan al iniciar cada turno propio.
- [ ] Jugar con ambas clases se siente tácticamente diferente.

## Notas
Dejar `ClassData` preparado para reutilizarlo en `T37` (entrenamiento desde aldeano).
