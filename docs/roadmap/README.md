# Tablero de desarrollo — Proyecto P

> **Auto-generado** por `scripts/sync_board.py --rebuild-index` (no edites las tablas a mano; edita los archivos en [`tasks/`](tasks/)).

- **GDD base:** `v2.0.0` · **Unity:** `6000.7.1f1` · **Repo:** `OuroTorrez/ProyectoP`
- **Progreso total:** **1/42** tareas hechas · **185 h** estimadas · **0 h** reales
- **Decisiones abiertas:** ver [DECISIONS.md](DECISIONS.md)

## Resumen por hito

| Hito | Objetivo | Ventana | Tareas | Hechas | Horas est. | Horas reales |
| :--- | :--- | :--- | :---: | :---: | :---: | :---: |
| **M0 Setup** | Repo y proyecto Unity 6000.7.1f1 listos para trabajar sin fricción | `2026-12-21 → 2027-01-03` | 3 | 1 | 7h | 0h |
| **M1 Grid hex** | Cuadrícula hexagonal isométrica reutilizable con terrenos y cámara | `2027-01-04 → 2027-01-17` | 4 | 0 | 15h | 0h |
| **M2 Base** | Construir con bonos de terreno/adyacencia, producir, investigar, craftear equipo y asignar aldeanos | `2027-01-18 → 2027-02-28` | 10 | 0 | 44h | 0h |
| **M3 Expedición** | Entrenar peleadores, descubrir especiales y recorrer expediciones en ramas con eventos y botín | `2027-03-01 → 2027-03-28` | 7 | 0 | 31h | 0h |
| **M4 Combate** | Combate táctico por turnos con coberturas, habilidades, equipo/consumibles e IA enemiga | `2027-03-29 → 2027-04-25` | 7 | 0 | 37h | 0h |
| **M5 Bucle cerrado** | Base, expedición y combate conectados con barra de amenaza, facciones ocultas y balance | `2027-04-26 → 2027-05-16` | 5 | 0 | 21h | 0h |
| **M6 Vertical slice** | Acto 1 jugable con arte/audio base, menús, playtest y build Windows v0.1 | `2027-05-17 → 2027-06-20` | 6 | 0 | 30h | 0h |

## Todas las tareas

### M0 Setup

| ID | Tarea | Estado | Área | Prioridad | Est. | Fecha límite | Depende de | Issue |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- | :---: |
| [T01](tasks/T01-configurar-git-unity.md) | Configurar git y Unity para control de versiones | `Hecha` | Setup | Alta | 2h | `2026-12-27` | — | #1 |
| [T02](tasks/T02-estructura-carpetas-asmdef.md) | Estructura de carpetas y assembly definitions | `Por hacer` | Setup | Alta | 3h | `2026-12-27` | T01 | #2 |
| [T03](tasks/T03-convenciones-repo-decisiones.md) | Convenciones del repo y decisiones iniciales | `Por hacer` | Setup | Media | 2h | `2027-01-03` | T01 | #3 |

### M1 Grid hex

| ID | Tarea | Estado | Área | Prioridad | Est. | Fecha límite | Depende de | Issue |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- | :---: |
| [T04](tasks/T04-coordenadas-hexagonales-axiales.md) | Coordenadas hexagonales axiales | `Por hacer` | Core | Alta | 4h | `2027-01-10` | T02 | #4 |
| [T05](tasks/T05-grid-hexagonal-terrenos.md) | Grid hexagonal y tipos de terreno | `Por hacer` | Core | Alta | 4h | `2027-01-10` | T04 | #5 |
| [T06](tasks/T06-render-isometrico-seleccion.md) | Render isométrico placeholder y selección | `Por hacer` | Core | Alta | 4h | `2027-01-17` | T05 | #6 |
| [T07](tasks/T07-camara-pan-zoom.md) | Cámara con pan y zoom | `Por hacer` | Core | Media | 3h | `2027-01-17` | T06 | #7 |

### M2 Base

