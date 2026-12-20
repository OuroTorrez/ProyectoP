# Diseño: Tablero de desarrollo híbrido (Proyecto P)

**Fecha:** 2026-12-20  
**Estado:** Pendiente de aprobación  
**Alcance:** Sistema de gestión de tareas híbrido (fuente de verdad local en Markdown + sincronización con GitHub Projects) y backlog completo v0.1 (`M0`–`M6`) alineado con el GDD `v2.0.0`.

---

## 1. Intención y por qué

El tablero actual (`Proyecto P – Tablero de desarrollo.xlsx`) es un archivo binario difícil de leer/editar por IA, propenso a conflictos en Git y sin espacio cómodo para guías prácticas paso a paso dentro de Unity.

Se busca una interfaz clara y definida que permita:
- **Edición fluida con IA y control de versiones en Git** (archivos de texto plano legibles).
- **Visualización tipo Kanban/Tabla en GitHub Projects** para el seguimiento diario del desarrollador.
- **Control de estado, dependencias, hitos, horas estimadas/reales y fechas límite**.
- **Descripciones claras con guías paso a paso de Unity `6000.7.1f1` (2D)** (por ejemplo: dónde crear el `ScriptableObject`, qué componente añadir en el Inspector, qué prefab armar y cómo verificarlo).
- **Cobertura completa del GDD `v2.0.0`**, incorporando los sistemas que quedaron fuera del Excel inicial.

## 2. Metas, no-metas y anti-metas

**Metas:**
- Tener una única fuente de verdad en texto plano dentro de `docs/roadmap/`.
- Poder regenerar un índice general legible (`docs/roadmap/README.md`) y validar dependencias con un solo comando.
- Poder sincronizar tareas hacia GitHub Issues y GitHub Projects (usando `gh`) de forma idempotente (sin duplicar issues).
- Incluir todas las tareas del Excel (33) más las tareas faltantes del GDD (9), sumando **42 tareas** organizadas en `M0`–`M6`.
- Mantener el registro de decisiones abiertas (`D01`–`D10`).

**No-metas:**
- No se elimina ni modifica el archivo `.xlsx` original (queda como respaldo histórico).
- No se implementa código de gameplay en Unity como parte de esta tarea; solo se crea la estructura documental y de sincronización del tablero.
- No se requiere montar un servidor web propio ni bases de datos externas.

**Anti-metas (qué haría fallar este diseño):**
- Depender de un solo archivo gigante de JSON/YAML difícil de editar parcialmente por IA.
- Crear guías genéricas sin pasos concretos aplicables a Unity `6000.7.1f1`.
- Sincronización frágil que duplique Issues en GitHub al correrse dos veces.

## 3. Enfoques considerados

| Enfoque | Resumen | Trade-offs | Decisión |
| :--- | :--- | :--- | :--- |
| **A. Híbrido (Markdown en repo + GitHub Projects)** | Un `.md` por tarea con frontmatter YAML + script Python que regenera el índice y sincroniza a GitHub Issues / Project v2 vía `gh`. | Requiere un script corto de sincronización, pero da edición perfecta para IA, historial Git limpio y vista Kanban en GitHub. | **Elegido** |
| **B. Solo GitHub Projects + Issues** | Todo vive únicamente en GitHub. | Cero archivos extra en repo, pero la IA depende de red/permisos para cada lectura o cambio. | Descartado |
| **C. Solo local (Markdown + HTML)** | Sin conexión con GitHub Projects. | 100% offline, pero pierde la visualización y relación con PRs/commits en GitHub. | Descartado |

## 4. Estructura del sistema en el repo

```text
docs/roadmap/
├── README.md                 # Índice auto-generado (avance por hito, horas, tabla de tareas)
├── board.json                # Metadatos de hitos (M0–M6), estados, áreas y opciones de GitHub Project
├── DECISIONS.md              # Registro de decisiones D01–D10 (estado, fecha límite, resolución)
└── tasks/
    ├── T01-configurar-git-unity.md
    ├── T02-estructura-carpetas-asmdef.md
    └── ... (42 archivos, uno por tarea)

.github/ISSUE_TEMPLATE/
└── tarea-proyecto-p.yml      # Plantilla para nuevas tareas creadas desde GitHub

scripts/
└── sync_board.py             # Script Python (stdlib): validar, regenerar índice y sincronizar con gh
```

### Esquema de cada tarea (`docs/roadmap/tasks/TXX-slug.md`)

