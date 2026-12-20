#!/usr/bin/env python3
"""
sync_board.py — Valida tareas en docs/roadmap/tasks/, regenera docs/roadmap/README.md
y sincroniza de forma idempotente con GitHub Issues y GitHub Projects v2 usando `gh`.

Sin dependencias externas (solo librería estándar de Python 3.9+).

Ejemplos de uso:
  python scripts/sync_board.py --rebuild-index
  python scripts/sync_board.py --dry-run
  python scripts/sync_board.py --sync
  python scripts/sync_board.py --sync --project 1 --owner OuroTorrez
"""

from __future__ import annotations

import argparse
import json
import re
import subprocess
import sys
from collections import defaultdict
from dataclasses import dataclass
from pathlib import Path
from typing import Dict, List, Optional, Tuple

ROOT = Path(__file__).resolve().parent.parent
ROADMAP_DIR = ROOT / "docs" / "roadmap"
TASKS_DIR = ROADMAP_DIR / "tasks"
BOARD_JSON = ROADMAP_DIR / "board.json"
README_MD = ROADMAP_DIR / "README.md"
DECISIONS_MD = ROADMAP_DIR / "DECISIONS.md"


@dataclass
class Task:
    path: Path
    meta: Dict[str, object]
    body: str
    raw_frontmatter_lines: List[str]

    @property
    def id(self) -> str:
        return str(self.meta.get("id", "")).strip()

    @property
    def title(self) -> str:
        return str(self.meta.get("title", "")).strip()

    @property
    def milestone(self) -> str:
        return str(self.meta.get("milestone", "")).strip()

    @property
    def status(self) -> str:
        return str(self.meta.get("status", "Por hacer")).strip()

    @property
    def priority(self) -> str:
        return str(self.meta.get("priority", "Media")).strip()

    @property
    def area(self) -> str:
        return str(self.meta.get("area", "Core")).strip()

    @property
    def estimate_hours(self) -> float:
        try:
            return float(self.meta.get("estimate_hours", 0))
        except (TypeError, ValueError):
            return 0.0

    @property
    def actual_hours(self) -> float:
        try:
            return float(self.meta.get("actual_hours", 0))
        except (TypeError, ValueError):
            return 0.0

    @property
    def due_date(self) -> str:
        return str(self.meta.get("due_date", "")).strip()

    @property
    def depends_on(self) -> List[str]:
        val = self.meta.get("depends_on", [])
        if isinstance(val, list):
            return [str(x).strip() for x in val if str(x).strip()]
        return []

    @property
    def github_issue(self) -> Optional[int]:
        val = self.meta.get("github_issue")
        if val is None or str(val).strip().lower() in ("", "null", "none"):
            return None
        try:
            return int(val)
        except (TypeError, ValueError):
            return None


def parse_scalar(value: str) -> object:
    v = value.strip()
    if v in ("null", "Null", "NULL", "~", ""):
        return None
    if v.startswith("[") and v.endswith("]"):
        inner = v[1:-1].strip()
        if not inner:
            return []
        return [item.strip().strip("'\"") for item in inner.split(",") if item.strip()]
    if (v.startswith('"') and v.endswith('"')) or (v.startswith("'") and v.endswith("'")):
        return v[1:-1]
    if re.fullmatch(r"-?\d+", v):
        return int(v)
    if re.fullmatch(r"-?\d+\.\d+", v):
        return float(v)
    return v


def parse_task_file(path: Path) -> Task:
    text = path.read_text(encoding="utf-8")
    if not text.startswith("---"):
        raise ValueError(f"{path.name}: falta frontmatter YAML inicial ('---').")
    parts = text.split("---", 2)
    if len(parts) < 3:
        raise ValueError(f"{path.name}: frontmatter YAML sin cierre ('---').")
    fm_lines = parts[1].strip("\r\n").splitlines()
    body = parts[2].lstrip("\r\n")
    meta: Dict[str, object] = {}
    for line in fm_lines:
        stripped = line.strip()
        if not stripped or stripped.startswith("#"):
            continue
        if ":" not in line:
            raise ValueError(f"{path.name}: línea inválida en frontmatter: {line!r}")
        key, raw_val = line.split(":", 1)
        # Quitar comentario inline fuera de comillas si aplica
        raw_val = re.sub(r"\s+#.*$", "", raw_val).strip()
        meta[key.strip()] = parse_scalar(raw_val)
    return Task(path=path, meta=meta, body=body, raw_frontmatter_lines=fm_lines)