| ID | Tarea | Estado | Área | Prioridad | Est. | Fecha límite | Depende de | Issue |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- | :---: |
| [T08](tasks/T08-sistema-recursos-hud.md) | Sistema de recursos y HUD mínimo | `Por hacer` | Base | Alta | 4h | `2027-01-24` | T02, D03 | #8 |
| [T09](tasks/T09-datos-edificios-colocacion.md) | Datos de edificios y colocación en casillas | `Por hacer` | Base | Alta | 4h | `2027-01-24` | T06, T08 | #9 |
| [T10](tasks/T10-bonos-por-terreno.md) | Bonos por terreno | `Por hacer` | Base | Media | 3h | `2027-01-31` | T09 | #10 |
| [T11](tasks/T11-produccion-ticks-velocidad.md) | Producción por ticks y velocidad de juego | `Por hacer` | Base | Alta | 4h | `2027-01-31` | T10 | #11 |
| [T12](tasks/T12-aldeanos-asignacion-edificios.md) | Aldeanos y asignación a edificios | `Por hacer` | Base | Alta | 5h | `2027-02-07` | T11 | #12 |
| [T13](tasks/T13-ui-construccion-panel-edificio.md) | UI de construcción y panel de edificio | `Por hacer` | UI | Alta | 4h | `2027-02-07` | T12 | #13 |
| [T14](tasks/T14-guardado-carga-base.md) | Guardado y carga de la base | `Por hacer` | Core | Alta | 6h | `2027-02-14` | T13 | #14 |
| [T34](tasks/T34-regla-base-adyacencia.md) | Regla base de adyacencia de edificios | `Por hacer` | Base | Media | 4h | `2027-02-14` | T10, T13 | #34 |
| [T35](tasks/T35-edificios-equipo-consumibles.md) | Edificios de equipo y consumibles | `Por hacer` | Base | Media | 5h | `2027-02-21` | T09, T13 | #35 |
| [T36](tasks/T36-cola-investigacion-limitada.md) | Cola de investigación limitada | `Por hacer` | Base | Media | 5h | `2027-02-28` | T11, T13 | #36 |

### M3 Expedición

| ID | Tarea | Estado | Área | Prioridad | Est. | Fecha límite | Depende de | Issue |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- | :---: |
| [T15](tasks/T15-generador-expedicion-ramas.md) | Generador de expedición en ramas | `Por hacer` | Expedición | Alta | 5h | `2027-03-07` | T02, D02 | #15 |
| [T16](tasks/T16-ui-mapa-expedicion.md) | UI del mapa de expedición | `Por hacer` | UI | Alta | 4h | `2027-03-07` | T15 | #16 |
| [T17](tasks/T17-equipo-expedicion.md) | Equipo de expedición | `Por hacer` | Expedición | Alta | 4h | `2027-03-21` | T14, T16, T35, T37, T38 | #17 |
| [T18](tasks/T18-nodos-evento-opciones.md) | Nodos de evento con opciones | `Por hacer` | Narrativa | Alta | 5h | `2027-03-21` | T16 | #18 |
| [T19](tasks/T19-resolucion-expedicion-botin-bajas.md) | Resolución de expedición, botín y bajas | `Por hacer` | Expedición | Alta | 4h | `2027-03-28` | T17, T18 | #19 |
| [T37](tasks/T37-entrenamiento-aldeanos-peleadores.md) | Entrenamiento de aldeanos a peleadores comunes | `Por hacer` | Expedición | Alta | 5h | `2027-03-14` | T12, D04 | #37 |
| [T38](tasks/T38-peleadores-especiales.md) | Peleadores especiales | `Por hacer` | Expedición | Media | 4h | `2027-03-14` | T37, D04 | #38 |

### M4 Combate

