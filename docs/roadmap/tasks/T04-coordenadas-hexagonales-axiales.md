---
id: T04
title: Coordenadas hexagonales axiales
milestone: M1 Grid hex
status: Hecha
priority: Alta
area: Core
estimate_hours: 4
actual_hours: 0
due_date: 2027-01-10
depends_on: [T02]
github_issue: 4
---
## Objetivo
Implementar coordenadas axiales reutilizables para las cuadrículas hexagonales.

## Entregable
- `CoordenadaHexagonal` inmutable en `ProyectoP.Core.Hexagonal`, con vecinos, distancia, suma, resta e igualdad.
- `MetricasHexagonales` convierte entre coordenadas axiales y posiciones de mundo 2D.
- Pruebas EditMode en `Assets/_Project/Tests/EditMode/`.

## Guía paso a paso en Unity
1. Abrir `Assets/_Project/Core/Hexagonal/` para consultar las coordenadas y métricas.
2. Abrir `Window → General → Test Runner → EditMode`.
3. Ejecutar `PruebasCoordenadasHexagonales` con Run All.

## Criterio de listo
- [x] `CoordenadaHexagonal` soporta igualdad, `GetHashCode`, 6 vecinos y distancia.
- [x] La conversión de coordenadas a mundo y su inversa son coherentes en perspectiva 2D.
- [x] Las pruebas EditMode de coordenadas pasan.

## Notas
La proyección usa hexágonos con vértice superior y una escala vertical configurable de 0.5 por defecto. La coordenada se mantiene independiente de MonoBehaviour.

Verificado con Unity 6000.7.1f1 en una copia del proyecto. Las 18 pruebas EditMode pasaron y no se registraron errores de compilación ni referencias circulares.