def update_frontmatter_field(path: Path, key: str, new_value: str) -> None:
    text = path.read_text(encoding="utf-8")
    parts = text.split("---", 2)
    if len(parts) < 3:
        return
    fm_lines = parts[1].strip("\r\n").splitlines()
    updated = False
    out_lines = []
    for line in fm_lines:
        if re.match(rf"^\s*{re.escape(key)}\s*:", line):
            out_lines.append(f"{key}: {new_value}")
            updated = True
        else:
            out_lines.append(line)
    if not updated:
        out_lines.append(f"{key}: {new_value}")
    new_text = "---\n" + "\n".join(out_lines) + "\n---\n" + parts[2].lstrip("\r\n")
    path.write_text(new_text, encoding="utf-8")


def load_decision_ids() -> set:
    if not DECISIONS_MD.exists():
        return set()
    content = DECISIONS_MD.read_text(encoding="utf-8")
    return set(re.findall(r"^\|\s*(D\d+)\s*\|", content, flags=re.MULTILINE))


def load_board() -> dict:
    return json.loads(BOARD_JSON.read_text(encoding="utf-8"))


def task_sort_key(task: Task) -> Tuple[int, str]:
    m = re.match(r"^[A-Za-z]+(\d+)$", task.id)
    return (int(m.group(1)) if m else 9999, task.id)


def load_tasks() -> List[Task]:
    if not TASKS_DIR.exists():
        return []
    tasks = [parse_task_file(p) for p in sorted(TASKS_DIR.glob("*.md"))]
    return sorted(tasks, key=task_sort_key)


def validate_tasks(tasks: List[Task], board: dict) -> List[str]:
    errors: List[str] = []
    valid_statuses = set(board.get("statuses", []))
    valid_priorities = set(board.get("priorities", []))
    valid_areas = set(board.get("areas", []))
    valid_milestones = {m["name"] for m in board.get("milestones", [])}
    task_ids = [t.id for t in tasks]
    seen = set()
    for tid in task_ids:
        if not tid:
            errors.append("Hay una tarea sin campo 'id'.")
        elif tid in seen:
            errors.append(f"ID duplicado: {tid}")
        seen.add(tid)

    decision_ids = load_decision_ids()
    known_deps = seen | decision_ids

    for t in tasks:
        if not t.title:
            errors.append(f"{t.id or t.path.name}: falta 'title'.")
        if t.milestone not in valid_milestones:
            errors.append(f"{t.id}: hito inválido '{t.milestone}'.")
        if t.status not in valid_statuses:
            errors.append(f"{t.id}: estado inválido '{t.status}'.")
        if t.priority not in valid_priorities:
            errors.append(f"{t.id}: prioridad inválida '{t.priority}'.")
        if t.area not in valid_areas:
            errors.append(f"{t.id}: área inválida '{t.area}'.")
        if t.due_date and not re.fullmatch(r"\d{4}-\d{2}-\d{2}", t.due_date):
            errors.append(f"{t.id}: fecha inválida '{t.due_date}' (usar YYYY-MM-DD).")
        for dep in t.depends_on:
            if dep not in known_deps:
                errors.append(f"{t.id}: dependencia desconocida '{dep}'.")
        if "## Guía paso a paso en Unity" not in t.body:
            errors.append(f"{t.id}: falta sección '## Guía paso a paso en Unity'.")
        if "## Criterio de listo" not in t.body:
            errors.append(f"{t.id}: falta sección '## Criterio de listo'.")
    return errors


def format_hours(val: float) -> str:
    return f"{int(val)}" if float(val).is_integer() else f"{val:.1f}"