| ID | Tarea | Estado | Área | Prioridad | Est. | Fecha límite | Depende de | Issue |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- | :---: |
| [T20](tasks/T20-combate-turnos-nucleo.md) | Combate por turnos núcleo | `Por hacer` | Combate | Alta | 8h | `2027-04-04` | T05, D04 | #20 |
| [T21](tasks/T21-pathfinding-a-star-hex.md) | Pathfinding A* y rango de movimiento en hex | `Por hacer` | Combate | Alta | 4h | `2027-04-04` | T20 | #21 |
| [T22](tasks/T22-coberturas-probabilidad-acierto.md) | Coberturas y probabilidad de acierto | `Por hacer` | Combate | Alta | 6h | `2027-04-11` | T21 | #22 |
| [T23](tasks/T23-clases-habilidades.md) | Clases y habilidades (2 clases) | `Por hacer` | Combate | Alta | 4h | `2027-04-11` | T20 | #23 |
| [T24](tasks/T24-ia-enemiga-basica.md) | IA enemiga básica | `Por hacer` | Combate | Alta | 7h | `2027-04-18` | T22 | #24 |
| [T25](tasks/T25-ui-combate-fin-encuentro.md) | UI de combate y fin del encuentro | `Por hacer` | UI | Alta | 4h | `2027-04-25` | T24, T39 | #25 |
| [T39](tasks/T39-integracion-equipo-consumibles-combate.md) | Integración de equipo y consumibles en combate | `Por hacer` | Combate | Media | 4h | `2027-04-18` | T20, T22, T35 | #39 |

### M5 Bucle cerrado

| ID | Tarea | Estado | Área | Prioridad | Est. | Fecha límite | Depende de | Issue |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- | :---: |
| [T26](tasks/T26-barra-amenaza-cuenta-regresiva.md) | Barra de amenaza (cuenta regresiva) | `Por hacer` | Core | Alta | 4h | `2027-05-02` | T19, D05 | #26 |
| [T27](tasks/T27-fin-de-partida.md) | Fin de partida (victoria y derrota) | `Por hacer` | Core | Alta | 3h | `2027-05-09` | T26 | #27 |
| [T28](tasks/T28-conectar-combate-expedicion-base.md) | Conectar combate, expedición y base | `Por hacer` | Core | Alta | 5h | `2027-05-16` | T25, T27, T40 | #28 |
| [T29](tasks/T29-primera-pasada-balance.md) | Primera pasada de balance | `Por hacer` | QA | Media | 4h | `2027-05-16` | T28, D05 | #29 |
| [T40](tasks/T40-sistema-facciones-relacion-oculta.md) | Sistema de facciones y relación oculta | `Por hacer` | Narrativa | Media | 5h | `2027-05-09` | T18, D07 | #40 |

### M6 Vertical slice

| ID | Tarea | Estado | Área | Prioridad | Est. | Fecha límite | Depende de | Issue |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- | :---: |
| [T30](tasks/T30-contenido-acto-1.md) | Contenido del Acto 1 | `Por hacer` | Narrativa | Alta | 8h | `2027-06-06` | T29, T40, D06 | #30 |
| [T31](tasks/T31-menu-principal-pausa-tutorial.md) | Menú principal, pausa y tutorial mínimo | `Por hacer` | UI | Alta | 5h | `2027-06-06` | T30, T41, T42 | #31 |
| [T32](tasks/T32-playtest-2-3-personas.md) | Playtest con 2 o 3 personas | `Por hacer` | QA | Alta | 4h | `2027-06-13` | T31 | #32 |
| [T33](tasks/T33-build-windows-v01.md) | Build de Windows y versión 0.1 | `Por hacer` | QA | Alta | 3h | `2027-06-20` | T32 | #33 |
| [T41](tasks/T41-pipeline-visual-aseprite-shader.md) | Pipeline visual base (Aseprite + shader crayón/cómic) | `Por hacer` | Arte | Alta | 6h | `2027-05-30` | T28, D01 | #41 |
| [T42](tasks/T42-audio-base-flstudio.md) | Audio base (FL Studio + AudioManager) | `Por hacer` | Audio | Media | 4h | `2027-05-30` | T28 | #42 |

## Flujo de trabajo (humano + IA)

1. **Editar tareas con IA:** modifica directamente el archivo `.md` correspondiente en `docs/roadmap/tasks/`.
2. **Validar y actualizar este índice:**
   ```powershell
   python scripts/sync_board.py --rebuild-index
   ```
3. **Previsualizar cambios para GitHub:**
   ```powershell
   python scripts/sync_board.py --dry-run
   ```
4. **Sincronizar Issues y GitHub Projects (requiere `gh auth login`):**
   ```powershell
   python scripts/sync_board.py --sync
   # O añadiendo los issues a un Project v2 existente:
   python scripts/sync_board.py --sync --project 1 --owner OuroTorrez
   ```