```yaml
---
id: T01
title: Configurar git y Unity para control de versiones
milestone: M0 Setup
status: Por hacer          # Por hacer | En curso | Bloqueada | Hecha
priority: Alta             # Alta | Media | Baja
area: Setup                # Setup | Core | Base | Expedición | Combate | Narrativa | Arte | Audio | UI | QA
estimate_hours: 2
actual_hours: 0
due_date: 2026-12-27
depends_on: []             # Ej: [T01, D03]
github_issue: null         # Se rellena automáticamente al sincronizar
---
```

Secciones estándar del cuerpo Markdown:
1. `## Objetivo`
2. `## Entregable`
3. `## Guía paso a paso en Unity` (pasos concretos en editor/Inspector/Assets/C#)
4. `## Ejemplo / Referencia` (estructura de datos, firma de clase o ejemplo breve)
5. `## Criterio de listo` (checklist `- [ ]`)
6. `## Notas`

## 5. Sincronización con GitHub Projects (`scripts/sync_board.py`)

El script usa únicamente la librería estándar de Python y la CLI `gh`:
- `python scripts/sync_board.py --rebuild-index` — valida frontmatter/dependencias y regenera `docs/roadmap/README.md`.
- `python scripts/sync_board.py --dry-run` — muestra las operaciones que haría en GitHub sin modificar nada.
- `python scripts/sync_board.py --sync --project <numero>` — crea o actualiza Issues en `OuroTorrez/ProyectoP` con labels (`hito:*`, `area:*`, `estado:*`), guarda el número en `github_issue` en cada `.md` y sincroniza los items al GitHub Project v2 indicado.

## 6. Backlog completo v0.1 (`M0`–`M6`, 42 tareas)

Se mantienen las **33 tareas del Excel** (renumeradas por hito o manteniendo IDs claros `T01`–`T33` para las originales y `T34`–`T42` para las nuevas — **decisión del diseñador:** mantener `T01`–`T33` originales para trazabilidad con el Excel y añadir `T34`–`T42` en el hito que corresponda) con **estimaciones ajustadas** donde el Excel se quedó corto, más **9 tareas faltantes del GDD**:

- **M0 Setup:** `T01`–`T03` (sin cambios de alcance; se añade detalle de `.gitattributes`/LFS en `T01`).
- **M1 Grid hex:** `T04`–`T07`.
- **M2 Base:** `T08`–`T14` + **3 nuevas**:
  - `T34` — **Regla base de adyacencia de edificios** (bono configurable por edificios vecinos del mismo tipo, GDD págs. 7–8).
  - `T35` — **Edificios de equipo y consumibles** (armas, armaduras e ítems crafteables básicos, GDD pág. 8).
  - `T36` — **Cola de investigación limitada** (cola estilo XCOM que desbloquea mejoras/recetas, GDD págs. 7–8).
- **M3 Expedición:** `T15`–`T19` + **2 nuevas**:
  - `T37` — **Entrenamiento de aldeanos a peleadores comunes** (nombre generado, rasgos menores, inversión visible, GDD págs. 11–12).
  - `T38` — **Peleadores especiales** (estructura para descubrir/reclutar personajes con rasgos únicos e impacto narrativo, GDD pág. 12).
- **M4 Combate:** `T20`–`T25` + **1 nueva**:
  - `T39` — **Integración de equipo y consumibles en combate** (usar armas, armaduras y consumibles de la base en batalla, GDD págs. 9, 11).
- **M5 Bucle cerrado:** `T26`–`T29` + **1 nueva**:
  - `T40` — **Sistema de facciones y relación oculta** (estado hostil/neutral/favorable por grupo y umbrales de evento, vinculado a `D07`, GDD pág. 12).
- **M6 Vertical slice:** `T30`–`T33` + **2 nuevas**:
  - `T41` — **Pipeline visual base (Aseprite + shader crayón/cómic)** (sprites hexagonales isométricos mínimos y prueba de shader 2D, vinculado a `D01`, GDD págs. 6–7).
  - `T42` — **Audio base (FL Studio + AudioManager)** (música mínima y SFX esenciales de UI, base y combate, GDD págs. 6, 14).

### Ajustes de estimación propuestos
Para reflejar trabajo real de un solo desarrollador en Unity (código + UI + pruebas):
- `T14` Guardado JSON: 4h → **6h**
- `T20` Combate por turnos (núcleo): 5h → **8h**
- `T22` Coberturas y % acierto: 5h → **6h**
- `T24` IA enemiga básica: 5h → **7h**
- `T30` Contenido Acto 1: 5h → **8h**

## 7. Decisiones dejadas al ejecutor
- Slugs exactos de los 42 archivos Markdown en `docs/roadmap/tasks/`.
- Redacción específica de los pasos en Unity para cada tarea (siempre referenciando Unity `6000.7.1f1` y paquetes del proyecto actual).
- Implementación interna de `scripts/sync_board.py` (sin dependencias externas, compatible con Windows PowerShell).
