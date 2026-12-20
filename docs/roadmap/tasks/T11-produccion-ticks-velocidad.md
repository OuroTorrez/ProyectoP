---
id: T11
title: Producción por ticks y velocidad de juego
milestone: M2 Base
status: Por hacer
priority: Alta
area: Base
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-31
depends_on: [T10]
github_issue: 11
---
## Objetivo
Establecer el pulso temporal de la base (`GameClock`) con estados `Pausa`, `1x` y `2x` para ejecutar la producción periódica de edificios y eventos temporales.

## Entregable
- `GameClock` que emite `OnTick(int tickNumber)` según la velocidad actual.
- Suscripción del sistema de producción de edificios para sumar recursos al `ResourceStore` en cada tick.
- Botones mínimos de `Pausa / 1x / 2x` en el HUD.

## Guía paso a paso en Unity
1. Crear `GameClock.cs` en `Assets/_Project/Core/Time/`.
2. Añadir `GameClock` al GameObject `BaseManager` (`Add Component → GameClock`).
3. Configurar en Inspector: `secondsPerTick` (ej. `2.0f`), `currentSpeed` (`1f`).
4. Acumular `Time.deltaTime * currentSpeed` sin usar `Time.timeScale = 0` para que la UI y la cámara sigan respondiendo en pausa.
5. En `ProductionSystem`, suscribirse a `OnTick` y aplicar la producción de cada edificio colocado.

## Ejemplo / Referencia
```csharp
private void Update()
{
    if (IsPaused) return;
    _accumulator += Time.deltaTime * _speedMultiplier;
    while (_accumulator >= secondsPerTick)
    {
        _accumulator -= secondsPerTick;
        TickCount++;
        OnTick?.Invoke(TickCount);
    }
}
```

## Criterio de listo
- [ ] En `1x` los recursos suben automáticamente cada tick.
- [ ] En `2x` la cadencia se duplica.
- [ ] En `Pausa` la producción se detiene pero la cámara y la UI siguen funcionando.

## Notas
`GameClock` también alimentará el entrenamiento de peleadores (`T37`), la cola de investigación (`T36`) y la amenaza global (`T26`).