def rebuild_index(tasks: List[Task], board: dict) -> None:
    by_ms: Dict[str, List[Task]] = defaultdict(list)
    for t in tasks:
        by_ms[t.milestone].append(t)

    total_tasks = len(tasks)
    done_tasks = sum(1 for t in tasks if t.status == "Hecha")
    total_est = sum(t.estimate_hours for t in tasks)
    total_act = sum(t.actual_hours for t in tasks)

    lines: List[str] = [
        f"# Tablero de desarrollo — {board['project_name']}",
        "",
        f"> **Auto-generado** por `scripts/sync_board.py --rebuild-index` (no edites las tablas a mano; edita los archivos en [`tasks/`](tasks/)).",
        "",
        f"- **GDD base:** `v{board['gdd_version']}` · **Unity:** `{board['unity_version']}` · **Repo:** `{board['repo']}`",
        f"- **Progreso total:** **{done_tasks}/{total_tasks}** tareas hechas · **{format_hours(total_est)} h** estimadas · **{format_hours(total_act)} h** reales",
        f"- **Decisiones abiertas:** ver [DECISIONS.md](DECISIONS.md)",
        "",
        "## Resumen por hito",
        "",
        "| Hito | Objetivo | Ventana | Tareas | Hechas | Horas est. | Horas reales |",
        "| :--- | :--- | :--- | :---: | :---: | :---: | :---: |",
    ]

    for ms in board.get("milestones", []):
        ms_tasks = by_ms.get(ms["name"], [])
        ms_done = sum(1 for t in ms_tasks if t.status == "Hecha")
        ms_est = sum(t.estimate_hours for t in ms_tasks)
        ms_act = sum(t.actual_hours for t in ms_tasks)
        window = f"{ms['start_date']} → {ms['due_date']}"
        lines.append(
            f"| **{ms['name']}** | {ms['objective']} | `{window}` | {len(ms_tasks)} | {ms_done} | {format_hours(ms_est)}h | {format_hours(ms_act)}h |"
        )

    lines.extend(["", "## Todas las tareas", ""])

    for ms in board.get("milestones", []):
        ms_tasks = by_ms.get(ms["name"], [])
        if not ms_tasks:
            continue
        lines.extend([
            f"### {ms['name']}",
            "",
            "| ID | Tarea | Estado | Área | Prioridad | Est. | Fecha límite | Depende de | Issue |",
            "| :--- | :--- | :---: | :---: | :---: | :---: | :---: | :--- | :---: |",
        ])
        for t in sorted(ms_tasks, key=task_sort_key):
            rel = f"tasks/{t.path.name}"
            deps = ", ".join(t.depends_on) if t.depends_on else "—"
            issue = f"#{t.github_issue}" if t.github_issue else "—"
            lines.append(
                f"| [{t.id}]({rel}) | {t.title} | `{t.status}` | {t.area} | {t.priority} | {format_hours(t.estimate_hours)}h | `{t.due_date}` | {deps} | {issue} |"
            )
        lines.append("")

    lines.extend([
        "## Flujo de trabajo (humano + IA)",
        "",
        "1. **Editar tareas con IA:** modifica directamente el archivo `.md` correspondiente en `docs/roadmap/tasks/`.",
        "2. **Validar y actualizar este índice:**",
        "   ```powershell",
        "   python scripts/sync_board.py --rebuild-index",
        "   ```",
        "3. **Previsualizar cambios para GitHub:**",
        "   ```powershell",
        "   python scripts/sync_board.py --dry-run",
        "   ```",
        "4. **Sincronizar Issues y GitHub Projects (requiere `gh auth login`):**",
        "   ```powershell",
        "   python scripts/sync_board.py --sync",
        "   # O añadiendo los issues a un Project v2 existente:",
        "   python scripts/sync_board.py --sync --project 1 --owner OuroTorrez",
        "   ```",
        "",
    ])

    README_MD.write_text("\n".join(lines), encoding="utf-8")


def run_gh(args: List[str], check: bool = True) -> subprocess.CompletedProcess:
    return subprocess.run(
        ["gh"] + args,
        capture_output=True,
        text=True,
        encoding="utf-8",
        check=check,
    )


def ensure_label(repo: str, name: str, color: str, dry_run: bool) -> None:
    if dry_run:
        return
    run_gh(["label", "create", name, "--repo", repo, "--color", color, "--force"], check=False)


def issue_title(task: Task) -> str:
    return f"[{task.id}] {task.title}"


def issue_body(task: Task) -> str:
    deps = ", ".join(task.depends_on) if task.depends_on else "Ninguna"
    header = (
        f"| Campo | Valor |\n"
        f"| :--- | :--- |\n"
        f"| **ID** | `{task.id}` |\n"
        f"| **Hito** | `{task.milestone}` |\n"
        f"| **Estado** | `{task.status}` |\n"
        f"| **Área** | `{task.area}` |\n"
        f"| **Prioridad** | `{task.priority}` |\n"
        f"| **Horas est.** | {format_hours(task.estimate_hours)} h |\n"
        f"| **Fecha límite** | `{task.due_date}` |\n"
        f"| **Depende de** | {deps} |\n"
        f"| **Fuente local** | `docs/roadmap/tasks/{task.path.name}` |\n\n---\n\n"
    )
    return header + task.body.strip() + "\n"


def slug_label(prefix: str, value: str) -> str:
    clean = value.lower().replace(" ", "-")
    return f"{prefix}:{clean}"


def sync_github(tasks: List[Task], board: dict, dry_run: bool, project_number: Optional[int], owner: Optional[str]) -> None:
    repo = board["repo"]
    existing_by_id: Dict[str, int] = {}

    if not dry_run:
        res = run_gh(["issue", "list", "--repo", repo, "--state", "all", "--limit", "500", "--json", "number,title"])
        for item in json.loads(res.stdout or "[]"):
            m = re.match(r"^\[(T\d+)\]", item.get("title", ""))
            if m:
                existing_by_id[m.group(1)] = int(item["number"])

        ensure_label(repo, "tarea", "1d76db", dry_run)
        for ms in board.get("milestones", []):
            ensure_label(repo, slug_label("hito", ms["id"]), "5319e7", dry_run)
        for area in board.get("areas", []):
            ensure_label(repo, slug_label("area", area), "0e8a16", dry_run)

    for t in tasks:
        ms_code = t.milestone.split(" ", 1)[0]
        labels = ["tarea", slug_label("hito", ms_code), slug_label("area", t.area)]
        title = issue_title(t)
        body = issue_body(t)
        num = t.github_issue or existing_by_id.get(t.id)

        if dry_run:
            action = f"UPDATE #{num}" if num else "CREATE"
            proj_note = f" -> Project #{project_number}" if project_number else ""
            print(f"[DRY-RUN] {action}: {title} | labels={labels} | status={t.status}{proj_note}")
            continue

        if num:
            run_gh(["issue", "edit", str(num), "--repo", repo, "--title", title, "--body", body, "--add-label", ",".join(labels)])
            target_state = "close" if t.status == "Hecha" else "reopen"
            run_gh(["issue", target_state, str(num), "--repo", repo], check=False)
            print(f"Actualizado #{num}: {title}")
        else:
            res = run_gh(["issue", "create", "--repo", repo, "--title", title, "--body", body, "--label", ",".join(labels)])
            url = (res.stdout or "").strip()
            m = re.search(r"/issues/(\d+)$", url)
            if m:
                num = int(m.group(1))
                update_frontmatter_field(t.path, "github_issue", str(num))
                if t.status == "Hecha":
                    run_gh(["issue", "close", str(num), "--repo", repo], check=False)
                print(f"Creado #{num}: {title}")
            else:
                print(f"Creado (sin número detectado): {title} -> {url}")

        if project_number and owner and num:
            issue_url = f"https://github.com/{repo}/issues/{num}"
            run_gh(["project", "item-add", str(project_number), "--owner", owner, "--url", issue_url], check=False)

    if not dry_run:
        rebuild_index(load_tasks(), board)


def main() -> int:
    parser = argparse.ArgumentParser(description="Gestiona y sincroniza el tablero híbrido de Proyecto P.")
    parser.add_argument("--rebuild-index", action="store_true", help="Valida tareas y regenera docs/roadmap/README.md.")
    parser.add_argument("--dry-run", action="store_true", help="Previsualiza la sincronización con GitHub sin hacer cambios.")
    parser.add_argument("--sync", action="store_true", help="Crea o actualiza Issues en GitHub (y los agrega a un Project si se indica).")
    parser.add_argument("--project", type=int, default=None, help="Número del GitHub Project v2.")
    parser.add_argument("--owner", type=str, default=None, help="Owner del GitHub Project v2 (ej. OuroTorrez).")
    args = parser.parse_args()

    if not (args.rebuild_index or args.dry_run or args.sync):
        args.rebuild_index = True

    board = load_board()
    tasks = load_tasks()
    errors = validate_tasks(tasks, board)
    if errors:
        print("ERRORES DE VALIDACIÓN:", file=sys.stderr)
        for err in errors:
            print(f"  - {err}", file=sys.stderr)
        return 1

    print(f"Validación OK: {len(tasks)} tareas encontradas.")

    if args.rebuild_index:
        rebuild_index(tasks, board)
        print(f"Índice actualizado: {README_MD.relative_to(ROOT)}")

    if args.dry_run or args.sync:
        owner = args.owner or board["repo"].split("/")[0]
        sync_github(tasks, board, dry_run=args.dry_run and not args.sync, project_number=args.project, owner=owner)

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
